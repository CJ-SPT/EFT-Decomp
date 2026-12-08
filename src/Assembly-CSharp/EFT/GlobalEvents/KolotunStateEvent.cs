// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032CB")]
[Obfuscation(Exclude = true)]
public class KolotunStateEvent : SyncEventFromServer
{
    [Token(Token = "0x40105FF")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x4010600")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int EventStage__BackingField;

    [Token(Token = "0x17003189")]
    public bool IsActive
    {
        [Token(Token = "0x601341B")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601341B nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x601341C")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601341C nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x1700318A")]
    public int EventStage
    {
        [Token(Token = "0x601341D")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601341D nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventStage__BackingField;
        }
        [Token(Token = "0x601341E")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601341E nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EventStage__BackingField = value;
        }
    }

    [Token(Token = "0x601341F")]
    [Address(RVA = "0x1225910", Offset = "0x1224310", VA = "0x181225910")]
    public void Invoke(bool isActive, int eventStage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601341F token=0x601341F RVA=0x1225910");
    }

    [Token(Token = "0x6013420")]
    [Address(RVA = "0x1225930", Offset = "0x1224330", VA = "0x181225930", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013420 token=0x6013420 RVA=0x1225930");
    }

    [Token(Token = "0x6013421")]
    [Address(RVA = "0x12259B0", Offset = "0x12243B0", VA = "0x1812259B0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013421 token=0x6013421 RVA=0x12259B0");
    }

    [Token(Token = "0x6013422")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013422 token=0x6013422 RVA=0x8BC6C0");
    }

    [Token(Token = "0x6013423")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public KolotunStateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013423 token=0x6013423 RVA=0x6C2000");
    }
}
