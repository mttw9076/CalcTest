using Xunit;
public class CalculatorTests
{
    [Fact]
    public void CorrectSum()
    {
        
        var calc = new Calculator();
        double result = calc.Calculate(5, 3, "+");
        Assert.Equal(8, result);
    }
    [Fact]
    public void DivisionByZero()
    {
        
        var calc = new Calculator();
        double result = calc.Calculate(5, 0, "/");
        Assert.True(double.IsNaN(result));
    }
    [Fact]
    public void InvalidOperator()
    {
        
        var calc = new Calculator();
        double result = calc.Calculate(5, 3, "%");
        Assert.True(double.IsNaN(result));
    }
    [Fact]
    public void Subtract_ReturnsCorrectDifference()
    {
        var calc = new Calculator();
        double result = calc.Calculate(10, 4, "-");
        Assert.Equal(6, result);
    }
}
