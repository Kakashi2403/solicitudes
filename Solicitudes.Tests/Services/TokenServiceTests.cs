using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using Solicitudes.Application.UseCases;
using System.Threading.Tasks;
using Xunit;

namespace Solicitudes.Tests.Services
{
    public class TokenServiceTests
    {
        [Fact]
        public async Task GetToken_ReturnsToken_WhenCredentialsValid()
        {
            var user = new UsuarioCore { Id = 1, Nombre = "User", Email = "u@e.com" };

            var authRepoMock = new Mock<IAuthRepositoryAdapter>();
            authRepoMock.Setup(r => r.GetByCredentialsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(user);

            var loggerMock = new Mock<ILogger<TokenResponse>>();

            var jwtSettings = new JwtSettings { SecretKey = "mysecretkey1234567890", ExpirationMinutes = 60 };
            var options = Options.Create(jwtSettings);

            var service = new TokenService(authRepoMock.Object, loggerMock.Object, options);

            var result = await service.GetToken(new Solucion.Core.EntitiesCore.Credentials { Email = "a", Password = "b" });

            Assert.NotNull(result);
            Assert.NotNull(result.Body);
            Assert.False(string.IsNullOrWhiteSpace(result.Body.AccessToken));
        }

        [Fact]
        public async Task GetToken_ReturnsError_WhenInvalidCredentials()
        {
            var authRepoMock = new Mock<IAuthRepositoryAdapter>();
            authRepoMock.Setup(r => r.GetByCredentialsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync((Solucion.Core.EntitiesCore.UsuarioCore?)null);

            var loggerMock = new Mock<ILogger<TokenResponse>>();

            var jwtSettings = new JwtSettings { SecretKey = "mysecretkey1234567890", ExpirationMinutes = 60 };
            var options = Options.Create(jwtSettings);

            var service = new TokenService(authRepoMock.Object, loggerMock.Object, options);

            var result = await service.GetToken(new Solucion.Core.EntitiesCore.Credentials { Email = "a", Password = "b" });

            Assert.NotNull(result);
            Assert.NotNull(result.Error);
        }
    }
}
