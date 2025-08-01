using System.Text.Json.Serialization;

namespace BoardGameDen2.Models
{
    public class BoardGame
    {
        [JsonPropertyName("ID")]
        public int ID { get; set; }

        [JsonPropertyName("Name")]
        public string Title { get; set; }

        [JsonPropertyName("MinPlayers")]
        public int MinPlayers { get; set; }

        [JsonPropertyName("MaxPlayers")]
        public int MaxPlayers { get; set; }

        [JsonPropertyName("MinTime")]
        public int MinTime { get; set; }

        [JsonPropertyName("MaxTime")]
        public int MaxTime { get; set; }

        [JsonPropertyName("BGGRating")]
        public double BGGRating { get; set; }

        [JsonPropertyName("URL")]
        public string URL { get; set; }

        [JsonPropertyName("Thumbnail")]
        public string Thumbnail { get; set; }

        [JsonPropertyName("Thumbnail2")]
        public string Thumbnail2 { get; set; }

        [JsonPropertyName("MainImage")]
        public string MainImage { get; set; }

        [JsonPropertyName("SalePrice")]
        public decimal SalePrice { get; set; }

        public decimal OurSalePrice { get; set; }
    }
}
