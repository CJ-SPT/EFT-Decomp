// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x2001392")]
public abstract class ParticleForceField : MonoBehaviour
{
    [Token(Token = "0x2001393")]
    protected struct GetForceParameters
    {
        [Token(Token = "0x4007821")]
        [FieldOffset(Offset = "0x0")]
        public float distanceToForceFieldCenterSqr;

        [Token(Token = "0x4007822")]
        [FieldOffset(Offset = "0x4")]
        public Vector3 scaledDirectionToForceFieldCenter;

        [Token(Token = "0x4007823")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 particlePosition;
    }

    [Token(Token = "0x400780E")]
    [FieldOffset(Offset = "0x20")]
    [Header("Common Controls")]
    [Tooltip("Force field spherical range.")]
    public float radius;

    [Token(Token = "0x400780F")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Maximum baseline force.")]
    public float force;

    [Token(Token = "0x4007810")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Internal force field position offset.")]
    public Vector3 center;

    [Token(Token = "0x4007811")]
    [FieldOffset(Offset = "0x34")]
    private float _radius;

    [Token(Token = "0x4007812")]
    [FieldOffset(Offset = "0x38")]
    private float radiusSqr;

    [Token(Token = "0x4007813")]
    [FieldOffset(Offset = "0x3C")]
    private float forceDeltaTime;

    [Token(Token = "0x4007814")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 transformPosition;

    [Token(Token = "0x4007815")]
    [FieldOffset(Offset = "0x50")]
    private float[] particleSystemExternalForcesMultipliers;

    [Token(Token = "0x4007816")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("Force scale as determined by distance to individual particles.")]
    public AnimationCurve forceOverDistance;

    [Token(Token = "0x4007817")]
    [FieldOffset(Offset = "0x60")]
    private ParticleSystem particleSystem;

    [Token(Token = "0x4007818")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip(
        "If nothing no particle systems are assigned, this force field will operate globally on ALL particle systems in the scene (NOT recommended).\n\nIf attached to a particle system, the force field will operate only on that system.\n\nIf specific particle systems are assigned, then the force field will operate on those systems only, even if attached to a particle system."
    )]
    public List<ParticleSystem> _particleSystems;

    [Token(Token = "0x4007819")]
    [FieldOffset(Offset = "0x70")]
    private int particleSystemsCount;

    [Token(Token = "0x400781A")]
    [FieldOffset(Offset = "0x78")]
    private List<ParticleSystem> particleSystems;

    [Token(Token = "0x400781B")]
    [FieldOffset(Offset = "0x80")]
    private ParticleSystem.Particle[][] particleSystemParticles;

    [Token(Token = "0x400781C")]
    [FieldOffset(Offset = "0x88")]
    private ParticleSystem.MainModule[] particleSystemMainModules;

    [Token(Token = "0x400781D")]
    [FieldOffset(Offset = "0x90")]
    private Renderer[] particleSystemRenderers;

    [Token(Token = "0x400781E")]
    [FieldOffset(Offset = "0x98")]
    protected ParticleSystem currentParticleSystem;

    [Token(Token = "0x400781F")]
    [FieldOffset(Offset = "0xA0")]
    protected GetForceParameters parameters;

    [Token(Token = "0x4007820")]
    [FieldOffset(Offset = "0xBC")]
    [Tooltip(
        "If TRUE, update even if target particle system(s) are invisible/offscreen.\n\nIf FALSE, update only if particles of the target system(s) are visible/onscreen."
    )]
    public bool alwaysUpdate;

    [Token(Token = "0x170012C7")]
    public float scaledRadius
    {
        [Token(Token = "0x6007ED4")]
        [Address(RVA = "0x230D0C0", Offset = "0x230BAC0", VA = "0x18230D0C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ED4 token=0x6007ED4 RVA=0x230D0C0"); }
    }

    [Token(Token = "0x6007ED5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ED5 token=0x6007ED5 RVA=0x6C2000");
    }

    [Token(Token = "0x6007ED6")]
    [Address(RVA = "0x2314B80", Offset = "0x2313580", VA = "0x182314B80", Slot = "5")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ED6 token=0x6007ED6 RVA=0x2314B80");
    }

    [Token(Token = "0x6007ED7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void PerParticleSystemSetup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ED7 token=0x6007ED7 RVA=0x6C2000");
    }

    [Token(Token = "0x6007ED8")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "7")]
    protected virtual Vector3 GetForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ED8 token=0x6007ED8 RVA=0x6E30E0");
    }

    [Token(Token = "0x6007ED9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ED9 token=0x6007ED9 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EDA")]
    [Address(RVA = "0x2314C10", Offset = "0x2313610", VA = "0x182314C10")]
    public void AddParticleSystem(ParticleSystem particleSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EDA token=0x6007EDA RVA=0x2314C10");
    }

    [Token(Token = "0x6007EDB")]
    [Address(RVA = "0x2314C70", Offset = "0x2313670", VA = "0x182314C70")]
    public void RemoveParticleSystem(ParticleSystem particleSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EDB token=0x6007EDB RVA=0x2314C70");
    }

    [Token(Token = "0x6007EDC")]
    [Address(RVA = "0x2314CD0", Offset = "0x23136D0", VA = "0x182314CD0", Slot = "9")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EDC token=0x6007EDC RVA=0x2314CD0");
    }

    [Token(Token = "0x6007EDD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EDD token=0x6007EDD RVA=0x6C2000");
    }

    [Token(Token = "0x6007EDE")]
    [Address(RVA = "0x230EE80", Offset = "0x230D880", VA = "0x18230EE80", Slot = "10")]
    protected virtual void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EDE token=0x6007EDE RVA=0x230EE80");
    }

    [Token(Token = "0x6007EDF")]
    [Address(RVA = "0x2316870", Offset = "0x2315270", VA = "0x182316870")]
    protected ParticleForceField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EDF token=0x6007EDF RVA=0x2316870");
    }
}
