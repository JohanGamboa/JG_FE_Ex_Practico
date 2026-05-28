using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using PokemonWebApp.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace PokemonWebApp.Services
{
    public class PokeServicio
    {
        private static readonly HttpClient client = new HttpClient();
        private const string BaseUrl = "https://pokeapi.co/api/v2/";

        public async Task<List<Pokemon>> GetPokemonsAsync(int limit = 20)
        {
            var listResponse = await client.GetStringAsync($"{BaseUrl}pokemon?limit={limit}");
            var pokemonList = JsonConvert.DeserializeObject<ListaPokemon>(listResponse);

            var pokemons = new List<Pokemon>();

            foreach (var item in pokemonList.results)
            {
                var detailJson = await client.GetStringAsync(item.url);
                var pokemon = JsonConvert.DeserializeObject<Pokemon>(detailJson);
                pokemons.Add(pokemon);
            }

            return pokemons;
        }

        public async Task<Pokemon> GetPokemonByNameAsync(string name)
        {
            var json = await client.GetStringAsync($"{BaseUrl}pokemon/{name}");
            return JsonConvert.DeserializeObject<Pokemon>(json);
        }
    }
}