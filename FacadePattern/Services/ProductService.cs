namespace FacadePattern.Services
{
    // 1. Subsistema: Producto
    public class ProductService
    {
        public string GetProductName(int productId)
        {
            // Simula consultar DB
            return productId == 1 ? "Laptop" : "Producto desconocido";
        }
    }
}
