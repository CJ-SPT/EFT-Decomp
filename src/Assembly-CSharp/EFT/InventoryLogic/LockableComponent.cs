// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D8F")]
public class LockableComponent : ItemComponent
{
    [Token(Token = "0x2002D90")]
    public sealed class BadKeyError : InventoryError
    {
        [Serializable]
        [Token(Token = "0x2002D91")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F51A")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F51B")]
            [FieldOffset(Offset = "0x8")]
            public static Func<string, string> _003C_003E9__3_0;

            [Token(Token = "0x6011984")]
            [Address(RVA = "0x10701A0", Offset = "0x106EBA0", VA = "0x1810701A0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011984 token=0x6011984 RVA=0x10701A0");
            }

            [Token(Token = "0x6011985")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011985 token=0x6011985 RVA=0x6C2000");
            }

            [Token(Token = "0x6011986")]
            [Address(RVA = "0x1070240", Offset = "0x106EC40", VA = "0x181070240")]
            internal string _003CToString_003Eb__3_0(string x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011986 token=0x6011986 RVA=0x1070240");
            }
        }

        [Token(Token = "0x400F518")]
        [FieldOffset(Offset = "0x10")]
        public readonly LockableComponent Lockable;

        [Token(Token = "0x400F519")]
        [FieldOffset(Offset = "0x18")]
        public readonly KeyComponent Key;

        [Token(Token = "0x6011981")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public BadKeyError(LockableComponent lockable, KeyComponent key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011981 token=0x6011981 RVA=0x106FBB0");
        }

        [Token(Token = "0x6011982")]
        [Address(RVA = "0x106FCC0", Offset = "0x106E6C0", VA = "0x18106FCC0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011982 token=0x6011982 RVA=0x106FCC0");
        }

        [Token(Token = "0x6011983")]
        [Address(RVA = "0x1070100", Offset = "0x106EB00", VA = "0x181070100", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011983 token=0x6011983 RVA=0x1070100");
        }
    }

    [Token(Token = "0x400F516")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public bool Locked;

    [Token(Token = "0x400F517")]
    [FieldOffset(Offset = "0x20")]
    private readonly ILockableComponentTemplate _template;

    [Token(Token = "0x17002B89")]
    public string[] KeyIds
    {
        [Token(Token = "0x601197D")]
        [Address(RVA = "0x106F180", Offset = "0x106DB80", VA = "0x18106F180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601197D token=0x601197D RVA=0x106F180"); }
    }

    [Token(Token = "0x601197E")]
    [Address(RVA = "0x7DDD40", Offset = "0x7DC740", VA = "0x1807DDD40")]
    public LockableComponent(Item item, ILockableComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601197E token=0x601197E RVA=0x7DDD40");
    }

    [Token(Token = "0x601197F")]
    [Address(RVA = "0x106F1D0", Offset = "0x106DBD0", VA = "0x18106F1D0")]
    public OperationResult Apply(Item item, ItemController itemController, Grid[] grids, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601197F token=0x601197F RVA=0x106F1D0");
    }

    [Token(Token = "0x6011980")]
    [Address(RVA = "0x106F550", Offset = "0x106DF50", VA = "0x18106F550")]
    public OperationResult<ApplyKeyResult> ApplyKey(KeyComponent key, [CanBeNull] InventoryController inventoryController, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011980 token=0x6011980 RVA=0x106F550");
    }
}
