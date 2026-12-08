// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C8")]
[Obfuscation(Exclude = true)]
public sealed class SyncClientEventState : SyncEventFromServer
{
    [Token(Token = "0x40105F7")]
    [FieldOffset(Offset = "0x18")]
    public int PlayerRaidID;

    [Token(Token = "0x40105F8")]
    [FieldOffset(Offset = "0x20")]
    public double GameInitialTime;

    [Token(Token = "0x40105F9")]
    [FieldOffset(Offset = "0x28")]
    public double EventStartTimestamp;

    [Token(Token = "0x40105FA")]
    [FieldOffset(Offset = "0x30")]
    public EEventState EventState;

    [Token(Token = "0x40105FB")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 RitualPosition;

    [Token(Token = "0x40105FC")]
    [FieldOffset(Offset = "0x40")]
    public string ExitName;

    [Token(Token = "0x601340B")]
    [Address(RVA = "0x1225410", Offset = "0x1223E10", VA = "0x181225410")]
    public void Invoke(
        int playerId,
        EEventState eventState,
        double eventStartTimestamp,
        Vector3 ritualPosition,
        double gameInitialTime,
        string exitName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601340B token=0x601340B RVA=0x1225410");
    }

    [Token(Token = "0x601340C")]
    [Address(RVA = "0x12254A0", Offset = "0x1223EA0", VA = "0x1812254A0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601340C token=0x601340C RVA=0x12254A0");
    }

    [Token(Token = "0x601340D")]
    [Address(RVA = "0x1225650", Offset = "0x1224050", VA = "0x181225650", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601340D token=0x601340D RVA=0x1225650");
    }

    [Token(Token = "0x601340E")]
    [Address(RVA = "0x12257E0", Offset = "0x12241E0", VA = "0x1812257E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601340E token=0x601340E RVA=0x12257E0");
    }

    [Token(Token = "0x601340F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SyncClientEventState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601340F token=0x601340F RVA=0x6C2000");
    }
}
