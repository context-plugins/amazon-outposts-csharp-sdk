using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Servers;

public class DefaultAwsOutpostsS3OutpostsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("region", Production.Region)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://s3-outposts.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
