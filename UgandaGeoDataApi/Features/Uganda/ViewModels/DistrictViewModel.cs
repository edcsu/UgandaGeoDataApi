using System.Text.Json;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels
{
    public class DistrictViewModel
    {
        /// <example>"98"</example>
        public string Id { get; set; } = default!;

        /// <example>"Abim"</example>
        public string Name { get; set; } = default!;

        /// <example>"/api/v1/districts/98"</example>
        public string Link { get; set; } = default!;

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
