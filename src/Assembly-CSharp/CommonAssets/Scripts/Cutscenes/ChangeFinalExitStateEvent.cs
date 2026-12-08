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

[Token(Token = "0x20015D0")]
[Obfuscation(Exclude = true)]
public class ChangeFinalExitStateEvent : SyncEventFromServer
{
    [Token(Token = "0x4008335")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int playerId__BackingField;

    [Token(Token = "0x4008336")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private EFinalExitStatus exitStatus__BackingField;

    [Token(Token = "0x17001479")]
    public int playerId
    {
        [Token(Token = "0x6008C90")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008C90 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.playerId__BackingField;
        }
        [Token(Token = "0x6008C91")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008C91 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.playerId__BackingField = value;
        }
    }

    [Token(Token = "0x1700147A")]
    public EFinalExitStatus exitStatus
    {
        [Token(Token = "0x6008C92")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008C92 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.exitStatus__BackingField;
        }
        [Token(Token = "0x6008C93")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008C93 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.exitStatus__BackingField = value;
        }
    }

    [Token(Token = "0x6008C94")]
    [Address(RVA = "0x9598B0", Offset = "0x9582B0", VA = "0x1809598B0")]
    public void Invoke(int idPlayer, EFinalExitStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C94 token=0x6008C94 RVA=0x9598B0");
    }

    [Token(Token = "0x6008C95")]
    [Address(RVA = "0x9599E0", Offset = "0x9583E0", VA = "0x1809599E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C95 token=0x6008C95 RVA=0x9599E0");
    }

    [Token(Token = "0x6008C96")]
    [Address(RVA = "0x24638B0", Offset = "0x24622B0", VA = "0x1824638B0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C96 token=0x6008C96 RVA=0x24638B0");
    }

    [Token(Token = "0x6008C97")]
    [Address(RVA = "0x2463940", Offset = "0x2462340", VA = "0x182463940", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C97 token=0x6008C97 RVA=0x2463940");
    }

    [Token(Token = "0x6008C98")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangeFinalExitStateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C98 token=0x6008C98 RVA=0x6C2000");
    }
}
