using Xunit;

public class AnalyzerTests
{
    [Fact]
    public void MaxAbs_ReturnsCorrectValue()
    {
        double[] arr = { -3, 2, -10, 4 };
        double result = Analyzer.MaxAbs(arr);
        Assert.Equal(10, result);
    }

    [Fact]
    public void MaxAbs_ThrowsOnEmptyArray()
    {
        Assert.Throws<ArgumentException>(() => Analyzer.MaxAbs(Array.Empty<double>()));
    }

    [Fact]
    public void MaxAbs_ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => Analyzer.MaxAbs(null!));
    }

    [Fact]
    public void MaxAbs_NaN_ReturnsNaN()
    {
        double[] arr = { 1, double.NaN, 5 };
        double result = Analyzer.MaxAbs(arr);
        Assert.Equal(5, result);
    }

    [Fact]
    public void MaxAbs_SingleElement()
    {
        double[] arr = { -7 };
        double result = Analyzer.MaxAbs(arr);
        Assert.Equal(7, result);
    }
}
