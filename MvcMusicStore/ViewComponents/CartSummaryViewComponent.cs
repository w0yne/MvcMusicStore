
using System.Linq;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MvcMusicStore.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities storeDB;

        public CartSummaryViewComponent(MusicStoreEntities storeDB)
        {
            this.storeDB = storeDB;
        }

        public IViewComponentResult Invoke()
        {
            var cart = ShoppingCart.GetCart(storeDB, this.HttpContext);

            var cartItems = cart.GetCartItems()
                .Select(a => a.Album.Title)
                .OrderBy(x => x);

            ViewBag.CartCount = cartItems.Count();
            ViewBag.CartSummary = string.Join("\n", cartItems.Distinct());

            return View();
        }
    }
}