// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037F0")]
public sealed class DogtagPreviewContextInteractions : BaseItemContextInteractions
{
    [Serializable]
    [Token(Token = "0x20037F1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011FED")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011FEE")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<ItemAttribute> _003C_003E9__8_0;

        [Token(Token = "0x4011FEF")]
        [FieldOffset(Offset = "0x10")]
        public static Predicate<ItemAttribute> _003C_003E9__8_1;

        [Token(Token = "0x4011FF0")]
        [FieldOffset(Offset = "0x18")]
        public static Func<string> _003C_003E9__8_2;

        [Token(Token = "0x6015704")]
        [Address(RVA = "0x14D8D10", Offset = "0x14D7710", VA = "0x1814D8D10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015704 token=0x6015704 RVA=0x14D8D10");
        }

        [Token(Token = "0x6015705")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015705 token=0x6015705 RVA=0x6C2000");
        }

        [Token(Token = "0x6015706")]
        [Address(RVA = "0x14D8DB0", Offset = "0x14D77B0", VA = "0x1814D8DB0")]
        internal bool _003CCreateAlivePreview_003Eb__8_0(ItemAttribute attribute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015706 token=0x6015706 RVA=0x14D8DB0");
        }

        [Token(Token = "0x6015707")]
        [Address(RVA = "0x14D8E90", Offset = "0x14D7890", VA = "0x1814D8E90")]
        internal bool _003CCreateAlivePreview_003Eb__8_1(ItemAttribute attribute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015707 token=0x6015707 RVA=0x14D8E90");
        }

        [Token(Token = "0x6015708")]
        [Address(RVA = "0x14D8F10", Offset = "0x14D7910", VA = "0x1814D8F10")]
        internal string _003CCreateAlivePreview_003Eb__8_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015708 token=0x6015708 RVA=0x14D8F10");
        }
    }

    [Token(Token = "0x4011FEB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _interactions;

    [Token(Token = "0x4011FEC")]
    [FieldOffset(Offset = "0x60")]
    private readonly Action _closeAction;

    [Token(Token = "0x170037E0")]
    public override bool ExaminationRequired
    {
        [Token(Token = "0x60156FE")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x060156FE nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170037E1")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x60156FF")]
        [Address(RVA = "0x14D8410", Offset = "0x14D6E10", VA = "0x1814D8410", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156FF token=0x60156FF RVA=0x14D8410"); }
    }

    [Token(Token = "0x6015700")]
    [Address(RVA = "0x14D8470", Offset = "0x14D6E70", VA = "0x1814D8470")]
    public DogtagPreviewContextInteractions(ItemContext itemContext, ItemUiContext itemUiContext, Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015700 token=0x6015700 RVA=0x14D8470");
    }

    [Token(Token = "0x6015701")]
    [Address(RVA = "0x14D84E0", Offset = "0x14D6EE0", VA = "0x1814D84E0", Slot = "10")]
    protected override void ExecuteInteractionInternal(EItemInfoButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015701 token=0x6015701 RVA=0x14D84E0");
    }

    [Token(Token = "0x6015702")]
    [Address(RVA = "0x14D8660", Offset = "0x14D7060", VA = "0x1814D8660")]
    private static Item CreateAlivePreview(Item source, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015702 token=0x6015702 RVA=0x14D8660");
    }

    [Token(Token = "0x6015703")]
    [Address(RVA = "0x14D8C50", Offset = "0x14D7650", VA = "0x1814D8C50")]
    static DogtagPreviewContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015703 token=0x6015703 RVA=0x14D8C50");
    }
}
