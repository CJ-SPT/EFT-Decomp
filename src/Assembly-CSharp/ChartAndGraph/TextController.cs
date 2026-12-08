// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001698")]
[RequireComponent(typeof(ChartItem))]
[ExecuteInEditMode]
public class TextController : MonoBehaviour
{
    [Token(Token = "0x2001699")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4008753")]
        [FieldOffset(Offset = "0x10")]
        public TextController _003C_003E4__this;

        [Token(Token = "0x4008754")]
        [FieldOffset(Offset = "0x18")]
        public float scale;

        [Token(Token = "0x60092AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092AD token=0x60092AD RVA=0x6C2000");
        }

        [Token(Token = "0x60092AE")]
        [Address(RVA = "0x24CE180", Offset = "0x24CCB80", VA = "0x1824CE180")]
        internal bool _003CApplyTextPosition_003Eb__0(BillboardText x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092AE token=0x60092AE RVA=0x24CE180");
        }
    }

    [Token(Token = "0x400874C")]
    [FieldOffset(Offset = "0x20")]
    public Camera Camera;

    [Token(Token = "0x400874D")]
    [FieldOffset(Offset = "0x28")]
    public float PlaneDistance;

    [Token(Token = "0x400874E")]
    private const float PreviousScale = -1f;

    [Token(Token = "0x400874F")]
    [FieldOffset(Offset = "0x30")]
    private Canvas _canvas;

    [Token(Token = "0x4008750")]
    [FieldOffset(Offset = "0x38")]
    private bool _invalidated;

    [Token(Token = "0x4008751")]
    [FieldOffset(Offset = "0x40")]
    private AnyChart _privateParent;

    [Token(Token = "0x4008752")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<BillboardText> _textList;

    [Token(Token = "0x1700159A")]
    internal List<BillboardText> Text
    {
        [Token(Token = "0x600929F")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600929F nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._textList;
        }
    }

    [Token(Token = "0x1700159B")]
    private Canvas SafeCanvas
    {
        [Token(Token = "0x60092A0")]
        [Address(RVA = "0x24CBDC0", Offset = "0x24CA7C0", VA = "0x1824CBDC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A0 token=0x60092A0 RVA=0x24CBDC0"); }
    }

    [Token(Token = "0x1700159C")]
    internal AnyChart Parent
    {
        [Token(Token = "0x60092A1")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060092A1 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._privateParent;
        }
        [Token(Token = "0x60092A2")]
        [Address(RVA = "0x24CBDE0", Offset = "0x24CA7E0", VA = "0x1824CBDE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A2 token=0x60092A2 RVA=0x24CBDE0"); }
    }

    [Token(Token = "0x60092A3")]
    [Address(RVA = "0x24CBFE0", Offset = "0x24CA9E0", VA = "0x1824CBFE0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A3 token=0x60092A3 RVA=0x24CBFE0");
    }

    [Token(Token = "0x60092A4")]
    [Address(RVA = "0x24CC070", Offset = "0x24CAA70", VA = "0x1824CC070")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A4 token=0x60092A4 RVA=0x24CC070");
    }

    [Token(Token = "0x60092A5")]
    [Address(RVA = "0x24CC100", Offset = "0x24CAB00", VA = "0x1824CC100")]
    private void Canvas_willRenderCanvases()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A5 token=0x60092A5 RVA=0x24CC100");
    }

    [Token(Token = "0x60092A6")]
    [Address(RVA = "0x24CC110", Offset = "0x24CAB10", VA = "0x1824CC110")]
    private void EnsureCanvas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A6 token=0x60092A6 RVA=0x24CC110");
    }

    [Token(Token = "0x60092A7")]
    [Address(RVA = "0x24CC560", Offset = "0x24CAF60", VA = "0x1824CC560")]
    public void DestroyAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A7 token=0x60092A7 RVA=0x24CC560");
    }

    [Token(Token = "0x60092A8")]
    [Address(RVA = "0x24CC9D0", Offset = "0x24CB3D0", VA = "0x1824CC9D0")]
    public void AddText(BillboardText billboard)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A8 token=0x60092A8 RVA=0x24CC9D0");
    }

    [Token(Token = "0x60092A9")]
    [Address(RVA = "0x24CD3D0", Offset = "0x24CBDD0", VA = "0x1824CD3D0")]
    private Camera EnsureCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092A9 token=0x60092A9 RVA=0x24CD3D0");
    }

    [Token(Token = "0x60092AA")]
    [Address(RVA = "0x24CD5F0", Offset = "0x24CBFF0", VA = "0x1824CD5F0")]
    private Camera AssignCamera(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092AA token=0x60092AA RVA=0x24CD5F0");
    }

    [Token(Token = "0x60092AB")]
    [Address(RVA = "0x24CD750", Offset = "0x24CC150", VA = "0x1824CD750")]
    public void ApplyTextPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092AB token=0x60092AB RVA=0x24CD750");
    }

    [Token(Token = "0x60092AC")]
    [Address(RVA = "0x24CE080", Offset = "0x24CCA80", VA = "0x1824CE080")]
    public TextController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092AC token=0x60092AC RVA=0x24CE080");
    }
}
