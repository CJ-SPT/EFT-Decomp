// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
[Token(Token = "0x200167A")]
public class GraphData : IInternalGraphData
{
    [Serializable]
    [Token(Token = "0x200167B")]
    public class CategoryData
    {
        [Token(Token = "0x40086C7")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x40086C8")]
        [FieldOffset(Offset = "0x18")]
        public bool IsBezierCurve;

        [Token(Token = "0x40086C9")]
        [FieldOffset(Offset = "0x1C")]
        public int SegmentsPerCurve;

        [Token(Token = "0x40086CA")]
        [FieldOffset(Offset = "0x20")]
        public List<DoubleVector3> mTmpCurveData;

        [Token(Token = "0x40086CB")]
        [FieldOffset(Offset = "0x28")]
        public List<DoubleVector3> Data;

        [Token(Token = "0x40086CC")]
        [FieldOffset(Offset = "0x30")]
        public bool Regenerate;

        [Token(Token = "0x40086CD")]
        [FieldOffset(Offset = "0x38")]
        public double? MaxX;

        [Token(Token = "0x40086CE")]
        [FieldOffset(Offset = "0x48")]
        public double? MaxY;

        [Token(Token = "0x40086CF")]
        [FieldOffset(Offset = "0x58")]
        public double? MinX;

        [Token(Token = "0x40086D0")]
        [FieldOffset(Offset = "0x68")]
        public double? MinY;

        [Token(Token = "0x40086D1")]
        [FieldOffset(Offset = "0x78")]
        public double? MaxRadius;

        [Token(Token = "0x40086D2")]
        [FieldOffset(Offset = "0x88")]
        public ChartItemEffect LineHoverPrefab;

        [Token(Token = "0x40086D3")]
        [FieldOffset(Offset = "0x90")]
        public ChartItemEffect PointHoverPrefab;

        [Token(Token = "0x40086D4")]
        [FieldOffset(Offset = "0x98")]
        public Material LineMaterial;

        [Token(Token = "0x40086D5")]
        [FieldOffset(Offset = "0xA0")]
        public MaterialTiling LineTiling;

        [Token(Token = "0x40086D6")]
        [FieldOffset(Offset = "0xA8")]
        public double LineThickness;

        [Token(Token = "0x40086D7")]
        [FieldOffset(Offset = "0xB0")]
        public Material FillMaterial;

        [Token(Token = "0x40086D8")]
        [FieldOffset(Offset = "0xB8")]
        public bool StetchFill;

        [Token(Token = "0x40086D9")]
        [FieldOffset(Offset = "0xC0")]
        public Material PointMaterial;

        [Token(Token = "0x40086DA")]
        [FieldOffset(Offset = "0xC8")]
        public double PointSize;

        [Token(Token = "0x40086DB")]
        [FieldOffset(Offset = "0xD0")]
        public PathGenerator LinePrefab;

        [Token(Token = "0x40086DC")]
        [FieldOffset(Offset = "0xD8")]
        public FillPathGenerator FillPrefab;

        [Token(Token = "0x40086DD")]
        [FieldOffset(Offset = "0xE0")]
        public GameObject DotPrefab;

        [Token(Token = "0x40086DE")]
        [FieldOffset(Offset = "0xE8")]
        public double Depth;

        [Token(Token = "0x60091B6")]
        [Address(RVA = "0x24BA9F0", Offset = "0x24B93F0", VA = "0x1824BA9F0")]
        public List<DoubleVector3> getPoints()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B6 token=0x60091B6 RVA=0x24BA9F0");
        }

        [Token(Token = "0x60091B7")]
        [Address(RVA = "0x24BAD80", Offset = "0x24B9780", VA = "0x1824BAD80")]
        public void AddInnerCurve(DoubleVector3 p1, DoubleVector3 c1, DoubleVector3 c2, DoubleVector3 p2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B7 token=0x60091B7 RVA=0x24BAD80");
        }

        [Token(Token = "0x60091B8")]
        [Address(RVA = "0x24BB020", Offset = "0x24B9A20", VA = "0x1824BB020")]
        public CategoryData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B8 token=0x60091B8 RVA=0x24BB020");
        }
    }

    [Token(Token = "0x200167C")]
    public class VectorComparer : IComparer<DoubleVector3>
    {
        [Token(Token = "0x60091B9")]
        [Address(RVA = "0x24BB190", Offset = "0x24B9B90", VA = "0x1824BB190", Slot = "4")]
        public int Compare(DoubleVector3 x, DoubleVector3 y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B9 token=0x60091B9 RVA=0x24BB190");
        }

        [Token(Token = "0x60091BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public VectorComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091BA token=0x60091BA RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200167D")]
    public class SerializedCategory
    {
        [Token(Token = "0x40086DF")]
        [FieldOffset(Offset = "0x10")]
        [NonCanvas]
        public double Depth;

        [Token(Token = "0x40086E0")]
        [FieldOffset(Offset = "0x18")]
        [NonCanvas]
        public PathGenerator LinePrefab;

        [Token(Token = "0x40086E1")]
        [FieldOffset(Offset = "0x20")]
        [NonCanvas]
        public FillPathGenerator FillPrefab;

        [Token(Token = "0x40086E2")]
        [FieldOffset(Offset = "0x28")]
        [NonCanvas]
        public GameObject DotPrefab;

        [Token(Token = "0x40086E3")]
        [FieldOffset(Offset = "0x30")]
        [HideInInspector]
        public DoubleVector3[] data;

        [Token(Token = "0x40086E4")]
        [FieldOffset(Offset = "0x38")]
        [HideInInspector]
        public double? MaxX;

        [Token(Token = "0x40086E5")]
        [FieldOffset(Offset = "0x48")]
        [HideInInspector]
        public double? MaxY;

        [Token(Token = "0x40086E6")]
        [FieldOffset(Offset = "0x58")]
        [HideInInspector]
        public double? MinX;

        [Token(Token = "0x40086E7")]
        [FieldOffset(Offset = "0x68")]
        [HideInInspector]
        public double? MinY;

        [Token(Token = "0x40086E8")]
        [FieldOffset(Offset = "0x78")]
        [HideInInspector]
        public double? MaxRadius;

        [Token(Token = "0x40086E9")]
        [FieldOffset(Offset = "0x88")]
        public string Name;

        [Token(Token = "0x40086EA")]
        [FieldOffset(Offset = "0x90")]
        public bool IsBezierCurve;

        [Token(Token = "0x40086EB")]
        [FieldOffset(Offset = "0x94")]
        public int SegmentsPerCurve;

        [Token(Token = "0x40086EC")]
        [FieldOffset(Offset = "0x98")]
        public ChartItemEffect LineHoverPrefab;

        [Token(Token = "0x40086ED")]
        [FieldOffset(Offset = "0xA0")]
        public ChartItemEffect PointHoverPrefab;

        [Token(Token = "0x40086EE")]
        [FieldOffset(Offset = "0xA8")]
        public Material Material;

        [Token(Token = "0x40086EF")]
        [FieldOffset(Offset = "0xB0")]
        public MaterialTiling LineTiling;

        [Token(Token = "0x40086F0")]
        [FieldOffset(Offset = "0xB8")]
        public Material InnerFill;

        [Token(Token = "0x40086F1")]
        [FieldOffset(Offset = "0xC0")]
        public double LineThickness;

        [Token(Token = "0x40086F2")]
        [FieldOffset(Offset = "0xC8")]
        public bool StetchFill;

        [Token(Token = "0x40086F3")]
        [FieldOffset(Offset = "0xD0")]
        public Material PointMaterial;

        [Token(Token = "0x40086F4")]
        [FieldOffset(Offset = "0xD8")]
        public double PointSize;

        [Token(Token = "0x60091BB")]
        [Address(RVA = "0x24BB1C0", Offset = "0x24B9BC0", VA = "0x1824BB1C0")]
        public SerializedCategory()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091BB token=0x60091BB RVA=0x24BB1C0");
        }
    }

    [Token(Token = "0x200167E")]
    private class Slider
    {
        [Token(Token = "0x40086F5")]
        [FieldOffset(Offset = "0x10")]
        public string category;

        [Token(Token = "0x40086F6")]
        [FieldOffset(Offset = "0x18")]
        public int from;

        [Token(Token = "0x40086F7")]
        [FieldOffset(Offset = "0x20")]
        public DoubleVector3 To;

        [Token(Token = "0x40086F8")]
        [FieldOffset(Offset = "0x38")]
        public DoubleVector3 current;

        [Token(Token = "0x40086F9")]
        [FieldOffset(Offset = "0x50")]
        public int index;

        [Token(Token = "0x40086FA")]
        [FieldOffset(Offset = "0x58")]
        public double startTime;

        [Token(Token = "0x40086FB")]
        [FieldOffset(Offset = "0x60")]
        public double totalTime;

        [Token(Token = "0x60091BC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Slider()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091BC token=0x60091BC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200167F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass72_0
    {
        [Token(Token = "0x40086FC")]
        [FieldOffset(Offset = "0x10")]
        public string category;

        [Token(Token = "0x60091BD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass72_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091BD token=0x60091BD RVA=0x6C2000");
        }

        [Token(Token = "0x60091BE")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CRemoveCategory_003Eb__0(Slider x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091BE token=0x60091BE RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2001680")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass77_0
    {
        [Token(Token = "0x40086FD")]
        [FieldOffset(Offset = "0x10")]
        public string category;

        [Token(Token = "0x60091BF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass77_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091BF token=0x60091BF RVA=0x6C2000");
        }

        [Token(Token = "0x60091C0")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CClearCategory_003Eb__0(Slider x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091C0 token=0x60091C0 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x40086B6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EventHandler m_DataChanged;

    [Token(Token = "0x40086B7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EventHandler m_RealtimeDataChanged;

    [Token(Token = "0x40086B8")]
    [FieldOffset(Offset = "0x20")]
    private bool _suspendEvents;

    [Token(Token = "0x40086B9")]
    [FieldOffset(Offset = "0x21")]
    private bool _sliderUpdated;

    [Token(Token = "0x40086BA")]
    [FieldOffset(Offset = "0x28")]
    private List<DoubleVector3> mTmpDriv;

    [Token(Token = "0x40086BB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private double automaticVerticalViewGap;

    [Token(Token = "0x40086BC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool automaticVerticallView;

    [Token(Token = "0x40086BD")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private double automaticcHorizontaViewGap;

    [Token(Token = "0x40086BE")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private bool automaticHorizontalView;

    [Token(Token = "0x40086BF")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private double horizontalViewSize;

    [Token(Token = "0x40086C0")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private double horizontalViewOrigin;

    [Token(Token = "0x40086C1")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private double verticalViewSize;

    [Token(Token = "0x40086C2")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private double verticalViewOrigin;

    [Token(Token = "0x40086C3")]
    [FieldOffset(Offset = "0x70")]
    private List<Slider> _sliders;

    [Token(Token = "0x40086C4")]
    [FieldOffset(Offset = "0x78")]
    private VectorComparer _comparer;

    [Token(Token = "0x40086C5")]
    [FieldOffset(Offset = "0x80")]
    private Dictionary<string, CategoryData> _categoryData;

    [Token(Token = "0x40086C6")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SerializedCategory[] mSerializedData;

    [Token(Token = "0x1700155E")]
    public double AutomaticVerticallViewGap
    {
        [Token(Token = "0x600916F")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800")]
        get
        {
            // Reimplemented token=0x0600916F nativeRVA=0x829800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.automaticVerticalViewGap;
        }
        [Token(Token = "0x6009170")]
        [Address(RVA = "0x24B4310", Offset = "0x24B2D10", VA = "0x1824B4310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009170 token=0x6009170 RVA=0x24B4310"); }
    }

    [Token(Token = "0x1700155F")]
    public bool AutomaticVerticallView
    {
        [Token(Token = "0x6009171")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x06009171 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.automaticVerticallView;
        }
        [Token(Token = "0x6009172")]
        [Address(RVA = "0x24B4360", Offset = "0x24B2D60", VA = "0x1824B4360")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009172 token=0x6009172 RVA=0x24B4360"); }
    }

    [Token(Token = "0x17001560")]
    public double AutomaticcHorizontaViewGap
    {
        [Token(Token = "0x6009173")]
        [Address(RVA = "0xCE5AA0", Offset = "0xCE44A0", VA = "0x180CE5AA0")]
        get
        {
            // Reimplemented token=0x06009173 nativeRVA=0xCE5AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.automaticcHorizontaViewGap;
        }
        [Token(Token = "0x6009174")]
        [Address(RVA = "0x24B43B0", Offset = "0x24B2DB0", VA = "0x1824B43B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009174 token=0x6009174 RVA=0x24B43B0"); }
    }

    [Token(Token = "0x17001561")]
    public bool AutomaticHorizontalView
    {
        [Token(Token = "0x6009175")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x06009175 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.automaticHorizontalView;
        }
        [Token(Token = "0x6009176")]
        [Address(RVA = "0x24B4400", Offset = "0x24B2E00", VA = "0x1824B4400")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009176 token=0x6009176 RVA=0x24B4400"); }
    }

    [Token(Token = "0x17001562")]
    public double HorizontalViewSize
    {
        [Token(Token = "0x6009179")]
        [Address(RVA = "0x1064C80", Offset = "0x1063680", VA = "0x181064C80")]
        get
        {
            // Reimplemented token=0x06009179 nativeRVA=0x1064C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.horizontalViewSize;
        }
        [Token(Token = "0x600917A")]
        [Address(RVA = "0x24B4550", Offset = "0x24B2F50", VA = "0x1824B4550")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600917A token=0x600917A RVA=0x24B4550"); }
    }

    [Token(Token = "0x17001563")]
    public double HorizontalViewOrigin
    {
        [Token(Token = "0x600917B")]
        [Address(RVA = "0xA85A40", Offset = "0xA84440", VA = "0x180A85A40")]
        get
        {
            // Reimplemented token=0x0600917B nativeRVA=0xA85A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.horizontalViewOrigin;
        }
        [Token(Token = "0x600917C")]
        [Address(RVA = "0x24B4560", Offset = "0x24B2F60", VA = "0x1824B4560")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600917C token=0x600917C RVA=0x24B4560"); }
    }

    [Token(Token = "0x17001564")]
    public double VerticalViewSize
    {
        [Token(Token = "0x600917D")]
        [Address(RVA = "0x8F0E50", Offset = "0x8EF850", VA = "0x1808F0E50")]
        get
        {
            // Reimplemented token=0x0600917D nativeRVA=0x8F0E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.verticalViewSize;
        }
        [Token(Token = "0x600917E")]
        [Address(RVA = "0x24B4570", Offset = "0x24B2F70", VA = "0x1824B4570")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600917E token=0x600917E RVA=0x24B4570"); }
    }

    [Token(Token = "0x17001565")]
    public double VerticalViewOrigin
    {
        [Token(Token = "0x600917F")]
        [Address(RVA = "0xA53FB0", Offset = "0xA529B0", VA = "0x180A53FB0")]
        get
        {
            // Reimplemented token=0x0600917F nativeRVA=0xA53FB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.verticalViewOrigin;
        }
        [Token(Token = "0x6009180")]
        [Address(RVA = "0x24B4580", Offset = "0x24B2F80", VA = "0x1824B4580")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009180 token=0x6009180 RVA=0x24B4580"); }
    }

    [Token(Token = "0x17001566")]
    private int ChartAndGraph_002EIInternalGraphData_002ETotalCategories
    {
        [Token(Token = "0x60091B2")]
        [Address(RVA = "0x24BA2A0", Offset = "0x24B8CA0", VA = "0x1824BA2A0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B2 token=0x60091B2 RVA=0x24BA2A0"); }
    }

    [Token(Token = "0x17001567")]
    private IEnumerable<CategoryData> ChartAndGraph_002EIInternalGraphData_002ECategories
    {
        [Token(Token = "0x60091B3")]
        [Address(RVA = "0x24BA2F0", Offset = "0x24B8CF0", VA = "0x1824BA2F0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B3 token=0x60091B3 RVA=0x24BA2F0"); }
    }

    [Token(Token = "0x14000177")]
    private event EventHandler DataChanged
    {
        [Token(Token = "0x600916B")]
        [Address(RVA = "0x24B3F50", Offset = "0x24B2950", VA = "0x1824B3F50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600916B token=0x600916B RVA=0x24B3F50"); }
        [Token(Token = "0x600916C")]
        [Address(RVA = "0x24B4040", Offset = "0x24B2A40", VA = "0x1824B4040")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600916C token=0x600916C RVA=0x24B4040"); }
    }

    [Token(Token = "0x14000178")]
    private event EventHandler RealtimeDataChanged
    {
        [Token(Token = "0x600916D")]
        [Address(RVA = "0x24B4130", Offset = "0x24B2B30", VA = "0x1824B4130")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600916D token=0x600916D RVA=0x24B4130"); }
        [Token(Token = "0x600916E")]
        [Address(RVA = "0x24B4220", Offset = "0x24B2C20", VA = "0x1824B4220")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600916E token=0x600916E RVA=0x24B4220"); }
    }

    [Token(Token = "0x14000179")]
    private event EventHandler ChartAndGraph_002EIInternalGraphData_002EInternalRealTimeDataChanged
    {
        [Token(Token = "0x6009189")]
        [Address(RVA = "0x24B4130", Offset = "0x24B2B30", VA = "0x1824B4130", Slot = "11")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009189 token=0x6009189 RVA=0x24B4130"); }
        [Token(Token = "0x600918A")]
        [Address(RVA = "0x24B4220", Offset = "0x24B2C20", VA = "0x1824B4220", Slot = "12")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600918A token=0x600918A RVA=0x24B4220"); }
    }

    [Token(Token = "0x1400017A")]
    private event EventHandler ChartAndGraph_002EIInternalGraphData_002EInternalDataChanged
    {
        [Token(Token = "0x600918B")]
        [Address(RVA = "0x24B3F50", Offset = "0x24B2950", VA = "0x1824B3F50", Slot = "9")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600918B token=0x600918B RVA=0x24B3F50"); }
        [Token(Token = "0x600918C")]
        [Address(RVA = "0x24B4040", Offset = "0x24B2A40", VA = "0x1824B4040", Slot = "10")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600918C token=0x600918C RVA=0x24B4040"); }
    }

    [Token(Token = "0x6009177")]
    [Address(RVA = "0x24B4440", Offset = "0x24B2E40", VA = "0x1824B4440")]
    public void RestoreDataValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009177 token=0x6009177 RVA=0x24B4440");
    }

    [Token(Token = "0x6009178")]
    [Address(RVA = "0x24B4480", Offset = "0x24B2E80", VA = "0x1824B4480")]
    private void RestoreDataValues(int axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009178 token=0x6009178 RVA=0x24B4480");
    }

    [Token(Token = "0x6009181")]
    [Address(RVA = "0x24B4590", Offset = "0x24B2F90", VA = "0x1824B4590")]
    private static void ModifyMinMax(CategoryData data, DoubleVector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009181 token=0x6009181 RVA=0x24B4590");
    }

    [Token(Token = "0x6009182")]
    [Address(RVA = "0x24B4710", Offset = "0x24B3110", VA = "0x1824B4710", Slot = "8")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009182 token=0x6009182 RVA=0x24B4710");
    }

    [Token(Token = "0x6009183")]
    [Address(RVA = "0x24B47D0", Offset = "0x24B31D0", VA = "0x1824B47D0")]
    private void RaiseRealtimeDataChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009183 token=0x6009183 RVA=0x24B47D0");
    }

    [Token(Token = "0x6009184")]
    [Address(RVA = "0x24B4860", Offset = "0x24B3260", VA = "0x1824B4860")]
    private void RaiseDataChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009184 token=0x6009184 RVA=0x24B4860");
    }

    [Token(Token = "0x6009185")]
    [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80")]
    public void StartBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009185 token=0x6009185 RVA=0xA1EC80");
    }

    [Token(Token = "0x6009186")]
    [Address(RVA = "0x24B48F0", Offset = "0x24B32F0", VA = "0x1824B48F0")]
    public void EndBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009186 token=0x6009186 RVA=0x24B48F0");
    }

    [Token(Token = "0x6009187")]
    [Address(RVA = "0x24B4980", Offset = "0x24B3380", VA = "0x1824B4980")]
    public void ClearAndMakeBezierCurve(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009187 token=0x6009187 RVA=0x24B4980");
    }

    [Token(Token = "0x6009188")]
    [Address(RVA = "0x24B4A90", Offset = "0x24B3490", VA = "0x1824B4A90")]
    public void ClearAndMakeLinear(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009188 token=0x6009188 RVA=0x24B4A90");
    }

    [Token(Token = "0x600918D")]
    [Address(RVA = "0x24B4BA0", Offset = "0x24B35A0", VA = "0x1824B4BA0")]
    public void RenameCategory(string prevName, string newName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600918D token=0x600918D RVA=0x24B4BA0");
    }

    [Token(Token = "0x600918E")]
    [Address(RVA = "0x24B4DE0", Offset = "0x24B37E0", VA = "0x1824B4DE0")]
    public void AddCategory(
        string category,
        Material lineMaterial,
        double lineThickness,
        MaterialTiling lineTiling,
        Material innerFill,
        bool strechFill,
        Material pointMaterial,
        double pointSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600918E token=0x600918E RVA=0x24B4DE0");
    }

    [Token(Token = "0x600918F")]
    [Address(RVA = "0x24B51D0", Offset = "0x24B3BD0", VA = "0x1824B51D0")]
    public void Set2DCategoryPrefabs(string category, ChartItemEffect lineHover, ChartItemEffect pointHover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600918F token=0x600918F RVA=0x24B51D0");
    }

    [Token(Token = "0x6009190")]
    [Address(RVA = "0x24B53A0", Offset = "0x24B3DA0", VA = "0x1824B53A0")]
    public void AddCategory3DGraph(
        string category,
        PathGenerator linePrefab,
        Material lineMaterial,
        double lineThickness,
        MaterialTiling lineTiling,
        FillPathGenerator fillPrefab,
        Material innerFill,
        bool strechFill,
        GameObject pointPrefab,
        Material pointMaterial,
        double pointSize,
        double depth,
        bool isCurve,
        int segmentsPerCurve
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009190 token=0x6009190 RVA=0x24B53A0");
    }

    [Token(Token = "0x6009191")]
    [Address(RVA = "0x24B5850", Offset = "0x24B4250", VA = "0x1824B5850")]
    public void SetCategoryLine(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009191 token=0x6009191 RVA=0x24B5850");
    }

    [Token(Token = "0x6009192")]
    [Address(RVA = "0x24B59E0", Offset = "0x24B43E0", VA = "0x1824B59E0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009192 token=0x6009192 RVA=0x24B59E0");
    }

    [Token(Token = "0x6009193")]
    [Address(RVA = "0x24B5A70", Offset = "0x24B4470", VA = "0x1824B5A70")]
    public bool HasCategory(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009193 token=0x6009193 RVA=0x24B5A70");
    }

    [Token(Token = "0x6009194")]
    [Address(RVA = "0x24B5AF0", Offset = "0x24B44F0", VA = "0x1824B5AF0")]
    public bool RemoveCategory(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009194 token=0x6009194 RVA=0x24B5AF0");
    }

    [Token(Token = "0x6009195")]
    [Address(RVA = "0x24B5C50", Offset = "0x24B4650", VA = "0x1824B5C50")]
    public void SetCategoryPoint(string category, Material pointMaterial, double pointSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009195 token=0x6009195 RVA=0x24B5C50");
    }

    [Token(Token = "0x6009196")]
    [Address(RVA = "0x24B5DD0", Offset = "0x24B47D0", VA = "0x1824B5DD0")]
    public void Set3DCategoryPrefabs(string category, PathGenerator linePrefab, FillPathGenerator fillPrefab, GameObject dotPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009196 token=0x6009196 RVA=0x24B5DD0");
    }

    [Token(Token = "0x6009197")]
    [Address(RVA = "0x24B6010", Offset = "0x24B4A10", VA = "0x1824B6010")]
    public void Set3DCategoryDepth(string category, double depth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009197 token=0x6009197 RVA=0x24B6010");
    }

    [Token(Token = "0x6009198")]
    [Address(RVA = "0x24B6140", Offset = "0x24B4B40", VA = "0x1824B6140")]
    public void SetCategoryFill(string category, Material fillMaterial, bool strechFill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009198 token=0x6009198 RVA=0x24B6140");
    }

    [Token(Token = "0x6009199")]
    [Address(RVA = "0x24B62D0", Offset = "0x24B4CD0", VA = "0x1824B62D0")]
    public void ClearCategory(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009199 token=0x6009199 RVA=0x24B62D0");
    }

    [Token(Token = "0x600919A")]
    [Address(RVA = "0x24B6620", Offset = "0x24B5020", VA = "0x1824B6620")]
    public void AddPointToCategory(string category, DateTime x, DateTime y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600919A token=0x600919A RVA=0x24B6620");
    }

    [Token(Token = "0x600919B")]
    [Address(RVA = "0x24B66D0", Offset = "0x24B50D0", VA = "0x1824B66D0")]
    public DoubleVector3 GetPoint(string category, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600919B token=0x600919B RVA=0x24B66D0");
    }

    [Token(Token = "0x600919C")]
    [Address(RVA = "0x24B6850", Offset = "0x24B5250", VA = "0x1824B6850")]
    public void AddPointToCategory(string category, DateTime x, double y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600919C token=0x600919C RVA=0x24B6850");
    }

    [Token(Token = "0x600919D")]
    [Address(RVA = "0x24B68E0", Offset = "0x24B52E0", VA = "0x1824B68E0")]
    public void AddPointToCategory(string category, double x, DateTime y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600919D token=0x600919D RVA=0x24B68E0");
    }

    [Token(Token = "0x600919E")]
    [Address(RVA = "0x24B6970", Offset = "0x24B5370", VA = "0x1824B6970")]
    public void AddPointToCategoryRealtime(string category, DateTime x, DateTime y, double slideTime = 0.0, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600919E token=0x600919E RVA=0x24B6970");
    }

    [Token(Token = "0x600919F")]
    [Address(RVA = "0x24B6A20", Offset = "0x24B5420", VA = "0x1824B6A20")]
    public void AddPointToCategoryRealtime(string category, DateTime x, double y, double slideTime = 0.0, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600919F token=0x600919F RVA=0x24B6A20");
    }

    [Token(Token = "0x60091A0")]
    [Address(RVA = "0x24B6AC0", Offset = "0x24B54C0", VA = "0x1824B6AC0")]
    public void AddPointToCategoryRealtime(string category, double x, DateTime y, double slideTime = 0.0, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A0 token=0x60091A0 RVA=0x24B6AC0");
    }

    [Token(Token = "0x60091A1")]
    [Address(RVA = "0x24B6B60", Offset = "0x24B5560", VA = "0x1824B6B60")]
    public void AddPointToCategoryRealtime(string category, double x, double y, double slideTime = 0.0, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A1 token=0x60091A1 RVA=0x24B6B60");
    }

    [Token(Token = "0x60091A2")]
    [Address(RVA = "0x24B6FB0", Offset = "0x24B59B0", VA = "0x1824B6FB0")]
    public void SetCurveInitialPoint(string category, DateTime x, double y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A2 token=0x60091A2 RVA=0x24B6FB0");
    }

    [Token(Token = "0x60091A3")]
    [Address(RVA = "0x24B7040", Offset = "0x24B5A40", VA = "0x1824B7040")]
    public void SetCurveInitialPoint(string category, DateTime x, DateTime y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A3 token=0x60091A3 RVA=0x24B7040");
    }

    [Token(Token = "0x60091A4")]
    [Address(RVA = "0x24B70F0", Offset = "0x24B5AF0", VA = "0x1824B70F0")]
    public void SetCurveInitialPoint(string category, double x, DateTime y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A4 token=0x60091A4 RVA=0x24B70F0");
    }

    [Token(Token = "0x60091A5")]
    [Address(RVA = "0x24B7180", Offset = "0x24B5B80", VA = "0x1824B7180")]
    public void SetCurveInitialPoint(string category, double x, double y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A5 token=0x60091A5 RVA=0x24B7180");
    }

    [Token(Token = "0x60091A6")]
    [Address(RVA = "0x24B74A0", Offset = "0x24B5EA0", VA = "0x1824B74A0")]
    private double min3(double a, double b, double c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A6 token=0x60091A6 RVA=0x24B74A0");
    }

    [Token(Token = "0x60091A7")]
    [Address(RVA = "0x24B7550", Offset = "0x24B5F50", VA = "0x1824B7550")]
    private double max3(double a, double b, double c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A7 token=0x60091A7 RVA=0x24B7550");
    }

    [Token(Token = "0x60091A8")]
    [Address(RVA = "0x24B7600", Offset = "0x24B6000", VA = "0x1824B7600")]
    private DoubleVector2 max3(DoubleVector2 a, DoubleVector2 b, DoubleVector2 c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A8 token=0x60091A8 RVA=0x24B7600");
    }

    [Token(Token = "0x60091A9")]
    [Address(RVA = "0x24B76A0", Offset = "0x24B60A0", VA = "0x1824B76A0")]
    private DoubleVector2 min3(DoubleVector2 a, DoubleVector2 b, DoubleVector2 c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091A9 token=0x60091A9 RVA=0x24B76A0");
    }

    [Token(Token = "0x60091AA")]
    [Address(RVA = "0x24B7740", Offset = "0x24B6140", VA = "0x1824B7740")]
    public void MakeCurveCategorySmooth(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091AA token=0x60091AA RVA=0x24B7740");
    }

    [Token(Token = "0x60091AB")]
    [Address(RVA = "0x24B7D10", Offset = "0x24B6710", VA = "0x1824B7D10")]
    public void AddLinearCurveToCategory(string category, DoubleVector2 toPoint, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091AB token=0x60091AB RVA=0x24B7D10");
    }

    [Token(Token = "0x60091AC")]
    [Address(RVA = "0x24B8070", Offset = "0x24B6A70", VA = "0x1824B8070")]
    public void AddCurveToCategory(
        string category,
        DoubleVector2 controlPointA,
        DoubleVector2 controlPointB,
        DoubleVector2 toPoint,
        double pointSize = -1.0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091AC token=0x60091AC RVA=0x24B8070");
    }

    [Token(Token = "0x60091AD")]
    [Address(RVA = "0x24B85B0", Offset = "0x24B6FB0", VA = "0x1824B85B0")]
    public void AddPointToCategory(string category, double x, double y, double pointSize = -1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091AD token=0x60091AD RVA=0x24B85B0");
    }

    [Token(Token = "0x60091AE")]
    [Address(RVA = "0x24B89A0", Offset = "0x24B73A0", VA = "0x1824B89A0", Slot = "5")]
    private double ChartAndGraph_002EIInternalGraphData_002EGetMaxValue(int axis, bool dataValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091AE token=0x60091AE RVA=0x24B89A0");
    }

    [Token(Token = "0x60091AF")]
    [Address(RVA = "0x24B9070", Offset = "0x24B7A70", VA = "0x1824B9070", Slot = "4")]
    private double ChartAndGraph_002EIInternalGraphData_002EGetMinValue(int axis, bool dataValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091AF token=0x60091AF RVA=0x24B9070");
    }

    [Token(Token = "0x60091B0")]
    [Address(RVA = "0x24B9770", Offset = "0x24B8170", VA = "0x1824B9770", Slot = "7")]
    private void ChartAndGraph_002EIInternalGraphData_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B0 token=0x60091B0 RVA=0x24B9770");
    }

    [Token(Token = "0x60091B1")]
    [Address(RVA = "0x24B9AA0", Offset = "0x24B84A0", VA = "0x1824B9AA0", Slot = "6")]
    private void ChartAndGraph_002EIInternalGraphData_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B1 token=0x60091B1 RVA=0x24B9AA0");
    }

    [Token(Token = "0x60091B4")]
    [Address(RVA = "0x24BA340", Offset = "0x24B8D40", VA = "0x1824BA340")]
    public GraphData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B4 token=0x60091B4 RVA=0x24BA340");
    }

    [Token(Token = "0x60091B5")]
    [Address(RVA = "0x24BA640", Offset = "0x24B9040", VA = "0x1824BA640")]
    [CompilerGenerated]
    private bool _003CUpdate_003Eb__51_0(Slider x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091B5 token=0x60091B5 RVA=0x24BA640");
    }
}
