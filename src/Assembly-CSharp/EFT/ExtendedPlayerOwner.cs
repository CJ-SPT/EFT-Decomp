// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002180")]
public class ExtendedPlayerOwner : PlayerOwner
{
    [Token(Token = "0x2002181")]
    private sealed class MockedInputTree : IInputTree
    {
        [Token(Token = "0x600D889")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        public void AddWithLowPriority(InputNode node)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D889 token=0x600D889 RVA=0x6C2000");
        }

        [Token(Token = "0x600D88A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void Add(InputNode node)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D88A token=0x600D88A RVA=0x6C2000");
        }

        [Token(Token = "0x600D88B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public void Remove(InputNode node)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D88B token=0x600D88B RVA=0x6C2000");
        }

        [Token(Token = "0x600D88C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        public bool Contains(InputNode node)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D88C token=0x600D88C RVA=0x6C3680");
        }

        [Token(Token = "0x600D88D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MockedInputTree()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D88D token=0x600D88D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x600D884")]
    [Address(RVA = "0xBABF40", Offset = "0xBAA940", VA = "0x180BABF40")]
    internal static ExtendedPlayerOwner Create(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D884 token=0x600D884 RVA=0xBABF40");
    }

    [Token(Token = "0x600D885")]
    [Address(RVA = "0xBABFD0", Offset = "0xBAA9D0", VA = "0x180BABFD0")]
    public ETranslateResult ExtendedTranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D885 token=0x600D885 RVA=0xBABFD0");
    }

    [Token(Token = "0x600D886")]
    [Address(RVA = "0xBABFF0", Offset = "0xBAA9F0", VA = "0x180BABFF0")]
    public void ExtendedTranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D886 token=0x600D886 RVA=0xBABFF0");
    }

    [Token(Token = "0x600D887")]
    [Address(RVA = "0xBAC010", Offset = "0xBAAA10", VA = "0x180BAC010")]
    public ECursorResult ExtendedShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D887 token=0x600D887 RVA=0xBAC010");
    }

    [Token(Token = "0x600D888")]
    [Address(RVA = "0xBAC030", Offset = "0xBAAA30", VA = "0x180BAC030")]
    public ExtendedPlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D888 token=0x600D888 RVA=0xBAC030");
    }
}
