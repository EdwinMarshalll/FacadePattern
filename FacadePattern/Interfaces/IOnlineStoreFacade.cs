namespace FacadePattern.Interfaces
{
    public interface IOnlineStoreFacade
    {
        bool BuyProduct(int productId, decimal amount);
    }
}
