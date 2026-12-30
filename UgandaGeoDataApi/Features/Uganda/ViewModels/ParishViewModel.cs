using System.Text.Json;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels
{
    public class ParishViewModel
    {
        /// <example>"9127"</example>
        public string Id { get; set; } = default!;

        /// <example>"Abongepach"</example>
        public string Name { get; set; } = default!;

        /// <example>"1546"</example>
        public string Subcounty { get; set; } = default!;

        /// <example>"/api/v1/parishes/9127"</example>
        public string Link { get; set; } = default!;

        public Parents Parents { get; set; } = default!;

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
