using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace DependencyDataFormat;

internal class BundleDependencyFormat
{
    [JsonProperty] internal Dictionary<string, List<string>> assetPathToBundleDeps { get; set; } = new();
}

[ProtoContract]
internal class BundleDependencyFormat2
{
    [JsonProperty] [ProtoMember(1)] internal Dictionary<string, string> addressableKeyToBundle { get; set; } = new();
    [JsonProperty] [ProtoMember(2)] internal Dictionary<string, string> rawAssetKeyToBundle { get; set; } = new();
    [JsonProperty] [ProtoMember(3)] internal Dictionary<string, List<string>> bundleToDependencies { get; set; } = new();
}
