using Microsoft.Extensions.Logging;
using Moq;

public class XmlProductParserTests
{
    private readonly Mock<ILogger<XmlProductParser>> _mockLogger;
    private readonly XmlProductParser _parser;
    private const string TestNamespace = "[http://tempuri.org/](http://tempuri.org/)";

    public XmlProductParserTests()
    {
        _mockLogger = new Mock<ILogger<XmlProductParser>>();
        _parser = new XmlProductParser(_mockLogger.Object);
    }
}