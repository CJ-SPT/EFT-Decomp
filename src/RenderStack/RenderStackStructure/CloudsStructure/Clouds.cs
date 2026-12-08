// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using RenderStackStructure.CloudsStructure.Rendering;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine.Rendering;

namespace RenderStackStructure.CloudsStructure;

[Token(Token = "0x200034E")]
public class Clouds : IClouds, IFeature
{
    [Token(Token = "0x4001632")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<CloudFeatureRenderer> _renderers;

    [Token(Token = "0x4001633")]
    [FieldOffset(Offset = "0x18")]
    private readonly SunCookieOwner _sunCookie;

    [Token(Token = "0x4001634")]
    [FieldOffset(Offset = "0x20")]
    private CloudLayer _cloudLayerSettings;

    [Token(Token = "0x4001635")]
    [FieldOffset(Offset = "0x28")]
    private CloudsResources _resources;

    [Token(Token = "0x4001636")]
    [FieldOffset(Offset = "0x30")]
    private CloudSharedRenderer _sharedRenderer;

    [Token(Token = "0x4001637")]
    [FieldOffset(Offset = "0x38")]
    private ISky _sky;

    [Token(Token = "0x4001638")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly CloudsProfile Profile__BackingField;

    [Token(Token = "0x17000836")]
    internal CloudsResources Resources
    {
        [Token(Token = "0x600164B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600164B nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resources;
        }
    }

    [Token(Token = "0x17000837")]
    public CloudsProfile Profile
    {
        [Token(Token = "0x600164C")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600164C nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000838")]
    public CloudLayer CloudLayerSettings
    {
        [Token(Token = "0x600164D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600164D nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cloudLayerSettings;
        }
    }

    [Token(Token = "0x600164E")]
    [Address(RVA = "0x4A4D090", Offset = "0x4A4BA90", VA = "0x184A4D090")]
    public Clouds(CloudsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600164E token=0x600164E RVA=0x4A4D090");
    }

    [Token(Token = "0x600164F")]
    [Address(RVA = "0x4A4D2A0", Offset = "0x4A4BCA0", VA = "0x184A4D2A0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600164F token=0x600164F RVA=0x4A4D2A0");
    }

    [Token(Token = "0x6001650")]
    [Address(RVA = "0x4A4D3A0", Offset = "0x4A4BDA0", VA = "0x184A4D3A0", Slot = "7")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001650 token=0x6001650 RVA=0x4A4D3A0");
    }

    [Token(Token = "0x6001651")]
    [Address(RVA = "0x4A4D450", Offset = "0x4A4BE50", VA = "0x184A4D450", Slot = "5")]
    public void ApplySettings(CloudLayer cloudLayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001651 token=0x6001651 RVA=0x4A4D450");
    }

    [Token(Token = "0x6001652")]
    [Address(RVA = "0x4A4D460", Offset = "0x4A4BE60", VA = "0x184A4D460", Slot = "6")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001652 token=0x6001652 RVA=0x4A4D460");
    }

    [Token(Token = "0x6001653")]
    [Address(RVA = "0x4A4D4D0", Offset = "0x4A4BED0", VA = "0x184A4D4D0")]
    internal void Register(CloudFeatureRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001653 token=0x6001653 RVA=0x4A4D4D0");
    }

    [Token(Token = "0x6001654")]
    [Address(RVA = "0x4A4D6C0", Offset = "0x4A4C0C0", VA = "0x184A4D6C0")]
    internal void RecordShadows(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001654 token=0x6001654 RVA=0x4A4D6C0");
    }

    [Token(Token = "0x6001655")]
    [Address(RVA = "0x4A4D700", Offset = "0x4A4C100", VA = "0x184A4D700")]
    internal void Unregister(CloudFeatureRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001655 token=0x6001655 RVA=0x4A4D700");
    }

    [Token(Token = "0x6001656")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001656 token=0x6001656 RVA=0x6C2000");
    }

    [Token(Token = "0x6001657")]
    [Address(RVA = "0x4A4D790", Offset = "0x4A4C190", VA = "0x184A4D790", Slot = "9")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001657 token=0x6001657 RVA=0x4A4D790");
    }

    [Token(Token = "0x6001658")]
    [Address(RVA = "0x4A4DAF0", Offset = "0x4A4C4F0", VA = "0x184A4DAF0")]
    private void CreateSharedObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001658 token=0x6001658 RVA=0x4A4DAF0");
    }

    [Token(Token = "0x6001659")]
    [Address(RVA = "0x4A4DC30", Offset = "0x4A4C630", VA = "0x184A4DC30")]
    private void ReleaseSharedObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001659 token=0x6001659 RVA=0x4A4DC30");
    }

    [Token(Token = "0x600165A")]
    [Address(RVA = "0x4A4DDE0", Offset = "0x4A4C7E0", VA = "0x184A4DDE0")]
    private void SetSettings(CloudLayer settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600165A token=0x600165A RVA=0x4A4DDE0");
    }
}
