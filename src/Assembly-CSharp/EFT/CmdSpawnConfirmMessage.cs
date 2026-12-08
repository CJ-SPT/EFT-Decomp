// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E4")]
public sealed class CmdSpawnConfirmMessage : ISerializableMessage
{
    [Token(Token = "0x40088F6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int PlayerId__BackingField;

    [Token(Token = "0x17001632")]
    public int PlayerId
    {
        [Token(Token = "0x600951E")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600951E nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerId__BackingField;
        }
        [Token(Token = "0x600951F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600951F nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerId__BackingField = value;
        }
    }

    [Token(Token = "0x6009520")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdSpawnConfirmMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009520 token=0x6009520 RVA=0x6C2000");
    }

    [Token(Token = "0x6009521")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public CmdSpawnConfirmMessage(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009521 token=0x6009521 RVA=0x6C2010");
    }

    [Token(Token = "0x6009522")]
    [Address(RVA = "0x24F3CE0", Offset = "0x24F26E0", VA = "0x1824F3CE0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009522 token=0x6009522 RVA=0x24F3CE0");
    }

    [Token(Token = "0x6009523")]
    [Address(RVA = "0x24F3C80", Offset = "0x24F2680", VA = "0x1824F3C80", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009523 token=0x6009523 RVA=0x24F3C80");
    }
}
