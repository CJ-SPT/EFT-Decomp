// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChartAndGraph.Axis;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
[Token(Token = "0x2001640")]
public abstract class AnyChart : MonoBehaviour, IInternalUse
{
    [Token(Token = "0x400857F")]
    [FieldOffset(Offset = "0x20")]
    private bool mGenerating;

    [Token(Token = "0x4008580")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<int, string> mHorizontalValueToStringMap;

    [Token(Token = "0x4008581")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, string> mVerticalValueToStringMap;

    [Token(Token = "0x4008582")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool keepOrthoSize;

    [Token(Token = "0x4008583")]
    [FieldOffset(Offset = "0x39")]
    [SerializeField]
    private bool vRSpaceText;

    [Token(Token = "0x4008584")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float vRSpaceScale;

    [Token(Token = "0x4008585")]
    [FieldOffset(Offset = "0x40")]
    private HashSet<object> mHovered;

    [Token(Token = "0x4008586")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsUnderCanvas__BackingField;

    [Token(Token = "0x4008587")]
    [FieldOffset(Offset = "0x49")]
    [CompilerGenerated]
    private bool CanvasChanged__BackingField;

    [Token(Token = "0x4008588")]
    [FieldOffset(Offset = "0x50")]
    protected ItemLabels mItemLabels;

    [Token(Token = "0x4008589")]
    [FieldOffset(Offset = "0x58")]
    protected VerticalAxis mVerticalAxis;

    [Token(Token = "0x400858A")]
    [FieldOffset(Offset = "0x60")]
    protected HorizontalAxis mHorizontalAxis;

    [Token(Token = "0x400858B")]
    [FieldOffset(Offset = "0x68")]
    protected CategoryLabels mCategoryLabels;

    [Token(Token = "0x400858C")]
    [FieldOffset(Offset = "0x70")]
    protected GroupLabels mGroupLabels;

    [Token(Token = "0x400858D")]
    [FieldOffset(Offset = "0x78")]
    protected GameObject VerticalMainDevisions;

    [Token(Token = "0x400858E")]
    [FieldOffset(Offset = "0x80")]
    protected GameObject VerticalSubDevisions;

    [Token(Token = "0x400858F")]
    [FieldOffset(Offset = "0x88")]
    protected GameObject HorizontalMainDevisions;

    [Token(Token = "0x4008590")]
    [FieldOffset(Offset = "0x90")]
    protected GameObject HorizontalSubDevisions;

    [Token(Token = "0x4008591")]
    [FieldOffset(Offset = "0x98")]
    private bool mGenerateOnNextUpdate;

    [Token(Token = "0x4008592")]
    [FieldOffset(Offset = "0x99")]
    protected bool hideHierarchy;

    [Token(Token = "0x4008593")]
    [FieldOffset(Offset = "0xA0")]
    private List<IAxisGenerator> mAxis;

    [Token(Token = "0x4008594")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private TextController TextController__BackingField;

    [Token(Token = "0x4008595")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_ChartGenerated;

    [Token(Token = "0x170014CE")]
    public Dictionary<int, string> VerticalValueToStringMap
    {
        [Token(Token = "0x6008EDB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06008EDB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mVerticalValueToStringMap;
        }
    }

    [Token(Token = "0x170014CF")]
    public Dictionary<int, string> HorizontalValueToStringMap
    {
        [Token(Token = "0x6008EDC")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06008EDC nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mHorizontalValueToStringMap;
        }
    }

    [Token(Token = "0x170014D0")]
    protected virtual Camera TextCameraLink
    {
        [Token(Token = "0x6008EDD")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "33")]
        get
        {
            // Reimplemented token=0x06008EDD nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170014D1")]
    protected virtual float TextIdleDistanceLink
    {
        [Token(Token = "0x6008EDE")]
        [Address(RVA = "0x13AAAE0", Offset = "0x13A94E0", VA = "0x1813AAAE0", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EDE token=0x6008EDE RVA=0x13AAAE0"); }
    }

    [Token(Token = "0x170014D2")]
    public bool KeepOrthoSize
    {
        [Token(Token = "0x6008EDF")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x06008EDF nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.keepOrthoSize;
        }
        [Token(Token = "0x6008EE0")]
        [Address(RVA = "0x2489E80", Offset = "0x2488880", VA = "0x182489E80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EE0 token=0x6008EE0 RVA=0x2489E80"); }
    }

    [Token(Token = "0x170014D3")]
    public bool VRSpaceText
    {
        [Token(Token = "0x6008EE1")]
        [Address(RVA = "0x1AAF3F0", Offset = "0x1AADDF0", VA = "0x181AAF3F0")]
        get
        {
            // Reimplemented token=0x06008EE1 nativeRVA=0x1AAF3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.vRSpaceText;
        }
        [Token(Token = "0x6008EE2")]
        [Address(RVA = "0x2489E90", Offset = "0x2488890", VA = "0x182489E90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EE2 token=0x6008EE2 RVA=0x2489E90"); }
    }

    [Token(Token = "0x170014D4")]
    public float VRSpaceScale
    {
        [Token(Token = "0x6008EE3")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06008EE3 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.vRSpaceScale;
        }
        [Token(Token = "0x6008EE4")]
        [Address(RVA = "0x2489EA0", Offset = "0x24888A0", VA = "0x182489EA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EE4 token=0x6008EE4 RVA=0x2489EA0"); }
    }

    [Token(Token = "0x170014D5")]
    protected bool IsUnderCanvas
    {
        [Token(Token = "0x6008EE5")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008EE5 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsUnderCanvas__BackingField;
        }
        [Token(Token = "0x6008EE6")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008EE6 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsUnderCanvas__BackingField = value;
        }
    }

    [Token(Token = "0x170014D6")]
    protected bool CanvasChanged
    {
        [Token(Token = "0x6008EE7")]
        [Address(RVA = "0x181C230", Offset = "0x181AC30", VA = "0x18181C230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008EE7 nativeRVA=0x181C230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanvasChanged__BackingField;
        }
        [Token(Token = "0x6008EE8")]
        [Address(RVA = "0x181C240", Offset = "0x181AC40", VA = "0x18181C240")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008EE8 nativeRVA=0x181C240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanvasChanged__BackingField = value;
        }
    }

    [Token(Token = "0x170014D7")]
    protected abstract float TotalDepthLink
    {
        [Token(Token = "0x6008EEE")]
        get;
    }

    [Token(Token = "0x170014D8")]
    protected abstract float TotalHeightLink
    {
        [Token(Token = "0x6008EEF")]
        get;
    }

    [Token(Token = "0x170014D9")]
    protected abstract float TotalWidthLink
    {
        [Token(Token = "0x6008EF0")]
        get;
    }

    [Token(Token = "0x170014DA")]
    private bool ChartAndGraph_002EIInternalUse_002EHideHierarchy
    {
        [Token(Token = "0x6008EF2")]
        [Address(RVA = "0xDC9720", Offset = "0xDC8120", VA = "0x180DC9720", Slot = "32")]
        get
        {
            // Reimplemented token=0x06008EF2 nativeRVA=0xDC9720.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.hideHierarchy;
        }
    }

    [Token(Token = "0x170014DB")]
    protected bool Invalidating
    {
        [Token(Token = "0x6008EF9")]
        [Address(RVA = "0x72C1C0", Offset = "0x72ABC0", VA = "0x18072C1C0")]
        get
        {
            // Reimplemented token=0x06008EF9 nativeRVA=0x72C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mGenerateOnNextUpdate;
        }
    }

    [Token(Token = "0x170014DC")]
    protected TextController TextController
    {
        [Token(Token = "0x6008EFE")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008EFE nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TextController__BackingField;
        }
        [Token(Token = "0x6008EFF")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EFF token=0x6008EFF RVA=0x722B60"); }
    }

    [Token(Token = "0x170014DD")]
    private ItemLabels ChartAndGraph_002EIInternalUse_002EItemLabels
    {
        [Token(Token = "0x6008F17")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06008F17 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mItemLabels;
        }
        [Token(Token = "0x6008F18")]
        [Address(RVA = "0x248CB40", Offset = "0x248B540", VA = "0x18248CB40", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F18 token=0x6008F18 RVA=0x248CB40"); }
    }

    [Token(Token = "0x170014DE")]
    private VerticalAxis ChartAndGraph_002EIInternalUse_002EVerticalAxis
    {
        [Token(Token = "0x6008F19")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "12")]
        get
        {
            // Reimplemented token=0x06008F19 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mVerticalAxis;
        }
        [Token(Token = "0x6008F1A")]
        [Address(RVA = "0x248CE90", Offset = "0x248B890", VA = "0x18248CE90", Slot = "13")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F1A token=0x6008F1A RVA=0x248CE90"); }
    }

    [Token(Token = "0x170014DF")]
    private HorizontalAxis ChartAndGraph_002EIInternalUse_002EHorizontalAxis
    {
        [Token(Token = "0x6008F1B")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06008F1B nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mHorizontalAxis;
        }
        [Token(Token = "0x6008F1C")]
        [Address(RVA = "0x248D1D0", Offset = "0x248BBD0", VA = "0x18248D1D0", Slot = "11")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F1C token=0x6008F1C RVA=0x248D1D0"); }
    }

    [Token(Token = "0x170014E0")]
    private CategoryLabels ChartAndGraph_002EIInternalUse_002ECategoryLabels
    {
        [Token(Token = "0x6008F1D")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "4")]
        get
        {
            // Reimplemented token=0x06008F1D nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mCategoryLabels;
        }
        [Token(Token = "0x6008F1E")]
        [Address(RVA = "0x248D510", Offset = "0x248BF10", VA = "0x18248D510", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F1E token=0x6008F1E RVA=0x248D510"); }
    }

    [Token(Token = "0x170014E1")]
    private GroupLabels ChartAndGraph_002EIInternalUse_002EGroupLabels
    {
        [Token(Token = "0x6008F1F")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06008F1F nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mGroupLabels;
        }
        [Token(Token = "0x6008F20")]
        [Address(RVA = "0x248D860", Offset = "0x248C260", VA = "0x18248D860", Slot = "9")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F20 token=0x6008F20 RVA=0x248D860"); }
    }

    [Token(Token = "0x170014E2")]
    private TextController ChartAndGraph_002EIInternalUse_002EInternalTextController
    {
        [Token(Token = "0x6008F21")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "16")]
        get
        {
            // Reimplemented token=0x06008F21 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TextController__BackingField;
        }
    }

    [Token(Token = "0x170014E3")]
    private Camera ChartAndGraph_002EIInternalUse_002EInternalTextCamera
    {
        [Token(Token = "0x6008F22")]
        [Address(RVA = "0xD960E0", Offset = "0xD94AE0", VA = "0x180D960E0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F22 token=0x6008F22 RVA=0xD960E0"); }
    }

    [Token(Token = "0x170014E4")]
    private float ChartAndGraph_002EIInternalUse_002EInternalTextIdleDistance
    {
        [Token(Token = "0x6008F23")]
        [Address(RVA = "0x248DBB0", Offset = "0x248C5B0", VA = "0x18248DBB0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F23 token=0x6008F23 RVA=0x248DBB0"); }
    }

    [Token(Token = "0x170014E5")]
    private float ChartAndGraph_002EIInternalUse_002EInternalTotalDepth
    {
        [Token(Token = "0x6008F27")]
        [Address(RVA = "0x880D60", Offset = "0x87F760", VA = "0x180880D60", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F27 token=0x6008F27 RVA=0x880D60"); }
    }

    [Token(Token = "0x170014E6")]
    private float ChartAndGraph_002EIInternalUse_002EInternalTotalWidth
    {
        [Token(Token = "0x6008F28")]
        [Address(RVA = "0x248DC30", Offset = "0x248C630", VA = "0x18248DC30", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F28 token=0x6008F28 RVA=0x248DC30"); }
    }

    [Token(Token = "0x170014E7")]
    private float ChartAndGraph_002EIInternalUse_002EInternalTotalHeight
    {
        [Token(Token = "0x6008F29")]
        [Address(RVA = "0x7C5C60", Offset = "0x7C4660", VA = "0x1807C5C60", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F29 token=0x6008F29 RVA=0x7C5C60"); }
    }

    [Token(Token = "0x170014E8")]
    protected abstract bool SupportsCategoryLabels
    {
        [Token(Token = "0x6008F2A")]
        get;
    }

    [Token(Token = "0x170014E9")]
    protected abstract bool SupportsItemLabels
    {
        [Token(Token = "0x6008F2B")]
        get;
    }

    [Token(Token = "0x170014EA")]
    protected abstract bool SupportsGroupLables
    {
        [Token(Token = "0x6008F2C")]
        get;
    }

    [Token(Token = "0x170014EB")]
    private bool ChartAndGraph_002EIInternalUse_002EInternalSupportsCategoryLables
    {
        [Token(Token = "0x6008F2D")]
        [Address(RVA = "0x248DC50", Offset = "0x248C650", VA = "0x18248DC50", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F2D token=0x6008F2D RVA=0x248DC50"); }
    }

    [Token(Token = "0x170014EC")]
    private bool ChartAndGraph_002EIInternalUse_002EInternalSupportsGroupLabels
    {
        [Token(Token = "0x6008F2E")]
        [Address(RVA = "0x791490", Offset = "0x78FE90", VA = "0x180791490", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F2E token=0x6008F2E RVA=0x791490"); }
    }

    [Token(Token = "0x170014ED")]
    private bool ChartAndGraph_002EIInternalUse_002EInternalSupportsItemLabels
    {
        [Token(Token = "0x6008F2F")]
        [Address(RVA = "0x248DC70", Offset = "0x248C670", VA = "0x18248DC70", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F2F token=0x6008F2F RVA=0x248DC70"); }
    }

    [Token(Token = "0x1400016A")]
    private event Action ChartGenerated
    {
        [Token(Token = "0x6008F0F")]
        [Address(RVA = "0x248C8E0", Offset = "0x248B2E0", VA = "0x18248C8E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F0F token=0x6008F0F RVA=0x248C8E0"); }
        [Token(Token = "0x6008F10")]
        [Address(RVA = "0x248C9E0", Offset = "0x248B3E0", VA = "0x18248C9E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F10 token=0x6008F10 RVA=0x248C9E0"); }
    }

    [Token(Token = "0x1400016B")]
    private event Action ChartAndGraph_002EIInternalUse_002EGenerated
    {
        [Token(Token = "0x6008F11")]
        [Address(RVA = "0x248C8E0", Offset = "0x248B2E0", VA = "0x18248C8E0", Slot = "30")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F11 token=0x6008F11 RVA=0x248C8E0"); }
        [Token(Token = "0x6008F12")]
        [Address(RVA = "0x248C9E0", Offset = "0x248B3E0", VA = "0x18248C9E0", Slot = "31")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F12 token=0x6008F12 RVA=0x248C9E0"); }
    }

    [Token(Token = "0x6008EE9")]
    [Address(RVA = "0x2489EB0", Offset = "0x24888B0", VA = "0x182489EB0")]
    private void AxisChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EE9 token=0x6008EE9 RVA=0x2489EB0");
    }

    [Token(Token = "0x6008EEA")]
    [Address(RVA = "0x7B5F70", Offset = "0x7B4970", VA = "0x1807B5F70", Slot = "35")]
    protected virtual void OnPropertyUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EEA token=0x6008EEA RVA=0x7B5F70");
    }

    [Token(Token = "0x6008EEB")]
    [Address(RVA = "0x2489EC0", Offset = "0x24888C0", VA = "0x182489EC0")]
    private void Labels_OnDataChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EEB token=0x6008EEB RVA=0x2489EC0");
    }

    [Token(Token = "0x6008EEC")]
    [Address(RVA = "0x2489EE0", Offset = "0x24888E0", VA = "0x182489EE0")]
    private void Labels_OnDataUpdate(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EEC token=0x6008EEC RVA=0x2489EE0");
    }

    [Token(Token = "0x6008EED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    protected virtual void OnLabelSettingChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EED token=0x6008EED RVA=0x6C2000");
    }

    [Token(Token = "0x6008EF1")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "40")]
    protected virtual double GetScrollOffset(int axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF1 token=0x6008EF1 RVA=0x7D5FC0");
    }

    [Token(Token = "0x6008EF3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    protected virtual void OnAxisValuesChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF3 token=0x6008EF3 RVA=0x6C2000");
    }

    [Token(Token = "0x6008EF4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    protected virtual void OnLabelSettingsSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF4 token=0x6008EF4 RVA=0x6C2000");
    }

    [Token(Token = "0x6008EF5")]
    [Address(RVA = "0x2489F00", Offset = "0x2488900", VA = "0x182489F00", Slot = "43")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF5 token=0x6008EF5 RVA=0x2489F00");
    }

    [Token(Token = "0x6008EF6")]
    [Address(RVA = "0x2489FD0", Offset = "0x24889D0", VA = "0x182489FD0")]
    private void DoCanvas(bool start)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF6 token=0x6008EF6 RVA=0x2489FD0");
    }

    [Token(Token = "0x6008EF7")]
    [Address(RVA = "0x248A100", Offset = "0x2488B00", VA = "0x18248A100")]
    private void CreateTextController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF7 token=0x6008EF7 RVA=0x248A100");
    }

    [Token(Token = "0x6008EF8")]
    [Address(RVA = "0x248A5A0", Offset = "0x2488FA0", VA = "0x18248A5A0")]
    private void EnsureTextController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EF8 token=0x6008EF8 RVA=0x248A5A0");
    }

    [Token(Token = "0x6008EFA")]
    [Address(RVA = "0x248A680", Offset = "0x2489080", VA = "0x18248A680", Slot = "44")]
    protected virtual void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EFA token=0x6008EFA RVA=0x248A680");
    }

    [Token(Token = "0x6008EFB")]
    [Address(RVA = "0x248A690", Offset = "0x2489090", VA = "0x18248A690", Slot = "45")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EFB token=0x6008EFB RVA=0x248A690");
    }

    [Token(Token = "0x6008EFC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EFC token=0x6008EFC RVA=0x6C2000");
    }

    [Token(Token = "0x6008EFD")]
    [Address(RVA = "0x248A770", Offset = "0x2489170", VA = "0x18248A770", Slot = "47")]
    protected virtual void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EFD token=0x6008EFD RVA=0x248A770");
    }

    [Token(Token = "0x6008F00")]
    protected abstract bool HasValues(AxisBase axis);

    [Token(Token = "0x6008F01")]
    protected abstract double MaxValue(AxisBase axis);

    [Token(Token = "0x6008F02")]
    protected abstract double MinValue(AxisBase axis);

    [Token(Token = "0x6008F03")]
    [Address(RVA = "0x248A860", Offset = "0x2489260", VA = "0x18248A860", Slot = "51")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F03 token=0x6008F03 RVA=0x248A860");
    }

    [Token(Token = "0x6008F04")]
    [Address(RVA = "0x248AB10", Offset = "0x2489510", VA = "0x18248AB10", Slot = "52")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F04 token=0x6008F04 RVA=0x248AB10");
    }

    [Token(Token = "0x6008F05")]
    [Address(RVA = "0x248AD80", Offset = "0x2489780", VA = "0x18248AD80")]
    public void GenerateChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F05 token=0x6008F05 RVA=0x248AD80");
    }

    [Token(Token = "0x6008F06")]
    [Address(RVA = "0x248B010", Offset = "0x2489A10", VA = "0x18248B010", Slot = "53")]
    public virtual void InternalGenerateChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F06 token=0x6008F06 RVA=0x248B010");
    }

    [Token(Token = "0x6008F07")]
    [Address(RVA = "0x248B0F0", Offset = "0x2489AF0", VA = "0x18248B0F0", Slot = "54")]
    protected virtual void ClearChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F07 token=0x6008F07 RVA=0x248B0F0");
    }

    [Token(Token = "0x6008F08")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "55")]
    protected virtual void OnNonHoverted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F08 token=0x6008F08 RVA=0x6C2000");
    }

    [Token(Token = "0x6008F09")]
    [Address(RVA = "0x248B970", Offset = "0x248A370", VA = "0x18248B970", Slot = "56")]
    protected virtual void OnItemLeave(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F09 token=0x6008F09 RVA=0x248B970");
    }

    [Token(Token = "0x6008F0A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "57")]
    protected virtual void OnItemSelected(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F0A token=0x6008F0A RVA=0x6C2000");
    }

    [Token(Token = "0x6008F0B")]
    [Address(RVA = "0x248BA10", Offset = "0x248A410", VA = "0x18248BA10", Slot = "58")]
    protected virtual void OnItemHoverted(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F0B token=0x6008F0B RVA=0x248BA10");
    }

    [Token(Token = "0x6008F0C")]
    [Address(RVA = "0x248BA80", Offset = "0x248A480", VA = "0x18248BA80", Slot = "59")]
    protected internal virtual IAxisGenerator InternalUpdateAxis(
        ref GameObject axisObject,
        AxisBase axisBase,
        ChartOrientation axisOrientation,
        bool isSubDiv,
        bool forceRecreate,
        double scrollOffset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F0C token=0x6008F0C RVA=0x248BA80");
    }

    [Token(Token = "0x6008F0D")]
    [Address(RVA = "0x248C170", Offset = "0x248AB70", VA = "0x18248C170", Slot = "60")]
    protected virtual void ValidateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F0D token=0x6008F0D RVA=0x248C170");
    }

    [Token(Token = "0x6008F0E")]
    [Address(RVA = "0x248C550", Offset = "0x248AF50", VA = "0x18248C550")]
    protected void GenerateAxis(bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F0E token=0x6008F0E RVA=0x248C550");
    }

    [Token(Token = "0x6008F13")]
    [Address(RVA = "0x13ADAC0", Offset = "0x13AC4C0", VA = "0x1813ADAC0", Slot = "20")]
    private void ChartAndGraph_002EIInternalUse_002EInternalItemSelected(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F13 token=0x6008F13 RVA=0x13ADAC0");
    }

    [Token(Token = "0x6008F14")]
    [Address(RVA = "0x248CAE0", Offset = "0x248B4E0", VA = "0x18248CAE0", Slot = "21")]
    private void ChartAndGraph_002EIInternalUse_002EInternalItemLeave(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F14 token=0x6008F14 RVA=0x248CAE0");
    }

    [Token(Token = "0x6008F15")]
    [Address(RVA = "0x248CB00", Offset = "0x248B500", VA = "0x18248CB00", Slot = "22")]
    private void ChartAndGraph_002EIInternalUse_002EInternalItemHovered(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F15 token=0x6008F15 RVA=0x248CB00");
    }

    [Token(Token = "0x6008F16")]
    [Address(RVA = "0x248CB20", Offset = "0x248B520", VA = "0x18248CB20", Slot = "23")]
    private void ChartAndGraph_002EIInternalUse_002ECallOnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F16 token=0x6008F16 RVA=0x248CB20");
    }

    [Token(Token = "0x6008F24")]
    [Address(RVA = "0x248DBD0", Offset = "0x248C5D0", VA = "0x18248DBD0", Slot = "17")]
    private bool ChartAndGraph_002EIInternalUse_002EInternalHasValues(AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F24 token=0x6008F24 RVA=0x248DBD0");
    }

    [Token(Token = "0x6008F25")]
    [Address(RVA = "0x248DBF0", Offset = "0x248C5F0", VA = "0x18248DBF0", Slot = "18")]
    private double ChartAndGraph_002EIInternalUse_002EInternalMaxValue(AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F25 token=0x6008F25 RVA=0x248DBF0");
    }

    [Token(Token = "0x6008F26")]
    [Address(RVA = "0x248DC10", Offset = "0x248C610", VA = "0x18248DC10", Slot = "19")]
    private double ChartAndGraph_002EIInternalUse_002EInternalMinValue(AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F26 token=0x6008F26 RVA=0x248DC10");
    }

    [Token(Token = "0x6008F30")]
    [Address(RVA = "0x248DC90", Offset = "0x248C690", VA = "0x18248DC90")]
    protected AnyChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F30 token=0x6008F30 RVA=0x248DC90");
    }
}
