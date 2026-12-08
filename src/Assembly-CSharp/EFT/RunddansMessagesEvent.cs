// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D2A")]
[Obfuscation(Exclude = true)]
public sealed class RunddansMessagesEvent : SyncEventFromServer
{
    [Token(Token = "0x2001D2B")]
    public enum EType
    {
        [Token(Token = "0x400AB34")]
        NoRequiredItem,

        [Token(Token = "0x400AB35")]
        NonInteractive,
    }

    [Token(Token = "0x400AB31")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x400AB32")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private EType Type__BackingField;

    [Token(Token = "0x17001CB6")]
    public int PlayerRaidId
    {
        [Token(Token = "0x600C031")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C031 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x600C032")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C032 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17001CB7")]
    public EType Type
    {
        [Token(Token = "0x600C033")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C033 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x600C034")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C034 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x600C035")]
    [Address(RVA = "0x9598B0", Offset = "0x9582B0", VA = "0x1809598B0")]
    public void Invoke(int playerId, EType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C035 token=0x600C035 RVA=0x9598B0");
    }

    [Token(Token = "0x600C036")]
    [Address(RVA = "0x9598C0", Offset = "0x9582C0", VA = "0x1809598C0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C036 token=0x600C036 RVA=0x9598C0");
    }

    [Token(Token = "0x600C037")]
    [Address(RVA = "0x959950", Offset = "0x958350", VA = "0x180959950", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C037 token=0x600C037 RVA=0x959950");
    }

    [Token(Token = "0x600C038")]
    [Address(RVA = "0x9599E0", Offset = "0x9583E0", VA = "0x1809599E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C038 token=0x600C038 RVA=0x9599E0");
    }

    [Token(Token = "0x600C039")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RunddansMessagesEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C039 token=0x600C039 RVA=0x6C2000");
    }
}
