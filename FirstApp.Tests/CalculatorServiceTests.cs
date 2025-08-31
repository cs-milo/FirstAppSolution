using FirstApp.Services;
using Xunit;

namespace FirstApp.Tests
{
    public class CalculatorServiceTests
    {
        [Fact]
        public void Add_ReturnsSum()
        {
            var calc = new CalculatorService();
            var result = calc.Add(2m, 3m);
            Assert.Equal(5m, result);
        }
    }
}
