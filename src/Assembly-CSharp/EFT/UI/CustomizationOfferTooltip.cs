// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Achievements;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037E5")]
public sealed class CustomizationOfferTooltip : Tooltip
{
    [Serializable]
    [Token(Token = "0x20037E6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011FC5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011FC6")]
        [FieldOffset(Offset = "0x8")]
        public static Action<bool> _003C_003E9__3_0;

        [Token(Token = "0x60156B9")]
        [Address(RVA = "0x14D57D0", Offset = "0x14D41D0", VA = "0x1814D57D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B9 token=0x60156B9 RVA=0x14D57D0");
        }

        [Token(Token = "0x60156BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156BA token=0x60156BA RVA=0x6C2000");
        }

        [Token(Token = "0x60156BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShow_003Eb__3_0(bool _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156BB token=0x60156BB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4011FC2")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ClothingRequirements _clothingRequirements;

    [Token(Token = "0x4011FC3")]
    [FieldOffset(Offset = "0xB0")]
    [Header("Configuration")]
    [SerializeField]
    private float _tooltipDelay;

    [Token(Token = "0x4011FC4")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    private Vector2 _tooltipOffset;

    [Token(Token = "0x60156B7")]
    [Address(RVA = "0x14D5560", Offset = "0x14D3F60", VA = "0x1814D5560")]
    public void Show(
        ClothingItem.FullOffer offer,
        Sprite clothingSprite,
        Profile profile,
        Profile.TraderInfo trader,
        QuestBook quests,
        AchievementsBook achievements,
        Stash stashGrid,
        OfferRequirements requirements
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B7 token=0x60156B7 RVA=0x14D5560");
    }

    [Token(Token = "0x60156B8")]
    [Address(RVA = "0x14D57A0", Offset = "0x14D41A0", VA = "0x1814D57A0")]
    public CustomizationOfferTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156B8 token=0x60156B8 RVA=0x14D57A0");
    }
}
