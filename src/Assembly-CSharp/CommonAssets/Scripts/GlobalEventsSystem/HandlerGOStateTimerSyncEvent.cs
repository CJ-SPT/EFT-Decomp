// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.GlobalEventsSystem;

[Token(Token = "0x200155D")]
[Obfuscation(Exclude = true)]
public class HandlerGOStateTimerSyncEvent : SyncEventFromServer
{
    [Token(Token = "0x40081E1")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool TargetState__BackingField;

    [Token(Token = "0x40081E2")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int TimerID__BackingField;

    [Token(Token = "0x17001434")]
    public bool TargetState
    {
        [Token(Token = "0x6008A62")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008A62 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetState__BackingField;
        }
        [Token(Token = "0x6008A63")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008A63 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetState__BackingField = value;
        }
    }

    [Token(Token = "0x17001435")]
    public int TimerID
    {
        [Token(Token = "0x6008A64")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008A64 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimerID__BackingField;
        }
        [Token(Token = "0x6008A65")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008A65 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimerID__BackingField = value;
        }
    }

    [Token(Token = "0x6008A66")]
    [Address(RVA = "0x2417D50", Offset = "0x2416750", VA = "0x182417D50")]
    public void Invoke(bool targetState, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A66 token=0x6008A66 RVA=0x2417D50");
    }

    [Token(Token = "0x6008A67")]
    [Address(RVA = "0x2417D60", Offset = "0x2416760", VA = "0x182417D60", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A67 token=0x6008A67 RVA=0x2417D60");
    }

    [Token(Token = "0x6008A68")]
    [Address(RVA = "0x2417DE0", Offset = "0x24167E0", VA = "0x182417DE0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A68 token=0x6008A68 RVA=0x2417DE0");
    }

    [Token(Token = "0x6008A69")]
    [Address(RVA = "0x2417E60", Offset = "0x2416860", VA = "0x182417E60", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A69 token=0x6008A69 RVA=0x2417E60");
    }

    [Token(Token = "0x6008A6A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HandlerGOStateTimerSyncEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A6A token=0x6008A6A RVA=0x6C2000");
    }
}
