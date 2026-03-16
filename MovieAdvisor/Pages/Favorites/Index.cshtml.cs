using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using MovieAdvisor.Models;
using System.Collections.Generic;

namespace MovieAdvisor.Pages.Favorites
{
    public class IndexModel : PageModel
    {
        private readonly FavoritesService _favoritesService;

        public IndexModel(FavoritesService favoritesService)
        {
            _favoritesService = favoritesService;
        }

        public List<Movie> FavoriteMovies { get; set; }

        public void OnGet()
        {
            FavoriteMovies = _favoritesService.GetFavorites();
        }

        public IActionResult OnPostRemoveFromFavorites(string title)
        {
            _favoritesService.RemoveFromFavorites(title);
            return RedirectToPage();
        }
    }
}