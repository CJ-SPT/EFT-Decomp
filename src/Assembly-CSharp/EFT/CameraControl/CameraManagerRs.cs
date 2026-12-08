// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cinemachine;
using EFT.Animations;
using EFT.Hideout;
using EFT.NextObservedPlayer;
using EFT.Settings;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using Prism.Utils;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.DLSS;
using RenderStackStructure.ImageEffects.InventoryBlurStructure;
using RenderStackStructure.VolumetricsStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.CameraControl;

[Token(Token = "0x2003497")]
public class CameraManagerRs : ICameraManager
{
    [Serializable]
    [Token(Token = "0x2003498")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010CE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010CE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<OcclusionCullingSwitcher, bool> _003C_003E9__91_0;

        [Token(Token = "0x6013F2C")]
        [Address(RVA = "0x12C93D0", Offset = "0x12C7DD0", VA = "0x1812C93D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F2C token=0x6013F2C RVA=0x12C93D0");
        }

        [Token(Token = "0x6013F2D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F2D token=0x6013F2D RVA=0x6C2000");
        }

        [Token(Token = "0x6013F2E")]
        [Address(RVA = "0x12C9470", Offset = "0x12C7E70", VA = "0x1812C9470")]
        internal bool _003CUpdateUseOcclusionCulling_003Eb__91_0(OcclusionCullingSwitcher switcher)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F2E token=0x6013F2E RVA=0x12C9470");
        }
    }

    [Token(Token = "0x2003499")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass87_0
    {
        [Token(Token = "0x4010CE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RenderStackStructure.Data.CameraType cameraType;

        [Token(Token = "0x4010CE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CameraManagerRs _003C_003E4__this;

        [Token(Token = "0x6013F2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass87_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F2F token=0x6013F2F RVA=0x6C2000");
        }

        [Token(Token = "0x6013F30")]
        [Address(RVA = "0x12C94A0", Offset = "0x12C7EA0", VA = "0x1812C94A0")]
        internal VolumeValue<float> _003CRegisterCameras_003Eb__0(RenderStack stack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F30 token=0x6013F30 RVA=0x12C94A0");
        }

        [Token(Token = "0x6013F31")]
        [Address(RVA = "0x12C9620", Offset = "0x12C8020", VA = "0x1812C9620")]
        internal void _003CRegisterCameras_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F31 token=0x6013F31 RVA=0x12C9620");
        }
    }

    [Token(Token = "0x200349A")]
    [CompilerGenerated]
    private sealed class _003CSetFovCoroutine_003Ed__107 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010CE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010CE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010CE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float x;

        [Token(Token = "0x4010CEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CameraManagerRs _003C_003E4__this;

        [Token(Token = "0x4010CEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float time;

        [Token(Token = "0x4010CEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _003CtargetFov_003E5__2;

        [Token(Token = "0x4010CED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CnormalTime_003E5__3;

        [Token(Token = "0x17003444")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6013F35")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F35 token=0x6013F35 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003445")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013F37")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F37 token=0x6013F37 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013F32")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetFovCoroutine_003Ed__107(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F32 token=0x6013F32 RVA=0x6C2010");
        }

        [Token(Token = "0x6013F33")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F33 token=0x6013F33 RVA=0x6C2000");
        }

        [Token(Token = "0x6013F34")]
        [Address(RVA = "0x12C9730", Offset = "0x12C8130", VA = "0x1812C9730", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F34 token=0x6013F34 RVA=0x12C9730");
        }

        [Token(Token = "0x6013F36")]
        [Address(RVA = "0x12C9A90", Offset = "0x12C8490", VA = "0x1812C9A90", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F36 token=0x6013F36 RVA=0x12C9A90");
        }
    }

    [Token(Token = "0x4010CBE")]
    private const string CAMERA_NAME = "FPS Camera RS";

    [Token(Token = "0x4010CBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private AimController _aimController;

    [Token(Token = "0x4010CC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private CrosshairEffectController _crosshairEffectController;

    [Token(Token = "0x4010CC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _isAiming;

    [Token(Token = "0x4010CC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
    private bool _usesTemporalJitter;

    [Token(Token = "0x4010CC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private EmptyEffectController _effectController;

    [Token(Token = "0x4010CC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private EmptyPostFx _postFx;

    [Token(Token = "0x4010CC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private LevelSettings _actualSettings;

    [Token(Token = "0x4010CC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private CameraLodBiasController _cameraLodBiasController;

    [Token(Token = "0x4010CC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _fov;

    [Token(Token = "0x4010CC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private FlareManager _flareManager;

    [Token(Token = "0x4010CC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private RenderStackStructure.ImageEffects.InventoryBlurStructure.InventoryBlur _blur;

    [Token(Token = "0x4010CCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Coroutine _fovCoroutine;

    [Token(Token = "0x4010CCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private bool? _occlusionCullingEnabled;

    [Token(Token = "0x4010CCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private StreamingController _streamingController;

    [Token(Token = "0x4010CCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private VRamUsageWrapper _vramWrapper;

    [Token(Token = "0x4010CCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly OpticCameraManagerRs _opticCameraManager;

    [Token(Token = "0x4010CCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly List<Action> _actionsToDispose;

    [Token(Token = "0x4010CD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private RenderStack _renderStack;

    [Token(Token = "0x4010CD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Player _player;

    [Token(Token = "0x4010CD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private ObservedPlayerView _spectatingTarget;

    [Token(Token = "0x4010CD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private ProceduralWeaponAnimation _opticSightSource;

    [Token(Token = "0x4010CD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private ReflexController _reflexController;

    [Token(Token = "0x4010CD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Renderer[] _nonLensRenderer;

    [Token(Token = "0x4010CD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Renderer[] _sightRenderers;

    [Token(Token = "0x4010CD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Renderer[] _handsRenderers;

    [Token(Token = "0x4010CD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private IHideoutCameraFlashlight Flashlight__BackingField;

    [Token(Token = "0x4010CD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private float LaserBeamFovFactor__BackingField;

    [Token(Token = "0x4010CDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    [CompilerGenerated]
    private bool ApplyDovFovOnCamera__BackingField;

    [Token(Token = "0x4010CDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Camera Camera__BackingField;

    [Token(Token = "0x4010CDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<float> m_OnFovChanged;

    [Token(Token = "0x4010CDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action m_OnCameraChanged;

    [Token(Token = "0x4010CDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Action<int> m_FoVUpdateAction;

    [Token(Token = "0x4010CDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private Action<Coroutine> m_ChangeFovCoroutineStarted;

    [Token(Token = "0x4010CE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action<bool, bool> m_OnDepthOfFieldChanged;

    [Token(Token = "0x4010CE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private Action<bool> m_OnChromaticAberrationChanged;

    [Token(Token = "0x4010CE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private Action m_OnGraphicsSettingsChanged;

    [Token(Token = "0x17003438")]
    public IOpticCameraManager OpticCameraManager
    {
        [Token(Token = "0x6013EBD")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EBD token=0x6013EBD RVA=0x702D60"); }
    }

    [Token(Token = "0x17003439")]
    public IEffectsController EffectsController
    {
        [Token(Token = "0x6013EBE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EBE token=0x6013EBE RVA=0x7246A0"); }
    }

    [Token(Token = "0x1700343A")]
    public IReflexController ReflexController
    {
        [Token(Token = "0x6013EBF")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EBF token=0x6013EBF RVA=0x722BC0"); }
    }

    [Token(Token = "0x1700343B")]
    public IHideoutCameraFlashlight Flashlight
    {
        [Token(Token = "0x6013EC0")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013EC0 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Flashlight__BackingField;
        }
        [Token(Token = "0x6013EC1")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EC1 token=0x6013EC1 RVA=0x722D80"); }
    }

    [Token(Token = "0x1700343C")]
    public IGradingPostFx PostFX
    {
        [Token(Token = "0x6013EC2")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EC2 token=0x6013EC2 RVA=0x78C440"); }
    }

    [Token(Token = "0x1700343D")]
    public ICrosshairEffectController CrosshairEffectController
    {
        [Token(Token = "0x6013EC3")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EC3 token=0x6013EC3 RVA=0x765DD0"); }
    }

    [Token(Token = "0x1700343E")]
    public float LaserBeamFovFactor
    {
        [Token(Token = "0x6013EC4")]
        [Address(RVA = "0x12BED50", Offset = "0x12BD750", VA = "0x1812BED50", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013EC4 nativeRVA=0x12BED50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LaserBeamFovFactor__BackingField;
        }
        [Token(Token = "0x6013EC5")]
        [Address(RVA = "0x12BED60", Offset = "0x12BD760", VA = "0x1812BED60", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013EC5 nativeRVA=0x12BED60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LaserBeamFovFactor__BackingField = value;
        }
    }

    [Token(Token = "0x1700343F")]
    public bool IsOcclusionCullingAllowed
    {
        [Token(Token = "0x6013EC6")]
        [Address(RVA = "0x12BED70", Offset = "0x12BD770", VA = "0x1812BED70", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EC6 token=0x6013EC6 RVA=0x12BED70"); }
    }

    [Token(Token = "0x17003440")]
    public bool ApplyDovFovOnCamera
    {
        [Token(Token = "0x6013EC7")]
        [Address(RVA = "0x12BEDC0", Offset = "0x12BD7C0", VA = "0x1812BEDC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013EC7 nativeRVA=0x12BEDC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ApplyDovFovOnCamera__BackingField;
        }
        [Token(Token = "0x6013EC8")]
        [Address(RVA = "0x12BEDD0", Offset = "0x12BD7D0", VA = "0x1812BEDD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013EC8 nativeRVA=0x12BEDD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ApplyDovFovOnCamera__BackingField = value;
        }
    }

    [Token(Token = "0x17003441")]
    public Camera Camera
    {
        [Token(Token = "0x6013EC9")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013EC9 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
        [Token(Token = "0x6013ECA")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ECA token=0x6013ECA RVA=0x722E60"); }
    }

    [Token(Token = "0x17003442")]
    public float Fov
    {
        [Token(Token = "0x6013ECB")]
        [Address(RVA = "0x12BEDE0", Offset = "0x12BD7E0", VA = "0x1812BEDE0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ECB token=0x6013ECB RVA=0x12BEDE0"); }
        [Token(Token = "0x6013ECC")]
        [Address(RVA = "0x12BEEA0", Offset = "0x12BD8A0", VA = "0x1812BEEA0", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ECC token=0x6013ECC RVA=0x12BEEA0"); }
    }

    [Token(Token = "0x17003443")]
    public bool IsActive
    {
        [Token(Token = "0x6013ECD")]
        [Address(RVA = "0x12BF0D0", Offset = "0x12BDAD0", VA = "0x1812BF0D0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ECD token=0x6013ECD RVA=0x12BF0D0"); }
        [Token(Token = "0x6013ECE")]
        [Address(RVA = "0x12BF180", Offset = "0x12BDB80", VA = "0x1812BF180", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ECE token=0x6013ECE RVA=0x12BF180"); }
    }

    [Token(Token = "0x140003F9")]
    public event Action<float> OnFovChanged
    {
        [Token(Token = "0x6013ECF")]
        [Address(RVA = "0x12BF1C0", Offset = "0x12BDBC0", VA = "0x1812BF1C0", Slot = "22")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ECF token=0x6013ECF RVA=0x12BF1C0"); }
        [Token(Token = "0x6013ED0")]
        [Address(RVA = "0x12BF2E0", Offset = "0x12BDCE0", VA = "0x1812BF2E0", Slot = "23")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED0 token=0x6013ED0 RVA=0x12BF2E0"); }
    }

    [Token(Token = "0x140003FA")]
    public event Action OnCameraChanged
    {
        [Token(Token = "0x6013ED1")]
        [Address(RVA = "0x12BF400", Offset = "0x12BDE00", VA = "0x1812BF400", Slot = "24")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED1 token=0x6013ED1 RVA=0x12BF400"); }
        [Token(Token = "0x6013ED2")]
        [Address(RVA = "0x12BF500", Offset = "0x12BDF00", VA = "0x1812BF500", Slot = "25")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED2 token=0x6013ED2 RVA=0x12BF500"); }
    }

    [Token(Token = "0x140003FB")]
    public event Action<int> FoVUpdateAction
    {
        [Token(Token = "0x6013ED3")]
        [Address(RVA = "0x12BF600", Offset = "0x12BE000", VA = "0x1812BF600", Slot = "18")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED3 token=0x6013ED3 RVA=0x12BF600"); }
        [Token(Token = "0x6013ED4")]
        [Address(RVA = "0x12BF720", Offset = "0x12BE120", VA = "0x1812BF720", Slot = "19")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED4 token=0x6013ED4 RVA=0x12BF720"); }
    }

    [Token(Token = "0x140003FC")]
    public event Action<Coroutine> ChangeFovCoroutineStarted
    {
        [Token(Token = "0x6013ED5")]
        [Address(RVA = "0x12BF840", Offset = "0x12BE240", VA = "0x1812BF840", Slot = "20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED5 token=0x6013ED5 RVA=0x12BF840"); }
        [Token(Token = "0x6013ED6")]
        [Address(RVA = "0x12BF960", Offset = "0x12BE360", VA = "0x1812BF960", Slot = "21")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED6 token=0x6013ED6 RVA=0x12BF960"); }
    }

    [Token(Token = "0x140003FD")]
    public event Action<bool, bool> OnDepthOfFieldChanged
    {
        [Token(Token = "0x6013ED7")]
        [Address(RVA = "0x12BFA80", Offset = "0x12BE480", VA = "0x1812BFA80", Slot = "26")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED7 token=0x6013ED7 RVA=0x12BFA80"); }
        [Token(Token = "0x6013ED8")]
        [Address(RVA = "0x12BFBA0", Offset = "0x12BE5A0", VA = "0x1812BFBA0", Slot = "27")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED8 token=0x6013ED8 RVA=0x12BFBA0"); }
    }

    [Token(Token = "0x140003FE")]
    public event Action<bool> OnChromaticAberrationChanged
    {
        [Token(Token = "0x6013ED9")]
        [Address(RVA = "0x12BFCC0", Offset = "0x12BE6C0", VA = "0x1812BFCC0", Slot = "28")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ED9 token=0x6013ED9 RVA=0x12BFCC0"); }
        [Token(Token = "0x6013EDA")]
        [Address(RVA = "0x12BFDE0", Offset = "0x12BE7E0", VA = "0x1812BFDE0", Slot = "29")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EDA token=0x6013EDA RVA=0x12BFDE0"); }
    }

    [Token(Token = "0x140003FF")]
    public event Action OnGraphicsSettingsChanged
    {
        [Token(Token = "0x6013EDB")]
        [Address(RVA = "0x12BFF00", Offset = "0x12BE900", VA = "0x1812BFF00", Slot = "30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EDB token=0x6013EDB RVA=0x12BFF00"); }
        [Token(Token = "0x6013EDC")]
        [Address(RVA = "0x12C0000", Offset = "0x12BEA00", VA = "0x1812C0000", Slot = "31")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EDC token=0x6013EDC RVA=0x12C0000"); }
    }

    [Token(Token = "0x6013EDD")]
    [Address(RVA = "0x12C0100", Offset = "0x12BEB00", VA = "0x1812C0100", Slot = "43")]
    public void SetCameraFromSettings(LevelSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EDD token=0x6013EDD RVA=0x12C0100");
    }

    [Token(Token = "0x6013EDE")]
    [Address(RVA = "0x12C01A0", Offset = "0x12BEBA0", VA = "0x1812C01A0", Slot = "36")]
    public void SetCameraFromPrefab([Optional] GameObject cameraPrefab, [Optional] PrismPreset prismPreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EDE token=0x6013EDE RVA=0x12C01A0");
    }

    [Token(Token = "0x6013EDF")]
    [Address(RVA = "0x12C01D0", Offset = "0x12BEBD0", VA = "0x1812C01D0")]
    private static Camera InstantiateCamera(GameObject cameraPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EDF token=0x6013EDF RVA=0x12C01D0");
    }

    [Token(Token = "0x6013EE0")]
    [Address(RVA = "0x12C02B0", Offset = "0x12BECB0", VA = "0x1812C02B0")]
    private void SetupCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE0 token=0x6013EE0 RVA=0x12C02B0");
    }

    [Token(Token = "0x6013EE1")]
    [Address(RVA = "0x12C0330", Offset = "0x12BED30", VA = "0x1812C0330", Slot = "49")]
    public void SetCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE1 token=0x6013EE1 RVA=0x12C0330");
    }

    [Token(Token = "0x6013EE2")]
    [Address(RVA = "0x12C08C0", Offset = "0x12BF2C0", VA = "0x1812C08C0")]
    private void SetEffectController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE2 token=0x6013EE2 RVA=0x12C08C0");
    }

    [Token(Token = "0x6013EE3")]
    [Address(RVA = "0x12C0AB0", Offset = "0x12BF4B0", VA = "0x1812C0AB0")]
    private void RegisterCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE3 token=0x6013EE3 RVA=0x12C0AB0");
    }

    [Token(Token = "0x6013EE4")]
    [Address(RVA = "0x12C1610", Offset = "0x12C0010", VA = "0x1812C1610")]
    private void OnCinemachineCameraUpdated(CinemachineBrain brain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE4 token=0x6013EE4 RVA=0x12C1610");
    }

    [Token(Token = "0x6013EE5")]
    [Address(RVA = "0x12C1A10", Offset = "0x12C0410", VA = "0x1812C1A10")]
    private void ApplyEffectiveFovToLodBias(float fov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE5 token=0x6013EE5 RVA=0x12C1A10");
    }

    [Token(Token = "0x6013EE6")]
    [Address(RVA = "0x12C1A80", Offset = "0x12C0480", VA = "0x1812C1A80", Slot = "48")]
    public void GetVRamUsage(out ulong totalVRam, out ulong localBudget, out ulong localCurrentUsage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE6 token=0x6013EE6 RVA=0x12C1A80");
    }

    [Token(Token = "0x6013EE7")]
    [Address(RVA = "0x12C1B20", Offset = "0x12C0520", VA = "0x1812C1B20", Slot = "47")]
    public void UpdateUseOcclusionCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE7 token=0x6013EE7 RVA=0x12C1B20");
    }

    [Token(Token = "0x6013EE8")]
    [Address(RVA = "0x12C1D70", Offset = "0x12C0770", VA = "0x1812C1D70", Slot = "46")]
    public void Blur(bool isActive, float time = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE8 token=0x6013EE8 RVA=0x12C1D70");
    }

    [Token(Token = "0x6013EE9")]
    [Address(RVA = "0x12C1DB0", Offset = "0x12C07B0", VA = "0x1812C1DB0", Slot = "45")]
    public float IncreaseStreamingMipMapBias(float bias)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EE9 token=0x6013EE9 RVA=0x12C1DB0");
    }

    [Token(Token = "0x6013EEA")]
    [Address(RVA = "0x12C1EF0", Offset = "0x12C08F0", VA = "0x1812C1EF0", Slot = "34")]
    public float Distance(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EEA token=0x6013EEA RVA=0x12C1EF0");
    }

    [Token(Token = "0x6013EEB")]
    [Address(RVA = "0x12C2160", Offset = "0x12C0B60", VA = "0x1812C2160", Slot = "35")]
    public float SqrDistance(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EEB token=0x6013EEB RVA=0x12C2160");
    }

    [Token(Token = "0x6013EEC")]
    [Address(RVA = "0x12C2350", Offset = "0x12C0D50", VA = "0x1812C2350", Slot = "40")]
    public float SqrDistanceWithZero(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EEC token=0x6013EEC RVA=0x12C2350");
    }

    [Token(Token = "0x6013EED")]
    [Address(RVA = "0x12C2540", Offset = "0x12C0F40", VA = "0x1812C2540", Slot = "41")]
    public void ForceSetPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EED token=0x6013EED RVA=0x12C2540");
    }

    [Token(Token = "0x6013EEE")]
    [Address(RVA = "0x12C2610", Offset = "0x12C1010", VA = "0x1812C2610")]
    private void SetDoFFocalDistance(int fov, float minFov = 55f, float maxFov = 75f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EEE token=0x6013EEE RVA=0x12C2610");
    }

    [Token(Token = "0x6013EEF")]
    [Address(RVA = "0x12C2690", Offset = "0x12C1090", VA = "0x1812C2690")]
    private void InitCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EEF token=0x6013EEF RVA=0x12C2690");
    }

    [Token(Token = "0x6013EF0")]
    [Address(RVA = "0x12C2E80", Offset = "0x12C1880", VA = "0x1812C2E80")]
    private void BindSettings(SettingsManager settingsManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF0 token=0x6013EF0 RVA=0x12C2E80");
    }

    [Token(Token = "0x6013EF1")]
    [Address(RVA = "0x12C34B0", Offset = "0x12C1EB0", VA = "0x1812C34B0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF1 token=0x6013EF1 RVA=0x12C34B0");
    }

    [Token(Token = "0x6013EF2")]
    [Address(RVA = "0x12C3560", Offset = "0x12C1F60", VA = "0x1812C3560")]
    private void UpdateStreamingMipmapBias()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF2 token=0x6013EF2 RVA=0x12C3560");
    }

    [Token(Token = "0x6013EF3")]
    [Address(RVA = "0x12C3780", Offset = "0x12C2180", VA = "0x1812C3780")]
    public void UpdateAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF3 token=0x6013EF3 RVA=0x12C3780");
    }

    [Token(Token = "0x6013EF4")]
    [Address(RVA = "0x12C3A50", Offset = "0x12C2450", VA = "0x1812C3A50")]
    private void ApplyFoV(int fov, int minFov, int maxFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF4 token=0x6013EF4 RVA=0x12C3A50");
    }

    [Token(Token = "0x6013EF5")]
    [Address(RVA = "0x12C3BF0", Offset = "0x12C25F0", VA = "0x1812C3BF0", Slot = "38")]
    public void SetFov(float x, float time, bool applyFovOnCamera = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF5 token=0x6013EF5 RVA=0x12C3BF0");
    }

    [Token(Token = "0x6013EF6")]
    [Address(RVA = "0x12C3E50", Offset = "0x12C2850", VA = "0x1812C3E50", Slot = "39")]
    public void SetFov(float targetFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF6 token=0x6013EF6 RVA=0x12C3E50");
    }

    [Token(Token = "0x6013EF7")]
    [Address(RVA = "0x12C3FC0", Offset = "0x12C29C0", VA = "0x1812C3FC0")]
    [IteratorStateMachine(typeof(_003CSetFovCoroutine_003Ed__107))]
    private IEnumerator SetFovCoroutine(float x, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF7 token=0x6013EF7 RVA=0x12C3FC0");
    }

    [Token(Token = "0x6013EF8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    public void SetOcclusionCullingEnabled(bool? value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF8 token=0x6013EF8 RVA=0x6C2000");
    }

    [Token(Token = "0x6013EF9")]
    [Address(RVA = "0x12C4080", Offset = "0x12C2A80", VA = "0x1812C4080")]
    private void RegisterAudioSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EF9 token=0x6013EF9 RVA=0x12C4080");
    }

    [Token(Token = "0x6013EFA")]
    [Address(RVA = "0x12C42C0", Offset = "0x12C2CC0", VA = "0x1812C42C0")]
    private void OpticCameraManagerOnOpticDisabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EFA token=0x6013EFA RVA=0x12C42C0");
    }

    [Token(Token = "0x6013EFB")]
    [Address(RVA = "0x12C42F0", Offset = "0x12C2CF0", VA = "0x1812C42F0", Slot = "44")]
    public void SetPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EFB token=0x6013EFB RVA=0x12C42F0");
    }

    [Token(Token = "0x6013EFC")]
    [Address(RVA = "0x12C4600", Offset = "0x12C3000", VA = "0x1812C4600", Slot = "32")]
    public void SetSpectatingTarget(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EFC token=0x6013EFC RVA=0x12C4600");
    }

    [Token(Token = "0x6013EFD")]
    [Address(RVA = "0x12C4660", Offset = "0x12C3060", VA = "0x1812C4660")]
    private void UpdateOpticSightSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EFD token=0x6013EFD RVA=0x12C4660");
    }

    [Token(Token = "0x6013EFE")]
    [Address(RVA = "0x12C4B20", Offset = "0x12C3520", VA = "0x1812C4B20")]
    private void OnCurrentOpticUpdate(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EFE token=0x6013EFE RVA=0x12C4B20");
    }

    [Token(Token = "0x6013EFF")]
    [Address(RVA = "0x12C4B30", Offset = "0x12C3530", VA = "0x1812C4B30")]
    private void RefreshCurrentOpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EFF token=0x6013EFF RVA=0x12C4B30");
    }

    [Token(Token = "0x6013F00")]
    [Address(RVA = "0x12C4E00", Offset = "0x12C3800", VA = "0x1812C4E00")]
    private OpticSight GetAimedOpticSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F00 token=0x6013F00 RVA=0x12C4E00");
    }

    [Token(Token = "0x6013F01")]
    [Address(RVA = "0x12C50F0", Offset = "0x12C3AF0", VA = "0x1812C50F0")]
    private bool IsSightRenderer(EntityId entityId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F01 token=0x6013F01 RVA=0x12C50F0");
    }

    [Token(Token = "0x6013F02")]
    [Address(RVA = "0x12C5270", Offset = "0x12C3C70", VA = "0x1812C5270")]
    private void OpticCameraManagerOnOpticEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F02 token=0x6013F02 RVA=0x12C5270");
    }

    [Token(Token = "0x6013F03")]
    [Address(RVA = "0x12C57B0", Offset = "0x12C41B0", VA = "0x1812C57B0")]
    private void CollectOpticSightRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F03 token=0x6013F03 RVA=0x12C57B0");
    }

    [Token(Token = "0x6013F04")]
    [Address(RVA = "0x12C5C30", Offset = "0x12C4630", VA = "0x1812C5C30")]
    private bool ShouldAddNonLensRenderer(Renderer renderer, Renderer lensRenderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F04 token=0x6013F04 RVA=0x12C5C30");
    }

    [Token(Token = "0x6013F05")]
    [Address(RVA = "0x12C5F20", Offset = "0x12C4920", VA = "0x1812C5F20")]
    private void AddNonLensRenderer(Renderer renderer, ref int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F05 token=0x6013F05 RVA=0x12C5F20");
    }

    [Token(Token = "0x6013F06")]
    [Address(RVA = "0x12C6020", Offset = "0x12C4A20", VA = "0x1812C6020")]
    private void EnsureNonLensRendererCapacity(int requiredCapacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F06 token=0x6013F06 RVA=0x12C6020");
    }

    [Token(Token = "0x6013F07")]
    [Address(RVA = "0x12C60B0", Offset = "0x12C4AB0", VA = "0x1812C60B0")]
    private void EnsureSightRendererCapacity(int requiredCapacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F07 token=0x6013F07 RVA=0x12C60B0");
    }

    [Token(Token = "0x6013F08")]
    [Address(RVA = "0x12C6120", Offset = "0x12C4B20", VA = "0x1812C6120")]
    private void OpticCameraManagerOnCollimatorEnabled(CollimatorSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F08 token=0x6013F08 RVA=0x12C6120");
    }

    [Token(Token = "0x6013F09")]
    [Address(RVA = "0x12C6230", Offset = "0x12C4C30", VA = "0x1812C6230")]
    private void OpticCameraManagerOnCollimatorUpdated(CollimatorSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F09 token=0x6013F09 RVA=0x12C6230");
    }

    [Token(Token = "0x6013F0A")]
    [Address(RVA = "0x12C62D0", Offset = "0x12C4CD0", VA = "0x1812C62D0")]
    private void OpticCameraManagerOnCollimatorDisabled(CollimatorSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F0A token=0x6013F0A RVA=0x12C62D0");
    }

    [Token(Token = "0x6013F0B")]
    [Address(RVA = "0x12C63E0", Offset = "0x12C4DE0", VA = "0x1812C63E0")]
    public void SetAspectRatio(float division)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F0B token=0x6013F0B RVA=0x12C63E0");
    }

    [Token(Token = "0x6013F0C")]
    [Address(RVA = "0x12C42C0", Offset = "0x12C2CC0", VA = "0x1812C42C0", Slot = "37")]
    public void SetSuperSampling(float sampling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F0C token=0x6013F0C RVA=0x12C42C0");
    }

    [Token(Token = "0x6013F0D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "51")]
    public void EnableAutoExposure(bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F0D token=0x6013F0D RVA=0x6C2000");
    }

    [Token(Token = "0x6013F0E")]
    [Address(RVA = "0x12C6470", Offset = "0x12C4E70", VA = "0x1812C6470", Slot = "52")]
    public void SetOverallVisibility(float range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F0E token=0x6013F0E RVA=0x12C6470");
    }

    [Token(Token = "0x6013F0F")]
    [Address(RVA = "0x12C65B0", Offset = "0x12C4FB0", VA = "0x1812C65B0", Slot = "53")]
    public void SetSSR(ESSRMode ssrMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F0F token=0x6013F0F RVA=0x12C65B0");
    }

    [Token(Token = "0x6013F10")]
    [Address(RVA = "0x12C66F0", Offset = "0x12C50F0", VA = "0x1812C66F0")]
    public void SetVolumetricLight(bool isEnabled, VolumetricResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F10 token=0x6013F10 RVA=0x12C66F0");
    }

    [Token(Token = "0x6013F11")]
    [Address(RVA = "0x12C6790", Offset = "0x12C5190", VA = "0x1812C6790", Slot = "54")]
    public bool UsesDLSSUpscaler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F11 token=0x6013F11 RVA=0x12C6790");
    }

    [Token(Token = "0x6013F12")]
    [Address(RVA = "0x6C36D0", Offset = "0x6C20D0", VA = "0x1806C36D0", Slot = "55")]
    public Vector3 RemapToHiRes(Vector3 lowRes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F12 token=0x6013F12 RVA=0x6C36D0");
    }

    [Token(Token = "0x6013F13")]
    [Address(RVA = "0x6C3580", Offset = "0x6C1F80", VA = "0x1806C3580", Slot = "56")]
    public RenderTargetIdentifier GetTargetRt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F13 token=0x6013F13 RVA=0x6C3580");
    }

    [Token(Token = "0x6013F14")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "50")]
    public bool GetSSREnabled()
    {
        // Reimplemented token=0x06013F14 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6013F15")]
    [Address(RVA = "0x12C67D0", Offset = "0x12C51D0", VA = "0x1812C67D0")]
    private void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F15 token=0x6013F15 RVA=0x12C67D0");
    }

    [Token(Token = "0x6013F16")]
    private void DestroyCameraComponent<T>()
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F16 token=0x6013F16 RVA=unavailable");
    }

    [Token(Token = "0x6013F17")]
    [Address(RVA = "0x12C74A0", Offset = "0x12C5EA0", VA = "0x1812C74A0", Slot = "42")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F17 token=0x6013F17 RVA=0x12C74A0");
    }

    [Token(Token = "0x6013F18")]
    [Address(RVA = "0x12C7940", Offset = "0x12C6340", VA = "0x1812C7940")]
    public void SetMipStreamingBufferSize(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F18 token=0x6013F18 RVA=0x12C7940");
    }

    [Token(Token = "0x6013F19")]
    [Address(RVA = "0x12C7990", Offset = "0x12C6390", VA = "0x1812C7990")]
    public void SetMipStreamingIOCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F19 token=0x6013F19 RVA=0x12C7990");
    }

    [Token(Token = "0x6013F1A")]
    [Address(RVA = "0x12C79E0", Offset = "0x12C63E0", VA = "0x1812C79E0")]
    public void SetupMandatorySettings(
        EAntialiasingMode antialiasingMode,
        EFSR2Mode fsr2Mode,
        EFSR3Mode fsr3Mode,
        EDLSSMode dlssMode,
        ESamplingMode samplingMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F1A token=0x6013F1A RVA=0x12C79E0");
    }

    [Token(Token = "0x6013F1B")]
    [Address(RVA = "0x12C80E0", Offset = "0x12C6AE0", VA = "0x1812C80E0")]
    private static bool IsTaaMode(EAntialiasingMode antialiasingMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F1B token=0x6013F1B RVA=0x12C80E0");
    }

    [Token(Token = "0x6013F1C")]
    [Address(RVA = "0x12C80F0", Offset = "0x12C6AF0", VA = "0x1812C80F0")]
    private void SetTemporalShaderKeywords(bool taaEnabled, bool dlssEnabledOnMainCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F1C token=0x6013F1C RVA=0x12C80F0");
    }

    [Token(Token = "0x6013F1D")]
    [Address(RVA = "0x12C8160", Offset = "0x12C6B60", VA = "0x1812C8160")]
    private void SetAntiAliasing(EAntialiasingMode quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F1D token=0x6013F1D RVA=0x12C8160");
    }

    [Token(Token = "0x6013F1E")]
    [Address(RVA = "0x12C8290", Offset = "0x12C6C90", VA = "0x1812C8290")]
    private void SetAntiAliasingForOpticCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F1E token=0x6013F1E RVA=0x12C8290");
    }

    [Token(Token = "0x6013F1F")]
    [Address(RVA = "0x12C82D0", Offset = "0x12C6CD0", VA = "0x1812C82D0")]
    private void SetSupersampling(ESamplingMode samplingMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F1F token=0x6013F1F RVA=0x12C82D0");
    }

    [Token(Token = "0x6013F20")]
    [Address(RVA = "0x12C83F0", Offset = "0x12C6DF0", VA = "0x1812C83F0")]
    private void SetFSR2(EFSR2Mode fsrMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F20 token=0x6013F20 RVA=0x12C83F0");
    }

    [Token(Token = "0x6013F21")]
    [Address(RVA = "0x12C8500", Offset = "0x12C6F00", VA = "0x1812C8500")]
    private void SetFSR3(EFSR3Mode fsrMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F21 token=0x6013F21 RVA=0x12C8500");
    }

    [Token(Token = "0x6013F22")]
    [Address(RVA = "0x12C8610", Offset = "0x12C7010", VA = "0x1812C8610")]
    private void SetDlss(EDLSSMode dlssMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F22 token=0x6013F22 RVA=0x12C8610");
    }

    [Token(Token = "0x6013F23")]
    [Address(RVA = "0x12C8730", Offset = "0x12C7130", VA = "0x1812C8730")]
    public void SetZBlur(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F23 token=0x6013F23 RVA=0x12C8730");
    }

    [Token(Token = "0x6013F24")]
    [Address(RVA = "0x12C87E0", Offset = "0x12C71E0", VA = "0x1812C87E0")]
    public void SetDlssPreset(EDLSSPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F24 token=0x6013F24 RVA=0x12C87E0");
    }

    [Token(Token = "0x6013F25")]
    [Address(RVA = "0x12C8860", Offset = "0x12C7260", VA = "0x1812C8860")]
    public void SetSSAO(ESSAOMode ssaoMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F25 token=0x6013F25 RVA=0x12C8860");
    }

    [Token(Token = "0x6013F26")]
    [Address(RVA = "0x12C8B50", Offset = "0x12C7550", VA = "0x1812C8B50")]
    public void SetSharpen(float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F26 token=0x6013F26 RVA=0x12C8B50");
    }

    [Token(Token = "0x6013F27")]
    [Address(RVA = "0x12C8C10", Offset = "0x12C7610", VA = "0x1812C8C10")]
    public void SetNoise(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F27 token=0x6013F27 RVA=0x12C8C10");
    }

    [Token(Token = "0x6013F28")]
    [Address(RVA = "0x12C8DC0", Offset = "0x12C77C0", VA = "0x1812C8DC0")]
    public void SetChromaticAberration(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F28 token=0x6013F28 RVA=0x12C8DC0");
    }

    [Token(Token = "0x6013F29")]
    [Address(RVA = "0x12C8DE0", Offset = "0x12C77E0", VA = "0x1812C8DE0")]
    public void SetTextureQuality(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F29 token=0x6013F29 RVA=0x12C8DE0");
    }

    [Token(Token = "0x6013F2A")]
    [Address(RVA = "0x12C8E60", Offset = "0x12C7860", VA = "0x1812C8E60")]
    public CameraManagerRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F2A token=0x6013F2A RVA=0x12C8E60");
    }

    [Token(Token = "0x6013F2B")]
    [Address(RVA = "0x12C9050", Offset = "0x12C7A50", VA = "0x1812C9050")]
    [CompilerGenerated]
    private void _003CSetCamera_003Eb__85_0(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F2B token=0x6013F2B RVA=0x12C9050");
    }
}
