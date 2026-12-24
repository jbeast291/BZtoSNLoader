using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace DependencyDataFormat;

[ProtoContract]
internal class FMODFileLocatorFormat
{
    [JsonProperty] [ProtoMember(1)] internal Dictionary<string, FMODAudioLocator> fileNameToLocation { get; set; } = new();
}

[ProtoContract]
internal record struct FMODAudioLocator(
    [property: ProtoMember(1)] string bankName,
    [property: ProtoMember(2)] int sampleIndex
);