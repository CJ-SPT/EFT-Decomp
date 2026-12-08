// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Serializable]
[Token(Token = "0x2001386")]
public class ParticleAffectorMT : MonoBehaviour
{
    [Token(Token = "0x40077A7")]
    [FieldOffset(Offset = "0x20")]
    public float force;

    [Token(Token = "0x40077A8")]
    [FieldOffset(Offset = "0x24")]
    public float speed;

    [Token(Token = "0x40077A9")]
    [FieldOffset(Offset = "0x28")]
    private ParticleSystem particleSystem;

    [Token(Token = "0x40077AA")]
    [FieldOffset(Offset = "0x30")]
    private ParticleSystem.Particle[] particles;

    [Token(Token = "0x40077AB")]
    [FieldOffset(Offset = "0x38")]
    private float randomX;

    [Token(Token = "0x40077AC")]
    [FieldOffset(Offset = "0x3C")]
    private float randomY;

    [Token(Token = "0x40077AD")]
    [FieldOffset(Offset = "0x40")]
    private float randomZ;

    [Token(Token = "0x40077AE")]
    [FieldOffset(Offset = "0x44")]
    private float offsetX;

    [Token(Token = "0x40077AF")]
    [FieldOffset(Offset = "0x48")]
    private float offsetY;

    [Token(Token = "0x40077B0")]
    [FieldOffset(Offset = "0x4C")]
    private float offsetZ;

    [Token(Token = "0x40077B1")]
    [FieldOffset(Offset = "0x50")]
    private float deltaTime;

    [Token(Token = "0x40077B2")]
    [FieldOffset(Offset = "0x58")]
    private Thread t;

    [Token(Token = "0x40077B3")]
    [FieldOffset(Offset = "0x60")]
    private readonly object locker;

    [Token(Token = "0x40077B4")]
    [FieldOffset(Offset = "0x68")]
    private bool processing;

    [Token(Token = "0x40077B5")]
    [FieldOffset(Offset = "0x69")]
    private bool isDoneAssigning;

    [Token(Token = "0x6007E84")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E84 token=0x6007E84 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E85")]
    [Address(RVA = "0x2308940", Offset = "0x2307340", VA = "0x182308940")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E85 token=0x6007E85 RVA=0x2308940");
    }

    [Token(Token = "0x6007E86")]
    [Address(RVA = "0x2308C30", Offset = "0x2307630", VA = "0x182308C30")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E86 token=0x6007E86 RVA=0x2308C30");
    }

    [Token(Token = "0x6007E87")]
    [Address(RVA = "0x2309270", Offset = "0x2307C70", VA = "0x182309270")]
    private void process()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E87 token=0x6007E87 RVA=0x2309270");
    }

    [Token(Token = "0x6007E88")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E88 token=0x6007E88 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E89")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E89 token=0x6007E89 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E8A")]
    [Address(RVA = "0x2309640", Offset = "0x2308040", VA = "0x182309640")]
    public ParticleAffectorMT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E8A token=0x6007E8A RVA=0x2309640");
    }
}
