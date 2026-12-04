# Scuola .NET API

REST API multi-layer sviluppata in **.NET 8** per la gestione di **Aule**, **Docenti** e **Studenti**, con autenticazione **JWT Bearer**, autorizzazione basata sui ruoli (`Admin` / `User`), persistenza **Entity Framework Core** su **MySQL**, documentazione **Swagger / OpenAPI** e suite di test automatici con **xUnit**.

## Architettura

La solution è strutturata secondo una separazione netta dei livelli di responsabilità:

| Progetto | Ruolo |
| --- | --- |
| `ProgettoAPI` | Entry point ASP.NET Core Web API, controller REST, Swagger, configurazione JWT, global exception handling (`ProblemDetails`) |
| `ProgettoAPI.BL` | Business logic, validazioni applicative, servizio di autenticazione JWT, mapping esplicito Entity ↔ DTO |
| `ProgettoAPI.DL` | Data access layer con `ScuolaContext` (EF Core + Pomelo MySQL) e repository asincroni |
| `ProgettoAPI.Models` | DTO con DataAnnotations, enum e classi di configurazione (zero dipendenze esterne) |
| `ProgettoAPI.Tests` | Unit test e integration test in-memory su repository, servizi e controller |

## Stack Tecnologico

- **.NET 8** / **ASP.NET Core Web API**
- **Entity Framework Core 8** + **Pomelo.EntityFrameworkCore.MySql**
- **JWT Bearer Authentication** (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)
- **xUnit** + **EF Core InMemory** per i test
- **GitHub Actions** per CI automatica (`restore`, `build`, `test`)

## Funzionalità Principali

- **Autenticazione JWT e RBAC**:
  - `POST /api/Login` genera un token JWT firmato (`HMAC-SHA256`) con claim e ruoli.
  - Gli endpoint `GET` richiedono autenticazione (`[Authorize]`); le operazioni di scrittura (`POST`, `PUT`, `DELETE`) richiedono il ruolo `Admin`.
- **Gestione Aule (`/api/Aula`)**:
  - CRUD completo con filtro per capienza minima, **soft delete** (`IsEliminato`) ed eliminazione fisica protetta (impedisce l'eliminazione definitiva se sono presenti studenti assegnati all'aula, restituendo `409 Conflict`).
- **Gestione Docenti (`/api/Docente`)**:
  - CRUD completo con ricerca case-insensitive per nome/cognome e filtro per anzianità di servizio minima.
- **Gestione Studenti (`/api/Studente`)**:
  - CRUD completo con caricamento dell'aula associata, ricerca per nome/cognome, filtro per aula e per anno scolastico (1–5), e verifica dell'esistenza dell'aula assegnata.
- **Gestione errori centralizzata**:
  - `GlobalExceptionHandler` (`IExceptionHandler`) converte eccezioni applicative e impreviste in risposte standard **RFC 7807 `ProblemDetails`**.

## Prerequisiti

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- **MySQL 8+** (per l'esecuzione locale dell'API; i test automatici non richiedono un database attivo)

## Setup Locale

1. **Clona il repository**:
   ```bash
   git clone <URL_DEL_REPOSITORY>
   cd ScuolaDotNetApi
   ```

2. **Crea il database MySQL**:
   Esegui lo script [`database/schema.sql`](database/schema.sql) (e facoltativamente [`database/seed.sql`](database/seed.sql) per i dati di esempio):
   ```bash
   mysql -u root -p < database/schema.sql
   mysql -u root -p < database/seed.sql
   ```

3. **Configura i segreti locali con `dotnet user-secrets`** *(nessuna password è salvata nel repository)*:
   Genera una chiave JWT Base64 di almeno 32 byte (256 bit) e imposta la connection string e gli utenti demo locali:
   ```powershell
   # Genera una chiave casuale Base64 (PowerShell)
   $bytes = New-Object byte[] 32
   [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
   $jwtKey = [Convert]::ToBase64String($bytes)

   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=127.0.0.1;port=3306;database=Scuola;user=root;password=LA_TUA_PASSWORD;" --project ProgettoAPI/ProgettoAPI.csproj
   dotnet user-secrets set "JwtConfiguration:Key" "$jwtKey" --project ProgettoAPI/ProgettoAPI.csproj
   dotnet user-secrets set "DemoAuthUsers:0:Password" "LA_TUA_PASS_ADMIN" --project ProgettoAPI/ProgettoAPI.csproj
   dotnet user-secrets set "DemoAuthUsers:1:Password" "LA_TUA_PASS_USER" --project ProgettoAPI/ProgettoAPI.csproj
   ```

4. **Avvia l'applicazione**:
   ```bash
   dotnet run --project ProgettoAPI/ProgettoAPI.csproj
   ```
   In modalità `Development` Swagger UI è disponibile all'indirizzo configurato in [`ProgettoAPI/Properties/launchSettings.json`](ProgettoAPI/Properties/launchSettings.json) (es. `http://localhost:5144/swagger`).

## Principali Endpoint API

| Metodo | Endpoint | Accesso | Descrizione |
| --- | --- | --- | --- |
| `POST` | `/api/Login` | Pubblico | Autenticazione e generazione JWT |
| `GET` | `/api/Aula` | Autenticato | Elenco aule attive |
| `GET` | `/api/Aula/{id}` | Autenticato | Dettaglio aula |
| `GET` | `/api/Aula/capienza/{minima}` | Autenticato | Aule per capienza minima |
| `POST` | `/api/Aula` | `Admin` | Crea nuova aula |
| `PUT` | `/api/Aula/{id}` | `Admin` | Aggiorna aula |
| `DELETE` | `/api/Aula/{id}` | `Admin` | Eliminazione logica aula |
| `DELETE` | `/api/Aula/{id}/permanent` | `Admin` | Eliminazione fisica aula |
| `GET` | `/api/Docente` | Autenticato | Elenco docenti |
| `GET` | `/api/Docente/{id}` | Autenticato | Dettaglio docente |
| `GET` | `/api/Docente/search?name=` | Autenticato | Ricerca docenti |
| `GET` | `/api/Docente/anzianita/{minima}` | Autenticato | Docenti per anzianità minima |
| `POST` / `PUT` / `DELETE` | `/api/Docente` | `Admin` | Creazione, modifica, eliminazione docente |
| `GET` | `/api/Studente` | Autenticato | Elenco studenti |
| `GET` | `/api/Studente/{id}` | Autenticato | Dettaglio studente |
| `GET` | `/api/Studente/search?name=` | Autenticato | Ricerca studenti |
| `GET` | `/api/Studente/aula/{idAula}` | Autenticato | Studenti per aula |
| `GET` | `/api/Studente/anno/{anno}` | Autenticato | Studenti per anno scolastico |
| `POST` / `PUT` / `DELETE` | `/api/Studente` | `Admin` | Creazione, modifica, eliminazione studente |

## Test

Esegui l'intera suite di test senza necessità di un'istanza MySQL attiva:

```bash
dotnet test ProgettoAPI.sln
```
