
using System.Linq;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MvcMusicStore.ViewComponents
{
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities storeDB;

        public GenreMenuViewComponent(MusicStoreEntities storeDB)
        {
            this.storeDB = storeDB;
        }

        public IViewComponentResult Invoke()
        {
            var genres = storeDB.Genres
                .OrderByDescending(
                    g => g.Albums.Sum(
                    a => a.OrderDetails.Sum(
                    od => od.Quantity)))
                .Take(9)
                .ToList();

            return View(genres);
        }
    }
}