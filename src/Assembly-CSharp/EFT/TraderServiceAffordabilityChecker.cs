// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CF5")]
public sealed class TraderServiceAffordabilityChecker
{
    [Serializable]
    [Token(Token = "0x2001CF6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400AA1F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400AA20")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemCounter, bool> _003C_003E9__4_0;

        [Token(Token = "0x600BF37")]
        [Address(RVA = "0x93B630", Offset = "0x93A030", VA = "0x18093B630")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF37 token=0x600BF37 RVA=0x93B630");
        }

        [Token(Token = "0x600BF38")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF38 token=0x600BF38 RVA=0x6C2000");
        }

        [Token(Token = "0x600BF39")]
        [Address(RVA = "0x93B6D0", Offset = "0x93A0D0", VA = "0x18093B6D0")]
        internal bool _003CCanAfford_003Eb__4_0(ItemCounter itemCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF39 token=0x600BF39 RVA=0x93B6D0");
        }
    }

    [Token(Token = "0x400AA1D")]
    [FieldOffset(Offset = "0x10")]
    public readonly ETraderServiceType ServiceType;

    [Token(Token = "0x400AA1E")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, ItemCounter> _itemsToPay;

    [Token(Token = "0x600BF34")]
    [Address(RVA = "0x93AD60", Offset = "0x939760", VA = "0x18093AD60")]
    public TraderServiceAffordabilityChecker(ETraderServiceType serviceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF34 token=0x600BF34 RVA=0x93AD60");
    }

    [Token(Token = "0x600BF35")]
    [Address(RVA = "0x93B2A0", Offset = "0x939CA0", VA = "0x18093B2A0")]
    public void CountItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF35 token=0x600BF35 RVA=0x93B2A0");
    }

    [Token(Token = "0x600BF36")]
    [Address(RVA = "0x93B3E0", Offset = "0x939DE0", VA = "0x18093B3E0")]
    public bool CanAfford()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF36 token=0x600BF36 RVA=0x93B3E0");
    }
}
