// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

[Token(Token = "0x2001677")]
[ExecuteInEditMode]
public abstract class GraphChartBase : AxisChart, ISerializationCallbackReceiver
{
    [Token(Token = "0x2001678")]
    public class GraphEventArgs
    {
        [Token(Token = "0x40086AF")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private float Magnitude__BackingField;

        [Token(Token = "0x40086B0")]
        [FieldOffset(Offset = "0x14")]
        [CompilerGenerated]
        private int Index__BackingField;

        [Token(Token = "0x40086B1")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private string XString__BackingField;

        [Token(Token = "0x40086B2")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string YString__BackingField;

        [Token(Token = "0x40086B3")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private Vector3 Position__BackingField;

        [Token(Token = "0x40086B4")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private DoubleVector2 Value__BackingField;

        [Token(Token = "0x40086B5")]
        [FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private string Category__BackingField;

        [Token(Token = "0x17001557")]
        public float Magnitude
        {
            [Token(Token = "0x600915C")]
            [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600915C nativeRVA=0x7262B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Magnitude__BackingField;
            }
            [Token(Token = "0x600915D")]
            [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600915D nativeRVA=0x7262C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Magnitude__BackingField = value;
            }
        }

        [Token(Token = "0x17001558")]
        public int Index
        {
            [Token(Token = "0x600915E")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600915E nativeRVA=0x871A20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Index__BackingField;
            }
            [Token(Token = "0x600915F")]
            [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600915F nativeRVA=0x871A30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Index__BackingField = value;
            }
        }

        [Token(Token = "0x17001559")]
        public string XString
        {
            [Token(Token = "0x6009160")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06009160 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.XString__BackingField;
            }
            [Token(Token = "0x6009161")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009161 token=0x6009161 RVA=0x759C30"); }
        }

        [Token(Token = "0x1700155A")]
        public string YString
        {
            [Token(Token = "0x6009162")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06009162 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.YString__BackingField;
            }
            [Token(Token = "0x6009163")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009163 token=0x6009163 RVA=0x710A20"); }
        }

        [Token(Token = "0x1700155B")]
        public Vector3 Position
        {
            [Token(Token = "0x6009164")]
            [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009164 token=0x6009164 RVA=0xDC7230"); }
            [Token(Token = "0x6009165")]
            [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009165 token=0x6009165 RVA=0x1221C70");
            }
        }

        [Token(Token = "0x1700155C")]
        public DoubleVector2 Value
        {
            [Token(Token = "0x6009166")]
            [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009166 token=0x6009166 RVA=0xF21D40"); }
            [Token(Token = "0x6009167")]
            [Address(RVA = "0x24B3F00", Offset = "0x24B2900", VA = "0x1824B3F00")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009167 token=0x6009167 RVA=0x24B3F00");
            }
        }

        [Token(Token = "0x1700155D")]
        public string Category
        {
            [Token(Token = "0x6009168")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06009168 nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Category__BackingField;
            }
            [Token(Token = "0x6009169")]
            [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009169 token=0x6009169 RVA=0x718790"); }
        }

        [Token(Token = "0x600915B")]
        [Address(RVA = "0x24B3DB0", Offset = "0x24B27B0", VA = "0x1824B3DB0")]
        public GraphEventArgs(
            int index,
            Vector3 position,
            DoubleVector2 value,
            float magnitude,
            string category,
            string xString,
            string yString
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600915B token=0x600915B RVA=0x24B3DB0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001679")]
    public class GraphEvent : UnityEvent<GraphEventArgs>
    {
        [Token(Token = "0x600916A")]
        [Address(RVA = "0x24B3F10", Offset = "0x24B2910", VA = "0x1824B3F10")]
        public GraphEvent()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600916A token=0x600916A RVA=0x24B3F10");
        }
    }

    [Token(Token = "0x40086A4")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    protected float heightRatio;

    [Token(Token = "0x40086A5")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    protected float widthRatio;

    [Token(Token = "0x40086A6")]
    [FieldOffset(Offset = "0xC0")]
    public GraphEvent PointClicked;

    [Token(Token = "0x40086A7")]
    [FieldOffset(Offset = "0xC8")]
    public GraphEvent PointHovered;

    [Token(Token = "0x40086A8")]
    [FieldOffset(Offset = "0xD0")]
    public UnityEvent NonHovered;

    [Token(Token = "0x40086A9")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private bool scrollable;

    [Token(Token = "0x40086AA")]
    [FieldOffset(Offset = "0xD9")]
    [HideInInspector]
    [SerializeField]
    private bool autoScrollHorizontally;

    [Token(Token = "0x40086AB")]
    [FieldOffset(Offset = "0xE0")]
    [HideInInspector]
    [SerializeField]
    private double horizontalScrolling;

    [Token(Token = "0x40086AC")]
    [FieldOffset(Offset = "0xE8")]
    [HideInInspector]
    [SerializeField]
    private bool autoScrollVertically;

    [Token(Token = "0x40086AD")]
    [FieldOffset(Offset = "0xF0")]
    [HideInInspector]
    [SerializeField]
    private double verticalScrolling;

    [Token(Token = "0x40086AE")]
    [FieldOffset(Offset = "0xF8")]
    [HideInInspector]
    [SerializeField]
    protected GraphData Data;

    [Token(Token = "0x17001549")]
    public float HeightRatio
    {
        [Token(Token = "0x6009129")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0")]
        get
        {
            // Reimplemented token=0x06009129 nativeRVA=0x8614F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.heightRatio;
        }
        [Token(Token = "0x600912A")]
        [Address(RVA = "0x24B0D20", Offset = "0x24AF720", VA = "0x1824B0D20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600912A token=0x600912A RVA=0x24B0D20"); }
    }

    [Token(Token = "0x1700154A")]
    public float WidthRatio
    {
        [Token(Token = "0x600912B")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0")]
        get
        {
            // Reimplemented token=0x0600912B nativeRVA=0x72C4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.widthRatio;
        }
        [Token(Token = "0x600912C")]
        [Address(RVA = "0x24B0D40", Offset = "0x24AF740", VA = "0x1824B0D40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600912C token=0x600912C RVA=0x24B0D40"); }
    }

    [Token(Token = "0x1700154B")]
    public bool Scrollable
    {
        [Token(Token = "0x600912D")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        get
        {
            // Reimplemented token=0x0600912D nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.scrollable;
        }
        [Token(Token = "0x600912E")]
        [Address(RVA = "0x24B0D60", Offset = "0x24AF760", VA = "0x1824B0D60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600912E token=0x600912E RVA=0x24B0D60"); }
    }

    [Token(Token = "0x1700154C")]
    public bool AutoScrollHorizontally
    {
        [Token(Token = "0x600912F")]
        [Address(RVA = "0xAF52C0", Offset = "0xAF3CC0", VA = "0x180AF52C0")]
        get
        {
            // Reimplemented token=0x0600912F nativeRVA=0xAF52C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.autoScrollHorizontally;
        }
        [Token(Token = "0x6009130")]
        [Address(RVA = "0x24B0D80", Offset = "0x24AF780", VA = "0x1824B0D80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009130 token=0x6009130 RVA=0x24B0D80"); }
    }

    [Token(Token = "0x1700154D")]
    public double HorizontalScrolling
    {
        [Token(Token = "0x6009131")]
        [Address(RVA = "0x24B0DA0", Offset = "0x24AF7A0", VA = "0x1824B0DA0")]
        get
        {
            // Reimplemented token=0x06009131 nativeRVA=0x24B0DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.horizontalScrolling;
        }
        [Token(Token = "0x6009132")]
        [Address(RVA = "0x24B0DB0", Offset = "0x24AF7B0", VA = "0x1824B0DB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009132 token=0x6009132 RVA=0x24B0DB0"); }
    }

    [Token(Token = "0x1700154E")]
    public bool AutoScrollVertically
    {
        [Token(Token = "0x6009133")]
        [Address(RVA = "0x14DB6A0", Offset = "0x14DA0A0", VA = "0x1814DB6A0")]
        get
        {
            // Reimplemented token=0x06009133 nativeRVA=0x14DB6A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.autoScrollVertically;
        }
        [Token(Token = "0x6009134")]
        [Address(RVA = "0x24B0DD0", Offset = "0x24AF7D0", VA = "0x1824B0DD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009134 token=0x6009134 RVA=0x24B0DD0"); }
    }

    [Token(Token = "0x1700154F")]
    public double VerticalScrolling
    {
        [Token(Token = "0x6009135")]
        [Address(RVA = "0x24B0DF0", Offset = "0x24AF7F0", VA = "0x1824B0DF0")]
        get
        {
            // Reimplemented token=0x06009135 nativeRVA=0x24B0DF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.verticalScrolling;
        }
        [Token(Token = "0x6009136")]
        [Address(RVA = "0x24B0E00", Offset = "0x24AF800", VA = "0x1824B0E00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009136 token=0x6009136 RVA=0x24B0E00"); }
    }

    [Token(Token = "0x17001550")]
    public GraphData DataSource
    {
        [Token(Token = "0x6009137")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x06009137 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Data;
        }
    }

    [Token(Token = "0x17001551")]
    protected override bool SupportsCategoryLabels
    {
        [Token(Token = "0x600914A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "61")]
        get
        {
            // Reimplemented token=0x0600914A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17001552")]
    protected override bool SupportsGroupLables
    {
        [Token(Token = "0x600914B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "63")]
        get
        {
            // Reimplemented token=0x0600914B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17001553")]
    protected override bool SupportsItemLabels
    {
        [Token(Token = "0x600914C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "62")]
        get
        {
            // Reimplemented token=0x0600914C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17001554")]
    protected override float TotalHeightLink
    {
        [Token(Token = "0x600914D")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0", Slot = "38")]
        get
        {
            // Reimplemented token=0x0600914D nativeRVA=0x8614F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.heightRatio;
        }
    }

    [Token(Token = "0x17001555")]
    protected override float TotalWidthLink
    {
        [Token(Token = "0x600914E")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0", Slot = "39")]
        get
        {
            // Reimplemented token=0x0600914E nativeRVA=0x72C4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.widthRatio;
        }
    }

    [Token(Token = "0x17001556")]
    protected override float TotalDepthLink
    {
        [Token(Token = "0x6009150")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "37")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009150 token=0x6009150 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x6009138")]
    [Address(RVA = "0x24B0E20", Offset = "0x24AF820", VA = "0x1824B0E20", Slot = "40")]
    protected override double GetScrollOffset(int axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009138 token=0x6009138 RVA=0x24B0E20");
    }

    [Token(Token = "0x6009139")]
    [Address(RVA = "0x24B0F20", Offset = "0x24AF920", VA = "0x1824B0F20")]
    private void HookEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009139 token=0x6009139 RVA=0x24B0F20");
    }

    [Token(Token = "0x600913A")]
    [Address(RVA = "0x11303D0", Offset = "0x112EDD0", VA = "0x1811303D0")]
    private void GraphChartBase_InternalRealTimeDataChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600913A token=0x600913A RVA=0x11303D0");
    }

    [Token(Token = "0x600913B")]
    [Address(RVA = "0x24B10C0", Offset = "0x24AFAC0", VA = "0x1824B10C0")]
    private void GraphChart_InternalDataChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600913B token=0x600913B RVA=0x24B10C0");
    }

    [Token(Token = "0x600913C")]
    [Address(RVA = "0x24B10E0", Offset = "0x24AFAE0", VA = "0x1824B10E0", Slot = "43")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600913C token=0x600913C RVA=0x24B10E0");
    }

    [Token(Token = "0x600913D")]
    [Address(RVA = "0x24B1220", Offset = "0x24AFC20", VA = "0x1824B1220", Slot = "47")]
    protected override void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600913D token=0x600913D RVA=0x24B1220");
    }

    [Token(Token = "0x600913E")]
    [Address(RVA = "0x24B10C0", Offset = "0x24AFAC0", VA = "0x1824B10C0", Slot = "36")]
    protected override void OnLabelSettingChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600913E token=0x600913E RVA=0x24B10C0");
    }

    [Token(Token = "0x600913F")]
    [Address(RVA = "0x24B10C0", Offset = "0x24AFAC0", VA = "0x1824B10C0", Slot = "41")]
    protected override void OnAxisValuesChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600913F token=0x600913F RVA=0x24B10C0");
    }

    [Token(Token = "0x6009140")]
    [Address(RVA = "0x24B10C0", Offset = "0x24AFAC0", VA = "0x1824B10C0", Slot = "42")]
    protected override void OnLabelSettingsSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009140 token=0x6009140 RVA=0x24B10C0");
    }

    [Token(Token = "0x6009141")]
    [Address(RVA = "0x24B13B0", Offset = "0x24AFDB0", VA = "0x1824B13B0")]
    protected DoubleVector4 interpolateInRect(Rect rect, DoubleVector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009141 token=0x6009141 RVA=0x24B13B0");
    }

    [Token(Token = "0x6009142")]
    [Address(RVA = "0x24B14A0", Offset = "0x24AFEA0", VA = "0x1824B14A0")]
    protected DoubleVector4 TransformPoint(Rect viewRect, Vector3 point, DoubleVector2 min, DoubleVector2 range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009142 token=0x6009142 RVA=0x24B14A0");
    }

    [Token(Token = "0x6009143")]
    [Address(RVA = "0x24B15B0", Offset = "0x24AFFB0", VA = "0x1824B15B0", Slot = "45")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009143 token=0x6009143 RVA=0x24B15B0");
    }

    [Token(Token = "0x6009144")]
    [Address(RVA = "0x24B16D0", Offset = "0x24B00D0", VA = "0x1824B16D0")]
    private void UpdateMinMax(DoubleVector3 point, ref double minX, ref double minY, ref double maxX, ref double maxY)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009144 token=0x6009144 RVA=0x24B16D0");
    }

    [Token(Token = "0x6009145")]
    [Address(RVA = "0x24B1800", Offset = "0x24B0200", VA = "0x1824B1800")]
    private Rect CreateUvRect(Rect completeRect, Rect lineRect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009145 token=0x6009145 RVA=0x24B1800");
    }

    [Token(Token = "0x6009146")]
    [Address(RVA = "0x24B19C0", Offset = "0x24B03C0", VA = "0x1824B19C0")]
    protected int ClipPoints(IList<DoubleVector3> points, List<DoubleVector4> res, out Rect uv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009146 token=0x6009146 RVA=0x24B19C0");
    }

    [Token(Token = "0x6009147")]
    [Address(RVA = "0x24B2530", Offset = "0x24B0F30", VA = "0x1824B2530")]
    protected void TransformPoints(IList<DoubleVector3> points, Rect viewRect, DoubleVector3 min, DoubleVector3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009147 token=0x6009147 RVA=0x24B2530");
    }

    [Token(Token = "0x6009148")]
    [Address(RVA = "0x24B29E0", Offset = "0x24B13E0", VA = "0x1824B29E0")]
    protected void TransformPoints(IList<DoubleVector4> points, List<Vector4> output, Rect viewRect, DoubleVector3 min, DoubleVector3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009148 token=0x6009148 RVA=0x24B29E0");
    }

    [Token(Token = "0x6009149")]
    [Address(RVA = "0x24B2ED0", Offset = "0x24B18D0", VA = "0x1824B2ED0", Slot = "60")]
    protected override void ValidateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009149 token=0x6009149 RVA=0x24B2ED0");
    }

    [Token(Token = "0x600914F")]
    [Address(RVA = "0x24B2F10", Offset = "0x24B1910", VA = "0x1824B2F10", Slot = "66")]
    public virtual void GenerateRealtime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600914F token=0x600914F RVA=0x24B2F10");
    }

    [Token(Token = "0x6009151")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "48")]
    protected override bool HasValues(AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009151 token=0x6009151 RVA=0x746A10");
    }

    [Token(Token = "0x6009152")]
    [Address(RVA = "0x24B2F20", Offset = "0x24B1920", VA = "0x1824B2F20", Slot = "49")]
    protected override double MaxValue(AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009152 token=0x6009152 RVA=0x24B2F20");
    }

    [Token(Token = "0x6009153")]
    [Address(RVA = "0x24B31B0", Offset = "0x24B1BB0", VA = "0x1824B31B0", Slot = "50")]
    protected override double MinValue(AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009153 token=0x6009153 RVA=0x24B31B0");
    }

    [Token(Token = "0x6009154")]
    [Address(RVA = "0x24B3440", Offset = "0x24B1E40", VA = "0x1824B3440", Slot = "64")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009154 token=0x6009154 RVA=0x24B3440");
    }

    [Token(Token = "0x6009155")]
    [Address(RVA = "0x24B34A0", Offset = "0x24B1EA0", VA = "0x1824B34A0", Slot = "65")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009155 token=0x6009155 RVA=0x24B34A0");
    }

    [Token(Token = "0x6009156")]
    [Address(RVA = "0x24B3500", Offset = "0x24B1F00", VA = "0x1824B3500", Slot = "58")]
    protected override void OnItemHoverted(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009156 token=0x6009156 RVA=0x24B3500");
    }

    [Token(Token = "0x6009157")]
    [Address(RVA = "0x24B3600", Offset = "0x24B2000", VA = "0x1824B3600")]
    protected string StringFromAxisFormat(double val, AxisBase axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009157 token=0x6009157 RVA=0x24B3600");
    }

    [Token(Token = "0x6009158")]
    [Address(RVA = "0x24B37C0", Offset = "0x24B21C0", VA = "0x1824B37C0")]
    protected string StringFromAxisFormat(double val, AxisBase axis, int fractionDigits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009158 token=0x6009158 RVA=0x24B37C0");
    }

    [Token(Token = "0x6009159")]
    [Address(RVA = "0x24B3A70", Offset = "0x24B2470", VA = "0x1824B3A70", Slot = "57")]
    protected override void OnItemSelected(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009159 token=0x6009159 RVA=0x24B3A70");
    }

    [Token(Token = "0x600915A")]
    [Address(RVA = "0x24B3B20", Offset = "0x24B2520", VA = "0x1824B3B20")]
    protected GraphChartBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600915A token=0x600915A RVA=0x24B3B20");
    }
}
