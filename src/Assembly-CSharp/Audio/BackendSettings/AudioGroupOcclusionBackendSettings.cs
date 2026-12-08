// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace Audio.BackendSettings;

[Serializable]
[Token(Token = "0x200120F")]
public class AudioGroupOcclusionBackendSettings
{
    [Token(Token = "0x4006EC2")]
    [FieldOffset(Offset = "0x10")]
    public BetterAudio.AudioSourceGroupType groupType;

    [Token(Token = "0x4006EC3")]
    [FieldOffset(Offset = "0x18")]
    public JToken occlusionSettings;

    [Token(Token = "0x6007659")]
    [Address(RVA = "0x21AADD0", Offset = "0x21A97D0", VA = "0x1821AADD0")]
    public AudioGroupOcclusionBackendSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007659 token=0x6007659 RVA=0x21AADD0");
    }
}
