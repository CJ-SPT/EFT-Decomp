// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Map;

[Token(Token = "0x20040DC")]
public sealed class ExtractionPointView : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x40151C1")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x40151C2")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _whiteIcon;

    [Token(Token = "0x40151C3")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _icon;

    [Token(Token = "0x40151C4")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _notGuaranteedIcon;

    [Token(Token = "0x40151C5")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _nameLeft;

    [Token(Token = "0x40151C6")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _nameRight;

    [Token(Token = "0x40151C7")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _textLeft;

    [Token(Token = "0x40151C8")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _textRight;

    [Token(Token = "0x40151C9")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private ExtractionPoint ExtractionPoint__BackingField;

    [Token(Token = "0x17003DB0")]
    public ExtractionPoint ExtractionPoint
    {
        [Token(Token = "0x6018BDB")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018BDB nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExtractionPoint__BackingField;
        }
        [Token(Token = "0x6018BDC")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BDC token=0x6018BDC RVA=0x722BD0"); }
    }

    [Token(Token = "0x6018BDD")]
    [Address(RVA = "0x199AA80", Offset = "0x1999480", VA = "0x18199AA80")]
    public void Show(ExtractionPoint point, Action<ExtractionPoint> onDoubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BDD token=0x6018BDD RVA=0x199AA80");
    }

    [Token(Token = "0x6018BDE")]
    [Address(RVA = "0x199AD20", Offset = "0x1999720", VA = "0x18199AD20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BDE token=0x6018BDE RVA=0x199AD20");
    }

    [Token(Token = "0x6018BDF")]
    [Address(RVA = "0x199B1A0", Offset = "0x1999BA0", VA = "0x18199B1A0")]
    public void SetMainColor(Color32 color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BDF token=0x6018BDF RVA=0x199B1A0");
    }

    [Token(Token = "0x6018BE0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void OnPointerClick([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE0 token=0x6018BE0 RVA=0x6C2000");
    }

    [Token(Token = "0x6018BE1")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ExtractionPointView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE1 token=0x6018BE1 RVA=0xBD6320");
    }
}
