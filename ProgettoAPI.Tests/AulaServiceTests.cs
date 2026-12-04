using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services;
using ProgettoAPI.Controllers;
using ProgettoAPI.DL.Models;
using ProgettoAPI.DL.Repositories;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.Tests
{
    public class AulaServiceTests
    {
        [Fact]
        public async Task CreateGetUpdateAndSoftDelete_WorkflowSucceeds()
        {
            await using var context = TestDbContextFactory.Create();
            var service = new AulaService(new AulaRepository(context));

            var created = await service.CreateAsync(new AulaDto { NomeAula = "  Aula 1A  ", Capienza = 25 });
            Assert.True(created.Id > 0);
            Assert.Equal("Aula 1A", created.NomeAula);
            Assert.False(created.IsEliminato);

            var fetched = await service.GetByIdAsync(created.Id!.Value);
            Assert.NotNull(fetched);
            Assert.Equal(25, fetched.Capienza);

            var updated = await service.UpdateAsync(created.Id.Value, new AulaDto { NomeAula = "Aula 1B", Capienza = 30 });
            Assert.True(updated);

            var byCapienza = await service.GetByCapienzaAsync(30);
            Assert.Single(byCapienza);
            Assert.Equal("Aula 1B", byCapienza[0].NomeAula);

            var softDeleted = await service.SoftDeleteAsync(created.Id.Value);
            Assert.True(softDeleted);

            Assert.Empty(await service.GetAllAsync(includeDeleted: false));
            Assert.Single(await service.GetAllAsync(includeDeleted: true));
            Assert.Null(await service.GetByIdAsync(created.Id.Value));
        }

        [Fact]
        public async Task DeletePermanent_WhenStudentsAssigned_ThrowsInvalidOperationException()
        {
            await using var context = TestDbContextFactory.Create();
            var aulaRepo = new AulaRepository(context);
            var service = new AulaService(aulaRepo);

            var aula = await service.CreateAsync(new AulaDto { NomeAula = "Lab 1", Capienza = 20 });
            context.Studente.Add(new Studente
            {
                CodiceFiscale = "VRDLCA08C12H501Z",
                Nome = "Luca",
                Cognome = "Verdi",
                Sesso = 1,
                DataNascita = new DateOnly(2008, 3, 12),
                AnnoClasse = 4,
                FkAula = aula.Id
            });
            await context.SaveChangesAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(aula.Id!.Value));
        }

        [Fact]
        public async Task DeletePermanent_WhenUnreferenced_RemovesAula()
        {
            await using var context = TestDbContextFactory.Create();
            var service = new AulaService(new AulaRepository(context));

            var aula = await service.CreateAsync(new AulaDto { NomeAula = "Lab 2", Capienza = 18 });
            Assert.True(await service.DeleteAsync(aula.Id!.Value));
            Assert.False(await service.DeleteAsync(aula.Id!.Value));
        }

        [Fact]
        public async Task GetByCapienza_WithNegativeValue_ThrowsArgumentException()
        {
            await using var context = TestDbContextFactory.Create();
            var service = new AulaService(new AulaRepository(context));

            await Assert.ThrowsAsync<ArgumentException>(() => service.GetByCapienzaAsync(-1));
        }

        [Fact]
        public async Task AulaController_ReturnsExpectedStatusCodes()
        {
            await using var context = TestDbContextFactory.Create();
            var controller = new AulaController(new AulaService(new AulaRepository(context)));

            var createResult = await controller.Create(new AulaDto { NomeAula = "Magna", Capienza = 100 });
            var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
            var createdDto = Assert.IsType<AulaDto>(createdAt.Value);

            var getOk = await controller.GetById(createdDto.Id!.Value);
            Assert.IsType<OkObjectResult>(getOk.Result);

            var getMissing = await controller.GetById(999);
            Assert.IsType<NotFoundResult>(getMissing.Result);

            var updateOk = await controller.Update(createdDto.Id.Value, new AulaDto { NomeAula = "Magna 2", Capienza = 120 });
            Assert.IsType<NoContentResult>(updateOk);

            var deleteOk = await controller.SoftDelete(createdDto.Id.Value);
            Assert.IsType<NoContentResult>(deleteOk);

            var deleteMissing = await controller.SoftDelete(999);
            Assert.IsType<NotFoundResult>(deleteMissing);
        }
    }
}
