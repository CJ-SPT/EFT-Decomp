// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030D5")]
public class Trasaction
{
    [Token(Token = "0x400FF3B")]
    [FieldOffset(Offset = "0x10")]
    private ETrasactionState state;

    [Token(Token = "0x400FF3C")]
    [FieldOffset(Offset = "0x18")]
    private Queue<ICommand> commandsQueue;

    [Token(Token = "0x400FF3D")]
    [FieldOffset(Offset = "0x20")]
    private Stack<ICommand> executedCommandsStack;

    [Token(Token = "0x17002FE2")]
    public ETrasactionState State
    {
        [Token(Token = "0x6012A20")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06012A20 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.state;
        }
    }

    [Token(Token = "0x6012A21")]
    [Address(RVA = "0x1174AD0", Offset = "0x11734D0", VA = "0x181174AD0")]
    public void Add(ICommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A21 token=0x6012A21 RVA=0x1174AD0");
    }

    [Token(Token = "0x6012A22")]
    [Address(RVA = "0x1174B30", Offset = "0x1173530", VA = "0x181174B30")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A22 token=0x6012A22 RVA=0x1174B30");
    }

    [Token(Token = "0x6012A23")]
    [Address(RVA = "0x1174BE0", Offset = "0x11735E0", VA = "0x181174BE0")]
    private bool AllCommandsSuccessfullyExecuted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A23 token=0x6012A23 RVA=0x1174BE0");
    }

    [Token(Token = "0x6012A24")]
    [Address(RVA = "0x1174C40", Offset = "0x1173640", VA = "0x181174C40")]
    private void ProcessCommand(ICommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A24 token=0x6012A24 RVA=0x1174C40");
    }

    [Token(Token = "0x6012A25")]
    [Address(RVA = "0x1174EC0", Offset = "0x11738C0", VA = "0x181174EC0")]
    private void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A25 token=0x6012A25 RVA=0x1174EC0");
    }

    [Token(Token = "0x6012A26")]
    [Address(RVA = "0x1175040", Offset = "0x1173A40", VA = "0x181175040")]
    public Trasaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A26 token=0x6012A26 RVA=0x1175040");
    }
}
