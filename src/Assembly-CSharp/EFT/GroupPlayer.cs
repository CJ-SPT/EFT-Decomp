// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F41")]
public class GroupPlayer : IProfileDataContainer
{
    [Token(Token = "0x400B6EA")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("aid")]
    public string AccountId;

    [Token(Token = "0x400B6EB")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x400B6EC")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("lookingGroup")]
    public bool LookingForGroup;

    [Token(Token = "0x400B6ED")]
    [FieldOffset(Offset = "0x21")]
    [JsonProperty("IsLeader")]
    public bool IsLeader;

    [Token(Token = "0x400B6EE")]
    [FieldOffset(Offset = "0x22")]
    [JsonProperty("IsReady")]
    public bool IsReady;

    [Token(Token = "0x400B6EF")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Info")]
    public PlayerInfo Info;

    [Token(Token = "0x400B6F0")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("PlayerVisualRepresentation")]
    [CanBeNull]
    private PlayerVisualRepresentationDescriptor _playerVisualRepresentation;

    [Token(Token = "0x400B6F1")]
    [FieldOffset(Offset = "0x38")]
    [JsonIgnore]
    [CanBeNull]
    public PlayerVisualRepresentation PlayerVisualRepresentation;

    [Token(Token = "0x17001D7D")]
    private string EFT_002EIProfileDataContainer_002EProfileId
    {
        [Token(Token = "0x600CA5C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600CA5C nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Token(Token = "0x17001D7E")]
    private string EFT_002EIProfileDataContainer_002ENickname
    {
        [Token(Token = "0x600CA5D")]
        [Address(RVA = "0xA97BC0", Offset = "0xA965C0", VA = "0x180A97BC0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA5D token=0x600CA5D RVA=0xA97BC0"); }
    }

    [Token(Token = "0x17001D7F")]
    private EPlayerSide EFT_002EIProfileDataContainer_002ESide
    {
        [Token(Token = "0x600CA5E")]
        [Address(RVA = "0xA97BE0", Offset = "0xA965E0", VA = "0x180A97BE0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA5E token=0x600CA5E RVA=0xA97BE0"); }
    }

    [Token(Token = "0x17001D80")]
    private int EFT_002EIProfileDataContainer_002EPrestigeLevel
    {
        [Token(Token = "0x600CA5F")]
        [Address(RVA = "0xA97C00", Offset = "0xA96600", VA = "0x180A97C00", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA5F token=0x600CA5F RVA=0xA97C00"); }
    }

    [Token(Token = "0x600CA60")]
    [Address(RVA = "0xA97C20", Offset = "0xA96620", VA = "0x180A97C20")]
    [OnSerializing]
    private void OnJSONSerialize(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA60 token=0x600CA60 RVA=0xA97C20");
    }

    [Token(Token = "0x600CA61")]
    [Address(RVA = "0xA97CE0", Offset = "0xA966E0", VA = "0x180A97CE0")]
    [OnDeserialized]
    private void OnJSONDeserialize(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA61 token=0x600CA61 RVA=0xA97CE0");
    }

    [Token(Token = "0x600CA62")]
    [Address(RVA = "0xA97DA0", Offset = "0xA967A0", VA = "0x180A97DA0")]
    public GroupPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA62 token=0x600CA62 RVA=0xA97DA0");
    }
}
