// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Achievements;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BCE")]
public sealed class ClothingItem : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x2003BCF")]
    public enum EClothingItemState
    {
        [Token(Token = "0x4013507")]
        Locked,

        [Token(Token = "0x4013508")]
        PurchaseAvailable,

        [Token(Token = "0x4013509")]
        Purchased,

        [Token(Token = "0x401350A")]
        Selected,
    }

    [Token(Token = "0x2003BD0")]
    public sealed class FullOffer
    {
        [Token(Token = "0x401350B")]
        [FieldOffset(Offset = "0x10")]
        public CustomizationOffer Offer;

        [Token(Token = "0x401350C")]
        [FieldOffset(Offset = "0x18")]
        public CustomizationSuite Suite;

        [Token(Token = "0x401350D")]
        [FieldOffset(Offset = "0x20")]
        public CustomizationClothing Clothing;

        [Token(Token = "0x6016C43")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FullOffer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C43 token=0x6016C43 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003BD1")]
    public sealed class OfferComparer : IComparer<FullOffer>
    {
        [Token(Token = "0x401350E")]
        [FieldOffset(Offset = "0x10")]
        private readonly CustomizationSolver _solver;

        [Token(Token = "0x6016C44")]
        [Address(RVA = "0x16CC090", Offset = "0x16CAA90", VA = "0x1816CC090", Slot = "4")]
        public int Compare(FullOffer x, FullOffer y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C44 token=0x6016C44 RVA=0x16CC090");
        }

        [Token(Token = "0x6016C45")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public OfferComparer(CustomizationSolver solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C45 token=0x6016C45 RVA=0x700780");
        }
    }

    [Token(Token = "0x40134EC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _clothingDescription;

    [Token(Token = "0x40134ED")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _clothingName;

    [Token(Token = "0x40134EE")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _clothingIcon;

    [Token(Token = "0x40134EF")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _iconLoader;

    [Token(Token = "0x40134F0")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _previewIcon;

    [Token(Token = "0x40134F1")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _clothingIconBorder;

    [Token(Token = "0x40134F2")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ColorMap _textColor;

    [Token(Token = "0x40134F3")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _hoveredBackground;

    [Token(Token = "0x40134F4")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _hoveredIcon;

    [Token(Token = "0x40134F5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _internalObtainIcon;

    [Token(Token = "0x40134F6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _externalObtainIcon;

    [Token(Token = "0x40134F7")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Dictionary<EClothingItemState, GameObject[]> _clothingItemStates;

    [Token(Token = "0x40134F8")]
    [FieldOffset(Offset = "0xD0")]
    private Action<ClothingItem> _onEquip;

    [Token(Token = "0x40134F9")]
    [FieldOffset(Offset = "0xD8")]
    private Action<ClothingItem> _onTestFit;

    [Token(Token = "0x40134FA")]
    [FieldOffset(Offset = "0xE0")]
    private ClothingIcon _icon;

    [Token(Token = "0x40134FB")]
    [FieldOffset(Offset = "0xE8")]
    private CustomizationOfferTooltip _tooltip;

    [Token(Token = "0x40134FC")]
    [FieldOffset(Offset = "0xF0")]
    private Stash _stashGrid;

    [Token(Token = "0x40134FD")]
    [FieldOffset(Offset = "0xF8")]
    private QuestBook _questBook;

    [Token(Token = "0x40134FE")]
    [FieldOffset(Offset = "0x100")]
    private AchievementsBook _achievementsBook;

    [Token(Token = "0x40134FF")]
    [FieldOffset(Offset = "0x108")]
    private Profile.TraderInfo _traderInfo;

    [Token(Token = "0x4013500")]
    [FieldOffset(Offset = "0x110")]
    private Profile _profile;

    [Token(Token = "0x4013501")]
    [FieldOffset(Offset = "0x118")]
    private bool _hovered;

    [Token(Token = "0x4013502")]
    [FieldOffset(Offset = "0x119")]
    private bool _previewed;

    [Token(Token = "0x4013503")]
    [FieldOffset(Offset = "0x11C")]
    [CompilerGenerated]
    private EClothingItemState State__BackingField;

    [Token(Token = "0x4013504")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private bool IsPurchased__BackingField;

    [Token(Token = "0x4013505")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private FullOffer Offer__BackingField;

    [Token(Token = "0x17003A07")]
    public EClothingItemState State
    {
        [Token(Token = "0x6016C2F")]
        [Address(RVA = "0x729C90", Offset = "0x728690", VA = "0x180729C90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C2F nativeRVA=0x729C90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x6016C30")]
        [Address(RVA = "0x729CA0", Offset = "0x7286A0", VA = "0x180729CA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016C30 nativeRVA=0x729CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x17003A08")]
    public bool IsPurchased
    {
        [Token(Token = "0x6016C31")]
        [Address(RVA = "0x702E20", Offset = "0x701820", VA = "0x180702E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C31 nativeRVA=0x702E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPurchased__BackingField;
        }
        [Token(Token = "0x6016C32")]
        [Address(RVA = "0xFD49E0", Offset = "0xFD33E0", VA = "0x180FD49E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016C32 nativeRVA=0xFD49E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPurchased__BackingField = value;
        }
    }

    [Token(Token = "0x17003A09")]
    public FullOffer Offer
    {
        [Token(Token = "0x6016C33")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C33 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Offer__BackingField;
        }
        [Token(Token = "0x6016C34")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C34 token=0x6016C34 RVA=0x723230"); }
    }

    [Token(Token = "0x17003A0A")]
    public Sprite ClothingIcon
    {
        [Token(Token = "0x6016C35")]
        [Address(RVA = "0x16CAEF0", Offset = "0x16C98F0", VA = "0x1816CAEF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C35 token=0x6016C35 RVA=0x16CAEF0"); }
    }

    [Token(Token = "0x6016C36")]
    [Address(RVA = "0x16CAF20", Offset = "0x16C9920", VA = "0x1816CAF20")]
    public void Init(
        Action<ClothingItem> onEquip,
        Action<ClothingItem> onTestFit,
        FullOffer offer,
        Profile profile,
        Profile.TraderInfo traderInfo,
        QuestBook questBook,
        AchievementsBook achievementsBook,
        Stash stashGrid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C36 token=0x6016C36 RVA=0x16CAF20");
    }

    [Token(Token = "0x6016C37")]
    [Address(RVA = "0x16CB430", Offset = "0x16C9E30", VA = "0x1816CB430")]
    private void IconChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C37 token=0x6016C37 RVA=0x16CB430");
    }

    [Token(Token = "0x6016C38")]
    [Address(RVA = "0x16CB440", Offset = "0x16C9E40", VA = "0x1816CB440")]
    private void ApplyIconState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C38 token=0x6016C38 RVA=0x16CB440");
    }

    [Token(Token = "0x6016C39")]
    [Address(RVA = "0x16CB650", Offset = "0x16CA050", VA = "0x1816CB650")]
    public void SetLock(bool isLocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C39 token=0x6016C39 RVA=0x16CB650");
    }

    [Token(Token = "0x6016C3A")]
    [Address(RVA = "0x16CB670", Offset = "0x16CA070", VA = "0x1816CB670")]
    public void SetItemState(EClothingItemState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C3A token=0x6016C3A RVA=0x16CB670");
    }

    [Token(Token = "0x6016C3B")]
    [Address(RVA = "0x16CB710", Offset = "0x16CA110", VA = "0x1816CB710")]
    public void SetPreviewState(bool preview)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C3B token=0x6016C3B RVA=0x16CB710");
    }

    [Token(Token = "0x6016C3C")]
    [Address(RVA = "0x16CB790", Offset = "0x16CA190", VA = "0x1816CB790")]
    public void SetHovered(bool hovered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C3C token=0x6016C3C RVA=0x16CB790");
    }

    [Token(Token = "0x6016C3D")]
    [Address(RVA = "0x16CB7F0", Offset = "0x16CA1F0", VA = "0x1816CB7F0")]
    private void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C3D token=0x6016C3D RVA=0x16CB7F0");
    }

    [Token(Token = "0x6016C3E")]
    [Address(RVA = "0x16CBD50", Offset = "0x16CA750", VA = "0x1816CBD50", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C3E token=0x6016C3E RVA=0x16CBD50");
    }

    [Token(Token = "0x6016C3F")]
    [Address(RVA = "0x16CBDF0", Offset = "0x16CA7F0", VA = "0x1816CBDF0", Slot = "20")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C3F token=0x6016C3F RVA=0x16CBDF0");
    }

    [Token(Token = "0x6016C40")]
    [Address(RVA = "0x16CBF00", Offset = "0x16CA900", VA = "0x1816CBF00", Slot = "21")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C40 token=0x6016C40 RVA=0x16CBF00");
    }

    [Token(Token = "0x6016C41")]
    [Address(RVA = "0x16CBF70", Offset = "0x16CA970", VA = "0x1816CBF70", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C41 token=0x6016C41 RVA=0x16CBF70");
    }

    [Token(Token = "0x6016C42")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ClothingItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C42 token=0x6016C42 RVA=0xBD6320");
    }
}
