// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Serializable]
[Token(Token = "0x2001649")]
public class ChartDivisionInfo : IInternalSettings
{
    [Token(Token = "0x200164A")]
    public enum DivisionMessure
    {
        [Token(Token = "0x40085BF")]
        TotalDivisions,

        [Token(Token = "0x40085C0")]
        DataUnits,
    }

    [Token(Token = "0x40085AA")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    [Canvas]
    [NonCanvas]
    [Tooltip("messure used to create divisions")]
    protected DivisionMessure messure;

    [Token(Token = "0x40085AB")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    [Canvas]
    [NonCanvas]
    [Tooltip("data units per division")]
    protected float unitsPerDivision;

    [Token(Token = "0x40085AC")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [Canvas]
    [NonCanvas]
    [Tooltip("total division lines")]
    private int total;

    [Token(Token = "0x40085AD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Canvas]
    [NonCanvas]
    [Tooltip("Material for the line of the division")]
    private Material material;

    [Token(Token = "0x40085AE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Canvas]
    [NonCanvas]
    [Tooltip("Material tiling for the division lines. Use this to strech or tile the material along the line")]
    private MaterialTiling materialTiling;

    [Token(Token = "0x40085AF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Simple]
    [NonCanvas]
    [Tooltip("The length of the far side of the division lines. This is used only by 3d chart when MarkDepth >0")]
    private AutoFloat markBackLength;

    [Token(Token = "0x40085B0")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Simple]
    [Canvas]
    [NonCanvas]
    [Tooltip("The length of the the division lines.")]
    private AutoFloat markLength;

    [Token(Token = "0x40085B1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Simple]
    [NonCanvas]
    private AutoFloat markDepth;

    [Token(Token = "0x40085B2")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Simple]
    [Canvas]
    [NonCanvas]
    [Tooltip("the thickness of the division lines")]
    private float markThickness;

    [Token(Token = "0x40085B3")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Simple]
    [Canvas]
    [NonCanvas]
    [Tooltip("A prefab for the division labels")]
    private Text textPrefab;

    [Token(Token = "0x40085B4")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Simple]
    [Canvas]
    [NonCanvas]
    [Tooltip("prefix for the axis labels")]
    private string textPrefix;

    [Token(Token = "0x40085B5")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Simple]
    [Canvas]
    [NonCanvas]
    [Tooltip("suffix for the axis labels")]
    private string textSuffix;

    [Token(Token = "0x40085B6")]
    [FieldOffset(Offset = "0x68")]
    [Range(0f, 7f)]
    [Simple]
    [Canvas]
    [NonCanvas]
    [SerializeField]
    [Tooltip("the number of fraction digits in text labels")]
    private int fractionDigits;

    [Token(Token = "0x40085B7")]
    [FieldOffset(Offset = "0x6C")]
    [Simple]
    [Canvas]
    [NonCanvas]
    [SerializeField]
    [Tooltip("Label font size")]
    private int fontSize;

    [Token(Token = "0x40085B8")]
    [FieldOffset(Offset = "0x70")]
    [Range(1f, 3f)]
    [Simple]
    [Canvas]
    [NonCanvas]
    [Tooltip("makes the labels sharper if they are blurry")]
    [SerializeField]
    private float fontSharpness;

    [Token(Token = "0x40085B9")]
    [FieldOffset(Offset = "0x74")]
    [Simple]
    [NonCanvas]
    [SerializeField]
    [Tooltip("depth seperation the division lables")]
    private float textDepth;

    [Token(Token = "0x40085BA")]
    [FieldOffset(Offset = "0x78")]
    [Simple]
    [Canvas]
    [NonCanvas]
    [SerializeField]
    [Tooltip("breadth seperation for the division labels")]
    private float textSeperation;

    [Token(Token = "0x40085BB")]
    [FieldOffset(Offset = "0x7C")]
    [Simple]
    [Canvas]
    [NonCanvas]
    [SerializeField]
    [Tooltip("Alignment of the division lables")]
    private ChartDivisionAligment alignment;

    [Token(Token = "0x40085BC")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private EventHandler m_OnDataUpdate;

    [Token(Token = "0x40085BD")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private EventHandler m_OnDataChanged;

    [Token(Token = "0x170014F2")]
    public int Total
    {
        [Token(Token = "0x6008F4E")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06008F4E nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.total;
        }
        [Token(Token = "0x6008F4F")]
        [Address(RVA = "0x8F3160", Offset = "0x8F1B60", VA = "0x1808F3160")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F4F token=0x6008F4F RVA=0x8F3160"); }
    }

    [Token(Token = "0x170014F3")]
    public Material Material
    {
        [Token(Token = "0x6008F50")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06008F50 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.material;
        }
        [Token(Token = "0x6008F51")]
        [Address(RVA = "0x2490650", Offset = "0x248F050", VA = "0x182490650")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F51 token=0x6008F51 RVA=0x2490650"); }
    }

    [Token(Token = "0x170014F4")]
    public MaterialTiling MaterialTiling
    {
        [Token(Token = "0x6008F52")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F52 token=0x6008F52 RVA=0x7246A0"); }
        [Token(Token = "0x6008F53")]
        [Address(RVA = "0x24906C0", Offset = "0x248F0C0", VA = "0x1824906C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F53 token=0x6008F53 RVA=0x24906C0"); }
    }

    [Token(Token = "0x170014F5")]
    public AutoFloat MarkBackLength
    {
        [Token(Token = "0x6008F54")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F54 token=0x6008F54 RVA=0x78C440"); }
        [Token(Token = "0x6008F55")]
        [Address(RVA = "0x24906E0", Offset = "0x248F0E0", VA = "0x1824906E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F55 token=0x6008F55 RVA=0x24906E0"); }
    }

    [Token(Token = "0x170014F6")]
    public AutoFloat MarkLength
    {
        [Token(Token = "0x6008F56")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F56 token=0x6008F56 RVA=0x72C150"); }
        [Token(Token = "0x6008F57")]
        [Address(RVA = "0x2490700", Offset = "0x248F100", VA = "0x182490700")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F57 token=0x6008F57 RVA=0x2490700"); }
    }

    [Token(Token = "0x170014F7")]
    public AutoFloat MarkDepth
    {
        [Token(Token = "0x6008F58")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F58 token=0x6008F58 RVA=0x7397A0"); }
        [Token(Token = "0x6008F59")]
        [Address(RVA = "0x248E060", Offset = "0x248CA60", VA = "0x18248E060")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F59 token=0x6008F59 RVA=0x248E060"); }
    }

    [Token(Token = "0x170014F8")]
    public float MarkThickness
    {
        [Token(Token = "0x6008F5A")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06008F5A nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.markThickness;
        }
        [Token(Token = "0x6008F5B")]
        [Address(RVA = "0x2490720", Offset = "0x248F120", VA = "0x182490720")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F5B token=0x6008F5B RVA=0x2490720"); }
    }

    [Token(Token = "0x170014F9")]
    public Text TextPrefab
    {
        [Token(Token = "0x6008F5C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06008F5C nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textPrefab;
        }
        [Token(Token = "0x6008F5D")]
        [Address(RVA = "0x2490740", Offset = "0x248F140", VA = "0x182490740")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F5D token=0x6008F5D RVA=0x2490740"); }
    }

    [Token(Token = "0x170014FA")]
    public string TextPrefix
    {
        [Token(Token = "0x6008F5E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06008F5E nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textPrefix;
        }
        [Token(Token = "0x6008F5F")]
        [Address(RVA = "0x24907B0", Offset = "0x248F1B0", VA = "0x1824907B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F5F token=0x6008F5F RVA=0x24907B0"); }
    }

    [Token(Token = "0x170014FB")]
    public string TextSuffix
    {
        [Token(Token = "0x6008F60")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06008F60 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textSuffix;
        }
        [Token(Token = "0x6008F61")]
        [Address(RVA = "0x2490820", Offset = "0x248F220", VA = "0x182490820")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F61 token=0x6008F61 RVA=0x2490820"); }
    }

    [Token(Token = "0x170014FC")]
    public int FractionDigits
    {
        [Token(Token = "0x6008F62")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x06008F62 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fractionDigits;
        }
        [Token(Token = "0x6008F63")]
        [Address(RVA = "0x739D20", Offset = "0x738720", VA = "0x180739D20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F63 token=0x6008F63 RVA=0x739D20"); }
    }

    [Token(Token = "0x170014FD")]
    public int FontSize
    {
        [Token(Token = "0x6008F64")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400")]
        get
        {
            // Reimplemented token=0x06008F64 nativeRVA=0xCC4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fontSize;
        }
        [Token(Token = "0x6008F65")]
        [Address(RVA = "0x2490890", Offset = "0x248F290", VA = "0x182490890")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F65 token=0x6008F65 RVA=0x2490890"); }
    }

    [Token(Token = "0x170014FE")]
    public float FontSharpness
    {
        [Token(Token = "0x6008F66")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x06008F66 nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fontSharpness;
        }
        [Token(Token = "0x6008F67")]
        [Address(RVA = "0x24908B0", Offset = "0x248F2B0", VA = "0x1824908B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F67 token=0x6008F67 RVA=0x24908B0"); }
    }

    [Token(Token = "0x170014FF")]
    public float TextDepth
    {
        [Token(Token = "0x6008F68")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x06008F68 nativeRVA=0xBE6AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textDepth;
        }
        [Token(Token = "0x6008F69")]
        [Address(RVA = "0x24908D0", Offset = "0x248F2D0", VA = "0x1824908D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F69 token=0x6008F69 RVA=0x24908D0"); }
    }

    [Token(Token = "0x17001500")]
    public float TextSeperation
    {
        [Token(Token = "0x6008F6A")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get
        {
            // Reimplemented token=0x06008F6A nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textSeperation;
        }
        [Token(Token = "0x6008F6B")]
        [Address(RVA = "0x24908F0", Offset = "0x248F2F0", VA = "0x1824908F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F6B token=0x6008F6B RVA=0x24908F0"); }
    }

    [Token(Token = "0x17001501")]
    public ChartDivisionAligment Alignment
    {
        [Token(Token = "0x6008F6C")]
        [Address(RVA = "0x104A1F0", Offset = "0x1048BF0", VA = "0x18104A1F0")]
        get
        {
            // Reimplemented token=0x06008F6C nativeRVA=0x104A1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.alignment;
        }
        [Token(Token = "0x6008F6D")]
        [Address(RVA = "0x2490910", Offset = "0x248F310", VA = "0x182490910")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F6D token=0x6008F6D RVA=0x2490910"); }
    }

    [Token(Token = "0x1400016C")]
    private event EventHandler OnDataUpdate
    {
        [Token(Token = "0x6008F6E")]
        [Address(RVA = "0x2490930", Offset = "0x248F330", VA = "0x182490930")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F6E token=0x6008F6E RVA=0x2490930"); }
        [Token(Token = "0x6008F6F")]
        [Address(RVA = "0x2490A30", Offset = "0x248F430", VA = "0x182490A30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F6F token=0x6008F6F RVA=0x2490A30"); }
    }

    [Token(Token = "0x1400016D")]
    private event EventHandler OnDataChanged
    {
        [Token(Token = "0x6008F70")]
        [Address(RVA = "0x2490B30", Offset = "0x248F530", VA = "0x182490B30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F70 token=0x6008F70 RVA=0x2490B30"); }
        [Token(Token = "0x6008F71")]
        [Address(RVA = "0x2490C30", Offset = "0x248F630", VA = "0x182490C30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F71 token=0x6008F71 RVA=0x2490C30"); }
    }

    [Token(Token = "0x1400016E")]
    private event EventHandler ChartAndGraph_002EIInternalSettings_002EInternalOnDataUpdate
    {
        [Token(Token = "0x6008F73")]
        [Address(RVA = "0x2490930", Offset = "0x248F330", VA = "0x182490930", Slot = "4")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F73 token=0x6008F73 RVA=0x2490930"); }
        [Token(Token = "0x6008F74")]
        [Address(RVA = "0x2490A30", Offset = "0x248F430", VA = "0x182490A30", Slot = "5")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F74 token=0x6008F74 RVA=0x2490A30"); }
    }

    [Token(Token = "0x1400016F")]
    private event EventHandler ChartAndGraph_002EIInternalSettings_002EInternalOnDataChanged
    {
        [Token(Token = "0x6008F75")]
        [Address(RVA = "0x2490B30", Offset = "0x248F530", VA = "0x182490B30", Slot = "6")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F75 token=0x6008F75 RVA=0x2490B30"); }
        [Token(Token = "0x6008F76")]
        [Address(RVA = "0x2490C30", Offset = "0x248F630", VA = "0x182490C30", Slot = "7")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F76 token=0x6008F76 RVA=0x2490C30"); }
    }

    [Token(Token = "0x6008F4C")]
    [Address(RVA = "0x24904D0", Offset = "0x248EED0", VA = "0x1824904D0")]
    public void ValidateProperites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F4C token=0x6008F4C RVA=0x24904D0");
    }

    [Token(Token = "0x6008F4D")]
    [Address(RVA = "0x120DB40", Offset = "0x120C540", VA = "0x18120DB40", Slot = "8")]
    protected virtual float ValidateTotal(float total)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F4D token=0x6008F4D RVA=0x120DB40");
    }

    [Token(Token = "0x6008F72")]
    [Address(RVA = "0x2490D30", Offset = "0x248F730", VA = "0x182490D30", Slot = "9")]
    protected virtual void RaiseOnChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F72 token=0x6008F72 RVA=0x2490D30");
    }

    [Token(Token = "0x6008F77")]
    [Address(RVA = "0x2490DC0", Offset = "0x248F7C0", VA = "0x182490DC0")]
    public ChartDivisionInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F77 token=0x6008F77 RVA=0x2490DC0");
    }
}
