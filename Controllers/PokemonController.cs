using ActAutonoma.Models;
using ActAutonoma.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace ActAutonoma.Controllers
{
    public class PokemonController : Controller
    {
        private const int PageSize = 20;

        private readonly PokemonService _pokemonService;

        public PokemonController(PokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        // GET: PokemonController
        public async Task<ActionResult> Index(int page = 0)
        {
            if (page < 0) page = 0;
            var offset = page * PageSize;
            var apiResult = await _pokemonService.GetPokemonsAsync(PageSize, offset);
            var list = apiResult.Results ?? new List<Pokemon>();

            ViewBag.Page = page;
            ViewBag.HasNext = !string.IsNullOrEmpty(apiResult.Next);
            ViewBag.HasPrevious = !string.IsNullOrEmpty(apiResult.Previous);

            return View(list);
        }

        // GET: PokemonController/Details/5
        public async Task<ActionResult> Details(string name, int page = 0)
        {
            if (string.IsNullOrWhiteSpace(name)) return RedirectToAction("Index", new { page });
            var pokemon = await _pokemonService.GetPokemonDetailAsync(name);
            ViewBag.Page = page;
            return View(pokemon);
        }

        // GET: PokemonController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PokemonController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PokemonController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PokemonController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PokemonController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PokemonController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
