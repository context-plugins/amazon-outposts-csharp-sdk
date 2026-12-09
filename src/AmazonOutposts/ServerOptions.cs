using AmazonOutposts.Servers;

namespace AmazonOutposts;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAwsOutpostsS3OutpostsApiOptions DefaultAwsOutpostsS3OutpostsApi { get; set; } = new();
}
