// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000936")]
public class PlayerOverlapManager : MonoBehaviour
{
    [Token(Token = "0x2000937")]
    public enum EExtrusionCollider
    {
        [Token(Token = "0x400361E")]
        Default,

        [Token(Token = "0x400361F")]
        Prone,
    }

    [Token(Token = "0x4003617")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ColliderExtrusion _headColliderExtrusion;

    [Token(Token = "0x4003618")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ColliderExtrusion _cameraColliderExtrusion;

    [Token(Token = "0x4003619")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Collider[] _headColliders;

    [Token(Token = "0x400361A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _proneColliderPivot;

    [Token(Token = "0x400361B")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _colliderExtrusionOffset;

    [Token(Token = "0x400361C")]
    [FieldOffset(Offset = "0x4C")]
    private EExtrusionCollider _lastSetCollider;

    [Token(Token = "0x17000A7E")]
    public Collider Collider
    {
        [Token(Token = "0x60042A4")]
        [Address(RVA = "0x1D66080", Offset = "0x1D64A80", VA = "0x181D66080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A4 token=0x60042A4 RVA=0x1D66080"); }
    }

    [Token(Token = "0x17000A7F")]
    public Collider CameraCollider
    {
        [Token(Token = "0x60042A5")]
        [Address(RVA = "0x1D660A0", Offset = "0x1D64AA0", VA = "0x181D660A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A5 token=0x60042A5 RVA=0x1D660A0"); }
    }

    [Token(Token = "0x60042A6")]
    [Address(RVA = "0x1D660C0", Offset = "0x1D64AC0", VA = "0x181D660C0")]
    public void Init(Collider playerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A6 token=0x60042A6 RVA=0x1D660C0");
    }

    [Token(Token = "0x60042A7")]
    [Address(RVA = "0x1D66270", Offset = "0x1D64C70", VA = "0x181D66270")]
    public void IgnoreCollider(Collider collider, bool ignore = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A7 token=0x60042A7 RVA=0x1D66270");
    }

    [Token(Token = "0x60042A8")]
    [Address(RVA = "0x1D66470", Offset = "0x1D64E70", VA = "0x181D66470")]
    public bool IsHeadCollider(Collider colliderForCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A8 token=0x60042A8 RVA=0x1D66470");
    }

    [Token(Token = "0x60042A9")]
    [Address(RVA = "0x1D66600", Offset = "0x1D65000", VA = "0x181D66600")]
    public void SetCollider(EExtrusionCollider colliderIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A9 token=0x60042A9 RVA=0x1D66600");
    }

    [Token(Token = "0x60042AA")]
    [Address(RVA = "0x1D66650", Offset = "0x1D65050", VA = "0x181D66650")]
    public void On()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042AA token=0x60042AA RVA=0x1D66650");
    }

    [Token(Token = "0x60042AB")]
    [Address(RVA = "0x1D66B50", Offset = "0x1D65550", VA = "0x181D66B50")]
    public Vector3 GetOffsetXZ()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042AB token=0x60042AB RVA=0x1D66B50");
    }

    [Token(Token = "0x60042AC")]
    [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
    public Vector3 GetOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042AC token=0x60042AC RVA=0x1B05210");
    }

    [Token(Token = "0x60042AD")]
    [Address(RVA = "0x1D66B70", Offset = "0x1D65570", VA = "0x181D66B70")]
    public void Off()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042AD token=0x60042AD RVA=0x1D66B70");
    }

    [Token(Token = "0x60042AE")]
    [Address(RVA = "0x1D66D00", Offset = "0x1D65700", VA = "0x181D66D00")]
    public void Calculate(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042AE token=0x60042AE RVA=0x1D66D00");
    }

    [Token(Token = "0x60042AF")]
    [Address(RVA = "0x1D66D70", Offset = "0x1D65770", VA = "0x181D66D70")]
    private void UpdateProneColliderPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042AF token=0x60042AF RVA=0x1D66D70");
    }

    [Token(Token = "0x60042B0")]
    [Address(RVA = "0x1D67010", Offset = "0x1D65A10", VA = "0x181D67010")]
    public void Calculate(Vector3 motion, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042B0 token=0x60042B0 RVA=0x1D67010");
    }

    [Token(Token = "0x60042B1")]
    [Address(RVA = "0x1D67270", Offset = "0x1D65C70", VA = "0x181D67270")]
    public void ExtrudeCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042B1 token=0x60042B1 RVA=0x1D67270");
    }

    [Token(Token = "0x60042B2")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlayerOverlapManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042B2 token=0x60042B2 RVA=0x6C3700");
    }
}
