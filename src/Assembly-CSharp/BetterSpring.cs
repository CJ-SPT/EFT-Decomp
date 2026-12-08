// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B66")]
public class BetterSpring
{
    [Token(Token = "0x400443F")]
    [FieldOffset(Offset = "0x10")]
    private Vector3 _pPos;

    [Token(Token = "0x4004440")]
    [FieldOffset(Offset = "0x1C")]
    private Vector3 _pVel;

    [Token(Token = "0x4004441")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Vector3 _equilibriumPos;

    [Token(Token = "0x4004442")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    public float _angularFrequency;

    [Token(Token = "0x4004443")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public float _dampingRatio;

    [Token(Token = "0x4004444")]
    private const float Epsilon = 0.0001f;

    [Token(Token = "0x4004445")]
    [FieldOffset(Offset = "0x3C")]
    private float _za;

    [Token(Token = "0x4004446")]
    [FieldOffset(Offset = "0x40")]
    private float _zb;

    [Token(Token = "0x4004447")]
    [FieldOffset(Offset = "0x44")]
    private float _z1;

    [Token(Token = "0x4004448")]
    [FieldOffset(Offset = "0x48")]
    private float _z2;

    [Token(Token = "0x4004449")]
    [FieldOffset(Offset = "0x4C")]
    private float _omegaZeta;

    [Token(Token = "0x400444A")]
    [FieldOffset(Offset = "0x50")]
    private float _alpha;

    [Token(Token = "0x17000C91")]
    public Vector3 Value
    {
        [Token(Token = "0x6005104")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005104 token=0x6005104 RVA=0xBDCA10"); }
    }

    [Token(Token = "0x17000C92")]
    public Vector3 EquilibriumPos
    {
        [Token(Token = "0x6005105")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005105 token=0x6005105 RVA=0xDC7230"); }
        [Token(Token = "0x6005106")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005106 token=0x6005106 RVA=0x1221C70"); }
    }

    [Token(Token = "0x60050FF")]
    [Address(RVA = "0x1E8C990", Offset = "0x1E8B390", VA = "0x181E8C990")]
    [ContextMenu("Runtime update")]
    public void Cache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050FF token=0x60050FF RVA=0x1E8C990");
    }

    [Token(Token = "0x6005100")]
    [Address(RVA = "0x1E8CA50", Offset = "0x1E8B450", VA = "0x181E8CA50")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005100 token=0x6005100 RVA=0x1E8CA50");
    }

    [Token(Token = "0x6005101")]
    [Address(RVA = "0x1E8CF50", Offset = "0x1E8B950", VA = "0x181E8CF50")]
    public void ApplyVelocity(Vector3 val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005101 token=0x6005101 RVA=0x1E8CF50");
    }

    [Token(Token = "0x6005102")]
    [Address(RVA = "0x1E8CF90", Offset = "0x1E8B990", VA = "0x181E8CF90")]
    public void ApplyVelocity(int comp, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005102 token=0x6005102 RVA=0x1E8CF90");
    }

    [Token(Token = "0x6005103")]
    [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
    public void ApplyPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005103 token=0x6005103 RVA=0x8220F0");
    }

    [Token(Token = "0x6005107")]
    [Address(RVA = "0x1E8CFD0", Offset = "0x1E8B9D0", VA = "0x181E8CFD0")]
    public BetterSpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005107 token=0x6005107 RVA=0x1E8CFD0");
    }
}
