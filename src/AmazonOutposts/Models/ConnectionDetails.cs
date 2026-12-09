using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record ConnectionDetails
{
    /// <summary>
    /// The public key of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientPublicKey")]
    public string? ClientPublicKey { get; init; }

    /// <summary>
    /// The public key of the server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerPublicKey")]
    public string? ServerPublicKey { get; init; }

    /// <summary>
    /// The endpoint for the server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerEndpoint")]
    public string? ServerEndpoint { get; init; }

    /// <summary>
    /// The client tunnel address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientTunnelAddress")]
    public string? ClientTunnelAddress { get; init; }

    /// <summary>
    /// The server tunnel address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerTunnelAddress")]
    public string? ServerTunnelAddress { get; init; }

    /// <summary>
    /// The allowed IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedIps")]
    public IReadOnlyList<string>? AllowedIps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectionDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientPublicKey.ValueEquals(other.ClientPublicKey)
            && ServerPublicKey.ValueEquals(other.ServerPublicKey)
            && ServerEndpoint.ValueEquals(other.ServerEndpoint)
            && ClientTunnelAddress.ValueEquals(other.ClientTunnelAddress)
            && ServerTunnelAddress.ValueEquals(other.ServerTunnelAddress)
            && AllowedIps.ValueEquals(other.AllowedIps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientPublicKey);
        hash.AddValue(ServerPublicKey);
        hash.AddValue(ServerEndpoint);
        hash.AddValue(ClientTunnelAddress);
        hash.AddValue(ServerTunnelAddress);
        hash.AddValue(AllowedIps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
