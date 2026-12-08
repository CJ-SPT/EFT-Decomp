// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x2001389")]
public abstract class ParticleAffector : MonoBehaviour
{
    [Token(Token = "0x200138A")]
    protected struct GetForceParameters
    {
        [Token(Token = "0x40077DB")]
        [FieldOffset(Offset = "0x0")]
        public float distanceToAffectorCenterSqr;

        [Token(Token = "0x40077DC")]
        [FieldOffset(Offset = "0x4")]
        public Vector3 scaledDirectionToAffectorCenter;

        [Token(Token = "0x40077DD")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 particlePosition;
    }

    [Token(Token = "0x40077C8")]
    [FieldOffset(Offset = "0x20")]
    [Header("Common Controls")]
    public float radius;

    [Token(Token = "0x40077C9")]
    [FieldOffset(Offset = "0x24")]
    public float force;

    [Token(Token = "0x40077CA")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 offset;

    [Token(Token = "0x40077CB")]
    [FieldOffset(Offset = "0x34")]
    private float _radius;

    [Token(Token = "0x40077CC")]
    [FieldOffset(Offset = "0x38")]
    private float radiusSqr;

    [Token(Token = "0x40077CD")]
    [FieldOffset(Offset = "0x3C")]
    private float forceDeltaTime;

    [Token(Token = "0x40077CE")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 transformPosition;

    [Token(Token = "0x40077CF")]
    [FieldOffset(Offset = "0x50")]
    private float[] particleSystemExternalForcesMultipliers;

    [Token(Token = "0x40077D0")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve scaleForceByDistance;

    [Token(Token = "0x40077D1")]
    [FieldOffset(Offset = "0x60")]
    private ParticleSystem particleSystem;

    [Token(Token = "0x40077D2")]
    [FieldOffset(Offset = "0x68")]
    public List<ParticleSystem> _particleSystems;

    [Token(Token = "0x40077D3")]
    [FieldOffset(Offset = "0x70")]
    private int particleSystemsCount;

    [Token(Token = "0x40077D4")]
    [FieldOffset(Offset = "0x78")]
    private List<ParticleSystem> particleSystems;

    [Token(Token = "0x40077D5")]
    [FieldOffset(Offset = "0x80")]
    private ParticleSystem.Particle[][] particleSystemParticles;

    [Token(Token = "0x40077D6")]
    [FieldOffset(Offset = "0x88")]
    private ParticleSystem.MainModule[] particleSystemMainModules;

    [Token(Token = "0x40077D7")]
    [FieldOffset(Offset = "0x90")]
    private Renderer[] particleSystemRenderers;

    [Token(Token = "0x40077D8")]
    [FieldOffset(Offset = "0x98")]
    protected ParticleSystem currentParticleSystem;

    [Token(Token = "0x40077D9")]
    [FieldOffset(Offset = "0xA0")]
    protected GetForceParameters parameters;

    [Token(Token = "0x40077DA")]
    [FieldOffset(Offset = "0xBC")]
    public bool alwaysUpdate;

    [Token(Token = "0x170012C6")]
    public float scaledRadius
    {
        [Token(Token = "0x6007E9E")]
        [Address(RVA = "0x230D0C0", Offset = "0x230BAC0", VA = "0x18230D0C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E9E token=0x6007E9E RVA=0x230D0C0"); }
    }

    [Token(Token = "0x6007E9F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E9F token=0x6007E9F RVA=0x6C2000");
    }

    [Token(Token = "0x6007EA0")]
    [Address(RVA = "0x230D190", Offset = "0x230BB90", VA = "0x18230D190", Slot = "5")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA0 token=0x6007EA0 RVA=0x230D190");
    }

    [Token(Token = "0x6007EA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void PerParticleSystemSetup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA1 token=0x6007EA1 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EA2")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "7")]
    protected virtual Vector3 GetForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA2 token=0x6007EA2 RVA=0x6E30E0");
    }

    [Token(Token = "0x6007EA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA3 token=0x6007EA3 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EA4")]
    [Address(RVA = "0x230D220", Offset = "0x230BC20", VA = "0x18230D220")]
    public void AddParticleSystem(ParticleSystem particleSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA4 token=0x6007EA4 RVA=0x230D220");
    }

    [Token(Token = "0x6007EA5")]
    [Address(RVA = "0x230D280", Offset = "0x230BC80", VA = "0x18230D280")]
    public void RemoveParticleSystem(ParticleSystem particleSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA5 token=0x6007EA5 RVA=0x230D280");
    }

    [Token(Token = "0x6007EA6")]
    [Address(RVA = "0x230D2E0", Offset = "0x230BCE0", VA = "0x18230D2E0", Slot = "9")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA6 token=0x6007EA6 RVA=0x230D2E0");
    }

    [Token(Token = "0x6007EA7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA7 token=0x6007EA7 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EA8")]
    [Address(RVA = "0x230EE80", Offset = "0x230D880", VA = "0x18230EE80", Slot = "10")]
    protected virtual void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA8 token=0x6007EA8 RVA=0x230EE80");
    }

    [Token(Token = "0x6007EA9")]
    [Address(RVA = "0x230F070", Offset = "0x230DA70", VA = "0x18230F070")]
    protected ParticleAffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EA9 token=0x6007EA9 RVA=0x230F070");
    }
}
