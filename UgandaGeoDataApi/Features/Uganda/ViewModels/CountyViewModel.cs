using System.Text.Json;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels
{
    public class CountyViewModel
    {
        public string Id { get; set; } = default!;

        public string Name { get; set; } = default!;

        public string District { get; set; } = default!;

        public string Link { get; set; } = default!;

        public Parents Parents { get; set; } = default!;

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
