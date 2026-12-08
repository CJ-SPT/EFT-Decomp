// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20018BC")]
public sealed class LocalRaidSettings
{
    [Token(Token = "0x40092FA")]
    [FieldOffset(Offset = "0x10")]
    public string serverId;

    [Token(Token = "0x40092FB")]
    [FieldOffset(Offset = "0x18")]
    public string location;

    [Token(Token = "0x40092FC")]
    [FieldOffset(Offset = "0x20")]
    public EDateTime timeVariant;

    [Token(Token = "0x40092FD")]
    [FieldOffset(Offset = "0x24")]
    public ELocalMode mode;

    [Token(Token = "0x40092FE")]
    [FieldOffset(Offset = "0x28")]
    public ESideType playerSide;

    [Token(Token = "0x40092FF")]
    [FieldOffset(Offset = "0x2C")]
    public ELocationTransition transitionType;

    [Token(Token = "0x4009300")]
    [FieldOffset(Offset = "0x30")]
    public TransitSettings transition;

    [Token(Token = "0x4009301")]
    [FieldOffset(Offset = "0x38")]
    [JsonIgnore]
    public LocationSettings.Location selectedLocation;

    [Token(Token = "0x6009DAB")]
    [Address(RVA = "0x257CA00", Offset = "0x257B400", VA = "0x18257CA00", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DAB token=0x6009DAB RVA=0x257CA00");
    }

    [Token(Token = "0x6009DAC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LocalRaidSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DAC token=0x6009DAC RVA=0x6C2000");
    }
}
