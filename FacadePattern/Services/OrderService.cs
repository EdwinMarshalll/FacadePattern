namespace FacadePattern.Services
{
    // 2. Subsistema: Pedidos
    public class OrderService
    {
        public void CreateOrder(int productId)
        {
            Console.WriteLine($"PEdido creado para el producto: {productId}");
        }
    }
}
