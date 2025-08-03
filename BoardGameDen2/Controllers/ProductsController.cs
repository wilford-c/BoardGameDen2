using BoardGameDen2.Services;
using Microsoft.AspNetCore.Mvc;
using BoardGameDen2.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;




namespace BoardGameDen2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly BoardGameService _boardGameService;

        public ProductsController(BoardGameService boardGameService)
        {
            _boardGameService = boardGameService;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(string searchString)
        {

            var boardGames = await _boardGameService.GetBoardGamesAsync();


            if (!string.IsNullOrEmpty(searchString))
            {
                boardGames = boardGames
                    .Where(g => g.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }


            ViewData["SearchString"] = searchString;
            return View(boardGames);
        }

        [AllowAnonymous]
        [HttpGet("api")]
        [Produces("application/json")]
        public async Task<IActionResult> GetGamesApi(string? searchString)
        {
            try
            {
                var boardGames = await _boardGameService.GetBoardGamesAsync(searchString);
                return Ok(boardGames);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Something went wrong: {ex.Message}");
            }
        }
    }
}