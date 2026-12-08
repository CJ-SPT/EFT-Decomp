// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D8D")]
public class HeatEmitter : MonoBehaviour
{
    [Token(Token = "0x4005225")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Bounds;

    [Token(Token = "0x4005226")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 Center;

    [Token(Token = "0x4005227")]
    [FieldOffset(Offset = "0x38")]
    [MinMaxVec2(0f, 3f, -1f)]
    public Vector2 LifetimeDelta;

    [Token(Token = "0x4005228")]
    [FieldOffset(Offset = "0x40")]
    [MinMaxVec2(0.01f, 1f, -1f)]
    public Vector2 Size;

    [Token(Token = "0x4005229")]
    [FieldOffset(Offset = "0x48")]
    public float IrradiationRate;

    [Token(Token = "0x400522A")]
    [FieldOffset(Offset = "0x4C")]
    public float HeatIncreasePerShot;

    [Token(Token = "0x400522B")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve CountByHeat;

    [Token(Token = "0x400522C")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve LifeTimeByHeat;

    [Token(Token = "0x400522D")]
    [FieldOffset(Offset = "0x60")]
    public float _heat;

    [Token(Token = "0x400522E")]
    [FieldOffset(Offset = "0x64")]
    private float _lastEmitTime;

    [Token(Token = "0x400522F")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 prevPos;

    [Token(Token = "0x4005230")]
    [FieldOffset(Offset = "0x74")]
    public float VelocityFactor;

    [Token(Token = "0x6005CFB")]
    [Address(RVA = "0x1FA4D60", Offset = "0x1FA3760", VA = "0x181FA4D60")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CFB token=0x6005CFB RVA=0x1FA4D60");
    }

    [Token(Token = "0x6005CFC")]
    [Address(RVA = "0x1FA4E40", Offset = "0x1FA3840", VA = "0x181FA4E40")]
    public void Emit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CFC token=0x6005CFC RVA=0x1FA4E40");
    }

    [Token(Token = "0x6005CFD")]
    [Address(RVA = "0x1FA5550", Offset = "0x1FA3F50", VA = "0x181FA5550")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CFD token=0x6005CFD RVA=0x1FA5550");
    }

    [Token(Token = "0x6005CFE")]
    [Address(RVA = "0x1FA56B0", Offset = "0x1FA40B0", VA = "0x181FA56B0")]
    public void OnShot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CFE token=0x6005CFE RVA=0x1FA56B0");
    }

    [Token(Token = "0x6005CFF")]
    [Address(RVA = "0x1FA56E0", Offset = "0x1FA40E0", VA = "0x181FA56E0")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CFF token=0x6005CFF RVA=0x1FA56E0");
    }

    [Token(Token = "0x6005D00")]
    [Address(RVA = "0x1FA5B00", Offset = "0x1FA4500", VA = "0x181FA5B00")]
    public HeatEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D00 token=0x6005D00 RVA=0x1FA5B00");
    }
}
