// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000A6")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera Main Script")]
public class TOD_Camera : MonoBehaviour
{
    [Token(Token = "0x400033B")]
    [FieldOffset(Offset = "0x20")]
    public TOD_Sky sky;

    [Token(Token = "0x400033C")]
    [FieldOffset(Offset = "0x28")]
    public bool DomePosToCamera;

    [Token(Token = "0x400033D")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 DomePosOffset;

    [Token(Token = "0x400033E")]
    [FieldOffset(Offset = "0x38")]
    public bool DomeScaleToFarClip;

    [Token(Token = "0x400033F")]
    [FieldOffset(Offset = "0x3C")]
    public float DomeScaleFactor;

    [Token(Token = "0x4000340")]
    [FieldOffset(Offset = "0x40")]
    private Camera cameraComponent;

    [Token(Token = "0x4000341")]
    [FieldOffset(Offset = "0x48")]
    private Transform cameraTransform;

    [Token(Token = "0x17000140")]
    public bool HDR
    {
        [Token(Token = "0x60003E1")]
        [Address(RVA = "0x721860", Offset = "0x720260", VA = "0x180721860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E1 token=0x60003E1 RVA=0x721860"); }
    }

    [Token(Token = "0x60003E2")]
    [Address(RVA = "0x721950", Offset = "0x720350", VA = "0x180721950")]
    protected void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E2 token=0x60003E2 RVA=0x721950");
    }

    [Token(Token = "0x60003E3")]
    [Address(RVA = "0x721980", Offset = "0x720380", VA = "0x180721980")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E3 token=0x60003E3 RVA=0x721980");
    }

    [Token(Token = "0x60003E4")]
    [Address(RVA = "0x721C70", Offset = "0x720670", VA = "0x180721C70")]
    protected void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E4 token=0x60003E4 RVA=0x721C70");
    }

    [Token(Token = "0x60003E5")]
    [Address(RVA = "0x721E40", Offset = "0x720840", VA = "0x180721E40")]
    protected void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E5 token=0x60003E5 RVA=0x721E40");
    }

    [Token(Token = "0x60003E6")]
    [Address(RVA = "0x7220C0", Offset = "0x720AC0", VA = "0x1807220C0")]
    public void DoDomeScaleToFarClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E6 token=0x60003E6 RVA=0x7220C0");
    }

    [Token(Token = "0x60003E7")]
    [Address(RVA = "0x722240", Offset = "0x720C40", VA = "0x180722240")]
    public void DoDomePosToCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E7 token=0x60003E7 RVA=0x722240");
    }

    [Token(Token = "0x60003E8")]
    [Address(RVA = "0x722640", Offset = "0x721040", VA = "0x180722640")]
    public TOD_Camera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E8 token=0x60003E8 RVA=0x722640");
    }
}
