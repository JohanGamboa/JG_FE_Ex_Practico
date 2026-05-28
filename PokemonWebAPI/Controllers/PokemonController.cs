using PokemonWebApp.Services;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PokemonWebApp.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokeServicio _service = new PokeServicio();

        public async Task<ActionResult> Index()
        {
            var pokemons = await _service.GetPokemonsAsync(20);
            return View(pokemons);
        }

        public async Task<ActionResult> Details(string name)
        {
            var pokemon = await _service.GetPokemonByNameAsync(name);
            return View(pokemon);
        }
    }
}