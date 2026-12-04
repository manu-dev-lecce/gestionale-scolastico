using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services;
using ProgettoAPI.Controllers;
using ProgettoAPI.DL.Repositories;
using ProgettoAPI.Models.Dto;
using ProgettoAPI.Models.Enum;

namespace ProgettoAPI.Tests
{
    public class DocenteServiceTests
    {
        [Fact]
        public async Task CreateSearchUpdateAndDelete_WorkflowSucceeds()
        {
            await using var context = TestDbContextFactory.Create();
            var service = new DocenteService(new DocenteRepository(context));

            var created = await service.CreateAsync(new DocenteDto
            {
                CodiceFiscale = "rssmra80a01h501u",
                Nome = "Marco",
                Cognome = "Rossi",
                Sesso = SessoEnum.Uomo,
                DataNascita = new DateOnly(1980, 1, 1),
                AnzianitaServizio = 12,
                Stipendio = 2350m
            });

            Assert.True(created.Id > 0);
            Assert.Equal("RSSMRA80A01H501U", created.CodiceFiscale);

            var byName = await service.GetByNameAsync("ross");
            Assert.Single(byName);

            var byAnzianita = await service.GetByAnzianitaAsync(10);
            Assert.Single(byAnzianita);

            Assert.Empty(await service.GetByNameAsync("   "));

            var updated = await service.UpdateAsync(created.Id!.Value, new DocenteDto
            {
                CodiceFiscale = "RSSMRA80A01H501U",
                Nome = "Marco",
                Cognome = "Rossi",
                Sesso = SessoEnum.Uomo,
                DataNascita = new DateOnly(1980, 1, 1),
                AnzianitaServizio = 15,
                Stipendio = 2500m
            });
            Assert.True(updated);

            var fetched = await service.GetByIdAsync(created.Id.Value);
            Assert.NotNull(fetched);
            Assert.Equal(15, fetched.AnzianitaServizio);
            Assert.Equal(2500m, fetched.Stipendio);

            Assert.True(await service.DeleteAsync(created.Id.Value));
            Assert.Null(await service.GetByIdAsync(created.Id.Value));
        }

        [Fact]
        public async Task GetByAnzianita_WithNegativeValue_ThrowsArgumentException()
        {
            await using var context = TestDbContextFactory.Create();
            var service = new DocenteService(new DocenteRepository(context));

            await Assert.ThrowsAsync<ArgumentException>(() => service.GetByAnzianitaAsync(-1));
        }

        [Fact]
        public async Task DocenteController_ReturnsExpectedStatusCodes()
        {
            await using var context = TestDbContextFactory.Create();
            var controller = new DocenteController(new DocenteService(new DocenteRepository(context)));

            var createResult = await controller.Create(new DocenteDto
            {
                CodiceFiscale = "BNCLRA85M45F205K",
                Nome = "Laura",
                Cognome = "Bianchi",
                Sesso = SessoEnum.Donna,
                DataNascita = new DateOnly(1985, 8, 5),
                AnzianitaServizio = 8,
                Stipendio = 2150m
            });

            var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
            var createdDto = Assert.IsType<DocenteDto>(createdAt.Value);

            Assert.IsType<OkObjectResult>((await controller.GetById(createdDto.Id!.Value)).Result);
            Assert.IsType<NotFoundResult>((await controller.GetById(999)).Result);
            Assert.IsType<NoContentResult>(await controller.Delete(createdDto.Id.Value));
            Assert.IsType<NotFoundResult>(await controller.Delete(999));
        }
    }
}
