// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015DA")]
[Obfuscation(Exclude = true)]
public class FinalExitZoneInitEvent : SyncEventFromServer
{
    [Token(Token = "0x4008352")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int seats__BackingField;

    [Token(Token = "0x4008353")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int evacuateTime__BackingField;

    [Token(Token = "0x17001491")]
    public int seats
    {
        [Token(Token = "0x6008CED")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CED nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.seats__BackingField;
        }
        [Token(Token = "0x6008CEE")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CEE nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.seats__BackingField = value;
        }
    }

    [Token(Token = "0x17001492")]
    public int evacuateTime
    {
        [Token(Token = "0x6008CEF")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CEF nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.evacuateTime__BackingField;
        }
        [Token(Token = "0x6008CF0")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CF0 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.evacuateTime__BackingField = value;
        }
    }

    [Token(Token = "0x6008CF1")]
    [Address(RVA = "0x9598B0", Offset = "0x9582B0", VA = "0x1809598B0")]
    public void Invoke(int seatsValue, int evacuateValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF1 token=0x6008CF1 RVA=0x9598B0");
    }

    [Token(Token = "0x6008CF2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF2 token=0x6008CF2 RVA=0x6C2000");
    }

    [Token(Token = "0x6008CF3")]
    [Address(RVA = "0x2464E00", Offset = "0x2463800", VA = "0x182464E00", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF3 token=0x6008CF3 RVA=0x2464E00");
    }

    [Token(Token = "0x6008CF4")]
    [Address(RVA = "0x2464E80", Offset = "0x2463880", VA = "0x182464E80", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF4 token=0x6008CF4 RVA=0x2464E80");
    }

    [Token(Token = "0x6008CF5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FinalExitZoneInitEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF5 token=0x6008CF5 RVA=0x6C2000");
    }
}
