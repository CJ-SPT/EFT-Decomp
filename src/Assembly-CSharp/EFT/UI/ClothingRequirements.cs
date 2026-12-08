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
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037D6")]
public sealed class ClothingRequirements : UIElement
{
    [Token(Token = "0x20037D7")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4011F8A")]
        [FieldOffset(Offset = "0x0")]
        public static UnityAction _003C0_003E__CloseTooltip;

        [Token(Token = "0x4011F8B")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C1_003E__CloseTooltip;
    }

    [Serializable]
    [Token(Token = "0x20037D8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011F8C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011F8D")]
        [FieldOffset(Offset = "0x8")]
        public static UnityAction _003C_003E9__10_0;

        [Token(Token = "0x6015693")]
        [Address(RVA = "0x14D1BA0", Offset = "0x14D05A0", VA = "0x1814D1BA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015693 token=0x6015693 RVA=0x14D1BA0");
        }

        [Token(Token = "0x6015694")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015694 token=0x6015694 RVA=0x6C2000");
        }

        [Token(Token = "0x6015695")]
        [Address(RVA = "0x14D1C40", Offset = "0x14D0640", VA = "0x1814D1C40")]
        internal void _003CSetupExternalObtainButtonTooltip_003Eb__10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015695 token=0x6015695 RVA=0x14D1C40");
        }
    }

    [Token(Token = "0x4011F81")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _clothingImage;

    [Token(Token = "0x4011F82")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _suiteName;

    [Token(Token = "0x4011F83")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _suiteDescription;

    [Token(Token = "0x4011F84")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _externalObtain;

    [Token(Token = "0x4011F85")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _internalObtain;

    [Token(Token = "0x4011F86")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private SkillsAndLevelsRequirementsPanel _skillsAndLevelsRow;

    [Token(Token = "0x4011F87")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _externalObtainButton;

    [Token(Token = "0x4011F88")]
    [FieldOffset(Offset = "0xA8")]
    private Profile _profile;

    [Token(Token = "0x4011F89")]
    [FieldOffset(Offset = "0xB0")]
    private string _expansionsOfferUrl;

    [Token(Token = "0x601568E")]
    [Address(RVA = "0x14D0F00", Offset = "0x14CF900", VA = "0x1814D0F00")]
    public void Show(
        ClothingItem.FullOffer offer,
        Sprite clothingSprite,
        Profile profile,
        Profile.TraderInfo trader,
        QuestBook quests,
        AchievementsBook achievements,
        Stash stashGrid,
        OfferRequirements requirements,
        Action<bool> onAvailableChanged
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601568E token=0x601568E RVA=0x14D0F00");
    }

    [Token(Token = "0x601568F")]
    [Address(RVA = "0x14D1720", Offset = "0x14D0120", VA = "0x1814D1720")]
    private void SetupExternalObtainButtonTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601568F token=0x601568F RVA=0x14D1720");
    }

    [Token(Token = "0x6015690")]
    [Address(RVA = "0x14D1AA0", Offset = "0x14D04A0", VA = "0x1814D1AA0")]
    private void HandleExternalObtainButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015690 token=0x6015690 RVA=0x14D1AA0");
    }

    [Token(Token = "0x6015691")]
    [Address(RVA = "0xD6EE80", Offset = "0xD6D880", VA = "0x180D6EE80", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015691 token=0x6015691 RVA=0xD6EE80");
    }

    [Token(Token = "0x6015692")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ClothingRequirements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015692 token=0x6015692 RVA=0xBD6320");
    }
}
