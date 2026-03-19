using ActAutonoma.Models;
using Newtonsoft.Json;

namespace ActAutonoma.Services
{
    public class PokemonService
    {
        private HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PokemonApi> GetPokemonsAsync(int limit = 20, int offset = 0)
        {
            var url = $"https://pokeapi.co/api/v2/pokemon?limit={limit}&offset={offset}";
            var response = await _httpClient.GetStringAsync(url);
            var pokemons = JsonConvert.DeserializeObject<PokemonApi>(response);
            if (pokemons?.Results == null) return new PokemonApi { Results = new List<Pokemon>() };

            foreach (var p in pokemons.Results)
            {
                p.ImageUrl = GetSpriteUrlFromApiUrl(p.Url);
            }

            return pokemons;
        }

        public async Task<PokemonDetail> GetPokemonDetailAsync(string name)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{name}");
            var pokemonDetail = JsonConvert.DeserializeObject<PokemonDetail>(response);
            return pokemonDetail ?? new PokemonDetail();
        }

         private string GetSpriteUrlFromApiUrl(string apiUrl)
        {
            if (string.IsNullOrWhiteSpace(apiUrl)) return null;
            var trimmed = apiUrl.TrimEnd('/');
            var parts = trimmed.Split('/');
            if (!int.TryParse(parts.Last(), out var id)) return null;
            return $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{id}.png";
        }
    }

}
