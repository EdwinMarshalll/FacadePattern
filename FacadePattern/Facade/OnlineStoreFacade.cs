using FacadePattern.Interfaces;
using FacadePattern.Services;

namespace FacadePattern.Facade
{
    // 2. Fachada: Simplifica toda la logica de compra
    public class OnlineStoreFacade : IOnlineStoreFacade
    {
        private readonly ProductService _productService;
        private readonly OrderService _orderService;
        private readonly PaymentService _paymentService;

        public OnlineStoreFacade()
        {
            _productService = new ProductService();
            _orderService = new OrderService();
            _paymentService = new PaymentService();
        }

        // Metodo de alto nivel: comprar un producto
        public bool BuyProduct(int productId, decimal amount)
        {
            // Validar producto
            var productName = _productService.GetProductName(productId);
            if (productName == "Producto desconocido")
            {
                Console.WriteLine("Producto no encontrado.");
                return false;
            }

            // Crear pedido
            _orderService.CreateOrder(productId);

            // Procesar pago
            return _paymentService.ProcessPayment(amount);
        }
    }
}
