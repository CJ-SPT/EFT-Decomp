// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F09")]
public class SlotItemView : GridItemView
{
    [Serializable]
    [Token(Token = "0x2003F0A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401467C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401467D")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<ItemAttribute> _003C_003E9__24_0;

        [Token(Token = "0x60180C9")]
        [Address(RVA = "0x187AE00", Offset = "0x1879800", VA = "0x18187AE00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C9 token=0x60180C9 RVA=0x187AE00");
        }

        [Token(Token = "0x60180CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180CA token=0x60180CA RVA=0x6C2000");
        }

        [Token(Token = "0x60180CB")]
        [Address(RVA = "0x187AEA0", Offset = "0x18798A0", VA = "0x18187AEA0")]
        internal bool _003CUpdateInfo_003Eb__24_0(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180CB token=0x60180CB RVA=0x187AEA0");
        }
    }

    [Token(Token = "0x2003F0B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x401467E")]
        [FieldOffset(Offset = "0x10")]
        public Mastering mastered;

        [Token(Token = "0x60180CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180CC token=0x60180CC RVA=0x6C2000");
        }

        [Token(Token = "0x60180CD")]
        [Address(RVA = "0x187AF20", Offset = "0x1879920", VA = "0x18187AF20")]
        internal float _003CUpdateInfo_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180CD token=0x60180CD RVA=0x187AF20");
        }
    }

    [Token(Token = "0x401466E")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    protected Image BackgroundPattern;

    [Token(Token = "0x401466F")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    protected Image BackgroundShadow;

    [Token(Token = "0x4014670")]
    [FieldOffset(Offset = "0x2F0")]
    [SerializeField]
    private Slider _masteringSlider;

    [Token(Token = "0x4014671")]
    [FieldOffset(Offset = "0x2F8")]
    [SerializeField]
    private Image _masteringIcon;

    [Token(Token = "0x4014672")]
    [FieldOffset(Offset = "0x300")]
    [SerializeField]
    private DurabilitySlider _durabilitySlider;

    [Token(Token = "0x4014673")]
    [FieldOffset(Offset = "0x308")]
    [SerializeField]
    private TextMeshProUGUI _masteringLabel;

    [Token(Token = "0x4014674")]
    [FieldOffset(Offset = "0x310")]
    [SerializeField]
    private GameObject _masteringParent;

    [Token(Token = "0x4014675")]
    private const float DURABILITY_THRESHOLD = 10f;

    [Token(Token = "0x4014676")]
    [FieldOffset(Offset = "0x318")]
    private ItemAttribute _durabilityItemAttribute;

    [Token(Token = "0x4014677")]
    [FieldOffset(Offset = "0x320")]
    private bool _showWeaponSkills;

    [Token(Token = "0x4014678")]
    [FieldOffset(Offset = "0x321")]
    private bool _showResource;

    [Token(Token = "0x4014679")]
    [FieldOffset(Offset = "0x328")]
    private SkillManager _skills;

    [Token(Token = "0x401467A")]
    [FieldOffset(Offset = "0x330")]
    private bool _isSpecSlotLayout;

    [Token(Token = "0x401467B")]
    [FieldOffset(Offset = "0x331")]
    private bool _isBeingExaminated;

    [Token(Token = "0x17003C82")]
    protected override string ValueFormat
    {
        [Token(Token = "0x60180BB")]
        [Address(RVA = "0x1879940", Offset = "0x1878340", VA = "0x181879940", Slot = "59")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180BB token=0x60180BB RVA=0x1879940"); }
    }

    [Token(Token = "0x60180BC")]
    [Address(RVA = "0x18799A0", Offset = "0x18783A0", VA = "0x1818799A0", Slot = "30")]
    protected override void OnBeingExaminedChanged(bool isBeingExamined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180BC token=0x60180BC RVA=0x18799A0");
    }

    [Token(Token = "0x60180BD")]
    [Address(RVA = "0x18799E0", Offset = "0x18783E0", VA = "0x1818799E0")]
    private void ValidateMastering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180BD token=0x60180BD RVA=0x18799E0");
    }

    [Token(Token = "0x60180BE")]
    [Address(RVA = "0x1879BD0", Offset = "0x18785D0", VA = "0x181879BD0")]
    private void ValidateDurability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180BE token=0x60180BE RVA=0x1879BD0");
    }

    [Token(Token = "0x60180BF")]
    [Address(RVA = "0x1879D20", Offset = "0x1878720", VA = "0x181879D20")]
    public static SlotItemView Create(
        Item item,
        ItemContext sourceContext,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance,
        WishlistManager wishlistStorage
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180BF token=0x60180BF RVA=0x1879D20");
    }

    [Token(Token = "0x60180C0")]
    [Address(RVA = "0x1879E40", Offset = "0x1878840", VA = "0x181879E40")]
    protected SlotItemView NewSlotItemView(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance,
        WishlistManager wishlistStorage
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C0 token=0x60180C0 RVA=0x1879E40");
    }

    [Token(Token = "0x60180C1")]
    [Address(RVA = "0x187A0F0", Offset = "0x1878AF0", VA = "0x18187A0F0")]
    private void UpdateSlotType(bool forcedRedraw)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C1 token=0x60180C1 RVA=0x187A0F0");
    }

    [Token(Token = "0x60180C2")]
    [Address(RVA = "0x187A1D0", Offset = "0x1878BD0", VA = "0x18187A1D0", Slot = "64")]
    protected override void OnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C2 token=0x60180C2 RVA=0x187A1D0");
    }

    [Token(Token = "0x60180C3")]
    [Address(RVA = "0x187A240", Offset = "0x1878C40", VA = "0x18187A240", Slot = "35")]
    protected override void UpdateStaticInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C3 token=0x60180C3 RVA=0x187A240");
    }

    [Token(Token = "0x60180C4")]
    [Address(RVA = "0x187A460", Offset = "0x1878E60", VA = "0x18187A460", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C4 token=0x60180C4 RVA=0x187A460");
    }

    [Token(Token = "0x60180C5")]
    [Address(RVA = "0x187A9F0", Offset = "0x18793F0", VA = "0x18187A9F0", Slot = "32")]
    protected override void UpdateInfoVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C5 token=0x60180C5 RVA=0x187A9F0");
    }

    [Token(Token = "0x60180C6")]
    [Address(RVA = "0x187AC70", Offset = "0x1879670", VA = "0x18187AC70")]
    private void UpdateDurabilitySlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C6 token=0x60180C6 RVA=0x187AC70");
    }

    [Token(Token = "0x60180C7")]
    [Address(RVA = "0x187ACC0", Offset = "0x18796C0", VA = "0x18187ACC0")]
    private static void AlignTransform(RectTransform rectTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C7 token=0x60180C7 RVA=0x187ACC0");
    }

    [Token(Token = "0x60180C8")]
    [Address(RVA = "0x187ADB0", Offset = "0x18797B0", VA = "0x18187ADB0")]
    public SlotItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180C8 token=0x60180C8 RVA=0x187ADB0");
    }
}
