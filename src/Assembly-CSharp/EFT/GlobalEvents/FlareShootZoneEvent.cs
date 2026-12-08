// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032A2")]
[Obfuscation(Exclude = true)]
public class FlareShootZoneEvent : SyncEventFromServer
{
    [Token(Token = "0x20032A3")]
    public enum EZoneEventType
    {
        [Token(Token = "0x401059E")]
        None,

        [Token(Token = "0x401059F")]
        PlayerEnteredZone,

        [Token(Token = "0x40105A0")]
        PlayerExitedZone,

        [Token(Token = "0x40105A1")]
        FiredPlayerAddedInShotList,

        [Token(Token = "0x40105A2")]
        PlayerByPartyAddedInShotList,

        [Token(Token = "0x40105A3")]
        PlayerWithImmuneReconnected,
    }

    [Token(Token = "0x4010599")]
    [FieldOffset(Offset = "0x18")]
    private EZoneEventType _zoneEventType;

    [Token(Token = "0x401059A")]
    [FieldOffset(Offset = "0x1C")]
    private int _playerRaidId;

    [Token(Token = "0x401059B")]
    [FieldOffset(Offset = "0x20")]
    private FlareEventType _flareEventType;

    [Token(Token = "0x401059C")]
    [FieldOffset(Offset = "0x28")]
    private string _zoneID;

    [Token(Token = "0x17003147")]
    public EZoneEventType ZoneEventType
    {
        [Token(Token = "0x6013318")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06013318 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._zoneEventType;
        }
    }

    [Token(Token = "0x17003148")]
    public int PlayerRaidID
    {
        [Token(Token = "0x6013319")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x06013319 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerRaidId;
        }
    }

    [Token(Token = "0x17003149")]
    public FlareEventType FlareEventType
    {
        [Token(Token = "0x601331A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0601331A nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareEventType;
        }
    }

    [Token(Token = "0x1700314A")]
    public string ZoneID
    {
        [Token(Token = "0x601331B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0601331B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._zoneID;
        }
    }

    [Token(Token = "0x601331C")]
    [Address(RVA = "0x1221050", Offset = "0x121FA50", VA = "0x181221050")]
    public void Invoke(FlareEventType flareType, EZoneEventType eventType, int playerRaidID, string zoneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601331C token=0x601331C RVA=0x1221050");
    }

    [Token(Token = "0x601331D")]
    [Address(RVA = "0x12210C0", Offset = "0x121FAC0", VA = "0x1812210C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601331D token=0x601331D RVA=0x12210C0");
    }

    [Token(Token = "0x601331E")]
    [Address(RVA = "0x1221160", Offset = "0x121FB60", VA = "0x181221160", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601331E token=0x601331E RVA=0x1221160");
    }

    [Token(Token = "0x601331F")]
    [Address(RVA = "0x1221220", Offset = "0x121FC20", VA = "0x181221220", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601331F token=0x601331F RVA=0x1221220");
    }

    [Token(Token = "0x6013320")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FlareShootZoneEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013320 token=0x6013320 RVA=0x6C2000");
    }
}
