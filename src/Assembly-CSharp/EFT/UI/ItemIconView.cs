// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AD5")]
public class ItemIconView : UIElement
{
    [Token(Token = "0x4012FAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _mainImage;

    [Token(Token = "0x4012FAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _iconLoader;

    [Token(Token = "0x4012FAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Vector3 _iconRotation;

    [Token(Token = "0x4012FAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _mainRect;

    [Token(Token = "0x4012FAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Action<bool, PointerEventData> _onHover;

    [Token(Token = "0x4012FB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    protected ItemIcon ItemIcon;

    [Token(Token = "0x170039AF")]
    protected Image MainImage
    {
        [Token(Token = "0x601670E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x0601670E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mainImage;
        }
    }

    [Token(Token = "0x170039B0")]
    protected GameObject IconLoader
    {
        [Token(Token = "0x601670F")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x0601670F nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._iconLoader;
        }
    }

    [Token(Token = "0x6016710")]
    [Address(RVA = "0x1659810", Offset = "0x1658210", VA = "0x181659810")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016710 token=0x6016710 RVA=0x1659810");
    }

    [Token(Token = "0x6016711")]
    [Address(RVA = "0x1659920", Offset = "0x1658320", VA = "0x181659920")]
    public void Show([CanBeNull] Item item, Action<bool, PointerEventData> onHover, [Optional] Sprite emptyIconSprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016711 token=0x6016711 RVA=0x1659920");
    }

    [Token(Token = "0x6016712")]
    [Address(RVA = "0x1659C30", Offset = "0x1658630", VA = "0x181659C30", Slot = "19")]
    protected virtual void OnHoverEnd(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016712 token=0x6016712 RVA=0x1659C30");
    }

    [Token(Token = "0x6016713")]
    [Address(RVA = "0x1659C60", Offset = "0x1658660", VA = "0x181659C60")]
    private void OnIconChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016713 token=0x6016713 RVA=0x1659C60");
    }

    [Token(Token = "0x6016714")]
    [Address(RVA = "0x1659FC0", Offset = "0x16589C0", VA = "0x181659FC0")]
    private void ShowEmptySprite(Sprite emptySprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016714 token=0x6016714 RVA=0x1659FC0");
    }

    [Token(Token = "0x6016715")]
    [Address(RVA = "0x165A310", Offset = "0x1658D10", VA = "0x18165A310", Slot = "20")]
    protected virtual void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016715 token=0x6016715 RVA=0x165A310");
    }

    [Token(Token = "0x6016716")]
    [Address(RVA = "0x165A930", Offset = "0x1659330", VA = "0x18165A930")]
    public ItemIconView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016716 token=0x6016716 RVA=0x165A930");
    }

    [Token(Token = "0x6016717")]
    [Address(RVA = "0x165A960", Offset = "0x1659360", VA = "0x18165A960")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_0(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016717 token=0x6016717 RVA=0x165A960");
    }
}
