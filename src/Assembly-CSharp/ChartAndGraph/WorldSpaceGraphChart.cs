// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001681")]
public class WorldSpaceGraphChart : GraphChartBase
{
    [Serializable]
    [Token(Token = "0x2001682")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4008704")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4008705")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DoubleVector3, Vector3> _003C_003E9__27_0;

        [Token(Token = "0x60091D3")]
        [Address(RVA = "0x24BEC10", Offset = "0x24BD610", VA = "0x1824BEC10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091D3 token=0x60091D3 RVA=0x24BEC10");
        }

        [Token(Token = "0x60091D4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091D4 token=0x60091D4 RVA=0x6C2000");
        }

        [Token(Token = "0x60091D5")]
        [Address(RVA = "0x24BECB0", Offset = "0x24BD6B0", VA = "0x1824BECB0")]
        internal Vector3 _003CInternalGenerateChart_003Eb__27_0(DoubleVector3 x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091D5 token=0x60091D5 RVA=0x24BECB0");
        }
    }

    [Token(Token = "0x40086FE")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private float _textIdleDistance;

    [Token(Token = "0x40086FF")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    [Tooltip(
        "If this value is set all the text in the chart will be rendered to this specific camera. otherwise text is rendered to the main camera"
    )]
    private Camera _textCamera;

    [Token(Token = "0x4008700")]
    [FieldOffset(Offset = "0x110")]
    private readonly Dictionary<string, List<BillboardText>> _texts;

    [Token(Token = "0x4008701")]
    [FieldOffset(Offset = "0x118")]
    private float _totalDepth;

    [Token(Token = "0x4008702")]
    [FieldOffset(Offset = "0x120")]
    private GameObject _emptyPointPrefab;

    [Token(Token = "0x4008703")]
    [FieldOffset(Offset = "0x128")]
    private readonly HashSet<BillboardText> _activeTexts;

    [Token(Token = "0x17001568")]
    public Camera TextCamera
    {
        [Token(Token = "0x60091C1")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        get
        {
            // Reimplemented token=0x060091C1 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._textCamera;
        }
        [Token(Token = "0x60091C2")]
        [Address(RVA = "0x24BB1E0", Offset = "0x24B9BE0", VA = "0x1824BB1E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091C2 token=0x60091C2 RVA=0x24BB1E0"); }
    }

    [Token(Token = "0x17001569")]
    protected override Camera TextCameraLink
    {
        [Token(Token = "0x60091C3")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080", Slot = "33")]
        get
        {
            // Reimplemented token=0x060091C3 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._textCamera;
        }
    }

    [Token(Token = "0x1700156A")]
    public float TextIdleDistance
    {
        [Token(Token = "0x60091C4")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        get
        {
            // Reimplemented token=0x060091C4 nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._textIdleDistance;
        }
        [Token(Token = "0x60091C5")]
        [Address(RVA = "0x24BB250", Offset = "0x24B9C50", VA = "0x1824BB250")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091C5 token=0x60091C5 RVA=0x24BB250"); }
    }

    [Token(Token = "0x1700156B")]
    protected override float TextIdleDistanceLink
    {
        [Token(Token = "0x60091C6")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40", Slot = "34")]
        get
        {
            // Reimplemented token=0x060091C6 nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._textIdleDistance;
        }
    }

    [Token(Token = "0x1700156C")]
    protected override float TotalDepthLink
    {
        [Token(Token = "0x60091C7")]
        [Address(RVA = "0x17873A0", Offset = "0x1785DA0", VA = "0x1817873A0", Slot = "37")]
        get
        {
            // Reimplemented token=0x060091C7 nativeRVA=0x17873A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._totalDepth;
        }
    }

    [Token(Token = "0x60091C8")]
    [Address(RVA = "0x24BB270", Offset = "0x24B9C70", VA = "0x1824BB270", Slot = "35")]
    protected override void OnPropertyUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091C8 token=0x60091C8 RVA=0x24BB270");
    }

    [Token(Token = "0x60091C9")]
    [Address(RVA = "0x24BB2B0", Offset = "0x24B9CB0", VA = "0x1824BB2B0")]
    private GameObject CreatePointObject(GraphData.CategoryData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091C9 token=0x60091C9 RVA=0x24BB2B0");
    }

    [Token(Token = "0x60091CA")]
    [Address(RVA = "0x24BB8E0", Offset = "0x24BA2E0", VA = "0x1824BB8E0")]
    private FillPathGenerator CreateFillObject(GraphData.CategoryData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091CA token=0x60091CA RVA=0x24BB8E0");
    }

    [Token(Token = "0x60091CB")]
    [Address(RVA = "0x24BBD40", Offset = "0x24BA740", VA = "0x1824BBD40")]
    private PathGenerator CreateLineObject(GraphData.CategoryData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091CB token=0x60091CB RVA=0x24BBD40");
    }

    [Token(Token = "0x60091CC")]
    [Address(RVA = "0x24BC1A0", Offset = "0x24BABA0", VA = "0x1824BC1A0", Slot = "55")]
    protected override void OnNonHoverted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091CC token=0x60091CC RVA=0x24BC1A0");
    }

    [Token(Token = "0x60091CD")]
    [Address(RVA = "0x24BC490", Offset = "0x24BAE90", VA = "0x1824BC490", Slot = "58")]
    protected override void OnItemHoverted(object userData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091CD token=0x60091CD RVA=0x24BC490");
    }

    [Token(Token = "0x60091CE")]
    [Address(RVA = "0x24BC9A0", Offset = "0x24BB3A0", VA = "0x1824BC9A0")]
    private void AddBillboardText(string cat, BillboardText text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091CE token=0x60091CE RVA=0x24BC9A0");
    }

    [Token(Token = "0x60091CF")]
    [Address(RVA = "0x24BCAE0", Offset = "0x24BB4E0", VA = "0x1824BCAE0", Slot = "54")]
    protected override void ClearChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091CF token=0x60091CF RVA=0x24BCAE0");
    }

    [Token(Token = "0x60091D0")]
    [Address(RVA = "0x24BCB60", Offset = "0x24BB560", VA = "0x1824BCB60", Slot = "66")]
    public override void GenerateRealtime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091D0 token=0x60091D0 RVA=0x24BCB60");
    }

    [Token(Token = "0x60091D1")]
    [Address(RVA = "0x24BCBD0", Offset = "0x24BB5D0", VA = "0x1824BCBD0", Slot = "53")]
    public override void InternalGenerateChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091D1 token=0x60091D1 RVA=0x24BCBD0");
    }

    [Token(Token = "0x60091D2")]
    [Address(RVA = "0x24BEA90", Offset = "0x24BD490", VA = "0x1824BEA90")]
    public WorldSpaceGraphChart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060091D2 token=0x60091D2 RVA=0x24BEA90");
    }
}
