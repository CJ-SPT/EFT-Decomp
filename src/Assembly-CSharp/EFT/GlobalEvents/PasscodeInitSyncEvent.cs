// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B4")]
[Obfuscation(Exclude = true)]
public sealed class PasscodeInitSyncEvent : SyncEventFromServer
{
    [Token(Token = "0x20032B5")]
    public sealed class Entry
    {
        [Token(Token = "0x40105C8")]
        [FieldOffset(Offset = "0x10")]
        public string PasscodeId;

        [Token(Token = "0x40105C9")]
        [FieldOffset(Offset = "0x18")]
        public readonly List<string> Hints;

        [Token(Token = "0x601338C")]
        [Address(RVA = "0x1223600", Offset = "0x1222000", VA = "0x181223600")]
        public Entry()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601338C token=0x601338C RVA=0x1223600");
        }
    }

    [Token(Token = "0x40105C6")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x40105C7")]
    [FieldOffset(Offset = "0x20")]
    public readonly List<Entry> Entries;

    [Token(Token = "0x17003166")]
    public int PlayerRaidId
    {
        [Token(Token = "0x6013385")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013385 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013386")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013386 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x6013387")]
    [Address(RVA = "0x12228E0", Offset = "0x12212E0", VA = "0x1812228E0")]
    public void Invoke(int playerRaidId, IReadOnlyDictionary<string, List<string>> hintsByPasscodeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013387 token=0x6013387 RVA=0x12228E0");
    }

    [Token(Token = "0x6013388")]
    [Address(RVA = "0x1222E60", Offset = "0x1221860", VA = "0x181222E60", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013388 token=0x6013388 RVA=0x1222E60");
    }

    [Token(Token = "0x6013389")]
    [Address(RVA = "0x1223250", Offset = "0x1221C50", VA = "0x181223250", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013389 token=0x6013389 RVA=0x1223250");
    }

    [Token(Token = "0x601338A")]
    [Address(RVA = "0x12234D0", Offset = "0x1221ED0", VA = "0x1812234D0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601338A token=0x601338A RVA=0x12234D0");
    }

    [Token(Token = "0x601338B")]
    [Address(RVA = "0x1223540", Offset = "0x1221F40", VA = "0x181223540")]
    public PasscodeInitSyncEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601338B token=0x601338B RVA=0x1223540");
    }
}
