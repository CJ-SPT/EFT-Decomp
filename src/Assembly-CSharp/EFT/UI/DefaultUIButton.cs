// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200373D")]
[RequireComponent(typeof(TweenAnimatedButton))]
public sealed class DefaultUIButton : ButtonFeedback
{
    [Token(Token = "0x4011B50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Sprite _iconSprite;

    [Token(Token = "0x4011B51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Sprite _iconIdleSprite;

    [Token(Token = "0x4011B52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private string _text;

    [Token(Token = "0x4011B53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private int _fontSize;

    [Token(Token = "0x4011B54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private float _minWidth;

    [Token(Token = "0x4011B55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private bool _useEllipsis;

    [Token(Token = "0x4011B56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private string _enabledTooltip;

    [Token(Token = "0x4011B57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private string _disabledTooltip;

    [Token(Token = "0x4011B58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _headerLabel;

    [Token(Token = "0x4011B59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _sizeLabel;

    [Token(Token = "0x4011B5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _iconImage;

    [Token(Token = "0x4011B5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _iconIdleImage;

    [Token(Token = "0x4011B5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _iconContainer;

    [Token(Token = "0x4011B5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    [HideInInspector]
    private TweenAnimatedButton _button;

    [Token(Token = "0x4011B5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    [HideInInspector]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4011B5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private bool _rawText;

    [NonSerialized]
    [Token(Token = "0x4011B60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public readonly UnityEvent OnClick;

    [NonSerialized]
    [Token(Token = "0x4011B61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public readonly UnityEvent OnMouseOver;

    [NonSerialized]
    [Token(Token = "0x4011B62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public readonly UnityEvent OnMouseOut;

    [Token(Token = "0x4011B63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Action _localeUnsubscriber;

    [Token(Token = "0x1700375C")]
    public string HeaderText
    {
        [Token(Token = "0x60152B2")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x060152B2 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._text;
        }
    }

    [Token(Token = "0x1700375D")]
    public int HeaderSize
    {
        [Token(Token = "0x60152B3")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0")]
        get
        {
            // Reimplemented token=0x060152B3 nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fontSize;
        }
    }

    [Token(Token = "0x1700375E")]
    public override bool Interactable
    {
        [Token(Token = "0x60152B4")]
        [Address(RVA = "0x1485540", Offset = "0x1483F40", VA = "0x181485540", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152B4 token=0x60152B4 RVA=0x1485540"); }
        [Token(Token = "0x60152B5")]
        [Address(RVA = "0x1485550", Offset = "0x1483F50", VA = "0x181485550", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152B5 token=0x60152B5 RVA=0x1485550"); }
    }

    [Token(Token = "0x60152B6")]
    [Address(RVA = "0x14855F0", Offset = "0x1483FF0", VA = "0x1814855F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152B6 token=0x60152B6 RVA=0x14855F0");
    }

    [Token(Token = "0x60152B7")]
    [Address(RVA = "0x1485900", Offset = "0x1484300", VA = "0x181485900")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152B7 token=0x60152B7 RVA=0x1485900");
    }

    [Token(Token = "0x60152B8")]
    [Address(RVA = "0x1485A40", Offset = "0x1484440", VA = "0x181485A40")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152B8 token=0x60152B8 RVA=0x1485A40");
    }

    [Token(Token = "0x60152B9")]
    [Address(RVA = "0x1485AD0", Offset = "0x14844D0", VA = "0x181485AD0")]
    public void SetRawText(string text, int fontSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152B9 token=0x60152B9 RVA=0x1485AD0");
    }

    [Token(Token = "0x60152BA")]
    [Address(RVA = "0x1485AF0", Offset = "0x14844F0", VA = "0x181485AF0")]
    public void SetHeaderText(string text, int fontSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152BA token=0x60152BA RVA=0x1485AF0");
    }

    [Token(Token = "0x60152BB")]
    [Address(RVA = "0x1485B30", Offset = "0x1484530", VA = "0x181485B30")]
    public void SetHeaderText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152BB token=0x60152BB RVA=0x1485B30");
    }

    [Token(Token = "0x60152BC")]
    [Address(RVA = "0x1485B90", Offset = "0x1484590", VA = "0x181485B90")]
    private void SetText(string text, int fontSize, bool rawText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152BC token=0x60152BC RVA=0x1485B90");
    }

    [Token(Token = "0x60152BD")]
    [Address(RVA = "0x1485C20", Offset = "0x1484620", VA = "0x181485C20")]
    public void SetIcon(Sprite icon, [Optional] Sprite iconIdle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152BD token=0x60152BD RVA=0x1485C20");
    }

    [Token(Token = "0x60152BE")]
    [Address(RVA = "0x1485CF0", Offset = "0x14846F0", VA = "0x181485CF0")]
    private void SetTooltips(string enabledTooltip, string disabledTooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152BE token=0x60152BE RVA=0x1485CF0");
    }

    [Token(Token = "0x60152BF")]
    [Address(RVA = "0x1485E00", Offset = "0x1484800", VA = "0x181485E00")]
    private void UpdateMinWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152BF token=0x60152BF RVA=0x1485E00");
    }

    [Token(Token = "0x60152C0")]
    [Address(RVA = "0x1485FC0", Offset = "0x14849C0", VA = "0x181485FC0")]
    private void UpdateFontSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C0 token=0x60152C0 RVA=0x1485FC0");
    }

    [Token(Token = "0x60152C1")]
    [Address(RVA = "0x1486170", Offset = "0x1484B70", VA = "0x181486170")]
    private void UpdateIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C1 token=0x60152C1 RVA=0x1486170");
    }

    [Token(Token = "0x60152C2")]
    [Address(RVA = "0x1486520", Offset = "0x1484F20", VA = "0x181486520")]
    private void UpdateText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C2 token=0x60152C2 RVA=0x1486520");
    }

    [Token(Token = "0x60152C3")]
    [Address(RVA = "0x14866E0", Offset = "0x14850E0", VA = "0x1814866E0")]
    private void UpdateSizeText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C3 token=0x60152C3 RVA=0x14866E0");
    }

    [Token(Token = "0x60152C4")]
    [Address(RVA = "0x14869A0", Offset = "0x14853A0", VA = "0x1814869A0", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C4 token=0x60152C4 RVA=0x14869A0");
    }

    [Token(Token = "0x60152C5")]
    [Address(RVA = "0x14869D0", Offset = "0x14853D0", VA = "0x1814869D0", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C5 token=0x60152C5 RVA=0x14869D0");
    }

    [Token(Token = "0x60152C6")]
    [Address(RVA = "0x1486A20", Offset = "0x1485420", VA = "0x181486A20")]
    private void UpdateEllipsis()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C6 token=0x60152C6 RVA=0x1486A20");
    }

    [Token(Token = "0x60152C7")]
    [Address(RVA = "0x1486BE0", Offset = "0x14855E0", VA = "0x181486BE0")]
    private void ApplyParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C7 token=0x60152C7 RVA=0x1486BE0");
    }

    [Token(Token = "0x60152C8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetDirty(UnityEngine.Object unityObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C8 token=0x60152C8 RVA=0x6C2000");
    }

    [Token(Token = "0x60152C9")]
    [Address(RVA = "0x1486D10", Offset = "0x1485710", VA = "0x181486D10")]
    public DefaultUIButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152C9 token=0x60152C9 RVA=0x1486D10");
    }

    [Token(Token = "0x60152CA")]
    [Address(RVA = "0x1486EF0", Offset = "0x14858F0", VA = "0x181486EF0")]
    [CompilerGenerated]
    private void _003CAwake_003Eg__OnClickHandler_007C27_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152CA token=0x60152CA RVA=0x1486EF0");
    }
}
