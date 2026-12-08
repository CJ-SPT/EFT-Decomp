// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.RshgExplosionStructure;

[Token(Token = "0x2000175")]
public class RshgExplosion : IRshgExplosion, IFeature
{
    [Token(Token = "0x2000176")]
    [CompilerGenerated]
    private sealed class _003CProceed_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4000B7C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4000B7D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4000B7E")]
        [FieldOffset(Offset = "0x20")]
        public RshgExplosion _003C_003E4__this;

        [Token(Token = "0x4000B7F")]
        [FieldOffset(Offset = "0x28")]
        public IReadOnlyList<Vector3> edgeWorldPositions;

        [Token(Token = "0x4000B80")]
        [FieldOffset(Offset = "0x30")]
        public IReadOnlyList<Vector3> randomGridWorldPositions;

        [Token(Token = "0x17000435")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6000A2C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A2C token=0x6000A2C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000436")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6000A2E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A2E token=0x6000A2E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6000A29")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CProceed_003Ed__29(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A29 token=0x6000A29 RVA=0x6C2010");
        }

        [Token(Token = "0x6000A2A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A2A token=0x6000A2A RVA=0x6C2000");
        }

        [Token(Token = "0x6000A2B")]
        [Address(RVA = "0x4AFE0F0", Offset = "0x4AFCAF0", VA = "0x184AFE0F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A2B token=0x6000A2B RVA=0x4AFE0F0");
        }

        [Token(Token = "0x6000A2D")]
        [Address(RVA = "0x4AFE2D0", Offset = "0x4AFCCD0", VA = "0x184AFE2D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A2D token=0x6000A2D RVA=0x4AFE2D0");
        }
    }

    [Token(Token = "0x2000177")]
    [CompilerGenerated]
    private sealed class _003CRender_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4000B81")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4000B82")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4000B83")]
        [FieldOffset(Offset = "0x20")]
        public RshgExplosion _003C_003E4__this;

        [Token(Token = "0x4000B84")]
        [FieldOffset(Offset = "0x28")]
        private float _003Ctime_003E5__2;

        [Token(Token = "0x4000B85")]
        [FieldOffset(Offset = "0x2C")]
        private float _003Cintensity_003E5__3;

        [Token(Token = "0x17000437")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6000A32")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A32 token=0x6000A32 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000438")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6000A34")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A34 token=0x6000A34 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6000A2F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRender_003Ed__31(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A2F token=0x6000A2F RVA=0x6C2010");
        }

        [Token(Token = "0x6000A30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A30 token=0x6000A30 RVA=0x6C2000");
        }

        [Token(Token = "0x6000A31")]
        [Address(RVA = "0x4AFE310", Offset = "0x4AFCD10", VA = "0x184AFE310", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A31 token=0x6000A31 RVA=0x4AFE310");
        }

        [Token(Token = "0x6000A33")]
        [Address(RVA = "0x4AFE6D0", Offset = "0x4AFD0D0", VA = "0x184AFE6D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A33 token=0x6000A33 RVA=0x4AFE6D0");
        }
    }

    [Token(Token = "0x4000B6E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ParticleBufferId;

    [Token(Token = "0x4000B6F")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BlendId;

    [Token(Token = "0x4000B70")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ColorIntensity;

    [Token(Token = "0x4000B71")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int IndoorId;

    [Token(Token = "0x4000B72")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ThermalVisionColorId;

    [Token(Token = "0x4000B73")]
    [FieldOffset(Offset = "0x10")]
    private float _particleSize;

    [Token(Token = "0x4000B74")]
    [FieldOffset(Offset = "0x14")]
    private float _duration;

    [Token(Token = "0x4000B75")]
    [FieldOffset(Offset = "0x18")]
    private Gradient _gradient;

    [Token(Token = "0x4000B76")]
    [FieldOffset(Offset = "0x20")]
    private bool _particlesDirty;

    [Token(Token = "0x4000B77")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly RshgExplosionProfile Profile__BackingField;

    [Token(Token = "0x4000B78")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Material Material__BackingField;

    [Token(Token = "0x4000B79")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ComputeBuffer ParticleBuffer__BackingField;

    [Token(Token = "0x4000B7A")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly List<Particle> Particles__BackingField;

    [Token(Token = "0x4000B7B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsIndoor__BackingField;

    [Token(Token = "0x17000430")]
    public RshgExplosionProfile Profile
    {
        [Token(Token = "0x6000A17")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A17 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000431")]
    public Material Material
    {
        [Token(Token = "0x6000A18")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A18 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
    }

    [Token(Token = "0x17000432")]
    public ComputeBuffer ParticleBuffer
    {
        [Token(Token = "0x6000A19")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A19 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ParticleBuffer__BackingField;
        }
    }

    [Token(Token = "0x17000433")]
    public List<Particle> Particles
    {
        [Token(Token = "0x6000A1A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A1A nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Particles__BackingField;
        }
    }

    [Token(Token = "0x17000434")]
    public bool IsIndoor
    {
        [Token(Token = "0x6000A1B")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A1B nativeRVA=0x751BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsIndoor__BackingField;
        }
        [Token(Token = "0x6000A1C")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000A1C nativeRVA=0x751BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsIndoor__BackingField = value;
        }
    }

    [Token(Token = "0x6000A1D")]
    [Address(RVA = "0x4AFD0F0", Offset = "0x4AFBAF0", VA = "0x184AFD0F0")]
    public RshgExplosion(RshgExplosionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A1D token=0x6000A1D RVA=0x4AFD0F0");
    }

    [Token(Token = "0x6000A1E")]
    [Address(RVA = "0x4AFD460", Offset = "0x4AFBE60", VA = "0x184AFD460", Slot = "13")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A1E token=0x6000A1E RVA=0x4AFD460");
    }

    [Token(Token = "0x6000A1F")]
    [Address(RVA = "0x4AFD4D0", Offset = "0x4AFBED0", VA = "0x184AFD4D0", Slot = "9")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A1F token=0x6000A1F RVA=0x4AFD4D0");
    }

    [Token(Token = "0x6000A20")]
    [Address(RVA = "0x4AFD540", Offset = "0x4AFBF40", VA = "0x184AFD540", Slot = "6")]
    public void Launch(float particleSize, float duration, Gradient gradient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A20 token=0x6000A20 RVA=0x4AFD540");
    }

    [Token(Token = "0x6000A21")]
    [Address(RVA = "0x4AFD6B0", Offset = "0x4AFC0B0", VA = "0x184AFD6B0", Slot = "7")]
    [IteratorStateMachine(typeof(_003CProceed_003Ed__29))]
    public IEnumerator Proceed(IReadOnlyList<Vector3> edgeWorldPositions, IReadOnlyList<Vector3> randomGridWorldPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A21 token=0x6000A21 RVA=0x4AFD6B0");
    }

    [Token(Token = "0x6000A22")]
    [Address(RVA = "0x4AFD810", Offset = "0x4AFC210", VA = "0x184AFD810", Slot = "8")]
    public void DrawEdge(IReadOnlyList<Vector3> edgeWorldPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A22 token=0x6000A22 RVA=0x4AFD810");
    }

    [Token(Token = "0x6000A23")]
    [Address(RVA = "0x4AFDA90", Offset = "0x4AFC490", VA = "0x184AFDA90")]
    [IteratorStateMachine(typeof(_003CRender_003Ed__31))]
    private IEnumerator Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A23 token=0x6000A23 RVA=0x4AFDA90");
    }

    [Token(Token = "0x6000A24")]
    [Address(RVA = "0x4AFDB30", Offset = "0x4AFC530", VA = "0x184AFDB30")]
    private void SetupParticleCollection(IReadOnlyList<Vector3> edgeWorldPositions, IReadOnlyList<Vector3> randomGridWorldPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A24 token=0x6000A24 RVA=0x4AFDB30");
    }

    [Token(Token = "0x6000A25")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A25 token=0x6000A25 RVA=0x6C2000");
    }

    [Token(Token = "0x6000A26")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A26 token=0x6000A26 RVA=0x6C2000");
    }

    [Token(Token = "0x6000A27")]
    [Address(RVA = "0x4AFDF70", Offset = "0x4AFC970", VA = "0x184AFDF70")]
    internal void Upload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A27 token=0x6000A27 RVA=0x4AFDF70");
    }

    [Token(Token = "0x6000A28")]
    [Address(RVA = "0x4AFDFD0", Offset = "0x4AFC9D0", VA = "0x184AFDFD0")]
    static RshgExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A28 token=0x6000A28 RVA=0x4AFDFD0");
    }
}
