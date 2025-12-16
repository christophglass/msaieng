using Azure;
using Azure.AI.Vision.ImageAnalysis;
using DotNetEnv;

namespace AnalyzePictures;

public class Tests
{
    private ImageAnalysisClient _client;
    private Uri _endpoint;
    private AzureKeyCredential _credential;
    private string _imagePath;
    
    [SetUp]
    public void Setup()
    {
        Env.Load();
        
        _endpoint = new Uri(Environment.GetEnvironmentVariable("ENDPOINT") ?? string.Empty);
        _credential = new AzureKeyCredential(Environment.GetEnvironmentVariable("API_KEY") ?? string.Empty);
        _client = new ImageAnalysisClient(_endpoint, _credential);
        _imagePath = "ich.jpg";
    }

    [Test]
    public void Test1()
    {
        var imageData = new BinaryData(File.ReadAllBytes(_imagePath));
        Assert.IsNotNull(imageData);
        
        ImageAnalysisResult result = _client.Analyze(imageData, VisualFeatures.Caption | VisualFeatures.Tags, new ImageAnalysisOptions { GenderNeutralCaption = true });
        Assert.IsNotNull(result);
    }
}