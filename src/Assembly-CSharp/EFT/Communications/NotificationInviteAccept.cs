// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D1")]
public sealed class NotificationInviteAccept : Notification
{
    [Token(Token = "0x400CC6B")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("aid")]
    public string AccountId;

    [Token(Token = "0x400CC6C")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("_id")]
    public string PlayerId;

    [Token(Token = "0x400CC6D")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("Info")]
    public PlayerInfo Info;

    [Token(Token = "0x400CC6E")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("IsReady")]
    public bool IsReady;

    [Token(Token = "0x400CC6F")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("PlayerVisualRepresentation")]
    [CanBeNull]
    public PlayerVisualRepresentationDescriptor PlayerVisualRepresentation;

    [Token(Token = "0x17002064")]
    public override string Description
    {
        [Token(Token = "0x600E32C")]
        [Address(RVA = "0xC9C7E0", Offset = "0xC9B1E0", VA = "0x180C9C7E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E32C token=0x600E32C RVA=0xC9C7E0"); }
    }

    [Token(Token = "0x600E32D")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInviteAccept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E32D token=0x600E32D RVA=0xC9AB50");
    }
}
