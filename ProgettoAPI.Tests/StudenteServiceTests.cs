using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services;
using ProgettoAPI.Controllers;
using ProgettoAPI.DL.Repositories;
using ProgettoAPI.Models.Dto;
using ProgettoAPI.Models.Enum;

namespace ProgettoAPI.Tests
{
    public class StudenteServiceTests
    {
        [Fact]
        public async Task CreateAndFilterByAulaAndAnno_Succeeds()
        {
            await using var context = TestDbContextFactory.Create();
            var aulaRepo = new AulaRepository(context);
            var studenteRepo = new StudenteRepository(context);
            var aulaService = new AulaService(aulaRepo);
            var studenteService = new StudenteService(studenteRepo, aulaRepo);

            var aula = await aulaService.CreateAsync(new AulaDto { NomeAula = "3B", Capienza = 24 });

            var created = await studenteService.CreateAsync(new StudenteDto
            {
                CodiceFiscale = "vrdlca08c12h501z",
                Nome = "Luca",
                Cognome = "Verdi",
                Sesso = SessoEnum.Uomo,
                DataNascita = new DateOnly(2008, 3, 12),
                AnnoClasse = 4,
                FkAula = aula.Id
            });

            Assert.True(created.Id > 0);
            Assert.Equal("VRDLCA08C12H501Z", created.CodiceFiscale);
            Assert.NotNull(created.Aula);
            Assert.Equal("3B", created.Aula.NomeAula);

            Assert.Single(await studenteService.GetByAulaAsync(aula.Id!.Value));
            Assert.Single(await studenteService.GetByAnnoAsync(4));
            Assert.Single(await studenteService.GetByNameAsync("luca"));
            Assert.Empty(await studenteService.GetByAnnoAsync(2));
        }

        [Fact]
        public async Task CreateOrUpdate_WithMissingAula_ThrowsKeyNotFoundException()
        {
            await using var context = TestDbContextFactory.Create();
            var studenteService = new StudenteService(
                new StudenteRepository(context),
                new AulaRepository(context));

            var dto = new StudenteDto
            {
                CodiceFiscale = "VRDLCA08C12H501Z",
                Nome = "Luca",
                Cognome = "Verdi",
                Sesso = SessoEnum.Uomo,
                DataNascita = new DateOnly(2008, 3, 12),
                AnnoClasse = 4,
                FkAula = 999
            };

            await Assert.ThrowsAsync<KeyNotFoundException>(() => studenteService.CreateAsync(dto));
            await Assert.ThrowsAsync<KeyNotFoundException>(() => studenteService.UpdateAsync(1, dto));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public async Task GetByAnno_OutOfRange_ThrowsArgumentException(int anno)
        {
            await using var context = TestDbContextFactory.Create();
            var studenteService = new StudenteService(
                new StudenteRepository(context),
                new AulaRepository(context));

            await Assert.ThrowsAsync<ArgumentException>(() => studenteService.GetByAnnoAsync(anno));
        }

        [Fact]
        public async Task StudenteController_ReturnsExpectedStatusCodes()
        {
            await using var context = TestDbContextFactory.Create();
            var aulaRepo = new AulaRepository(context);
            var studenteService = new StudenteService(new StudenteRepository(context), aulaRepo);
            var controller = new StudenteController(studenteService);

            var createResult = await controller.Create(new StudenteDto
            {
                CodiceFiscale = "GLLSVA07E55F205X",
                Nome = "Sara",
                Cognome = "Galli",
                Sesso = SessoEnum.Donna,
                DataNascita = new DateOnly(2007, 5, 15),
                AnnoClasse = 5
            });

            var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
            var createdDto = Assert.IsType<StudenteDto>(createdAt.Value);

            Assert.IsType<OkObjectResult>((await controller.GetById(createdDto.Id!.Value)).Result);
            Assert.IsType<NotFoundResult>((await controller.GetById(999)).Result);

            var updated = await controller.Update(createdDto.Id.Value, new StudenteDto
            {
                CodiceFiscale = "GLLSVA07E55F205X",
                Nome = "Sara",
                Cognome = "Galli",
                Sesso = SessoEnum.Donna,
                DataNascita = new DateOnly(2007, 5, 15),
                AnnoClasse = 5
            });
            Assert.IsType<NoContentResult>(updated);

            Assert.IsType<NoContentResult>(await controller.Delete(createdDto.Id.Value));
            Assert.IsType<NotFoundResult>(await controller.Delete(999));
        }
    }
}
