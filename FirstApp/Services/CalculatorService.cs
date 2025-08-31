namespace FirstApp.Services
{
    // Stateless service; simple example for DI
    public class CalculatorService : ICalculator
    {
        public decimal Add(decimal a, decimal b) => a + b;
        public decimal Multiply(decimal a, decimal b) => a * b;
    }
}
