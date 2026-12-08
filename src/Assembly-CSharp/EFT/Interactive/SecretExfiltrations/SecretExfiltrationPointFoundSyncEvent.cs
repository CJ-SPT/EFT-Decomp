// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.Interactive.SecretExfiltrations;

[Token(Token = "0x200362C")]
[Obfuscation(Exclude = true)]
public class SecretExfiltrationPointFoundSyncEvent : SyncEventFromClient
{
    [Token(Token = "0x4011549")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x401154A")]
    [FieldOffset(Offset = "0x28")]
    public string ExitName;

    [Token(Token = "0x401154B")]
    [FieldOffset(Offset = "0x30")]
    public bool ShareExitToGroup;

    [Token(Token = "0x1700366D")]
    public int PlayerRaidId
    {
        [Token(Token = "0x6014C45")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C45 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x6014C46")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014C46 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x6014C47")]
    [Address(RVA = "0x1402BF0", Offset = "0x14015F0", VA = "0x181402BF0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C47 token=0x6014C47 RVA=0x1402BF0");
    }

    [Token(Token = "0x6014C48")]
    [Address(RVA = "0x1402C50", Offset = "0x1401650", VA = "0x181402C50", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C48 token=0x6014C48 RVA=0x1402C50");
    }

    [Token(Token = "0x6014C49")]
    [Address(RVA = "0x1402CF0", Offset = "0x14016F0", VA = "0x181402CF0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C49 token=0x6014C49 RVA=0x1402CF0");
    }

    [Token(Token = "0x6014C4A")]
    [Address(RVA = "0x1402DF0", Offset = "0x14017F0", VA = "0x181402DF0")]
    public void Invoke(int playerId, string exitName, bool shareExit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C4A token=0x6014C4A RVA=0x1402DF0");
    }

    [Token(Token = "0x6014C4B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SecretExfiltrationPointFoundSyncEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C4B token=0x6014C4B RVA=0x6C2000");
    }
}
