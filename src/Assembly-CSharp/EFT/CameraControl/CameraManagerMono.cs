// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Animations;
using EFT.Hideout;
using EFT.NextObservedPlayer;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Prism.Utils;
using RenderStackStructure.DLSS;
using UnityEngine;
using UnityEngine.Rendering;
using UnityStandardAssets.CinematicEffects;

namespace EFT.CameraControl;

[Token(Token = "0x20034BD")]
public sealed class CameraManagerMono : ICameraManager
{
    [Serializable]
    [Token(Token = "0x20034BE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010DCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010DCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<OcclusionCullingSwitcher, bool> _003C_003E9__96_0;

        [Token(Token = "0x60140CC")]
        [Address(RVA = "0x12E4880", Offset = "0x12E3280", VA = "0x1812E4880")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140CC token=0x60140CC RVA=0x12E4880");
        }

        [Token(Token = "0x60140CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140CD token=0x60140CD RVA=0x6C2000");
        }

        [Token(Token = "0x60140CE")]
        [Address(RVA = "0x12C9470", Offset = "0x12C7E70", VA = "0x1812C9470")]
        internal bool _003CUpdateUseOcclusionCulling_003Eb__96_0(OcclusionCullingSwitcher switcher)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140CE token=0x60140CE RVA=0x12C9470");
        }
    }

    [Token(Token = "0x20034BF")]
    [CompilerGenerated]
    private sealed class _003CSetFovCoroutine_003Ed__109 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010DCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010DD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010DD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float x;

        [Token(Token = "0x4010DD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CameraManagerMono _003C_003E4__this;

        [Token(Token = "0x4010DD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float time;

        [Token(Token = "0x4010DD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _003CtargetFov_003E5__2;

        [Token(Token = "0x4010DD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CnormalTime_003E5__3;

        [Token(Token = "0x170034A8")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60140D2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140D2 token=0x60140D2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170034A9")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60140D4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140D4 token=0x60140D4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60140CF")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetFovCoroutine_003Ed__109(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140CF token=0x60140CF RVA=0x6C2010");
        }

        [Token(Token = "0x60140D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140D0 token=0x60140D0 RVA=0x6C2000");
        }

        [Token(Token = "0x60140D1")]
        [Address(RVA = "0x12E4920", Offset = "0x12E3320", VA = "0x1812E4920", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140D1 token=0x60140D1 RVA=0x12E4920");
        }

        [Token(Token = "0x60140D3")]
        [Address(RVA = "0x12E4C70", Offset = "0x12E3670", VA = "0x1812E4C70", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140D3 token=0x60140D3 RVA=0x12E4C70");
        }
    }

    [Token(Token = "0x4010DA3")]
    public const string CAMERA_NAME = "FPS Camera";

    [Token(Token = "0x4010DA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _dlssParamsId;

    [Token(Token = "0x4010DA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private IEffectsController EffectsController__BackingField;

    [Token(Token = "0x4010DA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private IHideoutCameraFlashlight Flashlight__BackingField;

    [Token(Token = "0x4010DA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private IGradingPostFx PostFX__BackingField;

    [Token(Token = "0x4010DA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly ICrosshairEffectController CrosshairEffectController__BackingField;

    [Token(Token = "0x4010DA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<float> m_OnFovChanged;

    [Token(Token = "0x4010DAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Camera Camera__BackingField;

    [Token(Token = "0x4010DAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnCameraChanged;

    [Token(Token = "0x4010DAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<bool, bool> m_OnDepthOfFieldChanged;

    [Token(Token = "0x4010DAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<bool> m_OnChromaticAberrationChanged;

    [Token(Token = "0x4010DAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnGraphicsSettingsChanged;

    [Token(Token = "0x4010DAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_OnSuperSamplingChanged;

    [Token(Token = "0x4010DB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_OnAntiAliasingChanged;

    [Token(Token = "0x4010DB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<int> m_FoVUpdateAction;

    [Token(Token = "0x4010DB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<Coroutine> m_ChangeFovCoroutineStarted;

    [Token(Token = "0x4010DB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool ApplyDovFovOnCamera__BackingField;

    [Token(Token = "0x4010DB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private float LaserBeamFovFactor__BackingField;

    [Token(Token = "0x4010DB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private ReflexController _reflexController;

    [Token(Token = "0x4010DB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private CameraLodBiasController _cameraLodBiasController;

    [Token(Token = "0x4010DB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private IDepthOfField _depthOfField;

    [Token(Token = "0x4010DB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private CC_Sharpen _ccSharpen;

    [Token(Token = "0x4010DB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private HBAO _hbao;

    [Token(Token = "0x4010DBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private AmbientOcclusion _ambientOcclusion;

    [Token(Token = "0x4010DBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private PrismEffects _prismEffects;

    [Token(Token = "0x4010DBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private ChromaticAberration _chromaticAberration;

    [Token(Token = "0x4010DBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private float _fov;

    [Token(Token = "0x4010DBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Coroutine _fovCoroutine;

    [Token(Token = "0x4010DBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private InventoryBlur _blur;

    [Token(Token = "0x4010DC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private SSAA _ssaa;

    [Token(Token = "0x4010DC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private SSAAImpl _ssaaImpl;

    [Token(Token = "0x4010DC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool? _occlusionCullingEnabled;

    [Token(Token = "0x4010DC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private StreamingController _streamingController;

    [Token(Token = "0x4010DC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private VRamUsageWrapper _vramWrapper;

    [Token(Token = "0x4010DC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Player _player;

    [Token(Token = "0x4010DC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private ObservedPlayerView _spectatingTarget;

    [Token(Token = "0x4010DC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private ProceduralWeaponAnimation _opticSightSource;

    [Token(Token = "0x4010DC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private OpticCameraManager _opticCameraManager;

    [Token(Token = "0x4010DC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private readonly List<Action> _actionsToDispose;

    [Token(Token = "0x4010DCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Renderer[] nonLensRenderer;

    [Token(Token = "0x4010DCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Renderer[] sightRenderers;

    [Token(Token = "0x4010DCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private Renderer[] handsRenderers;

    [Token(Token = "0x1700349B")]
    public IOpticCameraManager OpticCameraManager
    {
        [Token(Token = "0x6014067")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014067 token=0x6014067 RVA=0x7231B0"); }
    }

    [Token(Token = "0x1700349C")]
    public IEffectsController EffectsController
    {
        [Token(Token = "0x6014068")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014068 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EffectsController__BackingField;
        }
        [Token(Token = "0x6014069")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014069 token=0x6014069 RVA=0x700780"); }
    }

    [Token(Token = "0x1700349D")]
    public IHideoutCameraFlashlight Flashlight
    {
        [Token(Token = "0x601406A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601406A nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Flashlight__BackingField;
        }
        [Token(Token = "0x601406B")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601406B token=0x601406B RVA=0x759C30"); }
    }

    [Token(Token = "0x1700349E")]
    public IReflexController ReflexController
    {
        [Token(Token = "0x601406C")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601406C token=0x601406C RVA=0x7229D0"); }
    }

    [Token(Token = "0x1700349F")]
    public IGradingPostFx PostFX
    {
        [Token(Token = "0x601406D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601406D nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PostFX__BackingField;
        }
        [Token(Token = "0x601406E")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601406E token=0x601406E RVA=0x710A20"); }
    }

    [Token(Token = "0x170034A0")]
    public ICrosshairEffectController CrosshairEffectController
    {
        [Token(Token = "0x601406F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601406F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CrosshairEffectController__BackingField;
        }
    }

    [Token(Token = "0x170034A1")]
    public Camera Camera
    {
        [Token(Token = "0x6014072")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014072 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
        [Token(Token = "0x6014073")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014073 token=0x6014073 RVA=0x72C160"); }
    }

    [Token(Token = "0x170034A2")]
    public bool ApplyDovFovOnCamera
    {
        [Token(Token = "0x6014084")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014084 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ApplyDovFovOnCamera__BackingField;
        }
        [Token(Token = "0x6014085")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014085 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ApplyDovFovOnCamera__BackingField = value;
        }
    }

    [Token(Token = "0x170034A3")]
    public float Fov
    {
        [Token(Token = "0x6014086")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50", Slot = "7")]
        get
        {
            // Reimplemented token=0x06014086 nativeRVA=0x12DDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fov;
        }
        [Token(Token = "0x6014087")]
        [Address(RVA = "0x12DDB60", Offset = "0x12DC560", VA = "0x1812DDB60", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014087 token=0x6014087 RVA=0x12DDB60"); }
    }

    [Token(Token = "0x170034A4")]
    public bool IsActive
    {
        [Token(Token = "0x6014088")]
        [Address(RVA = "0x12DDC10", Offset = "0x12DC610", VA = "0x1812DDC10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014088 token=0x6014088 RVA=0x12DDC10"); }
        [Token(Token = "0x6014089")]
        [Address(RVA = "0x12DDCC0", Offset = "0x12DC6C0", VA = "0x1812DDCC0", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014089 token=0x6014089 RVA=0x12DDCC0"); }
    }

    [Token(Token = "0x170034A5")]
    public SSAA SSAA
    {
        [Token(Token = "0x601408A")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        get
        {
            // Reimplemented token=0x0601408A nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ssaa;
        }
    }

    [Token(Token = "0x170034A6")]
    public float LaserBeamFovFactor
    {
        [Token(Token = "0x601408B")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601408B nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LaserBeamFovFactor__BackingField;
        }
        [Token(Token = "0x601408C")]
        [Address(RVA = "0xA53B70", Offset = "0xA52570", VA = "0x180A53B70", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601408C nativeRVA=0xA53B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LaserBeamFovFactor__BackingField = value;
        }
    }

    [Token(Token = "0x170034A7")]
    public bool IsOcclusionCullingAllowed
    {
        [Token(Token = "0x601408D")]
        [Address(RVA = "0x12DDD00", Offset = "0x12DC700", VA = "0x1812DDD00", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601408D token=0x601408D RVA=0x12DDD00"); }
    }

    [Token(Token = "0x14000405")]
    public event Action<float> OnFovChanged
    {
        [Token(Token = "0x6014070")]
        [Address(RVA = "0x12DC930", Offset = "0x12DB330", VA = "0x1812DC930", Slot = "22")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014070 token=0x6014070 RVA=0x12DC930"); }
        [Token(Token = "0x6014071")]
        [Address(RVA = "0x12DCA40", Offset = "0x12DB440", VA = "0x1812DCA40", Slot = "23")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014071 token=0x6014071 RVA=0x12DCA40"); }
    }

    [Token(Token = "0x14000406")]
    public event Action OnCameraChanged
    {
        [Token(Token = "0x6014074")]
        [Address(RVA = "0x12DCB50", Offset = "0x12DB550", VA = "0x1812DCB50", Slot = "24")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014074 token=0x6014074 RVA=0x12DCB50"); }
        [Token(Token = "0x6014075")]
        [Address(RVA = "0x12DCC40", Offset = "0x12DB640", VA = "0x1812DCC40", Slot = "25")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014075 token=0x6014075 RVA=0x12DCC40"); }
    }

    [Token(Token = "0x14000407")]
    public event Action<bool, bool> OnDepthOfFieldChanged
    {
        [Token(Token = "0x6014076")]
        [Address(RVA = "0x12DCD30", Offset = "0x12DB730", VA = "0x1812DCD30", Slot = "26")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014076 token=0x6014076 RVA=0x12DCD30"); }
        [Token(Token = "0x6014077")]
        [Address(RVA = "0x12DCE40", Offset = "0x12DB840", VA = "0x1812DCE40", Slot = "27")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014077 token=0x6014077 RVA=0x12DCE40"); }
    }

    [Token(Token = "0x14000408")]
    public event Action<bool> OnChromaticAberrationChanged
    {
        [Token(Token = "0x6014078")]
        [Address(RVA = "0x12DCF50", Offset = "0x12DB950", VA = "0x1812DCF50", Slot = "28")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014078 token=0x6014078 RVA=0x12DCF50"); }
        [Token(Token = "0x6014079")]
        [Address(RVA = "0x12DD060", Offset = "0x12DBA60", VA = "0x1812DD060", Slot = "29")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014079 token=0x6014079 RVA=0x12DD060"); }
    }

    [Token(Token = "0x14000409")]
    public event Action OnGraphicsSettingsChanged
    {
        [Token(Token = "0x601407A")]
        [Address(RVA = "0x12DD170", Offset = "0x12DBB70", VA = "0x1812DD170", Slot = "30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601407A token=0x601407A RVA=0x12DD170"); }
        [Token(Token = "0x601407B")]
        [Address(RVA = "0x12DD260", Offset = "0x12DBC60", VA = "0x1812DD260", Slot = "31")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601407B token=0x601407B RVA=0x12DD260"); }
    }

    [Token(Token = "0x1400040A")]
    public event Action OnSuperSamplingChanged
    {
        [Token(Token = "0x601407C")]
        [Address(RVA = "0x12DD350", Offset = "0x12DBD50", VA = "0x1812DD350")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601407C token=0x601407C RVA=0x12DD350"); }
        [Token(Token = "0x601407D")]
        [Address(RVA = "0x12DD440", Offset = "0x12DBE40", VA = "0x1812DD440")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601407D token=0x601407D RVA=0x12DD440"); }
    }

    [Token(Token = "0x1400040B")]
    public event Action OnAntiAliasingChanged
    {
        [Token(Token = "0x601407E")]
        [Address(RVA = "0x12DD530", Offset = "0x12DBF30", VA = "0x1812DD530")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601407E token=0x601407E RVA=0x12DD530"); }
        [Token(Token = "0x601407F")]
        [Address(RVA = "0x12DD620", Offset = "0x12DC020", VA = "0x1812DD620")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601407F token=0x601407F RVA=0x12DD620"); }
    }

    [Token(Token = "0x1400040C")]
    public event Action<int> FoVUpdateAction
    {
        [Token(Token = "0x6014080")]
        [Address(RVA = "0x12DD710", Offset = "0x12DC110", VA = "0x1812DD710", Slot = "18")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014080 token=0x6014080 RVA=0x12DD710"); }
        [Token(Token = "0x6014081")]
        [Address(RVA = "0x12DD820", Offset = "0x12DC220", VA = "0x1812DD820", Slot = "19")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014081 token=0x6014081 RVA=0x12DD820"); }
    }

    [Token(Token = "0x1400040D")]
    public event Action<Coroutine> ChangeFovCoroutineStarted
    {
        [Token(Token = "0x6014082")]
        [Address(RVA = "0x12DD930", Offset = "0x12DC330", VA = "0x1812DD930", Slot = "20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014082 token=0x6014082 RVA=0x12DD930"); }
        [Token(Token = "0x6014083")]
        [Address(RVA = "0x12DDA40", Offset = "0x12DC440", VA = "0x1812DDA40", Slot = "21")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014083 token=0x6014083 RVA=0x12DDA40"); }
    }

    [Token(Token = "0x601408E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public void SetCameraFromSettings(LevelSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601408E token=0x601408E RVA=0x6C2000");
    }

    [Token(Token = "0x601408F")]
    [Address(RVA = "0x12DDD60", Offset = "0x12DC760", VA = "0x1812DDD60", Slot = "36")]
    public void SetCameraFromPrefab([Optional] [CanBeNull] GameObject cameraPrefab, [Optional] [CanBeNull] PrismPreset prismPreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601408F token=0x601408F RVA=0x12DDD60");
    }

    [Token(Token = "0x6014090")]
    [Address(RVA = "0x12DE250", Offset = "0x12DCC50", VA = "0x1812DE250")]
    private static void SetPrismPreset([NotNull] Camera camera, [NotNull] PrismPreset prismPreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014090 token=0x6014090 RVA=0x12DE250");
    }

    [Token(Token = "0x6014091")]
    [Address(RVA = "0x12DE3C0", Offset = "0x12DCDC0", VA = "0x1812DE3C0", Slot = "49")]
    public void SetCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014091 token=0x6014091 RVA=0x12DE3C0");
    }

    [Token(Token = "0x6014092")]
    [Address(RVA = "0x12DE5E0", Offset = "0x12DCFE0", VA = "0x1812DE5E0", Slot = "48")]
    public void GetVRamUsage(out ulong totalVRam, out ulong localBudget, out ulong localCurrentUsage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014092 token=0x6014092 RVA=0x12DE5E0");
    }

    [Token(Token = "0x6014093")]
    [Address(RVA = "0x12DE680", Offset = "0x12DD080", VA = "0x1812DE680", Slot = "47")]
    public void UpdateUseOcclusionCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014093 token=0x6014093 RVA=0x12DE680");
    }

    [Token(Token = "0x6014094")]
    [Address(RVA = "0x12DE8E0", Offset = "0x12DD2E0", VA = "0x1812DE8E0", Slot = "46")]
    public void Blur(bool isActive, float time = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014094 token=0x6014094 RVA=0x12DE8E0");
    }

    [Token(Token = "0x6014095")]
    [Address(RVA = "0x12DEAB0", Offset = "0x12DD4B0", VA = "0x1812DEAB0", Slot = "45")]
    public float IncreaseStreamingMipMapBias(float bias)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014095 token=0x6014095 RVA=0x12DEAB0");
    }

    [Token(Token = "0x6014096")]
    [Address(RVA = "0x12DEBF0", Offset = "0x12DD5F0", VA = "0x1812DEBF0", Slot = "34")]
    public float Distance(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014096 token=0x6014096 RVA=0x12DEBF0");
    }

    [Token(Token = "0x6014097")]
    [Address(RVA = "0x12DEE50", Offset = "0x12DD850", VA = "0x1812DEE50", Slot = "35")]
    public float SqrDistance(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014097 token=0x6014097 RVA=0x12DEE50");
    }

    [Token(Token = "0x6014098")]
    [Address(RVA = "0x12DF030", Offset = "0x12DDA30", VA = "0x1812DF030", Slot = "40")]
    public float SqrDistanceWithZero(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014098 token=0x6014098 RVA=0x12DF030");
    }

    [Token(Token = "0x6014099")]
    [Address(RVA = "0x12DF210", Offset = "0x12DDC10", VA = "0x1812DF210", Slot = "41")]
    public void ForceSetPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014099 token=0x6014099 RVA=0x12DF210");
    }

    [Token(Token = "0x601409A")]
    [Address(RVA = "0x12DF2E0", Offset = "0x12DDCE0", VA = "0x1812DF2E0")]
    private void SetDoFFocalDistance(int fov, float minFov = 55f, float maxFov = 75f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601409A token=0x601409A RVA=0x12DF2E0");
    }

    [Token(Token = "0x601409B")]
    [Address(RVA = "0x12DF360", Offset = "0x12DDD60", VA = "0x1812DF360")]
    private void InitCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601409B token=0x601409B RVA=0x12DF360");
    }

    [Token(Token = "0x601409C")]
    [Address(RVA = "0x12E03F0", Offset = "0x12DEDF0", VA = "0x1812E03F0")]
    private void UpdateStreamingMipmapBias()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601409C token=0x601409C RVA=0x12E03F0");
    }

    [Token(Token = "0x601409D")]
    [Address(RVA = "0x12E0630", Offset = "0x12DF030", VA = "0x1812E0630")]
    private void ApplyFoV(int fov, int minFov, int maxFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601409D token=0x601409D RVA=0x12E0630");
    }

    [Token(Token = "0x601409E")]
    [Address(RVA = "0x12E07F0", Offset = "0x12DF1F0", VA = "0x1812E07F0", Slot = "38")]
    public void SetFov(float x, float time, bool applyFovOnCamera = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601409E token=0x601409E RVA=0x12E07F0");
    }

    [Token(Token = "0x601409F")]
    [Address(RVA = "0x12E0A60", Offset = "0x12DF460", VA = "0x1812E0A60", Slot = "39")]
    public void SetFov(float targetFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601409F token=0x601409F RVA=0x12E0A60");
    }

    [Token(Token = "0x60140A0")]
    [Address(RVA = "0x12E0C80", Offset = "0x12DF680", VA = "0x1812E0C80")]
    [IteratorStateMachine(typeof(_003CSetFovCoroutine_003Ed__109))]
    private IEnumerator SetFovCoroutine(float x, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A0 token=0x60140A0 RVA=0x12E0C80");
    }

    [Token(Token = "0x60140A1")]
    [Address(RVA = "0x12E0D40", Offset = "0x12DF740", VA = "0x1812E0D40", Slot = "33")]
    public void SetOcclusionCullingEnabled(bool? value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A1 token=0x60140A1 RVA=0x12E0D40");
    }

    [Token(Token = "0x60140A2")]
    [Address(RVA = "0x12E0D50", Offset = "0x12DF750", VA = "0x1812E0D50")]
    private void OpticCameraManagerOnOpticTexturesAreChanged(Texture depthBuffer, Texture mvBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A2 token=0x60140A2 RVA=0x12E0D50");
    }

    [Token(Token = "0x60140A3")]
    [Address(RVA = "0x12E0D70", Offset = "0x12DF770", VA = "0x1812E0D70")]
    private void RegisterAudioSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A3 token=0x60140A3 RVA=0x12E0D70");
    }

    [Token(Token = "0x60140A4")]
    [Address(RVA = "0x12E0FF0", Offset = "0x12DF9F0", VA = "0x1812E0FF0")]
    private void OpticCameraManagerOnOpticDisabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A4 token=0x60140A4 RVA=0x12E0FF0");
    }

    [Token(Token = "0x60140A5")]
    [Address(RVA = "0x12E1030", Offset = "0x12DFA30", VA = "0x1812E1030", Slot = "44")]
    public void SetPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A5 token=0x60140A5 RVA=0x12E1030");
    }

    [Token(Token = "0x60140A6")]
    [Address(RVA = "0x12E1500", Offset = "0x12DFF00", VA = "0x1812E1500", Slot = "32")]
    public void SetSpectatingTarget(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A6 token=0x60140A6 RVA=0x12E1500");
    }

    [Token(Token = "0x60140A7")]
    [Address(RVA = "0x12E1560", Offset = "0x12DFF60", VA = "0x1812E1560")]
    private void UpdateOpticSightSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A7 token=0x60140A7 RVA=0x12E1560");
    }

    [Token(Token = "0x60140A8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnCurrentOpticUpdate(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A8 token=0x60140A8 RVA=0x6C2000");
    }

    [Token(Token = "0x60140A9")]
    [Address(RVA = "0x12E1A20", Offset = "0x12E0420", VA = "0x1812E1A20")]
    private void RefreshCurrentOpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140A9 token=0x60140A9 RVA=0x12E1A20");
    }

    [Token(Token = "0x60140AA")]
    [Address(RVA = "0x12E1BE0", Offset = "0x12E05E0", VA = "0x1812E1BE0")]
    private OpticSight GetCurrentOpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140AA token=0x60140AA RVA=0x12E1BE0");
    }

    [Token(Token = "0x60140AB")]
    [Address(RVA = "0x12E1ED0", Offset = "0x12E08D0", VA = "0x1812E1ED0")]
    private bool IsSightRenderer(EntityId entityId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140AB token=0x60140AB RVA=0x12E1ED0");
    }

    [Token(Token = "0x60140AC")]
    [Address(RVA = "0x12E2050", Offset = "0x12E0A50", VA = "0x1812E2050")]
    private void OpticCameraManagerOnOpticEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140AC token=0x60140AC RVA=0x12E2050");
    }

    [Token(Token = "0x60140AD")]
    [Address(RVA = "0x12E29B0", Offset = "0x12E13B0", VA = "0x1812E29B0")]
    private void CollectOpticSightRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140AD token=0x60140AD RVA=0x12E29B0");
    }

    [Token(Token = "0x60140AE")]
    [Address(RVA = "0x12E2F70", Offset = "0x12E1970", VA = "0x1812E2F70")]
    private void OpticCameraManagerOnCollimatorUpdated(CollimatorSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140AE token=0x60140AE RVA=0x12E2F70");
    }

    [Token(Token = "0x60140AF")]
    [Address(RVA = "0x12E3000", Offset = "0x12E1A00", VA = "0x1812E3000")]
    private void OpticCameraManagerOnCollimatorDisabled(CollimatorSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140AF token=0x60140AF RVA=0x12E3000");
    }

    [Token(Token = "0x60140B0")]
    [Address(RVA = "0x12E3040", Offset = "0x12E1A40", VA = "0x1812E3040")]
    public void SetAspectRatio(float division)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B0 token=0x60140B0 RVA=0x12E3040");
    }

    [Token(Token = "0x60140B1")]
    [Address(RVA = "0x12E31C0", Offset = "0x12E1BC0", VA = "0x1812E31C0", Slot = "37")]
    public void SetSuperSampling(float sampling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B1 token=0x60140B1 RVA=0x12E31C0");
    }

    [Token(Token = "0x60140B2")]
    [Address(RVA = "0x12E3210", Offset = "0x12E1C10", VA = "0x1812E3210")]
    public void SetChromaticAberration(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B2 token=0x60140B2 RVA=0x12E3210");
    }

    [Token(Token = "0x60140B3")]
    [Address(RVA = "0x12E3240", Offset = "0x12E1C40", VA = "0x1812E3240")]
    public void SetNoise(bool useNoise)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B3 token=0x60140B3 RVA=0x12E3240");
    }

    [Token(Token = "0x60140B4")]
    [Address(RVA = "0x12E3270", Offset = "0x12E1C70", VA = "0x1812E3270", Slot = "51")]
    public void EnableAutoExposure(bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B4 token=0x60140B4 RVA=0x12E3270");
    }

    [Token(Token = "0x60140B5")]
    [Address(RVA = "0x12E32A0", Offset = "0x12E1CA0", VA = "0x1812E32A0", Slot = "52")]
    public void SetOverallVisibility(float range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B5 token=0x60140B5 RVA=0x12E32A0");
    }

    [Token(Token = "0x60140B6")]
    [Address(RVA = "0x12C7940", Offset = "0x12C6340", VA = "0x1812C7940")]
    public void SetMipStreamingBufferSize(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B6 token=0x60140B6 RVA=0x12C7940");
    }

    [Token(Token = "0x60140B7")]
    [Address(RVA = "0x12C7990", Offset = "0x12C6390", VA = "0x1812C7990")]
    public void SetMipStreamingIOCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B7 token=0x60140B7 RVA=0x12C7990");
    }

    [Token(Token = "0x60140B8")]
    [Address(RVA = "0x12E33D0", Offset = "0x12E1DD0", VA = "0x1812E33D0")]
    public void SetSSAO(ESSAOMode ssaoMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B8 token=0x60140B8 RVA=0x12E33D0");
    }

    [Token(Token = "0x60140B9")]
    [Address(RVA = "0x12E3710", Offset = "0x12E2110", VA = "0x1812E3710")]
    public void SetSharpen(float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140B9 token=0x60140B9 RVA=0x12E3710");
    }

    [Token(Token = "0x60140BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void SetSSR(ESSRMode ssrMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140BA token=0x60140BA RVA=0x6C2000");
    }

    [Token(Token = "0x60140BB")]
    [Address(RVA = "0x12E3730", Offset = "0x12E2130", VA = "0x1812E3730", Slot = "54")]
    public bool UsesDLSSUpscaler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140BB token=0x60140BB RVA=0x12E3730");
    }

    [Token(Token = "0x60140BC")]
    [Address(RVA = "0x12E3750", Offset = "0x12E2150", VA = "0x1812E3750", Slot = "55")]
    public Vector3 RemapToHiRes(Vector3 lowRes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140BC token=0x60140BC RVA=0x12E3750");
    }

    [Token(Token = "0x60140BD")]
    [Address(RVA = "0x12E3780", Offset = "0x12E2180", VA = "0x1812E3780", Slot = "56")]
    public RenderTargetIdentifier GetTargetRt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140BD token=0x60140BD RVA=0x12E3780");
    }

    [Token(Token = "0x60140BE")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "50")]
    public bool GetSSREnabled()
    {
        // Reimplemented token=0x060140BE nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x60140BF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetAntiAliasing(EAntialiasingMode quality, EDLSSMode dlssMode, EFSR2Mode fsr2Mode, EFSR3Mode fsr3Mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140BF token=0x60140BF RVA=0x6C2000");
    }

    [Token(Token = "0x60140C0")]
    [Address(RVA = "0x12E37F0", Offset = "0x12E21F0", VA = "0x1812E37F0")]
    public void SetZBlur(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C0 token=0x60140C0 RVA=0x12E37F0");
    }

    [Token(Token = "0x60140C1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetDLSSPreset(EDLSSPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C1 token=0x60140C1 RVA=0x6C2000");
    }

    [Token(Token = "0x60140C2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetFSR(EFSRMode fsrMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C2 token=0x60140C2 RVA=0x6C2000");
    }

    [Token(Token = "0x60140C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetFSR2(EFSR2Mode fsr2Mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C3 token=0x60140C3 RVA=0x6C2000");
    }

    [Token(Token = "0x60140C4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetFSR3(EFSR3Mode fsr3Mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C4 token=0x60140C4 RVA=0x6C2000");
    }

    [Token(Token = "0x60140C5")]
    [Address(RVA = "0x12E3870", Offset = "0x12E2270", VA = "0x1812E3870")]
    private void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C5 token=0x60140C5 RVA=0x12E3870");
    }

    [Token(Token = "0x60140C6")]
    private void DestroyCameraComponent<T>()
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C6 token=0x60140C6 RVA=unavailable");
    }

    [Token(Token = "0x60140C7")]
    [Address(RVA = "0x12E4240", Offset = "0x12E2C40", VA = "0x1812E4240")]
    private void DisposeAfterPostFxDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C7 token=0x60140C7 RVA=0x12E4240");
    }

    [Token(Token = "0x60140C8")]
    [Address(RVA = "0x12E4250", Offset = "0x12E2C50", VA = "0x1812E4250", Slot = "42")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C8 token=0x60140C8 RVA=0x12E4250");
    }

    [Token(Token = "0x60140C9")]
    [Address(RVA = "0x12E44A0", Offset = "0x12E2EA0", VA = "0x1812E44A0")]
    public CameraManagerMono()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140C9 token=0x60140C9 RVA=0x12E44A0");
    }

    [Token(Token = "0x60140CA")]
    [Address(RVA = "0x12E4680", Offset = "0x12E3080", VA = "0x1812E4680")]
    static CameraManagerMono()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140CA token=0x60140CA RVA=0x12E4680");
    }

    [Token(Token = "0x60140CB")]
    [Address(RVA = "0x12E46E0", Offset = "0x12E30E0", VA = "0x1812E46E0")]
    [CompilerGenerated]
    private void _003CInitCamera_003Eb__104_0(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140CB token=0x60140CB RVA=0x12E46E0");
    }
}
