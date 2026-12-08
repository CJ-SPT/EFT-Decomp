// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.CameraControl;
using EFT.Settings.Graphics;
using EFT.SpeedTree;
using EFT.VolumePropagation.Rendering;
using Il2CppDummyDll;
using Prism.Utils;
using RenderStackStructure.PrecipitationOcclusionStructure;
using Systems.Effects;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000890")]
[AddComponentMenu("Scripts/Game/Components/LevelSettings")]
public class LevelSettings : MonoBehaviour, ICameraSettings
{
    [Token(Token = "0x2000891")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass80_0
    {
        [Token(Token = "0x40031CF")]
        [FieldOffset(Offset = "0x10")]
        public ESeason season;

        [Token(Token = "0x6003CAD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass80_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CAD token=0x6003CAD RVA=0x6C2000");
        }

        [Token(Token = "0x6003CAE")]
        [Address(RVA = "0x1CCF4B0", Offset = "0x1CCDEB0", VA = "0x181CCF4B0")]
        internal bool _003CFindPrecipitationObstacles_003Eb__0(PrecipitationObstacleGroup group)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CAE token=0x6003CAE RVA=0x1CCF4B0");
        }
    }

    [Token(Token = "0x2000892")]
    [CompilerGenerated]
    private sealed class _003CStart_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40031D0")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40031D1")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40031D2")]
        [FieldOffset(Offset = "0x20")]
        public LevelSettings _003C_003E4__this;

        [Token(Token = "0x170009CD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003CB2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB2 token=0x6003CB2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009CE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003CB4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB4 token=0x6003CB4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003CAF")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStart_003Ed__77(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CAF token=0x6003CAF RVA=0x6C2010");
        }

        [Token(Token = "0x6003CB0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB0 token=0x6003CB0 RVA=0x6C2000");
        }

        [Token(Token = "0x6003CB1")]
        [Address(RVA = "0x1CCF5A0", Offset = "0x1CCDFA0", VA = "0x181CCF5A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB1 token=0x6003CB1 RVA=0x1CCF5A0");
        }

        [Token(Token = "0x6003CB3")]
        [Address(RVA = "0x1CCF930", Offset = "0x1CCE330", VA = "0x181CCF930", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB3 token=0x6003CB3 RVA=0x1CCF930");
        }
    }

    [Token(Token = "0x4003192")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _useTimeOfYear;

    [Token(Token = "0x4003193")]
    [FieldOffset(Offset = "0x21")]
    [SerializeField]
    private ESeason _timeOfYear;

    [Token(Token = "0x4003194")]
    [FieldOffset(Offset = "0x28")]
    public CommonGraphicsSettings Common;

    [Token(Token = "0x4003195")]
    [FieldOffset(Offset = "0x30")]
    public HysteresisFilter HysteresisFilter;

    [Token(Token = "0x4003196")]
    [FieldOffset(Offset = "0x38")]
    public PrismPreset PrismPresetPrefab;

    [Token(Token = "0x4003197")]
    [FieldOffset(Offset = "0x40")]
    public Cubemap StaticSkyAtmosphere;

    [Token(Token = "0x4003198")]
    [FieldOffset(Offset = "0x48")]
    public Material StaticSkyDomeMaterial;

    [Token(Token = "0x4003199")]
    [FieldOffset(Offset = "0x50")]
    public Effects EffectContainerPrefab;

    [Token(Token = "0x400319A")]
    [FieldOffset(Offset = "0x58")]
    private IEnumerable<TreeWind> allTreeWind;

    [Token(Token = "0x400319B")]
    [FieldOffset(Offset = "0x60")]
    public Material skybox;

    [Token(Token = "0x400319C")]
    [FieldOffset(Offset = "0x68")]
    public bool DisableEffects;

    [Token(Token = "0x400319D")]
    [FieldOffset(Offset = "0x6C")]
    public Bounds RainBounds;

    [Token(Token = "0x400319E")]
    [FieldOffset(Offset = "0x84")]
    [Header("Ambient")]
    public AmbientMode AmbientMode;

    [Token(Token = "0x400319F")]
    [FieldOffset(Offset = "0x88")]
    public Color SkyColor;

    [Token(Token = "0x40031A0")]
    [FieldOffset(Offset = "0x98")]
    public Color EquatorColor;

    [Token(Token = "0x40031A1")]
    [FieldOffset(Offset = "0xA8")]
    public Color GroundColor;

    [Token(Token = "0x40031A2")]
    [FieldOffset(Offset = "0xB8")]
    public float AmbientIntensity;

    [Token(Token = "0x40031A3")]
    [FieldOffset(Offset = "0xBC")]
    [Header("NightVisionAmbient")]
    public Color NightVisionSkyColor;

    [Token(Token = "0x40031A4")]
    [FieldOffset(Offset = "0xCC")]
    public Color NightVisionEquatorColor;

    [Token(Token = "0x40031A5")]
    [FieldOffset(Offset = "0xDC")]
    public Color NightVisionGroundColor;

    [Token(Token = "0x40031A6")]
    [FieldOffset(Offset = "0xEC")]
    public float NightVisionAmbientIntensity;

    [Token(Token = "0x40031A7")]
    [FieldOffset(Offset = "0xF0")]
    [Space]
    [SerializeField]
    private Color _minSmokeAmbientColor;

    [Token(Token = "0x40031A8")]
    [FieldOffset(Offset = "0x100")]
    public float SSRFactor;

    [Token(Token = "0x40031A9")]
    [FieldOffset(Offset = "0x104")]
    [Header("Fog")]
    public bool fog;

    [Token(Token = "0x40031AA")]
    [FieldOffset(Offset = "0x108")]
    public Color fogColor;

    [Token(Token = "0x40031AB")]
    [FieldOffset(Offset = "0x118")]
    public float fogDensity;

    [Token(Token = "0x40031AC")]
    [FieldOffset(Offset = "0x11C")]
    public float fogEndDistance;

    [Token(Token = "0x40031AD")]
    [FieldOffset(Offset = "0x120")]
    public FogMode fogMode;

    [Token(Token = "0x40031AE")]
    [FieldOffset(Offset = "0x124")]
    public float fogStartDistance;

    [Token(Token = "0x40031AF")]
    [FieldOffset(Offset = "0x128")]
    [Header("Sun")]
    public Color SunColor;

    [Token(Token = "0x40031B0")]
    [FieldOffset(Offset = "0x138")]
    public float SunScratchesIntensity;

    [Token(Token = "0x40031B1")]
    [FieldOffset(Offset = "0x13C")]
    public float SunShaftsIntensity;

    [Token(Token = "0x40031B2")]
    [FieldOffset(Offset = "0x140")]
    public float SunShaftsDensity;

    [Token(Token = "0x40031B3")]
    [FieldOffset(Offset = "0x144")]
    public bool SunLensFlares;

    [Token(Token = "0x40031B4")]
    [FieldOffset(Offset = "0x145")]
    public bool SunBackGroung;

    [Token(Token = "0x40031B5")]
    [FieldOffset(Offset = "0x148")]
    public float LyingWater;

    [Token(Token = "0x40031B6")]
    [FieldOffset(Offset = "0x14C")]
    [Range(0f, 1f)]
    public float DirectionLightShadowForUnshadowedShaders;

    [Token(Token = "0x40031B7")]
    [FieldOffset(Offset = "0x150")]
    public float DistantShadowOffset;

    [Token(Token = "0x40031B8")]
    [FieldOffset(Offset = "0x154")]
    public float DistantShadowFarPlane;

    [Token(Token = "0x40031B9")]
    [FieldOffset(Offset = "0x158")]
    [Header("Scattering")]
    [Range(0f, 1f)]
    public float HeightFalloff;

    [Token(Token = "0x40031BA")]
    [FieldOffset(Offset = "0x15C")]
    public float ZeroLevel;

    [Token(Token = "0x40031BB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _directionLightShadow;

    [Token(Token = "0x40031BC")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _waterLevel;

    [Token(Token = "0x40031BD")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _topHorizontSkyColor;

    [Token(Token = "0x40031BE")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _minAmbientColor;

    [Token(Token = "0x40031BF")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _SSRFactorId;

    [Token(Token = "0x40031C0")]
    [FieldOffset(Offset = "0x160")]
    [Header("Compass")]
    [SerializeField]
    [Range(0f, 360f)]
    private float _northDirection;

    [Token(Token = "0x40031C1")]
    [FieldOffset(Offset = "0x164")]
    [SerializeField]
    public Vector4 MaxMapTextureMemory;

    [Token(Token = "0x40031C2")]
    [FieldOffset(Offset = "0x174")]
    [CompilerGenerated]
    private AmbientType AmbientType__BackingField;

    [Token(Token = "0x40031C3")]
    [FieldOffset(Offset = "0x178")]
    private Action _antiAliasingBinding;

    [Token(Token = "0x40031C4")]
    [FieldOffset(Offset = "0x180")]
    private Color ambientLight_temp;

    [Token(Token = "0x40031C5")]
    [FieldOffset(Offset = "0x190")]
    private float flareStrength_temp;

    [Token(Token = "0x40031C6")]
    [FieldOffset(Offset = "0x194")]
    private bool fog_temp;

    [Token(Token = "0x40031C7")]
    [FieldOffset(Offset = "0x198")]
    private Color fogColor_temp;

    [Token(Token = "0x40031C8")]
    [FieldOffset(Offset = "0x1A8")]
    private float fogDensity_temp;

    [Token(Token = "0x40031C9")]
    [FieldOffset(Offset = "0x1AC")]
    private float fogEndDistance_temp;

    [Token(Token = "0x40031CA")]
    [FieldOffset(Offset = "0x1B0")]
    private FogMode fogMode_temp;

    [Token(Token = "0x40031CB")]
    [FieldOffset(Offset = "0x1B4")]
    private float fogStartDistance_temp;

    [Token(Token = "0x40031CC")]
    [FieldOffset(Offset = "0x1B8")]
    private float haloStrength_temp;

    [Token(Token = "0x40031CD")]
    [FieldOffset(Offset = "0x1C0")]
    private Material skybox_temp;

    [Token(Token = "0x40031CE")]
    [FieldOffset(Offset = "0x1C8")]
    [Space]
    [SerializeField]
    private VolumeRenderConfig _volumeRenderConfig;

    [Token(Token = "0x170009C6")]
    private PrismPreset EFT_002ECameraControl_002EICameraSettings_002EPrismPresetPrefab
    {
        [Token(Token = "0x6003C95")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "4")]
        get
        {
            // Reimplemented token=0x06003C95 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrismPresetPrefab;
        }
    }

    [Token(Token = "0x170009C7")]
    private bool EFT_002ECameraControl_002EICameraSettings_002EDisableEffects
    {
        [Token(Token = "0x6003C96")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06003C96 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisableEffects;
        }
    }

    [Token(Token = "0x170009C8")]
    protected bool isTaaHighEnabled
    {
        [Token(Token = "0x6003C97")]
        [Address(RVA = "0x1CCBC70", Offset = "0x1CCA670", VA = "0x181CCBC70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C97 token=0x6003C97 RVA=0x1CCBC70"); }
    }

    [Token(Token = "0x170009C9")]
    public AmbientType AmbientType
    {
        [Token(Token = "0x6003C98")]
        [Address(RVA = "0x1CCBD70", Offset = "0x1CCA770", VA = "0x181CCBD70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003C98 nativeRVA=0x1CCBD70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AmbientType__BackingField;
        }
        [Token(Token = "0x6003C99")]
        [Address(RVA = "0x1CCBD80", Offset = "0x1CCA780", VA = "0x181CCBD80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003C99 nativeRVA=0x1CCBD80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AmbientType__BackingField = value;
        }
    }

    [Token(Token = "0x170009CA")]
    public Vector3 NorthVector
    {
        [Token(Token = "0x6003C9A")]
        [Address(RVA = "0x1CCBD90", Offset = "0x1CCA790", VA = "0x181CCBD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C9A token=0x6003C9A RVA=0x1CCBD90"); }
    }

    [Token(Token = "0x170009CB")]
    public float NorthDirection
    {
        [Token(Token = "0x6003C9B")]
        [Address(RVA = "0x10DD590", Offset = "0x10DBF90", VA = "0x1810DD590")]
        get
        {
            // Reimplemented token=0x06003C9B nativeRVA=0x10DD590.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._northDirection;
        }
    }

    [Token(Token = "0x170009CC")]
    public VolumeRenderConfig VolumeRenderConfig
    {
        [Token(Token = "0x6003C9C")]
        [Address(RVA = "0x809C10", Offset = "0x808610", VA = "0x180809C10")]
        get
        {
            // Reimplemented token=0x06003C9C nativeRVA=0x809C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._volumeRenderConfig;
        }
    }

    [Token(Token = "0x6003C9D")]
    [Address(RVA = "0x1CCC020", Offset = "0x1CCAA20", VA = "0x181CCC020")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C9D token=0x6003C9D RVA=0x1CCC020");
    }

    [Token(Token = "0x6003C9E")]
    [Address(RVA = "0x1CCC1C0", Offset = "0x1CCABC0", VA = "0x181CCC1C0")]
    [IteratorStateMachine(typeof(_003CStart_003Ed__77))]
    private IEnumerator Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C9E token=0x6003C9E RVA=0x1CCC1C0");
    }

    [Token(Token = "0x6003C9F")]
    [Address(RVA = "0x1CCC260", Offset = "0x1CCAC60", VA = "0x181CCC260")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C9F token=0x6003C9F RVA=0x1CCC260");
    }

    [Token(Token = "0x6003CA0")]
    [Address(RVA = "0x1CCC420", Offset = "0x1CCAE20", VA = "0x181CCC420")]
    public ESeason GetTimeOfYear(ESeason fallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA0 token=0x6003CA0 RVA=0x1CCC420");
    }

    [Token(Token = "0x6003CA1")]
    [Address(RVA = "0x1CCC430", Offset = "0x1CCAE30", VA = "0x181CCC430")]
    public PrecipitationObstacleGroup FindPrecipitationObstacles(ESeason season)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA1 token=0x6003CA1 RVA=0x1CCC430");
    }

    [Token(Token = "0x6003CA2")]
    [Address(RVA = "0x1CCC550", Offset = "0x1CCAF50", VA = "0x181CCC550")]
    public void OnPostLoadingScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA2 token=0x6003CA2 RVA=0x1CCC550");
    }

    [Token(Token = "0x6003CA3")]
    [Address(RVA = "0x1CCC8F0", Offset = "0x1CCB2F0", VA = "0x181CCC8F0")]
    public void ApplySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA3 token=0x6003CA3 RVA=0x1CCC8F0");
    }

    [Token(Token = "0x6003CA4")]
    [Address(RVA = "0x1CCD140", Offset = "0x1CCBB40", VA = "0x181CCD140")]
    public void GetSceneParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA4 token=0x6003CA4 RVA=0x1CCD140");
    }

    [Token(Token = "0x6003CA5")]
    [Address(RVA = "0x1CCD5D0", Offset = "0x1CCBFD0", VA = "0x181CCD5D0")]
    private void OnTaaChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA5 token=0x6003CA5 RVA=0x1CCD5D0");
    }

    [Token(Token = "0x6003CA6")]
    [Address(RVA = "0x1CCD5E0", Offset = "0x1CCBFE0", VA = "0x181CCD5E0")]
    private void SetMotionVectorsToAllTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA6 token=0x6003CA6 RVA=0x1CCD5E0");
    }

    [Token(Token = "0x6003CA7")]
    [Address(RVA = "0x1CCDE30", Offset = "0x1CCC830", VA = "0x181CCDE30")]
    public void ApplyTreeWindSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA7 token=0x6003CA7 RVA=0x1CCDE30");
    }

    [Token(Token = "0x6003CA8")]
    [Address(RVA = "0x1CCEBD0", Offset = "0x1CCD5D0", VA = "0x181CCEBD0")]
    private void OnPreCullCallback(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA8 token=0x6003CA8 RVA=0x1CCEBD0");
    }

    [Token(Token = "0x6003CA9")]
    [Address(RVA = "0x1CCF050", Offset = "0x1CCDA50", VA = "0x181CCF050")]
    private void UnBindAntiAliasing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CA9 token=0x6003CA9 RVA=0x1CCF050");
    }

    [Token(Token = "0x6003CAA")]
    [Address(RVA = "0x1CCF0E0", Offset = "0x1CCDAE0", VA = "0x181CCF0E0")]
    public LevelSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CAA token=0x6003CAA RVA=0x1CCF0E0");
    }

    [Token(Token = "0x6003CAB")]
    [Address(RVA = "0x1CCF390", Offset = "0x1CCDD90", VA = "0x181CCF390")]
    static LevelSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CAB token=0x6003CAB RVA=0x1CCF390");
    }

    [Token(Token = "0x6003CAC")]
    [Address(RVA = "0x1CCD5D0", Offset = "0x1CCBFD0", VA = "0x181CCD5D0")]
    [CompilerGenerated]
    private void _003COnPostLoadingScene_003Eb__81_0(EAntialiasingMode x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CAC token=0x6003CAC RVA=0x1CCD5D0");
    }
}
