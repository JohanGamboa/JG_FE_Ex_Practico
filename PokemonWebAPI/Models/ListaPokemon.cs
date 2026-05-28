using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PokemonWebApp.Models
{
    public class ListaPokemon
    {
        public List<PokemonBasic> results { get; set; }
    }

    public class PokemonBasic
    {
        public string name { get; set; }
        public string url { get; set; }
    }
}