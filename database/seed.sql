USE Scuola;

INSERT INTO Aula (NomeAula, Capienza, IsEliminato) VALUES
('Aula 1A', 25, 0),
('Laboratorio Informatica', 30, 0),
('Aula Magna', 120, 0);

INSERT INTO Docente (CodiceFiscale, Nome, Cognome, Sesso, DataNascita, AnzianitaServizio, Stipendio) VALUES
('RSSMRA80A01H501U', 'Marco', 'Rossi', 1, '1980-01-01', 12, 2350.00),
('BNCLRA85M45F205K', 'Laura', 'Bianchi', 2, '1985-08-05', 8, 2150.00);

INSERT INTO Studente (CodiceFiscale, Nome, Cognome, Sesso, DataNascita, AnnoClasse, FkAula) VALUES
('VRDLCA08C12H501Z', 'Luca', 'Verdi', 1, '2008-03-12', 4, 1),
('GLLSVA07E55F205X', 'Sara', 'Galli', 2, '2007-05-15', 5, 2);
