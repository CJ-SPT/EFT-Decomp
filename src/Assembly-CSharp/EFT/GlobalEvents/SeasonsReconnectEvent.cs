// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.Weather;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032CC")]
[Obfuscation(Exclude = true)]
public sealed class SeasonsReconnectEvent : SyncEventFromServer
{
    [Token(Token = "0x4010601")]
    [FieldOffset(Offset = "0x18")]
    public int PlayerRaidID;

    [Token(Token = "0x4010602")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private ESeasonStatus SeasonStatus__BackingField;

    [Token(Token = "0x4010603")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private SeasonsSettings SeasonsSettings__BackingField;

    [Token(Token = "0x1700318B")]
    public ESeasonStatus SeasonStatus
    {
        [Token(Token = "0x6013424")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013424 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonStatus__BackingField;
        }
        [Token(Token = "0x6013425")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013425 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SeasonStatus__BackingField = value;
        }
    }

    [Token(Token = "0x1700318C")]
    public SeasonsSettings SeasonsSettings
    {
        [Token(Token = "0x6013426")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013426 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonsSettings__BackingField;
        }
        [Token(Token = "0x6013427")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013427 token=0x6013427 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700318D")]
    private AbstractLogger Logger
    {
        [Token(Token = "0x6013428")]
        [Address(RVA = "0x1225A30", Offset = "0x1224430", VA = "0x181225A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013428 token=0x6013428 RVA=0x1225A30"); }
    }

    [Token(Token = "0x6013429")]
    [Address(RVA = "0x1225A40", Offset = "0x1224440", VA = "0x181225A40")]
    public void Invoke(int playerID, ESeasonStatus seasonStatus, SeasonsSettings seasonsSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013429 token=0x6013429 RVA=0x1225A40");
    }

    [Token(Token = "0x601342A")]
    [Address(RVA = "0x1225AA0", Offset = "0x12244A0", VA = "0x181225AA0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601342A token=0x601342A RVA=0x1225AA0");
    }

    [Token(Token = "0x601342B")]
    [Address(RVA = "0x1225D80", Offset = "0x1224780", VA = "0x181225D80", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601342B token=0x601342B RVA=0x1225D80");
    }

    [Token(Token = "0x601342C")]
    [Address(RVA = "0x804EA0", Offset = "0x8038A0", VA = "0x180804EA0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601342C token=0x601342C RVA=0x804EA0");
    }

    [Token(Token = "0x601342D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SeasonsReconnectEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601342D token=0x601342D RVA=0x6C2000");
    }
}
