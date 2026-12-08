// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x2001673")]
public class GraphChart : GraphChartBase, ICanvas
{
    [Token(Token = "0x2001674")]
    private class CategoryObject
    {
        [Token(Token = "0x400869B")]
        [FieldOffset(Offset = "0x10")]
        public CanvasChartMesh mItemLabels;

        [Token(Token = "0x400869C")]
        [FieldOffset(Offset = "0x18")]
        public CanvasLines mLines;

        [Token(Token = "0x400869D")]
        [FieldOffset(Offset = "0x20")]
        public CanvasLines mDots;

        [Token(Token = "0x400869E")]
        [FieldOffset(Offset = "0x28")]
        public CanvasLines mFill;

        [Token(Token = "0x400869F")]
        [FieldOffset(Offset = "0x30")]
        public Dictionary<int, string> mCahced;

        [Token(Token = "0x6009121")]
        [Address(RVA = "0x24B0AC0", Offset = "0x24AF4C0", VA = "0x1824B0AC0")]
        public CategoryObject()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009121 token=0x6009121 RVA=0x24B0AC0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001675")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40086A0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40086A1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DoubleVector3, Vector4> _003C_003E9__32_3;

        [Token(Token = "0x6009122")]
        [Address(RVA = "0x24B0B80", Offset = "0x24AF580", VA = "0x1824B0B80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009122 token=0x6009122 RVA=0x24B0B80");
        }

        [Token(Token = "0x6009123")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009123 token=0x6009123 RVA=0x6C2000");
        }

        [Token(Token = "0x6009124")]
        [Address(RVA = "0x24B0C20", Offset = "0x24AF620", VA = "0x1824B0C20")]
        internal Vector4 _003CInternalGenerateChart_003Eb__32_3(DoubleVector3 x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009124 token=0x6009124 RVA=0x24B0C20");
        }
    }

    [Token(Token = "0x2001676")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x40086A2")]
        [FieldOffset(Offset = "0x10")]
        public string catName;

        [Token(Token = "0x40086A3")]
        [FieldOffset(Offset = "0x18")]
        public GraphChart _003C_003E4__this;

        [Token(Token = "0x6009125")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009125 token=0x6009125 RVA=0x6C2000");
        }

        [Token(Token = "0x6009126")]
        [Address(RVA = "0x24B0C70", Offset = "0x24AF670", VA = "0x1824B0C70")]
        internal void _003CInternalGenerateChart_003Eb__0(int idx, Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009126 token=0x6009126 RVA=0x24B0C70");
        }

        [Token(Token = "0x6009127")]
        [Address(RVA = "0x24B0CB0", Offset = "0x24AF6B0", VA = "0x1824B0CB0")]
        internal void _003CInternalGenerateChart_003Eb__1(int idx, Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009127 token=0x6009127 RVA=0x24B0CB0");
        }

        [Token(Token = "0x6009128")]
        [Address(RVA = "0x24B0CF0", Offset = "0x24AF6F0", VA = "0x1824B0CF0")]
        internal void _003CInternalGenerateChart_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009128 token=0x6009128 RVA=0x24B0CF0");
        }
    }

    [Token(Token = "0x4008689")]
    [FieldOffset(Offset = "0x100")]
    private Vector2 mLastSetSize;

    [Token(Token = "0x400868A")]
    [FieldOffset(Offset = "0x108")]
    private HashSet<string> mOccupiedCateogies;

    [Token(Token = "0x400868B")]
    [FieldOffset(Offset = "0x110")]
    private Dictionary<string, Dictionary<int, BillboardText>> mTexts;

    [Token(Token = "0x400868C")]
    [FieldOffset(Offset = "0x118")]
    private HashSet<BillboardText> mActiveTexts;

    [Token(Token = "0x400868D")]
    [FieldOffset(Offset = "0x120")]
    private Dictionary<string, CategoryObject> mCategoryObjects;

    [Token(Token = "0x400868E")]
    [FieldOffset(Offset = "0x128")]
    private List<DoubleVector3> mTmpData;

    [Token(Token = "0x400868F")]
    [FieldOffset(Offset = "0x130")]
    private List<DoubleVector4> mClipped;

    [Token(Token = "0x4008690")]
    [FieldOffset(Offset = "0x138")]
    private List<Vector4> mTransformed;

    [Token(Token = "0x4008691")]
    [FieldOffset(Offset = "0x140")]
    private List<int> mTmpToRemove;

    [Token(Token = "0x4008692")]
    [FieldOffset(Offset = "0x148")]
    private GameObject mFixPosition;

    [Token(Token = "0x4008693")]
    [FieldOffset(Offset = "0x150")]
    private GameObject mMask;

    [Token(Token = "0x4008694")]
    [FieldOffset(Offset = "0x158")]
    private Vector2? mLastPosition;

    [Token(Token = "0x4008695")]
    [FieldOffset(Offset = "0x168")]
    private GraphicRaycaster mCaster;

    [Token(Token = "0x4008696")]
    [FieldOffset(Offset = "0x170")]
    private bool SupressRealtimeGeneration;

    [Token(Token = "0x4008697")]
    [FieldOffset(Offset = "0x178")]
    private StringBuilder mRealtimeStringBuilder;

    [Token(Token = "0x4008698")]
    [FieldOffset(Offset = "0x180")]
    public UnityEvent MousePan;

    [Token(Token = "0x4008699")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private bool horizontalPanning;

    [Token(Token = "0x400869A")]
    [FieldOffset(Offset = "0x189")]
    [SerializeField]
    private bool verticalPanning;

    [Token(Token = "0x17001547")]
    public bool HorizontalPanning
    {
        [Token(Token = "0x600910A")]
        [Address(RVA = "0x971750", Offset = "0x970150", VA = "0x180971750")]
        get
        {
            // Reimplemented token=0x0600910A nativeRVA=0x971750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.horizontalPanning;
        }
        [Token(Token = "0x600910B")]
        [Address(RVA = "0x24A88A0", Offset = "0x24A72A0", VA = "0x1824A88A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600910B token=0x600910B RVA=0x24A88A0"); }
    }

    [Token(Token = "0x17001548")]
    public bool VerticalPanning
    {
        [Token(Token = "0x600910C")]
        [Address(RVA = "0x24A88C0", Offset = "0x24A72C0", VA = "0x1824A88C0")]
        get
        {
            // Reimplemented token=0x0600910C nativeRVA=0x24A88C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.verticalPanning;
        }
        [Token(Token = "0x600910D")]
        [Address(RVA = "0x24A88D0", Offset = "0x24A72D0", VA = "0x1824A88D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600910D token=0x600910D RVA=0x24A88D0"); }
    }

    [Token(Token = "0x600910E")]
    [Address(RVA = "0x24A88F0", Offset = "0x24A72F0", VA = "0x1824A88F0")]
    private GameObject CreateRectMask(Rect viewRect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600910E token=0x600910E RVA=0x24A88F0");
    }

    [Token(Token = "0x600910F")]
    [Address(RVA = "0x24A8C40", Offset = "0x24A7640", VA = "0x1824A8C40")]
    private CanvasLines CreateDataObject(GraphData.CategoryData data, GameObject rectMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600910F token=0x600910F RVA=0x24A8C40");
    }

    [Token(Token = "0x6009110")]
    [Address(RVA = "0x24A90A0", Offset = "0x24A7AA0", VA = "0x1824A90A0", Slot = "45")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009110 token=0x6009110 RVA=0x24A90A0");
    }

    [Token(Token = "0x6009111")]
    [Address(RVA = "0x24A93E0", Offset = "0x24A7DE0", VA = "0x1824A93E0")]
    private void AddBillboardText(string cat, int index, BillboardText text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009111 token=0x6009111 RVA=0x24A93E0");
    }

    [Token(Token = "0x6009112")]
    [Address(RVA = "0x24A96B0", Offset = "0x24A80B0", VA = "0x1824A96B0", Slot = "54")]
    protected override void ClearChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009112 token=0x6009112 RVA=0x24A96B0");
    }

    [Token(Token = "0x6009113")]
    [Address(RVA = "0x24A9840", Offset = "0x24A8240", VA = "0x1824A9840")]
    private double AddRadius(double radius, double mag, double min, double max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009113 token=0x6009113 RVA=0x24A9840");
    }

    [Token(Token = "0x6009114")]
    [Address(RVA = "0x24A9860", Offset = "0x24A8260", VA = "0x1824A9860", Slot = "66")]
    public override void GenerateRealtime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009114 token=0x6009114 RVA=0x24A9860");
    }

    [Token(Token = "0x6009115")]
    [Address(RVA = "0x24AB660", Offset = "0x24AA060", VA = "0x1824AB660", Slot = "53")]
    public override void InternalGenerateChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009115 token=0x6009115 RVA=0x24AB660");
    }

    [Token(Token = "0x6009116")]
    [Address(RVA = "0x24AD400", Offset = "0x24ABE00", VA = "0x1824AD400")]
    private void MouseDraged(Vector2 delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009116 token=0x6009116 RVA=0x24AD400");
    }

    [Token(Token = "0x6009117")]
    [Address(RVA = "0x24AD610", Offset = "0x24AC010", VA = "0x1824AD610")]
    private void HandleMouseDrag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009117 token=0x6009117 RVA=0x24AD610");
    }

    [Token(Token = "0x6009118")]
    [Address(RVA = "0x24ADA10", Offset = "0x24AC410", VA = "0x1824ADA10")]
    private void Dots_Leave(string category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009118 token=0x6009118 RVA=0x24ADA10");
    }

    [Token(Token = "0x6009119")]
    [Address(RVA = "0x24ADF50", Offset = "0x24AC950", VA = "0x1824ADF50")]
    private void Dots_Click(string category, int idx, Vector2 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009119 token=0x6009119 RVA=0x24ADF50");
    }

    [Token(Token = "0x600911A")]
    [Address(RVA = "0x24AE860", Offset = "0x24AD260", VA = "0x1824AE860")]
    private void Dots_Hover(string category, int idx, Vector2 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600911A token=0x600911A RVA=0x24AE860");
    }

    [Token(Token = "0x600911B")]
    [Address(RVA = "0x24AF170", Offset = "0x24ADB70", VA = "0x1824AF170", Slot = "58")]
    protected override void OnItemHoverted(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600911B token=0x600911B RVA=0x24AF170");
    }

    [Token(Token = "0x600911C")]
    [Address(RVA = "0x24AF230", Offset = "0x24ADC30", VA = "0x1824AF230", Slot = "57")]
    protected override void OnItemSelected(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600911C token=0x600911C RVA=0x24AF230");
    }

    [Token(Token = "0x600911D")]
    [Address(RVA = "0x24AF380", Offset = "0x24ADD80", VA = "0x1824AF380", Slot = "56")]
    protected override void OnItemLeave(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600911D token=0x600911D RVA=0x24AF380");
    }

    [Token(Token = "0x600911E")]
    [Address(RVA = "0x24AF4F0", Offset = "0x24ADEF0", VA = "0x1824AF4F0")]
    private void FitCanvas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600911E token=0x600911E RVA=0x24AF4F0");
    }

    [Token(Token = "0x600911F")]
    [Address(RVA = "0x24B0490", Offset = "0x24AEE90", VA = "0x1824B0490")]
    public GraphChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600911F token=0x600911F RVA=0x24B0490");
    }

    [Token(Token = "0x6009120")]
    [Address(RVA = "0x24B0A40", Offset = "0x24AF440", VA = "0x1824B0A40")]
    [CompilerGenerated]
    private bool _003COnItemLeave_003Eb__40_0(string x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009120 token=0x6009120 RVA=0x24B0A40");
    }
}
