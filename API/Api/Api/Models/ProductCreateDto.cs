// Api/Models/ProductCreateDto.cs
namespace Api.Models
{
    public class ProductCreateDto
    {
        // общие
        public int CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ProductUrl { get; set; }
        public bool IsMain { get; set; }

        // laptop / computer / phone / tablet (строковые размеры у тебя в модели)
        public string? GPU { get; set; }
        public string? CPU { get; set; }
        public int? RAM { get; set; }
        public string? Storage { get; set; }
        public string? Os { get; set; }
        public string? ScreenSize { get; set; } // laptop/phone/tablet — string
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }
        public string? Motherboard { get; set; }

        // phone/tablet
        public string? ScreenType { get; set; }
        public string? OsVersion { get; set; }
        public string? ChargingInterface { get; set; }

        // tv-specific
        public decimal? TvScreenSize { get; set; } // TV у тебя decimal in model
        public string? TvScreenType { get; set; }
        public string? ScreenResolution { get; set; }
        public string? SmartTv { get; set; }
        public int? Ports { get; set; }

        // audio
        public string? AudioType { get; set; }
        public int? Power { get; set; }
        public string? Connectivity { get; set; }
    }
}
