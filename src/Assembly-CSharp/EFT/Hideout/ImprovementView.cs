// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002552")]
public class ImprovementView : UIElement
{
    [Serializable]
    [Token(Token = "0x2002553")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D231")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D232")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Requirement, bool> _003C_003E9__34_0;

        [Token(Token = "0x600EA43")]
        [Address(RVA = "0xD24050", Offset = "0xD22A50", VA = "0x180D24050")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA43 token=0x600EA43 RVA=0xD24050");
        }

        [Token(Token = "0x600EA44")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA44 token=0x600EA44 RVA=0x6C2000");
        }

        [Token(Token = "0x600EA45")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003CCanImprove_003Eb__34_0(Requirement v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA45 token=0x600EA45 RVA=0xD240F0");
        }
    }

    [Token(Token = "0x2002554")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x400D233")]
        [FieldOffset(Offset = "0x10")]
        public ImprovementView _003C_003E4__this;

        [Token(Token = "0x400D234")]
        [FieldOffset(Offset = "0x18")]
        public AreaData area;

        [Token(Token = "0x600EA46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA46 token=0x600EA46 RVA=0x6C2000");
        }

        [Token(Token = "0x600EA47")]
        [Address(RVA = "0xD24120", Offset = "0xD22B20", VA = "0x180D24120")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA47 token=0x600EA47 RVA=0xD24120");
        }

        [Token(Token = "0x600EA48")]
        [Address(RVA = "0xD24140", Offset = "0xD22B40", VA = "0x180D24140")]
        internal void _003CShow_003Eb__1(Requirement requirement, ItemRequirementPanel itemView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA48 token=0x600EA48 RVA=0xD24140");
        }
    }

    [Token(Token = "0x400D21D")]
    [FieldOffset(Offset = "0x70")]
    [Space]
    [SerializeField]
    private DefaultUIButton _startButton;

    [Token(Token = "0x400D21E")]
    [FieldOffset(Offset = "0x78")]
    [Space]
    [SerializeField]
    private GameObject _percentagePanel;

    [Token(Token = "0x400D21F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _percentageText;

    [Token(Token = "0x400D220")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _expectedTimePanel;

    [Token(Token = "0x400D221")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _expectedTime;

    [Token(Token = "0x400D222")]
    [FieldOffset(Offset = "0x98")]
    [Space]
    [SerializeField]
    private TextMeshProUGUI _status;

    [Token(Token = "0x400D223")]
    [FieldOffset(Offset = "0xA0")]
    [Space]
    [SerializeField]
    private ItemRequirementPanel _requiredItemTemplate;

    [Token(Token = "0x400D224")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _requiredItemsContainer;

    [Token(Token = "0x400D225")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private InventoryController InventoryController__BackingField;

    [Token(Token = "0x400D226")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private ItemUiContext ItemUiContext__BackingField;

    [Token(Token = "0x400D227")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private AreaData Area__BackingField;

    [Token(Token = "0x400D228")]
    protected const string REQUIREMENTS_NOT_FULFILLED = "hideout/Requirements are not fulfilled";

    [Token(Token = "0x400D229")]
    private const int INTERVAL_SECONDS = 1;

    [Token(Token = "0x400D22A")]
    [FieldOffset(Offset = "0xC8")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x400D22B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string _improvementProcessKey;

    [Token(Token = "0x400D22C")]
    [FieldOffset(Offset = "0x8")]
    private static readonly string _improvementCompletedKey;

    [Token(Token = "0x400D22D")]
    [FieldOffset(Offset = "0xD0")]
    private ViewList<Requirement, ItemRequirementPanel> _requirementsViewList;

    [Token(Token = "0x400D22E")]
    [FieldOffset(Offset = "0xD8")]
    private bool _isRequirementsFulfilled;

    [Token(Token = "0x400D22F")]
    [FieldOffset(Offset = "0xD9")]
    private bool _anyItemsReady;

    [Token(Token = "0x400D230")]
    [FieldOffset(Offset = "0xE0")]
    private Improvement _improvement;

    [Token(Token = "0x170021C1")]
    private InventoryController InventoryController
    {
        [Token(Token = "0x600EA2E")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EA2E nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
        [Token(Token = "0x600EA2F")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA2F token=0x600EA2F RVA=0x722BD0"); }
    }

    [Token(Token = "0x170021C2")]
    private ItemUiContext ItemUiContext
    {
        [Token(Token = "0x600EA30")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EA30 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemUiContext__BackingField;
        }
        [Token(Token = "0x600EA31")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA31 token=0x600EA31 RVA=0x722C40"); }
    }

    [Token(Token = "0x170021C3")]
    private AreaData Area
    {
        [Token(Token = "0x600EA32")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EA32 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Area__BackingField;
        }
        [Token(Token = "0x600EA33")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA33 token=0x600EA33 RVA=0x722CB0"); }
    }

    [Token(Token = "0x600EA34")]
    [Address(RVA = "0xD22830", Offset = "0xD21230", VA = "0x180D22830")]
    public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, Improvement improvement, AreaData area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA34 token=0x600EA34 RVA=0xD22830");
    }

    [Token(Token = "0x600EA35")]
    [Address(RVA = "0xD22D10", Offset = "0xD21710", VA = "0x180D22D10")]
    private void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA35 token=0x600EA35 RVA=0xD22D10");
    }

    [Token(Token = "0x600EA36")]
    [Address(RVA = "0xD230C0", Offset = "0xD21AC0", VA = "0x180D230C0")]
    private void ButtonUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA36 token=0x600EA36 RVA=0xD230C0");
    }

    [Token(Token = "0x600EA37")]
    [Address(RVA = "0xD23160", Offset = "0xD21B60", VA = "0x180D23160")]
    private void ExpectedTimeUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA37 token=0x600EA37 RVA=0xD23160");
    }

    [Token(Token = "0x600EA38")]
    [Address(RVA = "0xCEF960", Offset = "0xCEE360", VA = "0x180CEF960")]
    public new void ShowGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA38 token=0x600EA38 RVA=0xCEF960");
    }

    [Token(Token = "0x600EA39")]
    [Address(RVA = "0xD232A0", Offset = "0xD21CA0", VA = "0x180D232A0")]
    private bool CanImprove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA39 token=0x600EA39 RVA=0xD232A0");
    }

    [Token(Token = "0x600EA3A")]
    [Address(RVA = "0xD23420", Offset = "0xD21E20", VA = "0x180D23420")]
    public void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA3A token=0x600EA3A RVA=0xD23420");
    }

    [Token(Token = "0x600EA3B")]
    [Address(RVA = "0xD23840", Offset = "0xD22240", VA = "0x180D23840")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA3B token=0x600EA3B RVA=0xD23840");
    }

    [Token(Token = "0x600EA3C")]
    [Address(RVA = "0xD23940", Offset = "0xD22340", VA = "0x180D23940")]
    private void UpdateImprovementInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA3C token=0x600EA3C RVA=0xD23940");
    }

    [Token(Token = "0x600EA3D")]
    [Address(RVA = "0xD23C30", Offset = "0xD22630", VA = "0x180D23C30")]
    private void HandleButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA3D token=0x600EA3D RVA=0xD23C30");
    }

    [Token(Token = "0x600EA3E")]
    [Address(RVA = "0xD23D70", Offset = "0xD22770", VA = "0x180D23D70")]
    private void WaitingState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA3E token=0x600EA3E RVA=0xD23D70");
    }

    [Token(Token = "0x600EA3F")]
    [Address(RVA = "0xD23E00", Offset = "0xD22800", VA = "0x180D23E00")]
    private void ProducingState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA3F token=0x600EA3F RVA=0xD23E00");
    }

    [Token(Token = "0x600EA40")]
    [Address(RVA = "0xD23E90", Offset = "0xD22890", VA = "0x180D23E90")]
    private void CompleteState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA40 token=0x600EA40 RVA=0xD23E90");
    }

    [Token(Token = "0x600EA41")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ImprovementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA41 token=0x600EA41 RVA=0xBD6320");
    }

    [Token(Token = "0x600EA42")]
    [Address(RVA = "0xD23F20", Offset = "0xD22920", VA = "0x180D23F20")]
    static ImprovementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA42 token=0x600EA42 RVA=0xD23F20");
    }
}
