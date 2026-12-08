// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.Effects;
using BSG.CameraEffects;
using EFT.Ballistics;
using EFT.GlobalEvents;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.BlendStructure;
using RenderStackStructure.ImageEffects.BloodOnScreenStructure;
using RenderStackStructure.ImageEffects.DeathFadeStructure;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.DigitalGlitchStructure;
using RenderStackStructure.ImageEffects.DoubleVisionStructure;
using RenderStackStructure.ImageEffects.EyeBurnStructure;
using RenderStackStructure.ImageEffects.FastBlurStructure;
using RenderStackStructure.ImageEffects.FastVignetteStructure;
using RenderStackStructure.ImageEffects.FrostbiteStructure;
using RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;
using RenderStackStructure.ImageEffects.InfectionEffectStructure;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using RenderStackStructure.ImageEffects.RadialBlurStructure;
using RenderStackStructure.ImageEffects.SharpenStructure;
using RenderStackStructure.ImageEffects.TearsEffectStructure;
using RenderStackStructure.ImageEffects.WiggleStructure;
using RenderStackStructure.PrecipitationOcclusionStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x200349D")]
public class EmptyEffectController : IEffectsController, IDisposable
{
    [Token(Token = "0x200349E")]
    [CompilerGenerated]
    private sealed class _003CUpdateRadialBlur_003Ed__103 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010D2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010D2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010D2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EmptyEffectController _003C_003E4__this;

        [Token(Token = "0x4010D2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isActive;

        [Token(Token = "0x4010D2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float strengthFrom;

        [Token(Token = "0x4010D2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float strengthTo;

        [Token(Token = "0x4010D30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float residueTime;

        [Token(Token = "0x4010D31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float targetStrength;

        [Token(Token = "0x4010D32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _003CcurrentStrength_003E5__2;

        [Token(Token = "0x4010D33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003Ct_003E5__3;

        [Token(Token = "0x17003467")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6013F86")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F86 token=0x6013F86 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003468")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013F88")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F88 token=0x6013F88 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013F83")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUpdateRadialBlur_003Ed__103(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F83 token=0x6013F83 RVA=0x6C2010");
        }

        [Token(Token = "0x6013F84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F84 token=0x6013F84 RVA=0x6C2000");
        }

        [Token(Token = "0x6013F85")]
        [Address(RVA = "0x12D2170", Offset = "0x12D0B70", VA = "0x1812D2170", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F85 token=0x6013F85 RVA=0x12D2170");
        }

        [Token(Token = "0x6013F87")]
        [Address(RVA = "0x12D23F0", Offset = "0x12D0DF0", VA = "0x1812D23F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F87 token=0x6013F87 RVA=0x12D23F0");
        }
    }

    [Token(Token = "0x4010CF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly MaterialType[] _specialSoundEffects;

    [Token(Token = "0x4010CF9")]
    private const float AIM_PUNCH_COEFFICIENT = 11.5f;

    [Token(Token = "0x4010CFA")]
    private const float DEFAULT_FOCAL_LENGTH = 5.2f;

    [Token(Token = "0x4010CFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x4010CFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly WaterControllerRs _waterController;

    [Token(Token = "0x4010CFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly NightVisionController _nightVisionController;

    [Token(Token = "0x4010CFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly ThermalVisionController _thermalVisionController;

    [Token(Token = "0x4010CFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly VisorEffectController _visorEffectController;

    [Token(Token = "0x4010D00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly HighlighterController _highlightController;

    [Token(Token = "0x4010D01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly FaceCoverMaskController _faceCoverMaskController;

    [Token(Token = "0x4010D02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly DepthOfFieldController _depthOfFieldController;

    [Token(Token = "0x4010D03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly AutoexposureController _autoexposureController;

    [Token(Token = "0x4010D04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly RainfallController _rainfallController;

    [Token(Token = "0x4010D05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly ScreenWaterController _screenWaterController;

    [Token(Token = "0x4010D06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly RainScreenDropsController _rainScreenDropsController;

    [Token(Token = "0x4010D07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly WettingController _wettingController;

    [Token(Token = "0x4010D08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly RainCondensatorController _rainCondensatorController;

    [Token(Token = "0x4010D09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly HysteresisFilter _hysteresisFilter;

    [Token(Token = "0x4010D0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly List<EmptyEffectAccumulator> _effectAccumulators;

    [Token(Token = "0x4010D0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly LevelSettings _levelSettings;

    [Token(Token = "0x4010D0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private PrecipitationObstacleGroup _obstacleGroup;

    [Token(Token = "0x4010D0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private PrecipitationController _precipitationController;

    [Token(Token = "0x4010D0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _initialized;

    [Token(Token = "0x4010D0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Player _player;

    [Token(Token = "0x4010D10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Camera _camera;

    [Token(Token = "0x4010D11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Sharpen _sharpen;

    [Token(Token = "0x4010D12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Desaturate _desaturate;

    [Token(Token = "0x4010D13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private RadialBlur _radialBlur;

    [Token(Token = "0x4010D14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Blend _blend;

    [Token(Token = "0x4010D15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private FastVignette _vignette;

    [Token(Token = "0x4010D16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Wiggle _wiggle;

    [Token(Token = "0x4010D17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private MotionBlur _motionBlur;

    [Token(Token = "0x4010D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private DoubleVision _doubleVision;

    [Token(Token = "0x4010D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch _digitalGlitch;

    [Token(Token = "0x4010D1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private RenderStackStructure.ImageEffects.InfectionEffectStructure.InfectionEffect _zombieInfection;

    [Token(Token = "0x4010D1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect _grenadeFlash;

    [Token(Token = "0x4010D1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private RenderStackStructure.ImageEffects.FrostbiteStructure.FrostbiteEffect _frostbiteEffect;

    [Token(Token = "0x4010D1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private RenderStackStructure.ImageEffects.TearsEffectStructure.TearsEffect _tearsEffect;

    [Token(Token = "0x4010D1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private RenderStackStructure.ImageEffects.EyeBurnStructure.EyeBurn _eyeBurn;

    [Token(Token = "0x4010D1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private RenderStackStructure.ImageEffects.FastBlurStructure.FastBlur _fastBlur;

    [Token(Token = "0x4010D20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private RenderStackStructure.ImageEffects.DeathFadeStructure.DeathFade _deathFade;

    [Token(Token = "0x4010D21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private RenderStackStructure.ImageEffects.BloodOnScreenStructure.BloodOnScreen _bloodOnScreen;

    [Token(Token = "0x4010D22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private EmptySharpenAccumulator _sharpenAccumulator;

    [Token(Token = "0x4010D23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private EmptyRadialBlurAccumulator _radialBlurAccumulator;

    [Token(Token = "0x4010D24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private float _maxRadialBlur;

    [Token(Token = "0x4010D25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private float _maxDoubleScreen;

    [Token(Token = "0x4010D26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private Action _sharpenBinding;

    [Token(Token = "0x4010D27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4010D28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private bool IsCameraUnderRain__BackingField;

    [Token(Token = "0x4010D29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private readonly Dictionary<Type, HearingEffect> _hearingEffects;

    [Token(Token = "0x17003450")]
    public IWaterController WaterController
    {
        [Token(Token = "0x6013F44")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F44 token=0x6013F44 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17003451")]
    public INightVision NightVision
    {
        [Token(Token = "0x6013F45")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F45 token=0x6013F45 RVA=0x710A10"); }
    }

    [Token(Token = "0x17003452")]
    public IThermalVision ThermalVision
    {
        [Token(Token = "0x6013F46")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F46 token=0x6013F46 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17003453")]
    public IVisorEffect VisorEffect
    {
        [Token(Token = "0x6013F47")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F47 token=0x6013F47 RVA=0x78C440"); }
    }

    [Token(Token = "0x17003454")]
    public IHysteresisFilter VisorSwitcher
    {
        [Token(Token = "0x6013F48")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F48 token=0x6013F48 RVA=0x702D60"); }
    }

    [Token(Token = "0x17003455")]
    public IMeshHighlighter MeshHighlighter
    {
        [Token(Token = "0x6013F49")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F49 token=0x6013F49 RVA=0x72C150"); }
    }

    [Token(Token = "0x17003456")]
    public IRainController RainController
    {
        [Token(Token = "0x6013F4A")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F4A token=0x6013F4A RVA=0x702D50"); }
    }

    [Token(Token = "0x17003457")]
    public IRainfallController RainfallController
    {
        [Token(Token = "0x6013F4B")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F4B token=0x6013F4B RVA=0x722750"); }
    }

    [Token(Token = "0x17003458")]
    public IScreenWater ScreenWaterController
    {
        [Token(Token = "0x6013F4C")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F4C token=0x6013F4C RVA=0x7227C0"); }
    }

    [Token(Token = "0x17003459")]
    public IRainScreenDrops RainScreenDrops
    {
        [Token(Token = "0x6013F4D")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F4D token=0x6013F4D RVA=0x722830"); }
    }

    [Token(Token = "0x1700345A")]
    public IWettingController WettingController
    {
        [Token(Token = "0x6013F4E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F4E token=0x6013F4E RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x1700345B")]
    public IRainCondensatorController RainCondensatorController
    {
        [Token(Token = "0x6013F4F")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F4F token=0x6013F4F RVA=0x722900"); }
    }

    [Token(Token = "0x1700345C")]
    public IFaceCoverMaskEffect FaceCoverMask
    {
        [Token(Token = "0x6013F50")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F50 token=0x6013F50 RVA=0x7397A0"); }
    }

    [Token(Token = "0x1700345D")]
    public IDepthOfField DepthOfFieldController
    {
        [Token(Token = "0x6013F51")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F51 token=0x6013F51 RVA=0x718780"); }
    }

    [Token(Token = "0x1700345E")]
    public IAutoexposure AutoexposureController
    {
        [Token(Token = "0x6013F52")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F52 token=0x6013F52 RVA=0x7226E0"); }
    }

    [Token(Token = "0x1700345F")]
    public RenderStackStructure.ImageEffects.EyeBurnStructure.EyeBurn EyeBurn
    {
        [Token(Token = "0x6013F53")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220", Slot = "19")]
        get
        {
            // Reimplemented token=0x06013F53 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._eyeBurn;
        }
    }

    [Token(Token = "0x17003460")]
    public DoubleVision DoubleVision
    {
        [Token(Token = "0x6013F54")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "20")]
        get
        {
            // Reimplemented token=0x06013F54 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._doubleVision;
        }
    }

    [Token(Token = "0x17003461")]
    public RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch DigitalGlitch
    {
        [Token(Token = "0x6013F55")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010", Slot = "22")]
        get
        {
            // Reimplemented token=0x06013F55 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._digitalGlitch;
        }
    }

    [Token(Token = "0x17003462")]
    public RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect GrenadeFlash
    {
        [Token(Token = "0x6013F56")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06013F56 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._grenadeFlash;
        }
    }

    [Token(Token = "0x17003463")]
    public RenderStackStructure.ImageEffects.DeathFadeStructure.DeathFade DeathFade
    {
        [Token(Token = "0x6013F57")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        get
        {
            // Reimplemented token=0x06013F57 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._deathFade;
        }
    }

    [Token(Token = "0x17003464")]
    public Desaturate Desaturate
    {
        [Token(Token = "0x6013F58")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "23")]
        get
        {
            // Reimplemented token=0x06013F58 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._desaturate;
        }
    }

    [Token(Token = "0x17003465")]
    public float MaxDoubleScreen
    {
        [Token(Token = "0x6013F59")]
        [Address(RVA = "0x10DD580", Offset = "0x10DBF80", VA = "0x1810DD580", Slot = "24")]
        get
        {
            // Reimplemented token=0x06013F59 nativeRVA=0x10DD580.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxDoubleScreen;
        }
    }

    [Token(Token = "0x17003466")]
    public bool IsCameraUnderRain
    {
        [Token(Token = "0x6013F5A")]
        [Address(RVA = "0x7774B0", Offset = "0x775EB0", VA = "0x1807774B0", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013F5A nativeRVA=0x7774B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCameraUnderRain__BackingField;
        }
        [Token(Token = "0x6013F5B")]
        [Address(RVA = "0x12C9AD0", Offset = "0x12C84D0", VA = "0x1812C9AD0", Slot = "26")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013F5B nativeRVA=0x12C9AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCameraUnderRain__BackingField = value;
        }
    }

    [Token(Token = "0x6013F5C")]
    [Address(RVA = "0x12C9AE0", Offset = "0x12C84E0", VA = "0x1812C9AE0")]
    public EmptyEffectController(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F5C token=0x6013F5C RVA=0x12C9AE0");
    }

    [Token(Token = "0x6013F5D")]
    [Address(RVA = "0x12CA940", Offset = "0x12C9340", VA = "0x1812CA940")]
    private void OnSeasonsInitialized(ISeasonsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F5D token=0x6013F5D RVA=0x12CA940");
    }

    [Token(Token = "0x6013F5E")]
    [Address(RVA = "0x12CABD0", Offset = "0x12C95D0", VA = "0x1812CABD0")]
    private void ConfigurePrecipitation(ESeason season)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F5E token=0x6013F5E RVA=0x12CABD0");
    }

    [Token(Token = "0x6013F5F")]
    [Address(RVA = "0x12CB0A0", Offset = "0x12C9AA0", VA = "0x1812CB0A0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F5F token=0x6013F5F RVA=0x12CB0A0");
    }

    [Token(Token = "0x6013F60")]
    [Address(RVA = "0x12CB790", Offset = "0x12CA190", VA = "0x1812CB790")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F60 token=0x6013F60 RVA=0x12CB790");
    }

    [Token(Token = "0x6013F61")]
    [Address(RVA = "0x12CBF70", Offset = "0x12CA970", VA = "0x1812CBF70", Slot = "27")]
    public void OnPlayerDamaged(float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F61 token=0x6013F61 RVA=0x12CBF70");
    }

    [Token(Token = "0x6013F62")]
    [Address(RVA = "0x12CBFB0", Offset = "0x12CA9B0", VA = "0x1812CBFB0", Slot = "28")]
    [IteratorStateMachine(typeof(_003CUpdateRadialBlur_003Ed__103))]
    public IEnumerator UpdateRadialBlur(
        bool isActive,
        float targetStrength,
        float residueTime = 0.5f,
        float strengthFrom = 0.2f,
        float strengthTo = 0.7f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F62 token=0x6013F62 RVA=0x12CBFB0");
    }

    [Token(Token = "0x6013F63")]
    [Address(RVA = "0x12CC090", Offset = "0x12CAA90", VA = "0x1812CC090", Slot = "29")]
    public void OnScreenWaterEffect(bool isActive, float intensity = 0f, float speed = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F63 token=0x6013F63 RVA=0x12CC090");
    }

    [Token(Token = "0x6013F64")]
    [Address(RVA = "0x12CC110", Offset = "0x12CAB10", VA = "0x1812CC110", Slot = "30")]
    public void SetDoFFocalDistance(int fov, float minFov, float maxFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F64 token=0x6013F64 RVA=0x12CC110");
    }

    [Token(Token = "0x6013F65")]
    [Address(RVA = "0x12CC1E0", Offset = "0x12CABE0", VA = "0x1812CC1E0", Slot = "31")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F65 token=0x6013F65 RVA=0x12CC1E0");
    }

    [Token(Token = "0x6013F66")]
    [Address(RVA = "0x12CC510", Offset = "0x12CAF10", VA = "0x1812CC510")]
    private void UnsubscribePlayerEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F66 token=0x6013F66 RVA=0x12CC510");
    }

    [Token(Token = "0x6013F67")]
    [Address(RVA = "0x12CC9D0", Offset = "0x12CB3D0", VA = "0x1812CC9D0")]
    private void InitializeAccumulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F67 token=0x6013F67 RVA=0x12CC9D0");
    }

    [Token(Token = "0x6013F68")]
    [Address(RVA = "0x12CEB30", Offset = "0x12CD530", VA = "0x1812CEB30")]
    private void InitializeEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F68 token=0x6013F68 RVA=0x12CEB30");
    }

    [Token(Token = "0x6013F69")]
    [Address(RVA = "0x12CEE30", Offset = "0x12CD830", VA = "0x1812CEE30")]
    private void BindEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F69 token=0x6013F69 RVA=0x12CEE30");
    }

    [Token(Token = "0x6013F6A")]
    private void PauseHearingEffect<T>()
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F6A token=0x6013F6A RVA=unavailable");
    }

    [Token(Token = "0x6013F6B")]
    private void ResumeHearingEffect<T>()
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F6B token=0x6013F6B RVA=unavailable");
    }

    [Token(Token = "0x6013F6C")]
    private bool TryGetHearingEffect<T>(out HearingEffect effect)
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F6C token=0x6013F6C RVA=unavailable");
    }

    [Token(Token = "0x6013F6D")]
    private void AddHearingEffect<T>(HearingEffect effect)
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F6D token=0x6013F6D RVA=unavailable");
    }

    [Token(Token = "0x6013F6E")]
    [Address(RVA = "0x12CF1D0", Offset = "0x12CDBD0", VA = "0x1812CF1D0")]
    private void StopHearingEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F6E token=0x6013F6E RVA=0x12CF1D0");
    }

    [Token(Token = "0x6013F6F")]
    [Address(RVA = "0x12CF430", Offset = "0x12CDE30", VA = "0x1812CF430")]
    private void PlayerCameraControllerCreated(PlayerCameraController controller, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F6F token=0x6013F6F RVA=0x12CF430");
    }

    [Token(Token = "0x6013F70")]
    [Address(RVA = "0x12CFC20", Offset = "0x12CE620", VA = "0x1812CFC20")]
    private void OnEffectStarted(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F70 token=0x6013F70 RVA=0x12CFC20");
    }

    [Token(Token = "0x6013F71")]
    [Address(RVA = "0x12CFDA0", Offset = "0x12CE7A0", VA = "0x1812CFDA0")]
    private void OnEffectRemoved(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F71 token=0x6013F71 RVA=0x12CFDA0");
    }

    [Token(Token = "0x6013F72")]
    [Address(RVA = "0x12CFF20", Offset = "0x12CE920", VA = "0x1812CFF20")]
    private void OnStimulatorBuff(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F72 token=0x6013F72 RVA=0x12CFF20");
    }

    [Token(Token = "0x6013F73")]
    [Address(RVA = "0x12D00A0", Offset = "0x12CEAA0", VA = "0x1812D00A0")]
    private void PlayerCameraControllerDestroyed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F73 token=0x6013F73 RVA=0x12D00A0");
    }

    [Token(Token = "0x6013F74")]
    [Address(RVA = "0x12D00B0", Offset = "0x12CEAB0", VA = "0x1812D00B0")]
    private void OnPlayerDamaged(
        float damage,
        EBodyPart bodyPart,
        EDamageType type,
        float damageReducedByArmor,
        [Optional] [MetadataOffset(Offset = "0x110151")] MaterialType special
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F74 token=0x6013F74 RVA=0x12D00B0");
    }

    [Token(Token = "0x6013F75")]
    [Address(RVA = "0x12D0800", Offset = "0x12CF200", VA = "0x1812D0800")]
    private void OnHealthApplyDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F75 token=0x6013F75 RVA=0x12D0800");
    }

    [Token(Token = "0x6013F76")]
    [Address(RVA = "0x12D0B70", Offset = "0x12CF570", VA = "0x1812D0B70")]
    private void OnHealthDied(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F76 token=0x6013F76 RVA=0x12D0B70");
    }

    [Token(Token = "0x6013F77")]
    [Address(RVA = "0x12D0CD0", Offset = "0x12CF6D0", VA = "0x1812D0CD0")]
    private void OhSpectatingStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F77 token=0x6013F77 RVA=0x12D0CD0");
    }

    [Token(Token = "0x6013F78")]
    [Address(RVA = "0x12D0CE0", Offset = "0x12CF6E0", VA = "0x1812D0CE0")]
    private void ResetEffectsInstant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F78 token=0x6013F78 RVA=0x12D0CE0");
    }

    [Token(Token = "0x6013F79")]
    [Address(RVA = "0x12D1690", Offset = "0x12D0090", VA = "0x1812D1690")]
    private void ResetHeadEffectsInstant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F79 token=0x6013F79 RVA=0x12D1690");
    }

    [Token(Token = "0x6013F7A")]
    [Address(RVA = "0x12D18E0", Offset = "0x12D02E0", VA = "0x1812D18E0")]
    private void OnHealthBurnEyes(Vector3 position, float strength, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F7A token=0x6013F7A RVA=0x12D18E0");
    }

    [Token(Token = "0x6013F7B")]
    [Address(RVA = "0x12D19D0", Offset = "0x12D03D0", VA = "0x1812D19D0")]
    private void OnGlassesChanged(Visors glasses, bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F7B token=0x6013F7B RVA=0x12D19D0");
    }

    [Token(Token = "0x6013F7C")]
    [Address(RVA = "0x12D1B00", Offset = "0x12D0500", VA = "0x1812D1B00")]
    private void OnSharpenChangedHandler(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F7C token=0x6013F7C RVA=0x12D1B00");
    }

    [Token(Token = "0x6013F7D")]
    [Address(RVA = "0x12D1B30", Offset = "0x12D0530", VA = "0x1812D1B30")]
    private void OnClientPlayerEffectsPauseEvent(ClientPlayerEffectsPauseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F7D token=0x6013F7D RVA=0x12D1B30");
    }

    [Token(Token = "0x6013F7E")]
    [Address(RVA = "0x12D1D00", Offset = "0x12D0700", VA = "0x1812D1D00")]
    private void OnClientStartedSpectating(StartLocalSpectatingForTeammateEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F7E token=0x6013F7E RVA=0x12D1D00");
    }

    [Token(Token = "0x6013F7F")]
    [Address(RVA = "0x12D1E10", Offset = "0x12D0810", VA = "0x1812D1E10")]
    private void PlaySpecialSound(MaterialType specialMaterialType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F7F token=0x6013F7F RVA=0x12D1E10");
    }

    [Token(Token = "0x6013F80")]
    [Address(RVA = "0x12D2030", Offset = "0x12D0A30", VA = "0x1812D2030")]
    static EmptyEffectController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F80 token=0x6013F80 RVA=0x12D2030");
    }

    [Token(Token = "0x6013F81")]
    [Address(RVA = "0x12D2110", Offset = "0x12D0B10", VA = "0x1812D2110")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__100_0(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F81 token=0x6013F81 RVA=0x12D2110");
    }

    [Token(Token = "0x6013F82")]
    [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
    [CompilerGenerated]
    private Player _003CInitializeAccumulator_003Eb__108_0()
    {
        // Reimplemented token=0x06013F82 nativeRVA=0x722BC0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._player;
    }
}
