// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BSG.CameraEffects;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034B2")]
public class OpticCameraManagerRs : IOpticCameraManager
{
    [Token(Token = "0x20034B3")]
    private enum EOpticVisionMode
    {
        [Token(Token = "0x4010D6D")]
        None,

        [Token(Token = "0x4010D6E")]
        NightVision,

        [Token(Token = "0x4010D6F")]
        ThermalVision,
    }

    [Token(Token = "0x20034B4")]
    [CompilerGenerated]
    private sealed class _003CIE_PreWarm_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010D70")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010D71")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010D72")]
        [FieldOffset(Offset = "0x20")]
        public OpticCameraManagerRs _003C_003E4__this;

        [Token(Token = "0x1700348A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014016")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014016 token=0x6014016 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700348B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014018")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014018 token=0x6014018 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014013")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CIE_PreWarm_003Ed__81(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014013 token=0x6014013 RVA=0x6C2010");
        }

        [Token(Token = "0x6014014")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014014 token=0x6014014 RVA=0x6C2000");
        }

        [Token(Token = "0x6014015")]
        [Address(RVA = "0x12D8BE0", Offset = "0x12D75E0", VA = "0x1812D8BE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014015 token=0x6014015 RVA=0x12D8BE0");
        }

        [Token(Token = "0x6014017")]
        [Address(RVA = "0x12D8D60", Offset = "0x12D7760", VA = "0x1812D8D60", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014017 token=0x6014017 RVA=0x12D8D60");
        }
    }

    [Token(Token = "0x4010D54")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _camTexId;

    [Token(Token = "0x4010D55")]
    [FieldOffset(Offset = "0x10")]
    private RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x4010D56")]
    [FieldOffset(Offset = "0x18")]
    private ScopeOverlayController _scopeOverlayController;

    [Token(Token = "0x4010D57")]
    [FieldOffset(Offset = "0x20")]
    private NightVisionController _nightVisionController;

    [Token(Token = "0x4010D58")]
    [FieldOffset(Offset = "0x28")]
    private ThermalVisionController _thermalVisionController;

    [Token(Token = "0x4010D59")]
    [FieldOffset(Offset = "0x30")]
    private FisheyeController _fisheyeController;

    [Token(Token = "0x4010D5A")]
    [FieldOffset(Offset = "0x38")]
    private ChromaticAberrationController _chromaticAberrationController;

    [Token(Token = "0x4010D5B")]
    [FieldOffset(Offset = "0x40")]
    private UltimateBloomController _ultimateBloomController;

    [Token(Token = "0x4010D5C")]
    [FieldOffset(Offset = "0x48")]
    private FastBloomController _fastBloomController;

    [Token(Token = "0x4010D5D")]
    [FieldOffset(Offset = "0x50")]
    private FastVignetteController _fastVignetteController;

    [Token(Token = "0x4010D5E")]
    [FieldOffset(Offset = "0x58")]
    private PhotographicTonemapperController _photographicTonemapper;

    [Token(Token = "0x4010D5F")]
    [FieldOffset(Offset = "0x60")]
    private CrosshairOpticController _crosshairOpticController;

    [Token(Token = "0x4010D60")]
    [FieldOffset(Offset = "0x68")]
    private OpticCameraUpdaterRs _opticUpdater;

    [Token(Token = "0x4010D61")]
    [FieldOffset(Offset = "0x70")]
    private StreamingController _streamingController;

    [Token(Token = "0x4010D62")]
    [FieldOffset(Offset = "0x78")]
    private Coroutine _warmUpRoutine;

    [Token(Token = "0x4010D63")]
    [FieldOffset(Offset = "0x80")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x4010D64")]
    [FieldOffset(Offset = "0x88")]
    private EOpticVisionMode _visionMode;

    [Token(Token = "0x4010D65")]
    [FieldOffset(Offset = "0x8C")]
    private bool _isScreenMode;

    [Token(Token = "0x4010D66")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Camera Camera__BackingField;

    [Token(Token = "0x4010D67")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private OpticSight CurrentOpticSight__BackingField;

    [Token(Token = "0x4010D68")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action m_OnOpticEnabled;

    [Token(Token = "0x4010D69")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action m_OnOpticManagerInitialized;

    [Token(Token = "0x4010D6A")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_OnOpticDisabled;

    [Token(Token = "0x4010D6B")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action m_OnOpticChanged;

    [Token(Token = "0x1700347A")]
    public int OpticRenderResolution
    {
        [Token(Token = "0x6013FE6")]
        [Address(RVA = "0x12D4AF0", Offset = "0x12D34F0", VA = "0x1812D4AF0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06013FE6 nativeRVA=0x12D4AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 1024;
        }
    }

    [Token(Token = "0x1700347B")]
    public OpticComponentUpdater Updater
    {
        [Token(Token = "0x6013FE7")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013FE7 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x1700347C")]
    public Camera Camera
    {
        [Token(Token = "0x6013FE8")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013FE8 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
        [Token(Token = "0x6013FE9")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FE9 token=0x6013FE9 RVA=0x722A40"); }
    }

    [Token(Token = "0x1700347D")]
    private bool IsAnyOpticCameraRendering
    {
        [Token(Token = "0x6013FEA")]
        [Address(RVA = "0x12D4B00", Offset = "0x12D3500", VA = "0x1812D4B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FEA token=0x6013FEA RVA=0x12D4B00"); }
    }

    [Token(Token = "0x1700347E")]
    public OpticSight CurrentOpticSight
    {
        [Token(Token = "0x6013FEB")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013FEB nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentOpticSight__BackingField;
        }
        [Token(Token = "0x6013FEC")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FEC token=0x6013FEC RVA=0x722AA0"); }
    }

    [Token(Token = "0x1700347F")]
    public IScopeOverlayController ScopeOverlayController
    {
        [Token(Token = "0x6013FED")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FED token=0x6013FED RVA=0x765DD0"); }
    }

    [Token(Token = "0x17003480")]
    public ICrosshairOpticController CrosshairOpticController
    {
        [Token(Token = "0x6013FEE")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FEE token=0x6013FEE RVA=0x7227C0"); }
    }

    [Token(Token = "0x17003481")]
    public INightVision NightVision
    {
        [Token(Token = "0x6013FEF")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FEF token=0x6013FEF RVA=0x710A10"); }
    }

    [Token(Token = "0x17003482")]
    public IThermalVision ThermalVision
    {
        [Token(Token = "0x6013FF0")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF0 token=0x6013FF0 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17003483")]
    public IFisheye Fisheye
    {
        [Token(Token = "0x6013FF1")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF1 token=0x6013FF1 RVA=0x78C440"); }
    }

    [Token(Token = "0x17003484")]
    public IChromaticAberration ChromaticAberration
    {
        [Token(Token = "0x6013FF2")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF2 token=0x6013FF2 RVA=0x72C150"); }
    }

    [Token(Token = "0x17003485")]
    public IFastBloom FastBloom
    {
        [Token(Token = "0x6013FF3")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF3 token=0x6013FF3 RVA=0x718780"); }
    }

    [Token(Token = "0x17003486")]
    public IUltimateBloom UltimateBloom
    {
        [Token(Token = "0x6013FF4")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF4 token=0x6013FF4 RVA=0x7397A0"); }
    }

    [Token(Token = "0x17003487")]
    public IFastVignette FastVignette
    {
        [Token(Token = "0x6013FF5")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF5 token=0x6013FF5 RVA=0x7226E0"); }
    }

    [Token(Token = "0x17003488")]
    public IPhotographicTonemapper PhotographicTonemapper
    {
        [Token(Token = "0x6013FF6")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF6 token=0x6013FF6 RVA=0x722750"); }
    }

    [Token(Token = "0x17003489")]
    public RenderTexture RenderTarget
    {
        [Token(Token = "0x6013FF7")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "12")]
        get
        {
            // Reimplemented token=0x06013FF7 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderTexture;
        }
    }

    [Token(Token = "0x14000400")]
    public event Action OnOpticEnabled
    {
        [Token(Token = "0x6013FF8")]
        [Address(RVA = "0x12D4BD0", Offset = "0x12D35D0", VA = "0x1812D4BD0", Slot = "17")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF8 token=0x6013FF8 RVA=0x12D4BD0"); }
        [Token(Token = "0x6013FF9")]
        [Address(RVA = "0x12D4CD0", Offset = "0x12D36D0", VA = "0x1812D4CD0", Slot = "18")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FF9 token=0x6013FF9 RVA=0x12D4CD0"); }
    }

    [Token(Token = "0x14000401")]
    public event Action OnOpticManagerInitialized
    {
        [Token(Token = "0x6013FFA")]
        [Address(RVA = "0x12D4DD0", Offset = "0x12D37D0", VA = "0x1812D4DD0", Slot = "13")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FFA token=0x6013FFA RVA=0x12D4DD0"); }
        [Token(Token = "0x6013FFB")]
        [Address(RVA = "0x12D4ED0", Offset = "0x12D38D0", VA = "0x1812D4ED0", Slot = "14")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FFB token=0x6013FFB RVA=0x12D4ED0"); }
    }

    [Token(Token = "0x14000402")]
    public event Action OnOpticDisabled
    {
        [Token(Token = "0x6013FFC")]
        [Address(RVA = "0x12D4FD0", Offset = "0x12D39D0", VA = "0x1812D4FD0", Slot = "15")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FFC token=0x6013FFC RVA=0x12D4FD0"); }
        [Token(Token = "0x6013FFD")]
        [Address(RVA = "0x12D50D0", Offset = "0x12D3AD0", VA = "0x1812D50D0", Slot = "16")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FFD token=0x6013FFD RVA=0x12D50D0"); }
    }

    [Token(Token = "0x14000403")]
    public event Action OnOpticChanged
    {
        [Token(Token = "0x6013FFE")]
        [Address(RVA = "0x12D51D0", Offset = "0x12D3BD0", VA = "0x1812D51D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FFE token=0x6013FFE RVA=0x12D51D0"); }
        [Token(Token = "0x6013FFF")]
        [Address(RVA = "0x12D52D0", Offset = "0x12D3CD0", VA = "0x1812D52D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FFF token=0x6013FFF RVA=0x12D52D0"); }
    }

    [Token(Token = "0x6014000")]
    [Address(RVA = "0x12D53D0", Offset = "0x12D3DD0", VA = "0x1812D53D0")]
    public void Setup(Camera prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014000 token=0x6014000 RVA=0x12D53D0");
    }

    [Token(Token = "0x6014001")]
    [Address(RVA = "0x12D62D0", Offset = "0x12D4CD0", VA = "0x1812D62D0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014001 token=0x6014001 RVA=0x12D62D0");
    }

    [Token(Token = "0x6014002")]
    [Address(RVA = "0x12D6A40", Offset = "0x12D5440", VA = "0x1812D6A40")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014002 token=0x6014002 RVA=0x12D6A40");
    }

    [Token(Token = "0x6014003")]
    [Address(RVA = "0x12D6A80", Offset = "0x12D5480", VA = "0x1812D6A80")]
    public bool ApplyVisionState(
        OpticSettings.NightVisionModule nightVisionModule,
        OpticSettings.ThermalVisionModule thermalVisionModule,
        bool applyConfiguration
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014003 token=0x6014003 RVA=0x12D6A80");
    }

    [Token(Token = "0x6014004")]
    [Address(RVA = "0x12D6C90", Offset = "0x12D5690", VA = "0x1812D6C90")]
    public void ResetVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014004 token=0x6014004 RVA=0x12D6C90");
    }

    [Token(Token = "0x6014005")]
    [Address(RVA = "0x12D6D10", Offset = "0x12D5710", VA = "0x1812D6D10")]
    private EOpticVisionMode ResolveVisionMode(
        OpticSettings.NightVisionModule nightVisionModule,
        OpticSettings.ThermalVisionModule thermalVisionModule
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014005 token=0x6014005 RVA=0x12D6D10");
    }

    [Token(Token = "0x6014006")]
    [Address(RVA = "0x12D6EE0", Offset = "0x12D58E0", VA = "0x1812D6EE0")]
    private void OnChromaticAberrationChanged(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014006 token=0x6014006 RVA=0x12D6EE0");
    }

    [Token(Token = "0x6014007")]
    [Address(RVA = "0x12D6F00", Offset = "0x12D5900", VA = "0x1812D6F00")]
    public void ConfigureEffects(OpticSettings.PostEffectsModule module)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014007 token=0x6014007 RVA=0x12D6F00");
    }

    [Token(Token = "0x6014008")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetSSR(bool ssrEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014008 token=0x6014008 RVA=0x6C2000");
    }

    [Token(Token = "0x6014009")]
    [Address(RVA = "0x12D7530", Offset = "0x12D5F30", VA = "0x1812D7530")]
    private void SetResolution(int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014009 token=0x6014009 RVA=0x12D7530");
    }

    [Token(Token = "0x601400A")]
    [Address(RVA = "0x12D7900", Offset = "0x12D6300", VA = "0x1812D7900")]
    public void SetOpticSight(OpticSight opticSight, bool isScreenMode = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601400A token=0x601400A RVA=0x12D7900");
    }

    [Token(Token = "0x601400B")]
    [Address(RVA = "0x12D7AE0", Offset = "0x12D64E0", VA = "0x1812D7AE0")]
    private void EnableCurrentOpticSight(OpticSight opticSight, bool isScreenMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601400B token=0x601400B RVA=0x12D7AE0");
    }

    [Token(Token = "0x601400C")]
    [Address(RVA = "0x12D7DE0", Offset = "0x12D67E0", VA = "0x1812D7DE0")]
    private void SwitchScreenMode(bool isScreenMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601400C token=0x601400C RVA=0x12D7DE0");
    }

    [Token(Token = "0x601400D")]
    [Address(RVA = "0x12D7F90", Offset = "0x12D6990", VA = "0x1812D7F90")]
    private void DisableCurrentOpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601400D token=0x601400D RVA=0x12D7F90");
    }

    [Token(Token = "0x601400E")]
    [Address(RVA = "0x12D8300", Offset = "0x12D6D00", VA = "0x1812D8300")]
    [IteratorStateMachine(typeof(_003CIE_PreWarm_003Ed__81))]
    private IEnumerator IE_PreWarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601400E token=0x601400E RVA=0x12D8300");
    }

    [Token(Token = "0x601400F")]
    [Address(RVA = "0x12D83A0", Offset = "0x12D6DA0", VA = "0x1812D83A0", Slot = "19")]
    public void AttachToCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601400F token=0x601400F RVA=0x12D83A0");
    }

    [Token(Token = "0x6014010")]
    [Address(RVA = "0x12D8510", Offset = "0x12D6F10", VA = "0x1812D8510")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014010 token=0x6014010 RVA=0x12D8510");
    }

    [Token(Token = "0x6014011")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public OpticCameraManagerRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014011 token=0x6014011 RVA=0x6C2000");
    }

    [Token(Token = "0x6014012")]
    [Address(RVA = "0x12D8B80", Offset = "0x12D7580", VA = "0x1812D8B80")]
    static OpticCameraManagerRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014012 token=0x6014012 RVA=0x12D8B80");
    }
}
