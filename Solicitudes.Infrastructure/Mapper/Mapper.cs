using AutoMapper;
using Solicitudes.Infrastructure.Persistencia.Entidades;
using Solucion.Core.EntitiesCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitudes.Infrastructure.Mapper
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Usuario, UsuarioCore>().ReverseMap();
            CreateMap<Personaje, PersonajeCore>().ReverseMap();
            CreateMap<Solicitude, SolicitudeCore>().ReverseMap();
        }
    }
}
