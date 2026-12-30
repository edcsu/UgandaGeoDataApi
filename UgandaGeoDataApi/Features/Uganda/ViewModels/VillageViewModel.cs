using System.Text.Json;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels
{
    public class VillageViewModel
    {
        /// <example>"57217"</example>
        public string Id { get; set; } = default!;

        /// <example>"ABONGEPACH"</example>
        public string Name { get; set; } = default!;

        /// <example>"9127"</example>
        public string Parish { get; set; } = default!;

        /// <example>"/api/v1/villages/57217"</example>
        public string Link { get; set; } = default!;

        public Parents Parents { get; set; } = default!;

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
