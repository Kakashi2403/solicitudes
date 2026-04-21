using AutoMapper;
using Solicitudes.Infrastructure.Persistencia.Entidades;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Solicitudes.Infrastructure.Adapters
{
    public class CharactersAdapter(IUnitOfWork unitOfWork, IMapper mapper) :ICharactersAdapter
    {
        public async Task<IEnumerable<PersonajeCore>> ListAsync()
        {
            var repository = unitOfWork.Repository<Personaje>();

            // 1. Si ya hay datos en BD, devolverlos directamente
            var personajesDb = (await repository.GetAsync()).ToList();
            if (personajesDb.Any())
            {
                return mapper.Map<IEnumerable<PersonajeCore>>(personajesDb);
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using var httpClient = new HttpClient();

            var url = "https://rickandmortyapi.com/api/character";
            var personajesApi = new List<RickAndMortyCharacterDto>();

            while (!string.IsNullOrWhiteSpace(url))
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);

                // Manejo específico para 429
                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    await Task.Delay(3000); // espera 3 segundos
                    response = await httpClient.GetAsync(url);
                }

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var apiResult = JsonSerializer.Deserialize<RickAndMortyResponseDto>(json, options);

                if (apiResult?.Results != null && apiResult.Results.Any())
                {
                    personajesApi.AddRange(apiResult.Results);
                }

                url = apiResult?.Info?.Next;

                // pequeña pausa entre páginas para no saturar la API
                if (!string.IsNullOrWhiteSpace(url))
                {
                    await Task.Delay(500);
                }
            }

            var nuevosPersonajes = personajesApi
                .Select(x => new Personaje
                {
                    ExternalId = x.Id,
                    Nombre = x.Name,
                    Estado = x.Status,
                    Especie = x.Species,
                    Genero = x.Gender,
                    Origen = x.Origin?.Name ?? string.Empty,
                    ImagenUrl = x.Image,
                    FechaImport = DateTime.UtcNow
                })
                .ToList();

            if (nuevosPersonajes.Any())
            {
                foreach (var personaje in nuevosPersonajes)
                {
                    await repository.AddAsync(personaje);
                }

                await unitOfWork.SaveAsync();
            }

            var personajesActualizados = (await repository.GetAsync()).ToList();

            return mapper.Map<IEnumerable<PersonajeCore>>(personajesActualizados);
        }
        public async Task<PersonajeCore> GetByIdAsync(int Id)
        {
            var user = (await unitOfWork
                .Repository<Personaje>()
                .GetAsync(x => x.Id == Id))
                .FirstOrDefault();

            if (user is null) return null;

   
            var dto = mapper.Map<PersonajeCore>(user);

            return dto;
        }
        public async Task<PersonajeCore> CreateAsync(PersonajeCore dto)
        {
            var repoUser = unitOfWork.Repository<Personaje>();

            var user = (await repoUser.GetAsync(u => u.Id == dto.Id))
                       .FirstOrDefault();

            if (user is null)
            {
                user = mapper.Map<Personaje>(dto);

                await repoUser.InsertAsync(user);
                await unitOfWork.SaveAsync(); 
            }
            else
            {
                user = mapper.Map<Personaje>(dto);

                repoUser.Update(user);
                await unitOfWork.SaveAsync();
            }

            return mapper.Map<PersonajeCore>(user);
        }
        public async Task<PersonajeCore> UpdateAsync(PersonajeCore user)
        {
            var existingUser = (await unitOfWork.Repository<Personaje>()
                    .GetAsync(x => x.Id == user.Id))
                    .FirstOrDefault();

            var updateUser = mapper.Map<Personaje>(user);

            unitOfWork.Repository<Personaje>().Update(updateUser);
            await unitOfWork.SaveAsync();

            return mapper.Map<PersonajeCore>(updateUser);
        }
        public async Task<PersonajeCore> DeleteAsync(int Id)
        {
            var existingUser = (await unitOfWork.Repository<Personaje>()
                    .GetAsync(x => x.Id == Id))
                    .FirstOrDefault();

            unitOfWork.Repository<Personaje>().Update(existingUser!);
            await unitOfWork.SaveAsync();

            return mapper.Map<PersonajeCore>(existingUser);
        }
    }
}
