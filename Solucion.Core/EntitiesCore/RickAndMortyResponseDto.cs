using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Solucion.Core.EntitiesCore
{
    public class RickAndMortyResponseDto
    {
        [JsonPropertyName("info")]
        public RickAndMortyInfoDto Info { get; set; } = new();

        [JsonPropertyName("results")]
        public List<RickAndMortyCharacterDto> Results { get; set; } = new();
    }
}
