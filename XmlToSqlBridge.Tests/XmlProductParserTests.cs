using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

public class XmlProductParserTests
{
    private readonly Mock<ILogger<XmlProductParser>> _mockLogger;
    private readonly XmlProductParser _parser;
    private const string TestNamespace = "http://tempuri.org/";

    public XmlProductParserTests()
    {
        _mockLogger = new Mock<ILogger<XmlProductParser>>();
        _parser = new XmlProductParser(_mockLogger.Object);
    }

    [Fact]
    public void ParseProducts_ValidXml_ReturnsExpectedProducts()
    {
        string validXml = @"
                        <Products xmlns='http://tempuri.org/'>
                            <Product>
                                <Id>101</Id>
                                <Name>Hiiri</Name>
                                <Price>50</Price>
                            </Product>
                        </Products>";

        var result = _parser.ParseProducts(validXml, TestNamespace);

        Assert.Equal(1, result.Count);
        Assert.Equal(101, result[0].Id);
        Assert.Equal("Hiiri", result[0].Name);
        Assert.Equal(50, result[0].Price);
    }
}