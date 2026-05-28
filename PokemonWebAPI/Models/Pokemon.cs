using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PokemonWebApp.Models
{
    public class Pokemon
    {
        public string name { get; set; }
        public int id { get; set; }
        public int height { get; set; }
        public int weight { get; set; }

        public Sprites sprites { get; set; }

        public List<PokemonType> types { get; set; }

        public List<PokemonAbility> abilities { get; set; }
    }

    public class Sprites
    {
        public string front_default { get; set; }
    }

    public class PokemonType
    {
        public TypeInfo type { get; set; }
    }

    public class TypeInfo
    {
        public string name { get; set; }
    }

    public class PokemonAbility
    {
        public AbilityInfo ability { get; set; }
    }

    public class AbilityInfo
    {
        public string name { get; set; }
    }
}