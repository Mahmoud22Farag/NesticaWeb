using Nestica.Models.ViewModels;

namespace Nestica.Services
{
    public interface IShoppingCartService  
    {
        void AddItem(int productId, int quantity);
        void RemoveItem(int productId);
        void UpdateQuantity(int productId, int quantity);
        void ClearCart();
        List<CartItemViewModel> GetCartItems();
        decimal GetCartTotal();
        int GetCartItemsCount();
    }
}