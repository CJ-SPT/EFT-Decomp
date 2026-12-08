// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.BlastGangExplosion;

[Token(Token = "0x200036B")]
public sealed class BlastGangExplosion : IFeature
{
    [Token(Token = "0x40016E8")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Material, int> _instances;

    [Token(Token = "0x40016E9")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<Material> _order;

    [Token(Token = "0x40016EA")]
    [FieldOffset(Offset = "0x20")]
    private bool _disposed;

    [Token(Token = "0x40016EB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly BlastGangExplosionProfile Profile__BackingField;

    [Token(Token = "0x40016EC")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_Changed;

    [Token(Token = "0x17000875")]
    public BlastGangExplosionProfile Profile
    {
        [Token(Token = "0x6001708")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001708 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000876")]
    public bool HasParticles
    {
        [Token(Token = "0x600170B")]
        [Address(RVA = "0x4A599D0", Offset = "0x4A583D0", VA = "0x184A599D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170B token=0x600170B RVA=0x4A599D0"); }
    }

    [Token(Token = "0x1400001D")]
    public event Action Changed
    {
        [Token(Token = "0x6001709")]
        [Address(RVA = "0x4A597F0", Offset = "0x4A581F0", VA = "0x184A597F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001709 token=0x6001709 RVA=0x4A597F0"); }
        [Token(Token = "0x600170A")]
        [Address(RVA = "0x4A598E0", Offset = "0x4A582E0", VA = "0x184A598E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170A token=0x600170A RVA=0x4A598E0"); }
    }

    [Token(Token = "0x600170C")]
    [Address(RVA = "0x4A59B50", Offset = "0x4A58550", VA = "0x184A59B50")]
    public BlastGangExplosion(BlastGangExplosionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170C token=0x600170C RVA=0x4A59B50");
    }

    [Token(Token = "0x600170D")]
    [Address(RVA = "0x4A59D20", Offset = "0x4A58720", VA = "0x184A59D20")]
    public void Add(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170D token=0x600170D RVA=0x4A59D20");
    }

    [Token(Token = "0x600170E")]
    [Address(RVA = "0x4A59F00", Offset = "0x4A58900", VA = "0x184A59F00")]
    public void Update(Material material, int particleCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170E token=0x600170E RVA=0x4A59F00");
    }

    [Token(Token = "0x600170F")]
    [Address(RVA = "0x4A5A080", Offset = "0x4A58A80", VA = "0x184A5A080")]
    public void Remove(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600170F token=0x600170F RVA=0x4A5A080");
    }

    [Token(Token = "0x6001710")]
    [Address(RVA = "0x4A5A120", Offset = "0x4A58B20", VA = "0x184A5A120")]
    public void Draw(CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001710 token=0x6001710 RVA=0x4A5A120");
    }

    [Token(Token = "0x6001711")]
    [Address(RVA = "0x4A5A390", Offset = "0x4A58D90", VA = "0x184A5A390", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001711 token=0x6001711 RVA=0x4A5A390");
    }

    [Token(Token = "0x6001712")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001712 token=0x6001712 RVA=0x6C2000");
    }

    [Token(Token = "0x6001713")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001713 token=0x6001713 RVA=0x6C2000");
    }

    [Token(Token = "0x6001714")]
    [Address(RVA = "0x4A5A450", Offset = "0x4A58E50", VA = "0x184A5A450", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001714 token=0x6001714 RVA=0x4A5A450");
    }
}
