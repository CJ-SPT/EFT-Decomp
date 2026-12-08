// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Achievements;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037D5")]
public sealed class ClothingConfirmationWindow : Window<DialogWindowContext>
{
    [Token(Token = "0x4011F7F")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _unlockButton;

    [Token(Token = "0x4011F80")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ClothingRequirements _requirements;

    [Token(Token = "0x170037D2")]
    protected override bool DragEnabled
    {
        [Token(Token = "0x6015688")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "33")]
        get
        {
            // Reimplemented token=0x06015688 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6015689")]
    [Address(RVA = "0x14D0B20", Offset = "0x14CF520", VA = "0x1814D0B20", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015689 token=0x6015689 RVA=0x14D0B20");
    }

    [Token(Token = "0x601568A")]
    [Address(RVA = "0x14D0BF0", Offset = "0x14CF5F0", VA = "0x1814D0BF0")]
    public DialogWindowContext Show(
        ClothingItem.FullOffer offer,
        Profile profile,
        Profile.TraderInfo trader,
        QuestBook quests,
        AchievementsBook achievements,
        OfferRequirements requirements,
        Stash stashGrid,
        Sprite clothingSprite
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601568A token=0x601568A RVA=0x14D0BF0");
    }

    [Token(Token = "0x601568B")]
    [Address(RVA = "0x14D0E00", Offset = "0x14CF800", VA = "0x1814D0E00")]
    private void ChangeUnlockButtonAvailability(bool availableStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601568B token=0x601568B RVA=0x14D0E00");
    }

    [Token(Token = "0x601568C")]
    [Address(RVA = "0x14D0E30", Offset = "0x14CF830", VA = "0x1814D0E30")]
    private void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601568C token=0x601568C RVA=0x14D0E30");
    }

    [Token(Token = "0x601568D")]
    [Address(RVA = "0x14D0EC0", Offset = "0x14CF8C0", VA = "0x1814D0EC0")]
    public ClothingConfirmationWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601568D token=0x601568D RVA=0x14D0EC0");
    }
}
