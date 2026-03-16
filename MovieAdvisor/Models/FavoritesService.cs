using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MovieAdvisor.Models
{
    public class FavoritesService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "FavoriteMovies";

        public FavoritesService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public List<Movie> GetFavorites()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var favoritesJson = session.GetString(SessionKey);

            if (string.IsNullOrEmpty(favoritesJson))
            {
                return new List<Movie>();
            }

            return JsonConvert.DeserializeObject<List<Movie>>(favoritesJson);
        }

        private void SaveFavorites(List<Movie> favorites)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var favoritesJson = JsonConvert.SerializeObject(favorites);
            session.SetString(SessionKey, favoritesJson);
        }

        public void AddToFavorites(Movie movie)
        {
            var favorites = GetFavorites();

            if (!favorites.Exists(m => m.Title == movie.Title))
            {
                favorites.Add(movie);
                SaveFavorites(favorites);
            }
        }

        public void RemoveFromFavorites(string movieTitle)
        {
            var favorites = GetFavorites();
            var movie = favorites.Find(m => m.Title == movieTitle);

            if (movie != null)
            {
                favorites.Remove(movie);
                SaveFavorites(favorites);
            }
        }
    }
}