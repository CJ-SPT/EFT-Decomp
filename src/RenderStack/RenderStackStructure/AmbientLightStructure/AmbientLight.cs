// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using RenderStackStructure.SsrStructure;
using RenderStackStructure.WettingStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.AmbientLightStructure;

[Token(Token = "0x200036E")]
public class AmbientLight : IFeature
{
    [Token(Token = "0x40016F1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int EftAmbientId;

    [Token(Token = "0x40016F2")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ShcId;

    [Token(Token = "0x40016F3")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int[] ShaIds;

    [Token(Token = "0x40016F4")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int[] ShbIds;

    [Token(Token = "0x40016F5")]
    [FieldOffset(Offset = "0x10")]
    private ISky _sky;

    [Token(Token = "0x40016F6")]
    [FieldOffset(Offset = "0x18")]
    private IScreenSpaceReflections _screenSpaceReflections;

    [Token(Token = "0x40016F7")]
    [FieldOffset(Offset = "0x20")]
    private IWetting _wetting;

    [Token(Token = "0x40016F8")]
    [FieldOffset(Offset = "0x28")]
    private float _reflectionIntensity;

    [Token(Token = "0x40016F9")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly AmbientLightProfile Profile__BackingField;

    [Token(Token = "0x40016FA")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private SphericalHarmonicsL2 Harmonics__BackingField;

    [Token(Token = "0x40016FB")]
    [FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private Vector3 SunDirection__BackingField;

    [Token(Token = "0x17000879")]
    public AmbientLightProfile Profile
    {
        [Token(Token = "0x600171E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600171E nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x1700087A")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600171F")]
        [Address(RVA = "0xCA9C40", Offset = "0xCA8640", VA = "0x180CA9C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600171F token=0x600171F RVA=0xCA9C40"); }
    }

    [Token(Token = "0x1700087B")]
    public SphericalHarmonicsL2 Harmonics
    {
        [Token(Token = "0x6001720")]
        [Address(RVA = "0x4A5AE60", Offset = "0x4A59860", VA = "0x184A5AE60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001720 token=0x6001720 RVA=0x4A5AE60"); }
        [Token(Token = "0x6001721")]
        [Address(RVA = "0x4A5AEB0", Offset = "0x4A598B0", VA = "0x184A5AEB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001721 token=0x6001721 RVA=0x4A5AEB0"); }
    }

    [Token(Token = "0x1700087C")]
    public Vector3 SunDirection
    {
        [Token(Token = "0x6001722")]
        [Address(RVA = "0x1FAF7F0", Offset = "0x1FAE1F0", VA = "0x181FAF7F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001722 token=0x6001722 RVA=0x1FAF7F0"); }
        [Token(Token = "0x6001723")]
        [Address(RVA = "0x1FAF810", Offset = "0x1FAE210", VA = "0x181FAF810")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001723 token=0x6001723 RVA=0x1FAF810"); }
    }

    [Token(Token = "0x1700087D")]
    public float ReflectionIntensity
    {
        [Token(Token = "0x6001724")]
        [Address(RVA = "0x4A5AF00", Offset = "0x4A59900", VA = "0x184A5AF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001724 token=0x6001724 RVA=0x4A5AF00"); }
    }

    [Token(Token = "0x6001725")]
    [Address(RVA = "0x4A5B040", Offset = "0x4A59A40", VA = "0x184A5B040")]
    public AmbientLight(AmbientLightProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001725 token=0x6001725 RVA=0x4A5B040");
    }

    [Token(Token = "0x6001726")]
    [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
    public void SetReflectionIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001726 token=0x6001726 RVA=0x8BCB60");
    }

    [Token(Token = "0x6001727")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001727 token=0x6001727 RVA=0x6C2000");
    }

    [Token(Token = "0x6001728")]
    [Address(RVA = "0x4A5B0B0", Offset = "0x4A59AB0", VA = "0x184A5B0B0", Slot = "5")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001728 token=0x6001728 RVA=0x4A5B0B0");
    }

    [Token(Token = "0x6001729")]
    [Address(RVA = "0x4A5B250", Offset = "0x4A59C50", VA = "0x184A5B250", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001729 token=0x6001729 RVA=0x4A5B250");
    }

    [Token(Token = "0x600172A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172A token=0x600172A RVA=0x6C2000");
    }

    [Token(Token = "0x600172B")]
    [Address(RVA = "0x4A5B2C0", Offset = "0x4A59CC0", VA = "0x184A5B2C0", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172B token=0x600172B RVA=0x4A5B2C0");
    }

    [Token(Token = "0x600172C")]
    [Address(RVA = "0x4A5B430", Offset = "0x4A59E30", VA = "0x184A5B430")]
    private void UpdateSh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172C token=0x600172C RVA=0x4A5B430");
    }

    [Token(Token = "0x600172D")]
    [Address(RVA = "0x4A5B940", Offset = "0x4A5A340", VA = "0x184A5B940")]
    private Color GetColorTop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172D token=0x600172D RVA=0x4A5B940");
    }

    [Token(Token = "0x600172E")]
    [Address(RVA = "0x4A5BD00", Offset = "0x4A5A700", VA = "0x184A5BD00")]
    static AmbientLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600172E token=0x600172E RVA=0x4A5BD00");
    }
}
