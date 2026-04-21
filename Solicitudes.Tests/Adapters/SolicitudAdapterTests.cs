using AutoMapper;
using Moq;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using Solicitudes.Infrastructure.Adapters;
using Solicitudes.Infrastructure.Persistencia.Entidades;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Solicitudes.Tests.Adapters
{
    public class SolicitudAdapterTests
    {
        private readonly Mock<IUnitOfWork> unitOfWorkMock;
        private readonly Mock<IRepository<Solicitude>> repoMock;
        private readonly IMapper mapper;

        public SolicitudAdapterTests()
        {
            unitOfWorkMock = new Mock<IUnitOfWork>();
            repoMock = new Mock<IRepository<Solicitude>>();

            // Configurar AutoMapper simple usando el perfil existente si está disponible.
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new Solicitudes.Infrastructure.Mapper.MapperProfile());
            });
            mapper = config.CreateMapper();

            unitOfWorkMock.Setup(u => u.Repository<Solicitude>()).Returns(repoMock.Object);
        }

        [Fact]
        public async Task ListAsync_ReturnsMappedResults()
        {
            var entities = new List<Solicitude>
            {
                new Solicitude { Id = 1, Name = "A" },
                new Solicitude { Id = 2, Name = "B" }
            };

            repoMock.Setup(r => r.GetAsync(null)).ReturnsAsync(entities);

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);

            var result = (await adapter.ListAsync()).ToList();

            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Id == 1 && x.Name == "A");
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNullWhenNotFound()
        {
            repoMock.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Solicitude, bool>>>()))
                .ReturnsAsync(new List<Solicitude>());

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);
            var result = await adapter.GetByIdAsync(5);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_InsertsWhenNotExists()
        {
            repoMock.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Solicitude, bool>>>()))
                .ReturnsAsync(new List<Solicitude>());

            repoMock.Setup(r => r.InsertAsync(It.IsAny<Solicitude>()))
                .Returns(Task.CompletedTask)
                .Callback<Solicitude>(s => s.Id = 10);

            unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            var dto = new SolicitudeCore { Id = 0, Name = "New" };

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);
            var result = await adapter.CreateAsync(dto);

            Assert.Equal(10, result.Id);
            Assert.Equal("New", result.Name);
        }

        [Fact]
        public async Task CreateAsync_UpdatesWhenExists()
        {
            var existing = new Solicitude { Id = 2, Name = "Old" };
            repoMock.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Solicitude, bool>>>()))
                .ReturnsAsync(new List<Solicitude> { existing });

            unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            var dto = new SolicitudeCore { Id = 2, Name = "Updated" };

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);
            var result = await adapter.CreateAsync(dto);

            Assert.Equal(2, result.Id);
            Assert.Equal("Updated", result.Name);
        }

        [Fact]
        public async Task UpdateAsync_ThrowsWhenNotFound()
        {
            repoMock.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Solicitude, bool>>>()))
                .ReturnsAsync(new List<Solicitude>());

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);

            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await adapter.UpdateAsync(new SolicitudeCore { Id = 5 }));
        }

        [Fact]
        public async Task DeleteAsync_ThrowsWhenNotFound()
        {
            repoMock.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Solicitude, bool>>>()))
                .ReturnsAsync(new List<Solicitude>());

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);

            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await adapter.DeleteAsync(5));
        }

        [Fact]
        public async Task ListByUserIdAsync_ReturnsFiltered()
        {
            var entities = new List<Solicitude>
            {
                new Solicitude { Id = 1, Name = "A", UserId = 42 },
                new Solicitude { Id = 2, Name = "B", UserId = 42 },
                new Solicitude { Id = 3, Name = "C", UserId = 7 }
            };

            repoMock.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Solicitude, bool>>>()))
                .ReturnsAsync((System.Linq.Expressions.Expression<System.Func<Solicitude, bool>> expr) => entities.Where(expr.Compile()).ToList());

            var adapter = new SolicitudAdapter(unitOfWorkMock.Object, mapper);

            var result = (await adapter.ListByUserIdAsync(42)).ToList();

            Assert.Equal(2, result.Count);
        }
    }
}
