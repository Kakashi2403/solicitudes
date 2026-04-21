using AutoMapper;
using Solicitudes.Infrastructure.Persistencia.Entidades;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Solicitudes.Infrastructure.Adapters
{
    public class SolicitudAdapter : ISolicitudAdapter
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SolicitudAdapter(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<SolicitudeCore>> ListAsync()
        {
            var solicitudes = (await unitOfWork
                .Repository<Solicitude>()
                .GetAsync())
                .ToList();

            var resultado = mapper.Map<IEnumerable<SolicitudeCore>>(solicitudes);
            return resultado;
        }

        public async Task<SolicitudeCore?> GetByIdAsync(int Id)
        {
            var solicitudes = (await unitOfWork
                .Repository<Solicitude>()
                .GetAsync(x => x.Id == Id))
                .FirstOrDefault();

            if (solicitudes is null) return null;

            var dto = mapper.Map<SolicitudeCore>(solicitudes);
            return dto;
        }

        public async Task<SolicitudeCore> CreateAsync(SolicitudeCore dto)
        {
            var repoSolicitud = unitOfWork.Repository<Solicitude>();

            var solidto = (await repoSolicitud.GetAsync(u => u.Id == dto.Id))
                       .FirstOrDefault();

            if (solidto is null)
            {
                var solicidto = mapper.Map<Solicitude>(dto);

                await repoSolicitud.InsertAsync(solicidto);
                await unitOfWork.SaveAsync(); // obtener id generado

                return mapper.Map<SolicitudeCore>(solicidto);
            }
            else
            {
                // Si existe, actualizamos algunos campos y guardamos
                mapper.Map(dto, solidto);
                await unitOfWork.SaveAsync();

                return mapper.Map<SolicitudeCore>(solidto);
            }
        }

        public async Task<SolicitudeCore> UpdateAsync(SolicitudeCore solicitud)
        {
            var existing = (await unitOfWork.Repository<Solicitude>()
                    .GetAsync(x => x.Id == solicitud.Id))
                    .FirstOrDefault();

            if (existing is null) throw new KeyNotFoundException("Solicitud no encontrada.");

            mapper.Map(solicitud, existing);

            unitOfWork.Repository<Solicitude>().Update(existing);
            await unitOfWork.SaveAsync();

            return mapper.Map<SolicitudeCore>(existing);
        }

        public async Task<SolicitudeCore> DeleteAsync(int Id)
        {
            var existing = (await unitOfWork.Repository<Solicitude>()
                    .GetAsync(x => x.Id == Id))
                    .FirstOrDefault();

            if (existing is null) throw new KeyNotFoundException("Solicitud no encontrada.");

            unitOfWork.Repository<Solicitude>().Delete(existing);
            await unitOfWork.SaveAsync();

            return mapper.Map<SolicitudeCore>(existing);
        }

        public async Task<IEnumerable<SolicitudeCore>> ListByUserIdAsync(int Id)
        {
            var solicitudes = (await unitOfWork.Repository<Solicitude>()
                .GetAsync(x => x.Id == Id))
                .ToList();

            return mapper.Map<IEnumerable<SolicitudeCore>>(solicitudes);
        }
    }
}
