using System.Text.Json;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels
{
    public class CountyViewModel
    {
        /// <example>"242"</example>
        public string Id { get; set; } = default!;

        /// <example>"Labwor County"</example>
        public string Name { get; set; } = default!;

        /// <example>"98"</example>
        public string District { get; set; } = default!;

        /// <example>"/api/v1/counties/242"</example>
        public string Link { get; set; } = default!;

        public Parents Parents { get; set; } = default!;

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
