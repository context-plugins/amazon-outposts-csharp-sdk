using AmazonOutposts.Core.Models;
using AmazonOutposts.Servers;

namespace AmazonOutposts;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAwsOutpostsS3OutpostsApi(string path) =>
        _options.DefaultAwsOutpostsS3OutpostsApi.Resolve(_environment, path);
}
