// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016EC")]
public sealed class RpcGameStartingMessage : ISerializableMessage
{
    [Token(Token = "0x4008906")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int Seconds__BackingField;

    [Token(Token = "0x17001642")]
    public int Seconds
    {
        [Token(Token = "0x600955E")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600955E nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Seconds__BackingField;
        }
        [Token(Token = "0x600955F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600955F nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Seconds__BackingField = value;
        }
    }

    [Token(Token = "0x6009560")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcGameStartingMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009560 token=0x6009560 RVA=0x6C2000");
    }

    [Token(Token = "0x6009561")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public RpcGameStartingMessage(int seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009561 token=0x6009561 RVA=0x6C2010");
    }

    [Token(Token = "0x6009562")]
    [Address(RVA = "0x24F3CE0", Offset = "0x24F26E0", VA = "0x1824F3CE0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009562 token=0x6009562 RVA=0x24F3CE0");
    }

    [Token(Token = "0x6009563")]
    [Address(RVA = "0x24F3C80", Offset = "0x24F2680", VA = "0x1824F3C80", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009563 token=0x6009563 RVA=0x24F3C80");
    }
}
