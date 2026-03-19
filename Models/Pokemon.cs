using Newtonsoft.Json;
using System.Reflection;

namespace ActAutonoma.Models
{
    public class Pokemon
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string ImageUrl { get; set; }


    }

    public class PokemonApi
    {
        public int Count { get; set; }
        public string Next { get; set; }
        public string Previous { get; set; }
        public List<Pokemon> Results { get; set; }
    }

    public class PokemonDetail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BaseExperience { get; set; }
        public int Height { get; set; }
        public Sprites Sprites { get; set; }
        public List<PokemonType> Types { get; set; }
    }

    public class Sprites
    {
        [JsonProperty("front_default")]
        public string FrontDefault { get; set; }

        [JsonProperty("back_default")]
        public string BackDefault { get; set; }

        [JsonProperty("front_shiny")]
        public string FrontShiny { get; set; }

        [JsonProperty("back_shiny")]
        public string BackShiny { get; set; }
    }

    public class PokemonType
    {
        public int Slot { get; set; }
        public TypeInfo Type { get; set; }
    }

    public class TypeInfo
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }



}
