using AutoMapper;
using Solicitudes.Infrastructure.Mapper;
using Xunit;

namespace Solicitudes.Tests.Mapper
{
    public class MapperProfileTests
    {
        [Fact]
        public void AutoMapper_Configuration_IsValid()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MapperProfile());
            });

            config.AssertConfigurationIsValid();
        }
    }
}
