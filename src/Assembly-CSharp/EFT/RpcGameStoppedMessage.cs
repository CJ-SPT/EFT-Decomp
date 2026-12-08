// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016EF")]
public sealed class RpcGameStoppedMessage : ISerializableMessage
{
    [Token(Token = "0x400890C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ExitStatus ExitStatus__BackingField;

    [Token(Token = "0x400890D")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int PlaySeconds__BackingField;

    [Token(Token = "0x17001648")]
    public ExitStatus ExitStatus
    {
        [Token(Token = "0x6009576")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009576 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExitStatus__BackingField;
        }
        [Token(Token = "0x6009577")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009577 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExitStatus__BackingField = value;
        }
    }

    [Token(Token = "0x17001649")]
    public int PlaySeconds
    {
        [Token(Token = "0x6009578")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009578 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlaySeconds__BackingField;
        }
        [Token(Token = "0x6009579")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009579 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlaySeconds__BackingField = value;
        }
    }

    [Token(Token = "0x600957A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcGameStoppedMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600957A token=0x600957A RVA=0x6C2000");
    }

    [Token(Token = "0x600957B")]
    [Address(RVA = "0xCE50F0", Offset = "0xCE3AF0", VA = "0x180CE50F0")]
    public RpcGameStoppedMessage(ExitStatus exitStatus, int playSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600957B token=0x600957B RVA=0xCE50F0");
    }

    [Token(Token = "0x600957C")]
    [Address(RVA = "0x24F61C0", Offset = "0x24F4BC0", VA = "0x1824F61C0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600957C token=0x600957C RVA=0x24F61C0");
    }

    [Token(Token = "0x600957D")]
    [Address(RVA = "0x24F6250", Offset = "0x24F4C50", VA = "0x1824F6250", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600957D token=0x600957D RVA=0x24F6250");
    }
}
