// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.Chat;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A88")]
public sealed class SimpleSpecifiedContextButtons : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003A89")]
    public class ButtonTemplateDictionary<TEnum> : SerializableEnumDictionary<TEnum, SimpleContextMenuButton>
        where TEnum : struct, Enum
    {
        [Token(Token = "0x601658D")]
        public SimpleContextMenuButton GetTemplate(TEnum key, SimpleContextMenuButton defaultButton)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601658D token=0x601658D RVA=unavailable");
        }

        [Token(Token = "0x601658E")]
        public ButtonTemplateDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601658E token=0x601658E RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2003A8A")]
    public sealed class ItemInfoButtonDictionary : ButtonTemplateDictionary<EItemInfoButton>
    {
        [Token(Token = "0x601658F")]
        [Address(RVA = "0x163B190", Offset = "0x1639B90", VA = "0x18163B190")]
        public ItemInfoButtonDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601658F token=0x601658F RVA=0x163B190");
        }
    }

    [Serializable]
    [Token(Token = "0x2003A8B")]
    public sealed class FriendInteractionButtonDictionary : ButtonTemplateDictionary<EFriendInteractionButton>
    {
        [Token(Token = "0x6016590")]
        [Address(RVA = "0x163B1E0", Offset = "0x1639BE0", VA = "0x18163B1E0")]
        public FriendInteractionButtonDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016590 token=0x6016590 RVA=0x163B1E0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003A8C")]
    public sealed class WishlistInteractionsDictionary : ButtonTemplateDictionary<WishlistContextInteractions.EWishlistInteractions>
    {
        [Token(Token = "0x6016591")]
        [Address(RVA = "0x163B230", Offset = "0x1639C30", VA = "0x18163B230")]
        public WishlistInteractionsDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016591 token=0x6016591 RVA=0x163B230");
        }
    }

    [Token(Token = "0x4012E55")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ItemInfoButtonDictionary _itemInfoButtons;

    [Token(Token = "0x4012E56")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private FriendInteractionButtonDictionary _friendInteractionButtons;

    [Token(Token = "0x4012E57")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private WishlistInteractionsDictionary _wishlistInteractions;

    [Token(Token = "0x601658B")]
    [Address(RVA = "0x163AFD0", Offset = "0x16399D0", VA = "0x18163AFD0")]
    public SimpleContextMenuButton GetSpecifiedButton(Enum key, SimpleContextMenuButton defaultButton)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601658B token=0x601658B RVA=0x163AFD0");
    }

    [Token(Token = "0x601658C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SimpleSpecifiedContextButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601658C token=0x601658C RVA=0x6C3700");
    }
}
