// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C77")]
[ExecuteAlways]
public sealed class ScrollRectNoDrag : ScrollRect, ILayoutElement
{
    [Token(Token = "0x401389F")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    public bool ControlSize;

    [Token(Token = "0x40138A0")]
    [FieldOffset(Offset = "0x134")]
    [SerializeField]
    public float MaxWidth;

    [Token(Token = "0x40138A1")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    public float MaxHeight;

    [Token(Token = "0x40138A2")]
    [FieldOffset(Offset = "0x13C")]
    [SerializeField]
    public bool AutoZeroing;

    [Token(Token = "0x40138A3")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    public TextAnchor Alignment;

    [Token(Token = "0x40138A4")]
    [FieldOffset(Offset = "0x144")]
    private ScrollbarVisibility _defaultHorizontalScrollbarVisibility;

    [Token(Token = "0x40138A5")]
    [FieldOffset(Offset = "0x148")]
    private float _preferredWidth;

    [Token(Token = "0x40138A6")]
    [FieldOffset(Offset = "0x14C")]
    private float _preferredHeight;

    [Token(Token = "0x40138A7")]
    [FieldOffset(Offset = "0x150")]
    private RectTransform _rectTransform;

    [Token(Token = "0x17003A73")]
    private float UnityEngine_002EUI_002EILayoutElement_002EpreferredWidth
    {
        [Token(Token = "0x6016FD3")]
        [Address(RVA = "0x10BAD50", Offset = "0x10B9750", VA = "0x1810BAD50", Slot = "30")]
        get
        {
            // Reimplemented token=0x06016FD3 nativeRVA=0x10BAD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._preferredWidth;
        }
    }

    [Token(Token = "0x17003A74")]
    private float UnityEngine_002EUI_002EILayoutElement_002EpreferredHeight
    {
        [Token(Token = "0x6016FD4")]
        [Address(RVA = "0x10DD560", Offset = "0x10DBF60", VA = "0x1810DD560", Slot = "33")]
        get
        {
            // Reimplemented token=0x06016FD4 nativeRVA=0x10DD560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._preferredHeight;
        }
    }

    [Token(Token = "0x17003A75")]
    public override int layoutPriority
    {
        [Token(Token = "0x6016FD5")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "58")]
        get
        {
            // Reimplemented token=0x06016FD5 nativeRVA=0xB5B000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 1;
        }
    }

    [Token(Token = "0x6016FD6")]
    [Address(RVA = "0x174E7C0", Offset = "0x174D1C0", VA = "0x18174E7C0", Slot = "27")]
    private void UnityEngine_002EUI_002EILayoutElement_002ECalculateLayoutInputHorizontal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FD6 token=0x6016FD6 RVA=0x174E7C0");
    }

    [Token(Token = "0x6016FD7")]
    [Address(RVA = "0x174E980", Offset = "0x174D380", VA = "0x18174E980", Slot = "28")]
    private void UnityEngine_002EUI_002EILayoutElement_002ECalculateLayoutInputVertical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FD7 token=0x6016FD7 RVA=0x174E980");
    }

    [Token(Token = "0x6016FD8")]
    [Address(RVA = "0x174EB40", Offset = "0x174D540", VA = "0x18174EB40", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FD8 token=0x6016FD8 RVA=0x174EB40");
    }

    [Token(Token = "0x6016FD9")]
    [Address(RVA = "0x174EB60", Offset = "0x174D560", VA = "0x18174EB60")]
    public void UpdateLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FD9 token=0x6016FD9 RVA=0x174EB60");
    }

    [Token(Token = "0x6016FDA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public override void OnInitializePotentialDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FDA token=0x6016FDA RVA=0x6C2000");
    }

    [Token(Token = "0x6016FDB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public override void OnBeginDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FDB token=0x6016FDB RVA=0x6C2000");
    }

    [Token(Token = "0x6016FDC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    public override void OnEndDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FDC token=0x6016FDC RVA=0x6C2000");
    }

    [Token(Token = "0x6016FDD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    public override void OnDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FDD token=0x6016FDD RVA=0x6C2000");
    }

    [Token(Token = "0x6016FDE")]
    [Address(RVA = "0x174ECA0", Offset = "0x174D6A0", VA = "0x18174ECA0", Slot = "42")]
    public override void OnScroll([NotNull] PointerEventData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FDE token=0x6016FDE RVA=0x174ECA0");
    }

    [Token(Token = "0x6016FDF")]
    [Address(RVA = "0x174EFF0", Offset = "0x174D9F0", VA = "0x18174EFF0", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FDF token=0x6016FDF RVA=0x174EFF0");
    }

    [Token(Token = "0x6016FE0")]
    [Address(RVA = "0x174F0E0", Offset = "0x174DAE0", VA = "0x18174F0E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FE0 token=0x6016FE0 RVA=0x174F0E0");
    }

    [Token(Token = "0x6016FE1")]
    [Address(RVA = "0x174F3A0", Offset = "0x174DDA0", VA = "0x18174F3A0", Slot = "47")]
    protected override void SetContentAnchoredPosition(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FE1 token=0x6016FE1 RVA=0x174F3A0");
    }

    [Token(Token = "0x6016FE2")]
    [Address(RVA = "0x174F520", Offset = "0x174DF20", VA = "0x18174F520")]
    public ScrollRectNoDrag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FE2 token=0x6016FE2 RVA=0x174F520");
    }
}
