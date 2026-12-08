// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.AmbientLightStructure;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Attributes;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x200019F")]
public class PbrSky : IPbrSky, ISky, IFeature, ISunLight
{
    [Token(Token = "0x20001A0")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000C94")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<PbrSkySettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000C80")]
    [FieldOffset(Offset = "0x10")]
    private readonly SkyVolumeValues _sky;

    [Token(Token = "0x4000C81")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<PbrSkySettings> _lighting;

    [Token(Token = "0x4000C82")]
    [FieldOffset(Offset = "0x20")]
    private JobHandle _harmonicsHandle;

    [Token(Token = "0x4000C83")]
    [FieldOffset(Offset = "0x30")]
    private NativeArray<PbrSkyAmbient> _harmonicsResult;

    [Token(Token = "0x4000C84")]
    [FieldOffset(Offset = "0x40")]
    private ScatteringValues _scatteringValues;

    [Token(Token = "0x4000C85")]
    [FieldOffset(Offset = "0x90")]
    private ColorValues _colorValues;

    [Token(Token = "0x4000C86")]
    [FieldOffset(Offset = "0x12C")]
    private LightSourcesValues _lightSourcesValues;

    [Token(Token = "0x4000C87")]
    [FieldOffset(Offset = "0x178")]
    private AtmosphereValues _atmosphereValues;

    [Token(Token = "0x4000C88")]
    [FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private readonly PbrSkyProfile Profile__BackingField;

    [Token(Token = "0x4000C89")]
    [FieldOffset(Offset = "0x198")]
    [CompilerGenerated]
    private Vector3 SunDirection__BackingField;

    [Token(Token = "0x4000C8A")]
    [FieldOffset(Offset = "0x1A4")]
    [CompilerGenerated]
    private float SunVisibility__BackingField;

    [Token(Token = "0x4000C8B")]
    [FieldOffset(Offset = "0x1A8")]
    [CompilerGenerated]
    private float ClearSky__BackingField;

    [Token(Token = "0x4000C8C")]
    [FieldOffset(Offset = "0x1AC")]
    [CompilerGenerated]
    private bool IsDay__BackingField;

    [Token(Token = "0x4000C8D")]
    [FieldOffset(Offset = "0x1B0")]
    [CompilerGenerated]
    private float LevelRotation__BackingField;

    [Token(Token = "0x4000C8E")]
    [FieldOffset(Offset = "0x1B4")]
    [CompilerGenerated]
    private Vector3 MoonDirection__BackingField;

    [Token(Token = "0x4000C8F")]
    [FieldOffset(Offset = "0x1C0")]
    [CompilerGenerated]
    private float Fogginess__BackingField;

    [Token(Token = "0x4000C90")]
    [FieldOffset(Offset = "0x1C8")]
    [CompilerGenerated]
    private Light Sun__BackingField;

    [Token(Token = "0x4000C91")]
    [FieldOffset(Offset = "0x1D0")]
    [CompilerGenerated]
    private SphericalHarmonicsContainer HarmonicsContainer__BackingField;

    [Token(Token = "0x4000C92")]
    [FieldOffset(Offset = "0x2A8")]
    [CompilerGenerated]
    private SunValues SunValues__BackingField;

    [Token(Token = "0x4000C93")]
    [FieldOffset(Offset = "0x2F4")]
    [CompilerGenerated]
    private MoonValues MoonValues__BackingField;

    [Token(Token = "0x170004C0")]
    public PbrSkyProfile Profile
    {
        [Token(Token = "0x6000B3C")]
        [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B3C nativeRVA=0x809990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170004C1")]
    [Observable]
    public Vector3 SunDirection
    {
        [Token(Token = "0x6000B3D")]
        [Address(RVA = "0x4B0AC00", Offset = "0x4B09600", VA = "0x184B0AC00", Slot = "9")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B3D token=0x6000B3D RVA=0x4B0AC00"); }
        [Token(Token = "0x6000B3E")]
        [Address(RVA = "0x4B0AC20", Offset = "0x4B09620", VA = "0x184B0AC20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B3E token=0x6000B3E RVA=0x4B0AC20"); }
    }

    [Token(Token = "0x170004C2")]
    [Observable]
    public float SunVisibility
    {
        [Token(Token = "0x6000B3F")]
        [Address(RVA = "0x1098020", Offset = "0x1096A20", VA = "0x181098020", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B3F nativeRVA=0x1098020.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SunVisibility__BackingField;
        }
        [Token(Token = "0x6000B40")]
        [Address(RVA = "0x4B0AC40", Offset = "0x4B09640", VA = "0x184B0AC40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000B40 nativeRVA=0x4B0AC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.SunVisibility__BackingField = value;
        }
    }

    [Token(Token = "0x170004C3")]
    [Observable]
    public float ClearSky
    {
        [Token(Token = "0x6000B41")]
        [Address(RVA = "0x4B0AC50", Offset = "0x4B09650", VA = "0x184B0AC50", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B41 nativeRVA=0x4B0AC50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ClearSky__BackingField;
        }
        [Token(Token = "0x6000B42")]
        [Address(RVA = "0x4B0AC60", Offset = "0x4B09660", VA = "0x184B0AC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000B42 nativeRVA=0x4B0AC60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.ClearSky__BackingField = value;
        }
    }

    [Token(Token = "0x170004C4")]
    [Observable]
    public bool IsDay
    {
        [Token(Token = "0x6000B43")]
        [Address(RVA = "0x4B0AC70", Offset = "0x4B09670", VA = "0x184B0AC70", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B43 nativeRVA=0x4B0AC70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsDay__BackingField;
        }
        [Token(Token = "0x6000B44")]
        [Address(RVA = "0x4B0AC80", Offset = "0x4B09680", VA = "0x184B0AC80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000B44 nativeRVA=0x4B0AC80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsDay__BackingField = value;
        }
    }

    [Token(Token = "0x170004C5")]
    [Observable]
    public float LevelRotation
    {
        [Token(Token = "0x6000B45")]
        [Address(RVA = "0x10B93C0", Offset = "0x10B7DC0", VA = "0x1810B93C0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B45 nativeRVA=0x10B93C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LevelRotation__BackingField;
        }
        [Token(Token = "0x6000B46")]
        [Address(RVA = "0x1F2C110", Offset = "0x1F2AB10", VA = "0x181F2C110", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000B46 nativeRVA=0x1F2C110.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.LevelRotation__BackingField = value;
        }
    }

    [Token(Token = "0x170004C6")]
    [Observable]
    public Vector3 MoonDirection
    {
        [Token(Token = "0x6000B47")]
        [Address(RVA = "0x4B0AC90", Offset = "0x4B09690", VA = "0x184B0AC90")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B47 token=0x6000B47 RVA=0x4B0AC90"); }
        [Token(Token = "0x6000B48")]
        [Address(RVA = "0x4B0ACB0", Offset = "0x4B096B0", VA = "0x184B0ACB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B48 token=0x6000B48 RVA=0x4B0ACB0"); }
    }

    [Token(Token = "0x170004C7")]
    [Observable]
    public float Cloudiness
    {
        [Token(Token = "0x6000B49")]
        [Address(RVA = "0x4B0ACD0", Offset = "0x4B096D0", VA = "0x184B0ACD0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B49 token=0x6000B49 RVA=0x4B0ACD0"); }
    }

    [Token(Token = "0x170004C8")]
    [Observable]
    public float Fogginess
    {
        [Token(Token = "0x6000B4A")]
        [Address(RVA = "0x10DD690", Offset = "0x10DC090", VA = "0x1810DD690", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B4A nativeRVA=0x10DD690.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Fogginess__BackingField;
        }
        [Token(Token = "0x6000B4B")]
        [Address(RVA = "0x4B0AD30", Offset = "0x4B09730", VA = "0x184B0AD30", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000B4B nativeRVA=0x4B0AD30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Fogginess__BackingField = value;
        }
    }

    [Token(Token = "0x170004C9")]
    [Observable]
    public Light Sun
    {
        [Token(Token = "0x6000B4C")]
        [Address(RVA = "0x809C10", Offset = "0x808610", VA = "0x180809C10", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B4C nativeRVA=0x809C10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Sun__BackingField;
        }
        [Token(Token = "0x6000B4D")]
        [Address(RVA = "0x809C20", Offset = "0x808620", VA = "0x180809C20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B4D token=0x6000B4D RVA=0x809C20"); }
    }

    [Token(Token = "0x170004CA")]
    [Observable]
    [UsedImplicitly]
    internal string CycleLog
    {
        [Token(Token = "0x6000B4E")]
        [Address(RVA = "0x4B0AD40", Offset = "0x4B09740", VA = "0x184B0AD40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B4E token=0x6000B4E RVA=0x4B0AD40"); }
    }

    [Token(Token = "0x170004CB")]
    public Color AmbientColor
    {
        [Token(Token = "0x6000B4F")]
        [Address(RVA = "0x4B0ADA0", Offset = "0x4B097A0", VA = "0x184B0ADA0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B4F token=0x6000B4F RVA=0x4B0ADA0"); }
    }

    [Token(Token = "0x170004CC")]
    public SphericalHarmonicsContainer HarmonicsContainer
    {
        [Token(Token = "0x6000B50")]
        [Address(RVA = "0x4B0ADB0", Offset = "0x4B097B0", VA = "0x184B0ADB0", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B50 token=0x6000B50 RVA=0x4B0ADB0"); }
        [Token(Token = "0x6000B51")]
        [Address(RVA = "0x4B0AE40", Offset = "0x4B09840", VA = "0x184B0AE40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B51 token=0x6000B51 RVA=0x4B0AE40"); }
    }

    [Token(Token = "0x170004CD")]
    public SunValues SunValues
    {
        [Token(Token = "0x6000B52")]
        [Address(RVA = "0x4B0AEC0", Offset = "0x4B098C0", VA = "0x184B0AEC0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B52 token=0x6000B52 RVA=0x4B0AEC0"); }
        [Token(Token = "0x6000B53")]
        [Address(RVA = "0x4B0AF10", Offset = "0x4B09910", VA = "0x184B0AF10")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B53 token=0x6000B53 RVA=0x4B0AF10"); }
    }

    [Token(Token = "0x170004CE")]
    public MoonValues MoonValues
    {
        [Token(Token = "0x6000B54")]
        [Address(RVA = "0x4B0AF60", Offset = "0x4B09960", VA = "0x184B0AF60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B54 token=0x6000B54 RVA=0x4B0AF60"); }
        [Token(Token = "0x6000B55")]
        [Address(RVA = "0x4B0AFA0", Offset = "0x4B099A0", VA = "0x184B0AFA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B55 token=0x6000B55 RVA=0x4B0AFA0"); }
    }

    [Token(Token = "0x170004CF")]
    public VolumeValue<SkySettings> VolumeValue
    {
        [Token(Token = "0x6000B56")]
        [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B56 token=0x6000B56 RVA=0xC93B80"); }
    }

    [Token(Token = "0x170004D0")]
    public VolumeValue<PbrSkySettings> Lighting
    {
        [Token(Token = "0x6000B57")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000B57 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lighting;
        }
    }

    [Token(Token = "0x170004D1")]
    private VolumeValue<Color> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ESunColor
    {
        [Token(Token = "0x6000B58")]
        [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B58 token=0x6000B58 RVA=0xC93BA0"); }
    }

    [Token(Token = "0x170004D2")]
    private VolumeValue<Color> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ELightColor
    {
        [Token(Token = "0x6000B59")]
        [Address(RVA = "0xB5A6B0", Offset = "0xB590B0", VA = "0x180B5A6B0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B59 token=0x6000B59 RVA=0xB5A6B0"); }
    }

    [Token(Token = "0x170004D3")]
    private VolumeValue<float> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ESunIntensity
    {
        [Token(Token = "0x6000B5A")]
        [Address(RVA = "0x277D120", Offset = "0x277BB20", VA = "0x18277D120", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5A token=0x6000B5A RVA=0x277D120"); }
    }

    [Token(Token = "0x170004D4")]
    private VolumeValue<float> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ESunShadowStrength
    {
        [Token(Token = "0x6000B5B")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5B token=0x6000B5B RVA=0xD5D320"); }
    }

    [Token(Token = "0x6000B5C")]
    [Address(RVA = "0x4B0AFE0", Offset = "0x4B099E0", VA = "0x184B0AFE0")]
    public PbrSky(PbrSkyProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5C token=0x6000B5C RVA=0x4B0AFE0");
    }

    [Token(Token = "0x6000B5D")]
    [Address(RVA = "0x4B0B8D0", Offset = "0x4B0A2D0", VA = "0x184B0B8D0", Slot = "23")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5D token=0x6000B5D RVA=0x4B0B8D0");
    }

    [Token(Token = "0x6000B5E")]
    [Address(RVA = "0x809C20", Offset = "0x808620", VA = "0x180809C20", Slot = "18")]
    public void ProvideSun(Light sun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5E token=0x6000B5E RVA=0x809C20");
    }

    [Token(Token = "0x6000B5F")]
    [Address(RVA = "0x4B0BA70", Offset = "0x4B0A470", VA = "0x184B0BA70", Slot = "19")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5F token=0x6000B5F RVA=0x4B0BA70");
    }

    [Token(Token = "0x6000B60")]
    [Address(RVA = "0x4B0BAE0", Offset = "0x4B0A4E0", VA = "0x184B0BAE0", Slot = "21")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B60 token=0x6000B60 RVA=0x4B0BAE0");
    }

    [Token(Token = "0x6000B61")]
    [Address(RVA = "0x4B0C7C0", Offset = "0x4B0B1C0", VA = "0x184B0C7C0", Slot = "22")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B61 token=0x6000B61 RVA=0x4B0C7C0");
    }

    [Token(Token = "0x6000B62")]
    [Address(RVA = "0x4B0CBD0", Offset = "0x4B0B5D0", VA = "0x184B0CBD0")]
    private void ScheduleHarmonics(in HarmonicValues harmonicValues, in LightSourcesValues lightSourcesValues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B62 token=0x6000B62 RVA=0x4B0CBD0");
    }

    [Token(Token = "0x6000B63")]
    [Address(RVA = "0x4B0D200", Offset = "0x4B0BC00", VA = "0x184B0D200")]
    private void UpdateShaderParams(
        in ScatteringValues scatteringValues,
        in ColorValues colorValues,
        in LightSourcesValues dirs,
        in AtmosphereValues atmosphere
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B63 token=0x6000B63 RVA=0x4B0D200");
    }

    [Token(Token = "0x6000B64")]
    [Address(RVA = "0x4B0EB50", Offset = "0x4B0D550", VA = "0x184B0EB50")]
    private void UpdateSun(in LightSourcesValues lightSourcesValues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B64 token=0x6000B64 RVA=0x4B0EB50");
    }
}
