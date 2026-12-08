// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.HiZGpuCullingStructure;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000300")]
public sealed class Details : IDetails, IRenderStackObjectHost<DetailAuthoring>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x40013F7")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<DetailsRenderer> _renderers;

    [Token(Token = "0x40013F8")]
    [FieldOffset(Offset = "0x18")]
    private readonly DetailsResources _resources;

    [Token(Token = "0x40013F9")]
    [FieldOffset(Offset = "0x20")]
    private readonly DetailResidency _residency;

    [Token(Token = "0x40013FA")]
    [FieldOffset(Offset = "0x28")]
    private readonly DetailShadowDrawer _shadowDrawer;

    [Token(Token = "0x40013FB")]
    [FieldOffset(Offset = "0x30")]
    private IHiZGpuCulling _hiZ;

    [Token(Token = "0x40013FC")]
    [FieldOffset(Offset = "0x38")]
    private DetailsRenderer _streamingRenderer;

    [Token(Token = "0x40013FD")]
    [FieldOffset(Offset = "0x40")]
    private DetailsRenderer _shadowRenderer;

    [Token(Token = "0x40013FE")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _tramplePosition;

    [Token(Token = "0x40013FF")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 _trampleDirection;

    [Token(Token = "0x4001400")]
    [FieldOffset(Offset = "0x60")]
    private int _trampleFrame;

    [Token(Token = "0x4001401")]
    [FieldOffset(Offset = "0x64")]
    private bool _castShadows;

    [Token(Token = "0x4001402")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly DetailsProfile Profile__BackingField;

    [Token(Token = "0x4001403")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly bool HasMotion__BackingField;

    [Token(Token = "0x170007A8")]
    public DetailsProfile Profile
    {
        [Token(Token = "0x6001423")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001423 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170007A9")]
    public bool CastShadows
    {
        [Token(Token = "0x6001424")]
        [Address(RVA = "0x4B95DB0", Offset = "0x4B947B0", VA = "0x184B95DB0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001424 token=0x6001424 RVA=0x4B95DB0"); }
        [Token(Token = "0x6001425")]
        [Address(RVA = "0xDACE60", Offset = "0xDAB860", VA = "0x180DACE60", Slot = "5")]
        set
        {
            // Reimplemented token=0x06001425 nativeRVA=0xDACE60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this._castShadows = value;
        }
    }

    [Token(Token = "0x170007AA")]
    internal DetailsResources Resources
    {
        [Token(Token = "0x6001426")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001426 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resources;
        }
    }

    [Token(Token = "0x170007AB")]
    internal IHiZGpuCulling HiZ
    {
        [Token(Token = "0x6001427")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001427 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hiZ;
        }
    }

    [Token(Token = "0x170007AC")]
    internal bool HasMotion
    {
        [Token(Token = "0x6001428")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001428 nativeRVA=0x1194870.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HasMotion__BackingField;
        }
    }

    [Token(Token = "0x170007AD")]
    internal bool IsInitialized
    {
        [Token(Token = "0x6001429")]
        [Address(RVA = "0x8BBBD0", Offset = "0x8BA5D0", VA = "0x1808BBBD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001429 token=0x6001429 RVA=0x8BBBD0"); }
    }

    [Token(Token = "0x170007AE")]
    internal DetailsDebugInfo DebugInfo
    {
        [Token(Token = "0x600142A")]
        [Address(RVA = "0x4B95DE0", Offset = "0x4B947E0", VA = "0x184B95DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142A token=0x600142A RVA=0x4B95DE0"); }
    }

    [Token(Token = "0x600142B")]
    [Address(RVA = "0x4B962F0", Offset = "0x4B94CF0", VA = "0x184B962F0")]
    public Details(DetailsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142B token=0x600142B RVA=0x4B962F0");
    }

    [Token(Token = "0x600142C")]
    [Address(RVA = "0x4B967E0", Offset = "0x4B951E0", VA = "0x184B967E0", Slot = "7")]
    public void Register(DetailAuthoring authoring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142C token=0x600142C RVA=0x4B967E0");
    }

    [Token(Token = "0x600142D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Unregister(DetailAuthoring authoring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142D token=0x600142D RVA=0x6C2000");
    }

    [Token(Token = "0x600142E")]
    [Address(RVA = "0x4B967E0", Offset = "0x4B951E0", VA = "0x184B967E0", Slot = "9")]
    public void Changed(DetailAuthoring authoring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142E token=0x600142E RVA=0x4B967E0");
    }

    [Token(Token = "0x600142F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142F token=0x600142F RVA=0x6C2000");
    }

    [Token(Token = "0x6001430")]
    [Address(RVA = "0x4B96960", Offset = "0x4B95360", VA = "0x184B96960")]
    internal void RegisterRenderer(DetailsRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001430 token=0x6001430 RVA=0x4B96960");
    }

    [Token(Token = "0x6001431")]
    [Address(RVA = "0x4B96CE0", Offset = "0x4B956E0", VA = "0x184B96CE0")]
    internal void UnregisterRenderer(DetailsRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001431 token=0x6001431 RVA=0x4B96CE0");
    }

    [Token(Token = "0x6001432")]
    [Address(RVA = "0x4B96DF0", Offset = "0x4B957F0", VA = "0x184B96DF0", Slot = "6")]
    public void SetTrample(Vector3 position, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001432 token=0x6001432 RVA=0x4B96DF0");
    }

    [Token(Token = "0x6001433")]
    [Address(RVA = "0x4B96E60", Offset = "0x4B95860", VA = "0x184B96E60", Slot = "14")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001433 token=0x6001433 RVA=0x4B96E60");
    }

    [Token(Token = "0x6001434")]
    [Address(RVA = "0x4B96F10", Offset = "0x4B95910", VA = "0x184B96F10", Slot = "13")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001434 token=0x6001434 RVA=0x4B96F10");
    }

    [Token(Token = "0x6001435")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001435 token=0x6001435 RVA=0x6C2000");
    }

    [Token(Token = "0x6001436")]
    [Address(RVA = "0x4B96F90", Offset = "0x4B95990", VA = "0x184B96F90", Slot = "16")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001436 token=0x6001436 RVA=0x4B96F90");
    }

    [Token(Token = "0x6001437")]
    [Address(RVA = "0x4B97470", Offset = "0x4B95E70", VA = "0x184B97470", Slot = "17")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001437 token=0x6001437 RVA=0x4B97470");
    }

    [Token(Token = "0x6001438")]
    [Address(RVA = "0x4B97580", Offset = "0x4B95F80", VA = "0x184B97580")]
    private DetailsRenderer GetShadowRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001438 token=0x6001438 RVA=0x4B97580");
    }

    [Token(Token = "0x6001439")]
    [Address(RVA = "0x4B976B0", Offset = "0x4B960B0", VA = "0x184B976B0")]
    private DetailsRenderer GetStreamingRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001439 token=0x6001439 RVA=0x4B976B0");
    }

    [Token(Token = "0x600143A")]
    [Address(RVA = "0x4B977E0", Offset = "0x4B961E0", VA = "0x184B977E0")]
    public void RenderShadows(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143A token=0x600143A RVA=0x4B977E0");
    }
}
