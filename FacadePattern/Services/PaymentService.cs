namespace FacadePattern.Services
{
    // 3. Subsistema: Pago
    public class PaymentService
    {
        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Procesando pago de {amount:C}");
            // Simula que el pago es exitoso
            return true;
        }
    }
}
