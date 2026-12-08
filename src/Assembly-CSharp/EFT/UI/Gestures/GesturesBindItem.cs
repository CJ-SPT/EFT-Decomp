// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F93")]
public sealed class GesturesBindItem : GestureBaseItem
{
    [Token(Token = "0x40149E0")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40149E1")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _bindButton;

    [Token(Token = "0x40149E2")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x40149E3")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _commandLabel;

    [Token(Token = "0x40149E4")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _bindLabel;

    [Token(Token = "0x40149E5")]
    [FieldOffset(Offset = "0xA8")]
    private HashSet<EPhraseTrigger> _availablePhrases;

    [Token(Token = "0x40149E6")]
    [FieldOffset(Offset = "0xB0")]
    private ColorMap _colorMap;

    [Token(Token = "0x40149E7")]
    [FieldOffset(Offset = "0xB8")]
    private string _caption;

    [Token(Token = "0x40149E8")]
    [FieldOffset(Offset = "0xC0")]
    private int _index;

    [Token(Token = "0x40149E9")]
    [FieldOffset(Offset = "0xC8")]
    private GesturesQuickPanel _gesturesQuickPanel;

    [Token(Token = "0x40149EA")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private ECommand Command__BackingField;

    [Token(Token = "0x17003CAD")]
    public ECommand Command
    {
        [Token(Token = "0x60183F2")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060183F2 nativeRVA=0x729A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Command__BackingField;
        }
        [Token(Token = "0x60183F3")]
        [Address(RVA = "0x729A40", Offset = "0x728440", VA = "0x180729A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060183F3 nativeRVA=0x729A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Command__BackingField = value;
        }
    }

    [Token(Token = "0x17003CAE")]
    private bool IsAudio
    {
        [Token(Token = "0x60183F4")]
        [Address(RVA = "0x18DD630", Offset = "0x18DC030", VA = "0x1818DD630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183F4 token=0x60183F4 RVA=0x18DD630"); }
    }

    [Token(Token = "0x17003CAF")]
    private Color DefaultBackgroundColor
    {
        [Token(Token = "0x60183F5")]
        [Address(RVA = "0x18DD680", Offset = "0x18DC080", VA = "0x1818DD680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183F5 token=0x60183F5 RVA=0x18DD680"); }
    }

    [Token(Token = "0x17003CB0")]
    private Color SelectedBackgroundColor
    {
        [Token(Token = "0x60183F6")]
        [Address(RVA = "0x18DD860", Offset = "0x18DC260", VA = "0x1818DD860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183F6 token=0x60183F6 RVA=0x18DD860"); }
    }

    [Token(Token = "0x17003CB1")]
    private Color DefaultTextColor
    {
        [Token(Token = "0x60183F7")]
        [Address(RVA = "0x18DDA40", Offset = "0x18DC440", VA = "0x1818DDA40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183F7 token=0x60183F7 RVA=0x18DDA40"); }
    }

    [Token(Token = "0x17003CB2")]
    private Color SelectedTextColor
    {
        [Token(Token = "0x60183F8")]
        [Address(RVA = "0x18DDC20", Offset = "0x18DC620", VA = "0x1818DDC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183F8 token=0x60183F8 RVA=0x18DDC20"); }
    }

    [Token(Token = "0x17003CB3")]
    public override int ItemIndex
    {
        [Token(Token = "0x60183F9")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0", Slot = "22")]
        get
        {
            // Reimplemented token=0x060183F9 nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._index;
        }
    }

    [Token(Token = "0x17003CB4")]
    private bool IsAvailable
    {
        [Token(Token = "0x60183FA")]
        [Address(RVA = "0x18DDE00", Offset = "0x18DC800", VA = "0x1818DDE00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183FA token=0x60183FA RVA=0x18DDE00"); }
    }

    [Token(Token = "0x60183FB")]
    [Address(RVA = "0x18DDEB0", Offset = "0x18DC8B0", VA = "0x1818DDEB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183FB token=0x60183FB RVA=0x18DDEB0");
    }

    [Token(Token = "0x60183FC")]
    [Address(RVA = "0x18DDF60", Offset = "0x18DC960", VA = "0x1818DDF60")]
    public void Init(ColorMap colorMap, ECommand command, HashSet<EPhraseTrigger> availablePhrases, GesturesQuickPanel gesturesQuickPanel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183FC token=0x60183FC RVA=0x18DDF60");
    }

    [Token(Token = "0x60183FD")]
    [Address(RVA = "0x18DE1C0", Offset = "0x18DCBC0", VA = "0x1818DE1C0")]
    public void Show(int index, string caption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183FD token=0x60183FD RVA=0x18DE1C0");
    }

    [Token(Token = "0x60183FE")]
    [Address(RVA = "0x18DE250", Offset = "0x18DCC50", VA = "0x1818DE250", Slot = "23")]
    protected override void BindUpdatedHandler(GesturesMenu.UpdatedGestureBind bind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183FE token=0x60183FE RVA=0x18DE250");
    }

    [Token(Token = "0x60183FF")]
    [Address(RVA = "0x18DE330", Offset = "0x18DCD30", VA = "0x1818DE330")]
    private void UpdateVisual(int index, string caption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183FF token=0x60183FF RVA=0x18DE330");
    }

    [Token(Token = "0x6018400")]
    [Address(RVA = "0x18DE580", Offset = "0x18DCF80", VA = "0x1818DE580", Slot = "24")]
    protected override void UnderPointerChanged(bool isUnderPointer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018400 token=0x6018400 RVA=0x18DE580");
    }

    [Token(Token = "0x6018401")]
    [Address(RVA = "0x18DE650", Offset = "0x18DD050", VA = "0x1818DE650")]
    public GesturesBindItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018401 token=0x6018401 RVA=0x18DE650");
    }

    [Token(Token = "0x6018402")]
    [Address(RVA = "0x18DE660", Offset = "0x18DD060", VA = "0x1818DE660")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__28_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018402 token=0x6018402 RVA=0x18DE660");
    }
}
