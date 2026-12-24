using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace DependencyDataFormat;

[ProtoContract]
internal class BundleDependencyFormat
{
    [ProtoMember(1)] internal Dictionary<string, string> addressableKeyToBundle { get; set; } = new();
    [ProtoMember(2)] internal Dictionary<string, string> rawAssetKeyToBundle { get; set; } = new();
    [ProtoMember(3)] internal Dictionary<string, List<string>> bundleToDependencies { get; set; } = new();
}
