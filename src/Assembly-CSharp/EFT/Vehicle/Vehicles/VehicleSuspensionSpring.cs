// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle.Vehicles;

[Token(Token = "0x2003228")]
public class VehicleSuspensionSpring : MonoBehaviour
{
    [Token(Token = "0x401042D")]
    [FieldOffset(Offset = "0x20")]
    public Rigidbody rb;

    [Token(Token = "0x401042E")]
    [FieldOffset(Offset = "0x28")]
    public float restLenght;

    [Token(Token = "0x401042F")]
    [FieldOffset(Offset = "0x2C")]
    public float springTravel;

    [Token(Token = "0x4010430")]
    [FieldOffset(Offset = "0x30")]
    public float springStiffness;

    [Token(Token = "0x4010431")]
    [FieldOffset(Offset = "0x34")]
    public float damperStiffness;

    [Token(Token = "0x4010432")]
    [FieldOffset(Offset = "0x38")]
    private float minLenght;

    [Token(Token = "0x4010433")]
    [FieldOffset(Offset = "0x3C")]
    private float maxLenght;

    [Token(Token = "0x4010434")]
    [FieldOffset(Offset = "0x40")]
    private float lastLenghr;

    [Token(Token = "0x4010435")]
    [FieldOffset(Offset = "0x44")]
    private float springLenght;

    [Token(Token = "0x4010436")]
    [FieldOffset(Offset = "0x48")]
    private float springVelocity;

    [Token(Token = "0x4010437")]
    [FieldOffset(Offset = "0x4C")]
    private float springForce;

    [Token(Token = "0x4010438")]
    [FieldOffset(Offset = "0x50")]
    private float damperForce;

    [Token(Token = "0x4010439")]
    [FieldOffset(Offset = "0x54")]
    private float inertiaOffset;

    [Token(Token = "0x401043A")]
    [FieldOffset(Offset = "0x58")]
    public float wheelRadius;

    [Token(Token = "0x401043B")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private Vector3 SuspensionForce__BackingField;

    [Token(Token = "0x170030DE")]
    public Vector3 SuspensionForce
    {
        [Token(Token = "0x6013095")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013095 token=0x6013095 RVA=0xEDC830"); }
        [Token(Token = "0x6013096")]
        [Address(RVA = "0x11F2140", Offset = "0x11F0B40", VA = "0x1811F2140")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013096 token=0x6013096 RVA=0x11F2140"); }
    }

    [Token(Token = "0x6013097")]
    [Address(RVA = "0x11F2150", Offset = "0x11F0B50", VA = "0x1811F2150")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013097 token=0x6013097 RVA=0x11F2150");
    }

    [Token(Token = "0x6013098")]
    [Address(RVA = "0x11F2150", Offset = "0x11F0B50", VA = "0x1811F2150")]
    public void CalculateBaseParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013098 token=0x6013098 RVA=0x11F2150");
    }

    [Token(Token = "0x6013099")]
    [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
    public void SetOffset(float offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013099 token=0x6013099 RVA=0xE7E6E0");
    }

    [Token(Token = "0x601309A")]
    [Address(RVA = "0x11F2170", Offset = "0x11F0B70", VA = "0x1811F2170")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601309A token=0x601309A RVA=0x11F2170");
    }

    [Token(Token = "0x601309B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public VehicleSuspensionSpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601309B token=0x601309B RVA=0x6C3700");
    }
}
