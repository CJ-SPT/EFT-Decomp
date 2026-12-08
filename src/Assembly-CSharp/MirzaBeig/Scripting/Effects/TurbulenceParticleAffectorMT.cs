// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Serializable]
[Token(Token = "0x2001387")]
public class TurbulenceParticleAffectorMT : MonoBehaviour
{
    [Token(Token = "0x40077B6")]
    [FieldOffset(Offset = "0x20")]
    public float force;

    [Token(Token = "0x40077B7")]
    [FieldOffset(Offset = "0x24")]
    public float speed;

    [Token(Token = "0x40077B8")]
    [FieldOffset(Offset = "0x28")]
    private ParticleSystem particleSystem;

    [Token(Token = "0x40077B9")]
    [FieldOffset(Offset = "0x30")]
    private ParticleSystem.Particle[] particles;

    [Token(Token = "0x40077BA")]
    [FieldOffset(Offset = "0x38")]
    private float randomX;

    [Token(Token = "0x40077BB")]
    [FieldOffset(Offset = "0x3C")]
    private float randomY;

    [Token(Token = "0x40077BC")]
    [FieldOffset(Offset = "0x40")]
    private float randomZ;

    [Token(Token = "0x40077BD")]
    [FieldOffset(Offset = "0x44")]
    private float offsetX;

    [Token(Token = "0x40077BE")]
    [FieldOffset(Offset = "0x48")]
    private float offsetY;

    [Token(Token = "0x40077BF")]
    [FieldOffset(Offset = "0x4C")]
    private float offsetZ;

    [Token(Token = "0x40077C0")]
    [FieldOffset(Offset = "0x50")]
    private float deltaTime;

    [Token(Token = "0x40077C1")]
    [FieldOffset(Offset = "0x58")]
    private Thread t;

    [Token(Token = "0x40077C2")]
    [FieldOffset(Offset = "0x60")]
    private readonly object locker;

    [Token(Token = "0x40077C3")]
    [FieldOffset(Offset = "0x68")]
    private bool processing;

    [Token(Token = "0x40077C4")]
    [FieldOffset(Offset = "0x69")]
    private bool isDoneAssigning;

    [Token(Token = "0x6007E8B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E8B token=0x6007E8B RVA=0x6C2000");
    }

    [Token(Token = "0x6007E8C")]
    [Address(RVA = "0x2309720", Offset = "0x2308120", VA = "0x182309720")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E8C token=0x6007E8C RVA=0x2309720");
    }

    [Token(Token = "0x6007E8D")]
    [Address(RVA = "0x2309A10", Offset = "0x2308410", VA = "0x182309A10")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E8D token=0x6007E8D RVA=0x2309A10");
    }

    [Token(Token = "0x6007E8E")]
    [Address(RVA = "0x230A050", Offset = "0x2308A50", VA = "0x18230A050")]
    private void process()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E8E token=0x6007E8E RVA=0x230A050");
    }

    [Token(Token = "0x6007E8F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E8F token=0x6007E8F RVA=0x6C2000");
    }

    [Token(Token = "0x6007E90")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E90 token=0x6007E90 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E91")]
    [Address(RVA = "0x230A420", Offset = "0x2308E20", VA = "0x18230A420")]
    public TurbulenceParticleAffectorMT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E91 token=0x6007E91 RVA=0x230A420");
    }
}
