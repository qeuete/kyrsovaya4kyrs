using System.ComponentModel.DataAnnotations;

namespace Magaz.Models
{
    public class ProductViewModel
    {
        public int IdProduct { get; set; }
        // Общие поля
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ProductUrl { get; set; }
        public bool IsMain { get; set; }

        // ========== LAPTOP ==========
        public string GPU { get; set; }
        public string CPU { get; set; }
        public int? RAM { get; set; }
        public string Storage { get; set; }
        public string Os { get; set; }
        public string ScreenSize { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }

        // ========== COMPUTER ==========
        public string Motherboard { get; set; }

        // ========== PHONE / TABLET ==========
        public string ScreenType { get; set; }
        public string OsVersion { get; set; }
        public string ChargingInterface { get; set; }

        // ========== TV ==========
        public decimal? TvScreenSize { get; set; }
        public string TvScreenType { get; set; }
        public string ScreenResolution { get; set; }
        public string SmartTv { get; set; }
        public int? Ports { get; set; }

        // ========== AUDIO ==========
        public string AudioType { get; set; }
        public int? Power { get; set; }
        public string Connectivity { get; set; }
    }

}
