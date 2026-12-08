// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI.HealthTreatment;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BD9")]
public abstract class HealthTreatmentView : UIElement
{
    [Token(Token = "0x4013542")]
    private const string TREATMENT_NAME_LOC_PREFIX = "UI/HealthTreatmentName_";

    [Token(Token = "0x4013543")]
    private const string TREATMENT_ACTION_LOC_PREFIX = "UI/HealthTreatmentAction_";

    [Token(Token = "0x4013544")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private UpdatableToggle _checkbox;

    [Token(Token = "0x4013545")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _treatmentNameField;

    [Token(Token = "0x4013546")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _treatmentActionNameField;

    [Token(Token = "0x4013547")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _costField;

    [Token(Token = "0x4013548")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _highlight;

    [NonSerialized]
    [Token(Token = "0x4013549")]
    [FieldOffset(Offset = "0x98")]
    public BindableEvent<bool> OnSelect;

    [Token(Token = "0x401354A")]
    [FieldOffset(Offset = "0xA0")]
    private IHealthObserver _treatment;

    [Token(Token = "0x401354B")]
    [FieldOffset(Offset = "0xA8")]
    private bool _active;

    [Token(Token = "0x401354C")]
    [FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private float CostTotal__BackingField;

    [Token(Token = "0x17003A0B")]
    protected bool Active
    {
        [Token(Token = "0x6016C6F")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        get
        {
            // Reimplemented token=0x06016C6F nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._active;
        }
        [Token(Token = "0x6016C70")]
        [Address(RVA = "0x16D1890", Offset = "0x16D0290", VA = "0x1816D1890")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C70 token=0x6016C70 RVA=0x16D1890"); }
    }

    [Token(Token = "0x17003A0C")]
    protected float CostTotal
    {
        [Token(Token = "0x6016C71")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C71 nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CostTotal__BackingField;
        }
        [Token(Token = "0x6016C72")]
        [Address(RVA = "0x72C2F0", Offset = "0x72ACF0", VA = "0x18072C2F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06016C72 nativeRVA=0x72C2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CostTotal__BackingField = value;
        }
    }

    [Token(Token = "0x17003A0D")]
    private string TreatmentName
    {
        [Token(Token = "0x6016C73")]
        [Address(RVA = "0x16D18D0", Offset = "0x16D02D0", VA = "0x1816D18D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C73 token=0x6016C73 RVA=0x16D18D0"); }
    }

    [Token(Token = "0x6016C74")]
    [Address(RVA = "0x16D1930", Offset = "0x16D0330", VA = "0x1816D1930")]
    protected void Show(IHealthObserver treatment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C74 token=0x6016C74 RVA=0x16D1930");
    }

    [Token(Token = "0x6016C75")]
    [Address(RVA = "0x16D1BA0", Offset = "0x16D05A0", VA = "0x1816D1BA0")]
    public void SetSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C75 token=0x6016C75 RVA=0x16D1BA0");
    }

    [Token(Token = "0x6016C76")]
    [Address(RVA = "0x16D1CA0", Offset = "0x16D06A0", VA = "0x1816D1CA0")]
    protected void UpdateCost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C76 token=0x6016C76 RVA=0x16D1CA0");
    }

    [Token(Token = "0x6016C77")]
    [Address(RVA = "0x16D1D50", Offset = "0x16D0750", VA = "0x1816D1D50")]
    protected HealthTreatmentView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C77 token=0x6016C77 RVA=0x16D1D50");
    }
}
