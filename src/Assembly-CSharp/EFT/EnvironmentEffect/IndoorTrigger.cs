// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.EnvironmentEffect;

[Token(Token = "0x20033AD")]
public class IndoorTrigger : MonoBehaviour, EnvironmentManagerBase.IAABB
{
    [Token(Token = "0x4010901")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public bool IsBunker;

    [Token(Token = "0x4010902")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public float FadeTime;

    [Token(Token = "0x4010903")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public float BunkerDepth;

    [Token(Token = "0x4010904")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    public float BunkerLowPass;

    [Token(Token = "0x4010905")]
    [FieldOffset(Offset = "0x30")]
    [Space(15f)]
    [SerializeField]
    public float ExposureSpeed;

    [Token(Token = "0x4010906")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    public float ExposureOffset;

    [Token(Token = "0x4010907")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public float RainVolume;

    [Token(Token = "0x4010908")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    public Bounds Bounds;

    [Token(Token = "0x4010909")]
    [FieldOffset(Offset = "0x0")]
    private static int _cachedLayers;

    [Token(Token = "0x401090A")]
    [FieldOffset(Offset = "0x54")]
    public int AreaAutoId;

    [Token(Token = "0x601398E")]
    [Address(RVA = "0x126E8C0", Offset = "0x126D2C0", VA = "0x18126E8C0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601398E token=0x601398E RVA=0x126E8C0");
    }

    [Token(Token = "0x601398F")]
    [Address(RVA = "0x126EA40", Offset = "0x126D440", VA = "0x18126EA40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601398F token=0x601398F RVA=0x126EA40");
    }

    [Token(Token = "0x6013990")]
    [Address(RVA = "0x126EB40", Offset = "0x126D540", VA = "0x18126EB40", Slot = "4")]
    public void Reinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013990 token=0x6013990 RVA=0x126EB40");
    }

    [Token(Token = "0x6013991")]
    [Address(RVA = "0x126F9D0", Offset = "0x126E3D0", VA = "0x18126F9D0", Slot = "5")]
    [CanBeNull]
    public IndoorTrigger Check(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013991 token=0x6013991 RVA=0x126F9D0");
    }

    [Token(Token = "0x6013992")]
    [Address(RVA = "0x126FB80", Offset = "0x126E580", VA = "0x18126FB80")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013992 token=0x6013992 RVA=0x126FB80");
    }

    [Token(Token = "0x6013993")]
    [Address(RVA = "0x126FF10", Offset = "0x126E910", VA = "0x18126FF10")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013993 token=0x6013993 RVA=0x126FF10");
    }

    [Token(Token = "0x6013994")]
    [Address(RVA = "0x12701A0", Offset = "0x126EBA0", VA = "0x1812701A0")]
    public IndoorTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013994 token=0x6013994 RVA=0x12701A0");
    }
}
