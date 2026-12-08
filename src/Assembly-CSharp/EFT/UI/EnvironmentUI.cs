// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Customization;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003818")]
public sealed class EnvironmentUI : MonoBehaviourSingleton<EnvironmentUI>
{
    [Serializable]
    [Token(Token = "0x2003819")]
    public class EnvironmentData
    {
        [Token(Token = "0x401209E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EEnvironmentUIType Type;

        [Token(Token = "0x401209F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string SceneName;

        [Token(Token = "0x60157A5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public EnvironmentData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A5 token=0x60157A5 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200381A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40120A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40120A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<CustomizationEnvironmentUI, EEnvironmentUIType> _003C_003E9__47_0;

        [Token(Token = "0x60157A6")]
        [Address(RVA = "0x14E60C0", Offset = "0x14E4AC0", VA = "0x1814E60C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A6 token=0x60157A6 RVA=0x14E60C0");
        }

        [Token(Token = "0x60157A7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A7 token=0x60157A7 RVA=0x6C2000");
        }

        [Token(Token = "0x60157A8")]
        [Address(RVA = "0x14E6160", Offset = "0x14E4B60", VA = "0x1814E6160")]
        internal EEnvironmentUIType _003CGetRandomEnvironment_003Eb__47_0(CustomizationEnvironmentUI environment)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A8 token=0x60157A8 RVA=0x14E6160");
        }
    }

    [Token(Token = "0x200381B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x40120A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Image imageToFadeOut;

        [Token(Token = "0x60157A9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A9 token=0x60157A9 RVA=0x6C2000");
        }

        [Token(Token = "0x60157AA")]
        [Address(RVA = "0x14E6180", Offset = "0x14E4B80", VA = "0x1814E6180")]
        internal void _003CSwitchGlows_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157AA token=0x60157AA RVA=0x14E6180");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200381C")]
    [CompilerGenerated]
    private struct _003CRefreshEnvironmentAsync_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x40120A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40120A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40120A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EnvironmentUI _003C_003E4__this;

        [Token(Token = "0x40120A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60157AB")]
        [Address(RVA = "0x14E61B0", Offset = "0x14E4BB0", VA = "0x1814E61B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157AB token=0x60157AB RVA=0x14E61B0");
        }

        [Token(Token = "0x60157AC")]
        [Address(RVA = "0x14E65C0", Offset = "0x14E4FC0", VA = "0x1814E65C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157AC token=0x60157AC RVA=0x14E65C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200381D")]
    [CompilerGenerated]
    private struct _003CScheduleEnvironmentLoading_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x40120A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40120A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x40120A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string sceneName;

        [Token(Token = "0x40120AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40120AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EnvironmentUI _003C_003E4__this;

        [Token(Token = "0x40120AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Scene _003Cscene_003E5__2;

        [Token(Token = "0x40120AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private EnvironmentUIRoot _003CenvironmentRoot_003E5__3;

        [Token(Token = "0x40120AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60157AD")]
        [Address(RVA = "0x14E6620", Offset = "0x14E5020", VA = "0x1814E6620", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157AD token=0x60157AD RVA=0x14E6620");
        }

        [Token(Token = "0x60157AE")]
        [Address(RVA = "0x14E7200", Offset = "0x14E5C00", VA = "0x1814E7200", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157AE token=0x60157AE RVA=0x14E7200");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200381E")]
    [CompilerGenerated]
    private struct _003CSetEnvironmentAsync_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x40120AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40120B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40120B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EEnvironmentUIType environmentUiType;

        [Token(Token = "0x40120B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EnvironmentUI _003C_003E4__this;

        [Token(Token = "0x40120B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EnvironmentData _003Cenvironment_003E5__2;

        [Token(Token = "0x40120B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationTokenSource _003CloadCancellation_003E5__3;

        [Token(Token = "0x40120B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60157AF")]
        [Address(RVA = "0x14E7270", Offset = "0x14E5C70", VA = "0x1814E7270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157AF token=0x60157AF RVA=0x14E7270");
        }

        [Token(Token = "0x60157B0")]
        [Address(RVA = "0x14E7CC0", Offset = "0x14E66C0", VA = "0x1814E7CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B0 token=0x60157B0 RVA=0x14E7CC0");
        }
    }

    [Token(Token = "0x4012088")]
    private const float DEFAULT_ALPHA = 0.6f;

    [Token(Token = "0x4012089")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly List<GameObject> _gameObjectBuffer;

    [Token(Token = "0x401208A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly EEnvironmentUIType DEFAULT_ENVIRONMENT;

    [Token(Token = "0x401208B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Camera _alignmentCamera;

    [Token(Token = "0x401208C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _commonContainer;

    [Token(Token = "0x401208D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Image _topGlowRegularImage;

    [Token(Token = "0x401208E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Image _topGlowPveImage;

    [Token(Token = "0x401208F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Image _topGlowPvpSeasonImage;

    [Token(Token = "0x4012090")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private EnvironmentData[] _environments;

    [Token(Token = "0x4012091")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private EnvironmentShading _environmentShading;

    [Token(Token = "0x4012092")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private EnvironmentUIRoot _currentEnvironment;

    [Token(Token = "0x4012093")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private EEnvironmentUIType _currentEnvironmentUiType;

    [Token(Token = "0x4012094")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private EEnvironmentUIType? _loadingEnvironmentUiType;

    [Token(Token = "0x4012095")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private bool _lastVisibleStateEnvironment;

    [Token(Token = "0x4012096")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6D")]
    private bool _lastVisibleStateCamera;

    [Token(Token = "0x4012097")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x4012098")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _isMainScreen;

    [Token(Token = "0x4012099")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private EEventType[] _events;

    [Token(Token = "0x401209A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private CancellationTokenSource _environmentLoadCancellation;

    [Token(Token = "0x401209B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Sequence _currentSequence;

    [Token(Token = "0x401209C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private EGameMode _gameMode;

    [Token(Token = "0x401209D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private bool _isGameModeVisualInitialized;

    [Token(Token = "0x170037F3")]
    public EEventType[] Events
    {
        [Token(Token = "0x6015789")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06015789 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._events;
        }
        [Token(Token = "0x601578A")]
        [Address(RVA = "0x14E35C0", Offset = "0x14E1FC0", VA = "0x1814E35C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601578A token=0x601578A RVA=0x14E35C0"); }
    }

    [Token(Token = "0x170037F4")]
    public bool IsActive
    {
        [Token(Token = "0x601578B")]
        [Address(RVA = "0x14E3660", Offset = "0x14E2060", VA = "0x1814E3660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601578B token=0x601578B RVA=0x14E3660"); }
    }

    [Token(Token = "0x601578C")]
    [Address(RVA = "0x14E3750", Offset = "0x14E2150", VA = "0x1814E3750", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601578C token=0x601578C RVA=0x14E3750");
    }

    [Token(Token = "0x601578D")]
    [Address(RVA = "0x14E3930", Offset = "0x14E2330", VA = "0x1814E3930", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601578D token=0x601578D RVA=0x14E3930");
    }

    [Token(Token = "0x601578E")]
    [Address(RVA = "0x14E3A50", Offset = "0x14E2450", VA = "0x1814E3A50")]
    public void SetGameModeVisual(EGameMode gameMode, bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601578E token=0x601578E RVA=0x14E3A50");
    }

    [Token(Token = "0x601578F")]
    [Address(RVA = "0x14E3D90", Offset = "0x14E2790", VA = "0x1814E3D90")]
    private void SwitchGlows(Image imageToFadeOut, Image imageToFadeIn, bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601578F token=0x601578F RVA=0x14E3D90");
    }

    [Token(Token = "0x6015790")]
    [Address(RVA = "0x14E4170", Offset = "0x14E2B70", VA = "0x1814E4170")]
    private Image GetGameModeGlow(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015790 token=0x6015790 RVA=0x14E4170");
    }

    [Token(Token = "0x6015791")]
    [Address(RVA = "0x14E42A0", Offset = "0x14E2CA0", VA = "0x1814E42A0")]
    private void SetGlowStateImmediately(Image activeGlow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015791 token=0x6015791 RVA=0x14E42A0");
    }

    [Token(Token = "0x6015792")]
    [Address(RVA = "0x14E45F0", Offset = "0x14E2FF0", VA = "0x1814E45F0")]
    private static void SetGlowVisible(Image glow, bool visible, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015792 token=0x6015792 RVA=0x14E45F0");
    }

    [Token(Token = "0x6015793")]
    [Address(RVA = "0x14E4780", Offset = "0x14E3180", VA = "0x1814E4780")]
    [AsyncStateMachine(typeof(_003CRefreshEnvironmentAsync_003Ed__35))]
    public Task RefreshEnvironmentAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015793 token=0x6015793 RVA=0x14E4780");
    }

    [Token(Token = "0x6015794")]
    [Address(RVA = "0x14E4930", Offset = "0x14E3330", VA = "0x1814E4930")]
    [AsyncStateMachine(typeof(_003CSetEnvironmentAsync_003Ed__36))]
    public Task SetEnvironmentAsync(EEnvironmentUIType environmentUiType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015794 token=0x6015794 RVA=0x14E4930");
    }

    [Token(Token = "0x6015795")]
    [Address(RVA = "0x14E4B00", Offset = "0x14E3500", VA = "0x1814E4B00")]
    [AsyncStateMachine(typeof(_003CScheduleEnvironmentLoading_003Ed__37))]
    private Task<bool> ScheduleEnvironmentLoading(string sceneName, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015795 token=0x6015795 RVA=0x14E4B00");
    }

    [Token(Token = "0x6015796")]
    [Address(RVA = "0x14E4D50", Offset = "0x14E3750", VA = "0x1814E4D50")]
    public void ResetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015796 token=0x6015796 RVA=0x14E4D50");
    }

    [Token(Token = "0x6015797")]
    [Address(RVA = "0x14E4E50", Offset = "0x14E3850", VA = "0x1814E4E50")]
    public void SetAsMain(bool isMain, bool rotateForced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015797 token=0x6015797 RVA=0x14E4E50");
    }

    [Token(Token = "0x6015798")]
    [Address(RVA = "0x14E4FE0", Offset = "0x14E39E0", VA = "0x1814E4FE0")]
    public void ShowEnvironment(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015798 token=0x6015798 RVA=0x14E4FE0");
    }

    [Token(Token = "0x6015799")]
    [Address(RVA = "0x14E51D0", Offset = "0x14E3BD0", VA = "0x1814E51D0")]
    private void SyncMenuEnvironmentAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015799 token=0x6015799 RVA=0x14E51D0");
    }

    [Token(Token = "0x601579A")]
    [Address(RVA = "0x14E5350", Offset = "0x14E3D50", VA = "0x1814E5350")]
    public void ChangeShading(EShadingType shadingType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601579A token=0x601579A RVA=0x14E5350");
    }

    [Token(Token = "0x601579B")]
    [Address(RVA = "0x14E5380", Offset = "0x14E3D80", VA = "0x1814E5380")]
    public void ResetShading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601579B token=0x601579B RVA=0x14E5380");
    }

    [Token(Token = "0x601579C")]
    [Address(RVA = "0x14E53B0", Offset = "0x14E3DB0", VA = "0x1814E53B0")]
    public void ShowCameraContainer(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601579C token=0x601579C RVA=0x14E53B0");
    }

    [Token(Token = "0x601579D")]
    [Address(RVA = "0x14E55E0", Offset = "0x14E3FE0", VA = "0x1814E55E0")]
    public void EnableOverlay(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601579D token=0x601579D RVA=0x14E55E0");
    }

    [Token(Token = "0x601579E")]
    [Address(RVA = "0x14E5610", Offset = "0x14E4010", VA = "0x1814E5610")]
    public void Rotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601579E token=0x601579E RVA=0x14E5610");
    }

    [Token(Token = "0x601579F")]
    [Address(RVA = "0x14E5710", Offset = "0x14E4110", VA = "0x1814E5710")]
    private EEnvironmentUIType GetRandomEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601579F token=0x601579F RVA=0x14E5710");
    }

    [Token(Token = "0x60157A0")]
    [Address(RVA = "0x14E5C30", Offset = "0x14E4630", VA = "0x1814E5C30")]
    public EnvironmentUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A0 token=0x60157A0 RVA=0x14E5C30");
    }

    [Token(Token = "0x60157A1")]
    [Address(RVA = "0x14E5E20", Offset = "0x14E4820", VA = "0x1814E5E20")]
    static EnvironmentUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A1 token=0x60157A1 RVA=0x14E5E20");
    }

    [Token(Token = "0x60157A2")]
    [Address(RVA = "0x14E5F80", Offset = "0x14E4980", VA = "0x1814E5F80")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__28_0(EEnvironmentUIType uiType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A2 token=0x60157A2 RVA=0x14E5F80");
    }

    [Token(Token = "0x60157A3")]
    [Address(RVA = "0x14E6040", Offset = "0x14E4A40", VA = "0x1814E6040")]
    [CompilerGenerated]
    private void _003CShowEnvironment_003Eb__40_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A3 token=0x60157A3 RVA=0x14E6040");
    }

    [Token(Token = "0x60157A4")]
    [Address(RVA = "0x14E6080", Offset = "0x14E4A80", VA = "0x1814E6080")]
    [CompilerGenerated]
    private void _003CShowEnvironment_003Eb__40_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157A4 token=0x60157A4 RVA=0x14E6080");
    }
}
