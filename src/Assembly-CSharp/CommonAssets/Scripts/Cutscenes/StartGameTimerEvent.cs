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

[Token(Token = "0x20015EE")]
[Obfuscation(Exclude = true)]
public class StartGameTimerEvent : SyncEventFromServer
{
    [Token(Token = "0x40083C5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float PastTime__BackingField;

    [Token(Token = "0x40083C6")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int SessionSeconds__BackingField;

    [Token(Token = "0x170014A2")]
    public float PastTime
    {
        [Token(Token = "0x6008D6A")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008D6A nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PastTime__BackingField;
        }
        [Token(Token = "0x6008D6B")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06008D6B nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PastTime__BackingField = value;
        }
    }

    [Token(Token = "0x170014A3")]
    public int SessionSeconds
    {
        [Token(Token = "0x6008D6C")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008D6C nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SessionSeconds__BackingField;
        }
        [Token(Token = "0x6008D6D")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06008D6D nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SessionSeconds__BackingField = value;
        }
    }

    [Token(Token = "0x6008D6E")]
    [Address(RVA = "0x246FB00", Offset = "0x246E500", VA = "0x18246FB00")]
    public void Invoke(float pastTimeValue, int sessionSecondsValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D6E token=0x6008D6E RVA=0x246FB00");
    }

    [Token(Token = "0x6008D6F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D6F token=0x6008D6F RVA=0x6C2000");
    }

    [Token(Token = "0x6008D70")]
    [Address(RVA = "0x246FB10", Offset = "0x246E510", VA = "0x18246FB10", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D70 token=0x6008D70 RVA=0x246FB10");
    }

    [Token(Token = "0x6008D71")]
    [Address(RVA = "0x246FB90", Offset = "0x246E590", VA = "0x18246FB90", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D71 token=0x6008D71 RVA=0x246FB90");
    }

    [Token(Token = "0x6008D72")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StartGameTimerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D72 token=0x6008D72 RVA=0x6C2000");
    }
}
