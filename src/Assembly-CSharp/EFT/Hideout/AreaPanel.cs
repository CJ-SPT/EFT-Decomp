// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout;

[Token(Token = "0x2002640")]
public class AreaPanel : ButtonFeedback
{
    [Token(Token = "0x400D6B2")]
    private const float SET_INFO_DELAY = 0.5f;

    [Token(Token = "0x400D6B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AreaIcon _areaIcon;

    [Token(Token = "0x400D6B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _iconImageContainer;

    [Token(Token = "0x400D6B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _areaName;

    [Token(Token = "0x400D6B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _statusObject;

    [Token(Token = "0x400D6B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _areaStatus;

    [Token(Token = "0x400D6B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _progressTextField;

    [Token(Token = "0x400D6B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private int _currentDot;

    [Token(Token = "0x400D6BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Action<AreaPanel> _onSelected;

    [Token(Token = "0x400D6BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private AreaData Data__BackingField;

    [Token(Token = "0x400D6BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private AreaIcon AreaIconCreated__BackingField;

    [Token(Token = "0x400D6BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private bool _statusTicking;

    [Token(Token = "0x400D6BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
    private float _nextStatusUpdateTime;

    [Token(Token = "0x170022A7")]
    public AreaData Data
    {
        [Token(Token = "0x600EFF0")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EFF0 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Data__BackingField;
        }
        [Token(Token = "0x600EFF1")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFF1 token=0x600EFF1 RVA=0x722ED0"); }
    }

    [Token(Token = "0x170022A8")]
    protected AreaIcon AreaIconCreated
    {
        [Token(Token = "0x600EFF2")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EFF2 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaIconCreated__BackingField;
        }
        [Token(Token = "0x600EFF3")]
        [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFF3 token=0x600EFF3 RVA=0x722F40"); }
    }

    [Token(Token = "0x170022A9")]
    protected AreaIcon AreaIcon
    {
        [Token(Token = "0x600EFF4")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get
        {
            // Reimplemented token=0x0600EFF4 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaIcon;
        }
    }

    [Token(Token = "0x170022AA")]
    protected TextMeshProUGUI AreaName
    {
        [Token(Token = "0x600EFF5")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x0600EFF5 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaName;
        }
    }

    [Token(Token = "0x170022AB")]
    protected RectTransform Container
    {
        [Token(Token = "0x600EFF6")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x0600EFF6 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._iconImageContainer;
        }
    }

    [Token(Token = "0x170022AC")]
    private (string, string, bool) AreaStatusLabel
    {
        [Token(Token = "0x600EFF7")]
        [Address(RVA = "0xD94F90", Offset = "0xD93990", VA = "0x180D94F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFF7 token=0x600EFF7 RVA=0xD94F90"); }
    }

    [Token(Token = "0x600EFF8")]
    [Address(RVA = "0xD95470", Offset = "0xD93E70", VA = "0x180D95470")]
    public void Show(AreaData data, [Optional] Action<AreaPanel> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFF8 token=0x600EFF8 RVA=0xD95470");
    }

    [Token(Token = "0x600EFF9")]
    [Address(RVA = "0xD95680", Offset = "0xD94080", VA = "0x180D95680", Slot = "32")]
    protected virtual void Init(AreaData data, Action<AreaPanel> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFF9 token=0x600EFF9 RVA=0xD95680");
    }

    [Token(Token = "0x600EFFA")]
    [Address(RVA = "0xD95960", Offset = "0xD94360", VA = "0x180D95960", Slot = "33")]
    protected virtual void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFFA token=0x600EFFA RVA=0xD95960");
    }

    [Token(Token = "0x600EFFB")]
    [Address(RVA = "0xD95A10", Offset = "0xD94410", VA = "0x180D95A10", Slot = "34")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFFB token=0x600EFFB RVA=0xD95A10");
    }

    [Token(Token = "0x600EFFC")]
    [Address(RVA = "0xD95A90", Offset = "0xD94490", VA = "0x180D95A90")]
    private void UpdateStatusLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFFC token=0x600EFFC RVA=0xD95A90");
    }

    [Token(Token = "0x600EFFD")]
    [Address(RVA = "0xD95D90", Offset = "0xD94790", VA = "0x180D95D90", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFFD token=0x600EFFD RVA=0xD95D90");
    }

    [Token(Token = "0x600EFFE")]
    [Address(RVA = "0xD95E00", Offset = "0xD94800", VA = "0x180D95E00", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFFE token=0x600EFFE RVA=0xD95E00");
    }

    [Token(Token = "0x600EFFF")]
    [Address(RVA = "0xD95E80", Offset = "0xD94880", VA = "0x180D95E80", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFFF token=0x600EFFF RVA=0xD95E80");
    }

    [Token(Token = "0x600F000")]
    [Address(RVA = "0xD95F10", Offset = "0xD94910", VA = "0x180D95F10", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F000 token=0x600F000 RVA=0xD95F10");
    }

    [Token(Token = "0x600F001")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public AreaPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F001 token=0x600F001 RVA=0xD95F80");
    }

    [Token(Token = "0x600F002")]
    [Address(RVA = "0xD95FB0", Offset = "0xD949B0", VA = "0x180D95FB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__27_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F002 token=0x600F002 RVA=0xD95FB0");
    }

    [Token(Token = "0x600F003")]
    [Address(RVA = "0xD960E0", Offset = "0xD94AE0", VA = "0x180D960E0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__28_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F003 token=0x600F003 RVA=0xD960E0");
    }
}
