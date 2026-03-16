using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using MovieAdvisor.Models;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace MovieAdvisor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly FavoritesService _favoritesService;

        public IndexModel(ILogger<IndexModel> logger, FavoritesService favoritesService)
        {
            _logger = logger;
            _favoritesService = favoritesService;
        }

        public Movie? MovieOfTheDay { get; set; }

        public void OnGet()
        {
            var movies = new List<Movie>
            {
                new Movie { Title = "Начало (Inception)", Year = 2010, Genre = "Фантастика" },
                new Movie { Title = "Зеленая миля", Year = 1999, Genre = "Драма" },
                new Movie { Title = "Матрица", Year = 1999, Genre = "Боевик" },
                new Movie { Title = "Король Лев", Year = 1994, Genre = "Мультфильм" },
                new Movie { Title = "Побег из Шоушенка", Year = 1994, Genre = "Драма" },
                new Movie { Title = "Темный рыцарь", Year = 2008, Genre = "Боевик" },
                new Movie { Title = "Криминальное чтиво", Year = 1994, Genre = "Криминал" },
                new Movie { Title = "Форрест Гамп", Year = 1994, Genre = "Драма" },
                new Movie { Title = "Звездные войны: Эпизод 5 – Империя наносит ответный удар", Year = 1980, Genre = "Фантастика" },
                new Movie { Title = "Властелин колец: Братство кольца", Year = 2001, Genre = "Фэнтези" },
                new Movie { Title = "Крестный отец", Year = 1972, Genre = "Криминал" },
                new Movie { Title = "Бойцовский клуб", Year = 1999, Genre = "Триллер" },
                new Movie { Title = "Гладиатор", Year = 2000, Genre = "Исторический" },
                new Movie { Title = "Интерстеллар", Year = 2014, Genre = "Фантастика" },
                new Movie { Title = "Молчание ягнят", Year = 1991, Genre = "Триллер" },
                new Movie { Title = "Пираты Карибского моря: Проклятие Черной жемчужины", Year = 2003, Genre = "Приключения" },
                new Movie { Title = "Титаник", Year = 1997, Genre = "Мелодрама" },
                new Movie { Title = "Аватар", Year = 2009, Genre = "Фантастика" },
                new Movie { Title = "Гарри Поттер и философский камень", Year = 2001, Genre = "Фэнтези" },
                new Movie { Title = "В поисках Немо", Year = 2003, Genre = "Мультфильм" }
            };

            var random = new Random();
            int randomIndex = random.Next(movies.Count);
            MovieOfTheDay = movies[randomIndex];

            TempData["CurrentMovie"] = MovieOfTheDay.Title;
            TempData["CurrentMovieYear"] = MovieOfTheDay.Year;
            TempData["CurrentMovieGenre"] = MovieOfTheDay.Genre;
        }

        public IActionResult OnPostAddToFavorites(string title, int year, string genre)
        {
            var movie = new Movie { Title = title, Year = year, Genre = genre };
            _favoritesService.AddToFavorites(movie);

            return RedirectToPage();
        }
    }
}

