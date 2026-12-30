using System.Text.Json;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels
{
    public class SubCountyViewModel
    {
        /// <example>"1546"</example>
        public string Id { get; set; } = default!;

        /// <example>"Abim"</example>
        public string Name { get; set; } = default!;

        /// <example>"242"</example>
        public string County { get; set; } = default!;

        /// <example>"/api/v1/subcounties/1546"</example>
        public string Link { get; set; } = default!;

        public Parents Parents { get; set; } = default!;

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
