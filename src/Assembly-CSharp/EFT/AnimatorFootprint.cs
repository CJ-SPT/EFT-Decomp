// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C0F")]
public struct AnimatorFootprint : IDisposable
{
    [Token(Token = "0x400A40A")]
    [FieldOffset(Offset = "0x0")]
    public AnimatorStateFootprint[] layersFootprint;

    [Token(Token = "0x400A40B")]
    [FieldOffset(Offset = "0x0")]
    private static Stack<AnimatorStateFootprint[]> _listPool;

    [Token(Token = "0x600BACD")]
    [Address(RVA = "0x8E2C00", Offset = "0x8E1600", VA = "0x1808E2C00")]
    public static AnimatorFootprint Create(int layersFootprintLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BACD token=0x600BACD RVA=0x8E2C00");
    }

    [Token(Token = "0x600BACE")]
    [Address(RVA = "0x8E2CA0", Offset = "0x8E16A0", VA = "0x1808E2CA0")]
    public static AnimatorFootprint Create(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BACE token=0x600BACE RVA=0x8E2CA0");
    }

    [Token(Token = "0x600BACF")]
    [Address(RVA = "0x8E2EE0", Offset = "0x8E18E0", VA = "0x1808E2EE0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BACF token=0x600BACF RVA=0x8E2EE0");
    }

    [Token(Token = "0x600BAD0")]
    [Address(RVA = "0x8E2FA0", Offset = "0x8E19A0", VA = "0x1808E2FA0")]
    private static AnimatorStateFootprint[] GetListFromPool(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAD0 token=0x600BAD0 RVA=0x8E2FA0");
    }

    [Token(Token = "0x600BAD1")]
    [Address(RVA = "0x8E3230", Offset = "0x8E1C30", VA = "0x1808E3230")]
    private static void AddListToPool(AnimatorStateFootprint[] list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAD1 token=0x600BAD1 RVA=0x8E3230");
    }

    [Token(Token = "0x600BAD2")]
    [Address(RVA = "0x8E32C0", Offset = "0x8E1CC0", VA = "0x1808E32C0")]
    static AnimatorFootprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAD2 token=0x600BAD2 RVA=0x8E32C0");
    }
}
