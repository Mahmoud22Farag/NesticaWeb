using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Nestica.Data;
using Nestica.Models.ViewModels;
using Nestica.Services;
using System.Text.Json;

namespace Nestica.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ShoppingCartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCartId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var cartId = httpContext.Request.Cookies["CartId"];

            if (string.IsNullOrEmpty(cartId))
            {
                cartId = Guid.NewGuid().ToString();
                httpContext.Response.Cookies.Append("CartId", cartId, new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax
                });
            }

            return cartId;
        }

        public void AddItem(int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("الكمية يجب أن تكون أكبر من الصفر");

            var cartId = GetCartId();
            var product = _context.Products.Find(productId);

            if (product == null)
                throw new Exception("المنتج غير موجود");

            
            
            var cartItems = GetCartItems();
            var existingItem = cartItems.FirstOrDefault(item => item.ProductId == productId);

            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + quantity;
               
                existingItem.Quantity = newQuantity;
            }
            else
            {
                cartItems.Add(new CartItemViewModel
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    Price = (decimal)product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl,
                   // StockQuantity = product.StockQuantity
                });
            }

            SaveCartItems(cartItems);
        }

        public void RemoveItem(int productId)
        {
            var cartItems = GetCartItems();
            var itemToRemove = cartItems.FirstOrDefault(item => item.ProductId == productId);

            if (itemToRemove != null)
            {
                cartItems.Remove(itemToRemove);
                SaveCartItems(cartItems);
            }
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("الكمية لا يمكن أن تكون سالبة");

            if (quantity == 0)
            {
                RemoveItem(productId);
                return;
            }

            var cartItems = GetCartItems();
            var item = cartItems.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                var product = _context.Products.Find(productId);
                if (product == null)
                    throw new Exception("المنتج غير موجود");

                item.Quantity = quantity;
                SaveCartItems(cartItems);
            }
        }

        public void ClearCart()
        {
            var cartId = GetCartId();
            var httpContext = _httpContextAccessor.HttpContext;

            httpContext.Response.Cookies.Delete("CartId");
            httpContext.Response.Cookies.Delete($"Cart_{cartId}");
        }

        public List<CartItemViewModel> GetCartItems()
        {
            try
            {
                var cartId = GetCartId();
                var cartItemsJson = _httpContextAccessor.HttpContext.Request.Cookies[$"Cart_{cartId}"];

                if (string.IsNullOrEmpty(cartItemsJson))
                    return new List<CartItemViewModel>();

                var cartItems = JsonSerializer.Deserialize<List<CartItemViewModel>>(cartItemsJson);

                // تحديث معلومات المنتجات من الداتابيز
                foreach (var item in cartItems)
                {
                    var product = _context.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        // تحديث السعر والمخزون من الداتابيز
                        item.Price = (decimal)product.Price;
                        //item.StockQuantity = product.StockQuantity;
                        item.ProductName = product.Name;
                        item.ImageUrl = product.ImageUrl;
                    }
                }

                return cartItems;
            }
            catch (Exception)
            {
                return new List<CartItemViewModel>();
            }
        }

        public decimal GetCartTotal()
        {
            return GetCartItems().Sum(item => item.Price * item.Quantity);
        }

        public int GetCartItemsCount()
        {
            return GetCartItems().Sum(item => item.Quantity);
        }

        public class CartViewModel
        {
            public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();

            public decimal CartTotal => CartItems.Sum(item => item.Total);

            public int TotalItems => CartItems.Sum(item => item.Quantity);
        }

        public bool IsProductInCart(int productId)
        {
            return GetCartItems().Any(item => item.ProductId == productId);
        }

        public int GetProductQuantityInCart(int productId)
        {
            var item = GetCartItems().FirstOrDefault(i => i.ProductId == productId);
            return item?.Quantity ?? 0;
        }

        private void SaveCartItems(List<CartItemViewModel> cartItems)
        {
            try
            {
                var cartId = GetCartId();
                var cartItemsJson = JsonSerializer.Serialize(cartItems);

                _httpContextAccessor.HttpContext.Response.Cookies.Append($"Cart_{cartId}", cartItemsJson, new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save cart items: {ex.Message}");
            }
        }

        public void MergeCarts(string oldCartId, string newCartId)
        {
            try
            {
                var oldCartJson = _httpContextAccessor.HttpContext.Request.Cookies[$"Cart_{oldCartId}"];
                var newCartJson = _httpContextAccessor.HttpContext.Request.Cookies[$"Cart_{newCartId}"];

                if (!string.IsNullOrEmpty(oldCartJson))
                {
                    var oldCartItems = JsonSerializer.Deserialize<List<CartItemViewModel>>(oldCartJson);
                    var newCartItems = string.IsNullOrEmpty(newCartJson)
                        ? new List<CartItemViewModel>()
                        : JsonSerializer.Deserialize<List<CartItemViewModel>>(newCartJson);

                    // دمج العناصر
                    foreach (var oldItem in oldCartItems)
                    {
                        var existingItem = newCartItems.FirstOrDefault(item => item.ProductId == oldItem.ProductId);
                        if (existingItem != null)
                        {
                            existingItem.Quantity += oldItem.Quantity;
                        }
                        else
                        {
                            newCartItems.Add(oldItem);
                        }
                    }

                    // حفظ السلة المدمجة
                    var mergedCartJson = JsonSerializer.Serialize(newCartItems);
                    _httpContextAccessor.HttpContext.Response.Cookies.Append($"Cart_{newCartId}", mergedCartJson, new CookieOptions
                    {
                        Expires = DateTime.Now.AddDays(30),
                        HttpOnly = true,
                        IsEssential = true
                    });

                    // حذف السلة القديمة
                    _httpContextAccessor.HttpContext.Response.Cookies.Delete($"Cart_{oldCartId}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to merge carts: {ex.Message}");
            }
        }

        public void ValidateCart()
        {
            var cartItems = GetCartItems();
            var itemsToRemove = new List<CartItemViewModel>();

            foreach (var item in cartItems)
            {
                var product = _context.Products.Find(item.ProductId);
              
            }

            foreach (var item in itemsToRemove)
            {
                cartItems.Remove(item);
            }

            if (itemsToRemove.Any())
            {
                SaveCartItems(cartItems);
            }
        }
    }
}