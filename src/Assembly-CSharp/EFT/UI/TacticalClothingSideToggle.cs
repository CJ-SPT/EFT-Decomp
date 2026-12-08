// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BDD")]
public class TacticalClothingSideToggle : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
    [Serializable]
    [Token(Token = "0x2003BDE")]
    public class SideIconNode
    {
        [Token(Token = "0x4013566")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Sprite _activeIcon;

        [Token(Token = "0x4013567")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Sprite _inactiveIcon;

        [Token(Token = "0x4013568")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private Sprite _disabledIcon;

        [Token(Token = "0x6016C8D")]
        [Address(RVA = "0x16D2D70", Offset = "0x16D1770", VA = "0x1816D2D70")]
        public Sprite GetIcon(bool isInteractive, bool isSelected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C8D token=0x6016C8D RVA=0x16D2D70");
        }

        [Token(Token = "0x6016C8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SideIconNode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C8E token=0x6016C8E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x401355A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EPlayerSide _playerSide;

    [Token(Token = "0x401355B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image _sideIcon;

    [Token(Token = "0x401355C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x401355D")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Image _checkmark;

    [Token(Token = "0x401355E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private HoverTooltipArea _hover;

    [Token(Token = "0x401355F")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private SideIconNode _sideSpriteNode;

    [Token(Token = "0x4013560")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private SideIconNode _backgroundSpriteNode;

    [Token(Token = "0x4013561")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Sprite _commonCheckmarkSprite;

    [Token(Token = "0x4013562")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Sprite _tueCheckmarkSprite;

    [Token(Token = "0x4013563")]
    [FieldOffset(Offset = "0x68")]
    private Action<TacticalClothingSideToggle> _clickAction;

    [Token(Token = "0x4013564")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private bool IsInteractive__BackingField;

    [Token(Token = "0x4013565")]
    [FieldOffset(Offset = "0x71")]
    [CompilerGenerated]
    private bool IsOn__BackingField;

    [Token(Token = "0x17003A0F")]
    public bool IsInteractive
    {
        [Token(Token = "0x6016C84")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C84 nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInteractive__BackingField;
        }
        [Token(Token = "0x6016C85")]
        [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016C85 nativeRVA=0xE26990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInteractive__BackingField = value;
        }
    }

    [Token(Token = "0x17003A10")]
    public EPlayerSide PlayerSide
    {
        [Token(Token = "0x6016C86")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06016C86 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerSide;
        }
    }

    [Token(Token = "0x17003A11")]
    public bool IsOn
    {
        [Token(Token = "0x6016C87")]
        [Address(RVA = "0x16D2BA0", Offset = "0x16D15A0", VA = "0x1816D2BA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C87 nativeRVA=0x16D2BA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOn__BackingField;
        }
        [Token(Token = "0x6016C88")]
        [Address(RVA = "0x12B11C0", Offset = "0x12AFBC0", VA = "0x1812B11C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016C88 nativeRVA=0x12B11C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsOn__BackingField = value;
        }
    }

    [Token(Token = "0x6016C89")]
    [Address(RVA = "0x16D2BB0", Offset = "0x16D15B0", VA = "0x1816D2BB0")]
    public void Init(bool isInteractable, EMemberCategory category, Action<TacticalClothingSideToggle> clickAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C89 token=0x6016C89 RVA=0x16D2BB0");
    }

    [Token(Token = "0x6016C8A")]
    [Address(RVA = "0x16D2C80", Offset = "0x16D1680", VA = "0x1816D2C80")]
    public void SetValue(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C8A token=0x6016C8A RVA=0x16D2C80");
    }

    [Token(Token = "0x6016C8B")]
    [Address(RVA = "0x16D2D40", Offset = "0x16D1740", VA = "0x1816D2D40", Slot = "4")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C8B token=0x6016C8B RVA=0x16D2D40");
    }

    [Token(Token = "0x6016C8C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TacticalClothingSideToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C8C token=0x6016C8C RVA=0x6C3700");
    }
}
