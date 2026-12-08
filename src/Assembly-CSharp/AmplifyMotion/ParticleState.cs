// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion;

[Token(Token = "0x20042EA")]
internal class ParticleState : MotionState
{
    [Token(Token = "0x20042EB")]
    protected class Particle
    {
        [Token(Token = "0x401596B")]
        [FieldOffset(Offset = "0x10")]
        public int refCount;

        [Token(Token = "0x401596C")]
        [FieldOffset(Offset = "0x14")]
        public Matrix3x4 prevLocalToWorld;

        [Token(Token = "0x401596D")]
        [FieldOffset(Offset = "0x44")]
        public Matrix3x4 currLocalToWorld;

        [Token(Token = "0x60195D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Particle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D7 token=0x60195D7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x401595D")]
    [FieldOffset(Offset = "0x30")]
    public ParticleSystem m_particleSystem;

    [Token(Token = "0x401595E")]
    [FieldOffset(Offset = "0x38")]
    public ParticleSystemRenderer m_renderer;

    [Token(Token = "0x401595F")]
    [FieldOffset(Offset = "0x40")]
    private Mesh m_mesh;

    [Token(Token = "0x4015960")]
    [FieldOffset(Offset = "0x48")]
    private ParticleSystem.RotationOverLifetimeModule rotationOverLifetime;

    [Token(Token = "0x4015961")]
    [FieldOffset(Offset = "0x50")]
    private ParticleSystem.RotationBySpeedModule rotationBySpeed;

    [Token(Token = "0x4015962")]
    [FieldOffset(Offset = "0x58")]
    private ParticleSystem.Particle[] m_particles;

    [Token(Token = "0x4015963")]
    [FieldOffset(Offset = "0x60")]
    private Dictionary<uint, Particle> m_particleDict;

    [Token(Token = "0x4015964")]
    [FieldOffset(Offset = "0x68")]
    private List<uint> m_listToRemove;

    [Token(Token = "0x4015965")]
    [FieldOffset(Offset = "0x70")]
    private Stack<Particle> m_particleStack;

    [Token(Token = "0x4015966")]
    [FieldOffset(Offset = "0x78")]
    private int m_capacity;

    [Token(Token = "0x4015967")]
    [FieldOffset(Offset = "0x80")]
    private MaterialDesc[] m_sharedMaterials;

    [Token(Token = "0x4015968")]
    [FieldOffset(Offset = "0x88")]
    private bool m_moved;

    [Token(Token = "0x4015969")]
    [FieldOffset(Offset = "0x89")]
    private bool m_wasVisible;

    [Token(Token = "0x401596A")]
    [FieldOffset(Offset = "0x0")]
    private static HashSet<AmplifyMotionObjectBase> m_uniqueWarnings;

    [Token(Token = "0x60195CE")]
    [Address(RVA = "0x1A4CDB0", Offset = "0x1A4B7B0", VA = "0x181A4CDB0")]
    public ParticleState(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195CE token=0x60195CE RVA=0x1A4CDB0");
    }

    [Token(Token = "0x60195CF")]
    [Address(RVA = "0x1A4D090", Offset = "0x1A4BA90", VA = "0x181A4D090")]
    private void IssueError(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195CF token=0x60195CF RVA=0x1A4D090");
    }

    [Token(Token = "0x60195D0")]
    [Address(RVA = "0x1A4D1C0", Offset = "0x1A4BBC0", VA = "0x181A4D1C0")]
    private Mesh CreateBillboardMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D0 token=0x60195D0 RVA=0x1A4D1C0");
    }

    [Token(Token = "0x60195D1")]
    [Address(RVA = "0x1A4D420", Offset = "0x1A4BE20", VA = "0x181A4D420")]
    private Mesh CreateStretchedBillboardMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D1 token=0x60195D1 RVA=0x1A4D420");
    }

    [Token(Token = "0x60195D2")]
    [Address(RVA = "0x1A4D690", Offset = "0x1A4C090", VA = "0x181A4D690", Slot = "4")]
    internal override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D2 token=0x60195D2 RVA=0x1A4D690");
    }

    [Token(Token = "0x60195D3")]
    [Address(RVA = "0x1A4DE60", Offset = "0x1A4C860", VA = "0x181A4DE60")]
    private void RemoveDeadParticles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D3 token=0x60195D3 RVA=0x1A4DE60");
    }

    [Token(Token = "0x60195D4")]
    [Address(RVA = "0x1A4E170", Offset = "0x1A4CB70", VA = "0x181A4E170", Slot = "7")]
    internal override void UpdateTransform(CommandBuffer updateCB, bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D4 token=0x60195D4 RVA=0x1A4E170");
    }

    [Token(Token = "0x60195D5")]
    [Address(RVA = "0x1A4F550", Offset = "0x1A4DF50", VA = "0x181A4F550", Slot = "8")]
    internal override void RenderVectors(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D5 token=0x60195D5 RVA=0x1A4F550");
    }

    [Token(Token = "0x60195D6")]
    [Address(RVA = "0x1A4FEC0", Offset = "0x1A4E8C0", VA = "0x181A4FEC0")]
    static ParticleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D6 token=0x60195D6 RVA=0x1A4FEC0");
    }
}
