// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using EFT.InputSystem;
using EFT.Settings;
using EFT.Settings.Control;
using EFT.Settings.Sound;
using EFT.UI.Gestures;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D3A")]
public class ControlSettingsTab : SettingsTab
{
    [Token(Token = "0x2003D3B")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4013C40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<EPhraseTrigger, TaggedClip, TagBank, BaseSpeaker> _003C0_003E__OnPhraseToldHandler;
    }

    [Serializable]
    [Token(Token = "0x2003D3C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013C41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013C42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<EPressType, string> _003C_003E9__43_1;

        [Token(Token = "0x4013C43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<EPressType, EPressType> _003C_003E9__43_2;

        [Token(Token = "0x4013C44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<EPressType, bool> _003C_003E9__43_3;

        [Token(Token = "0x4013C45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<EPressType, string> _003C_003E9__43_4;

        [Token(Token = "0x4013C46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<EPressType, EPressType> _003C_003E9__43_5;

        [Token(Token = "0x4013C47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<InputSource, bool> _003C_003E9__48_0;

        [Token(Token = "0x6017464")]
        [Address(RVA = "0x1798DD0", Offset = "0x17977D0", VA = "0x181798DD0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017464 token=0x6017464 RVA=0x1798DD0");
        }

        [Token(Token = "0x6017465")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017465 token=0x6017465 RVA=0x6C2000");
        }

        [Token(Token = "0x6017466")]
        [Address(RVA = "0x1798E70", Offset = "0x1797870", VA = "0x181798E70")]
        internal string _003CShowBindings_003Eb__43_1(EPressType pressType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017466 token=0x6017466 RVA=0x1798E70");
        }

        [Token(Token = "0x6017467")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal EPressType _003CShowBindings_003Eb__43_2(EPressType pressType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017467 token=0x6017467 RVA=0x947D40");
        }

        [Token(Token = "0x6017468")]
        [Address(RVA = "0x1798EB0", Offset = "0x17978B0", VA = "0x181798EB0")]
        internal bool _003CShowBindings_003Eb__43_3(EPressType x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017468 token=0x6017468 RVA=0x1798EB0");
        }

        [Token(Token = "0x6017469")]
        [Address(RVA = "0x1798EC0", Offset = "0x17978C0", VA = "0x181798EC0")]
        internal string _003CShowBindings_003Eb__43_4(EPressType pressType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017469 token=0x6017469 RVA=0x1798EC0");
        }

        [Token(Token = "0x601746A")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal EPressType _003CShowBindings_003Eb__43_5(EPressType pressType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601746A token=0x601746A RVA=0x947D40");
        }

        [Token(Token = "0x601746B")]
        [Address(RVA = "0x1793330", Offset = "0x1791D30", VA = "0x181793330")]
        internal bool _003CKeyChosen_003Eb__48_0(InputSource variant)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601746B token=0x601746B RVA=0x1793330");
        }
    }

    [Token(Token = "0x2003D3D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x4013C48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DependencyGraph<Diz.Resources.IEasyBundle>.Token token;

        [Token(Token = "0x601746C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601746C token=0x601746C RVA=0x6C2000");
        }

        [Token(Token = "0x601746D")]
        [Address(RVA = "0x1798F00", Offset = "0x1797900", VA = "0x181798F00")]
        internal void _003CInitSpeaker_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601746D token=0x601746D RVA=0x1798F00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003D3E")]
    [CompilerGenerated]
    private struct _003CInitGestures_003Ed__52 : IAsyncStateMachine
    {
        [Token(Token = "0x4013C49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013C4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013C4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ControlSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013C4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601746E")]
        [Address(RVA = "0x1798F50", Offset = "0x1797950", VA = "0x181798F50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601746E token=0x601746E RVA=0x1798F50");
        }

        [Token(Token = "0x601746F")]
        [Address(RVA = "0x17996D0", Offset = "0x17980D0", VA = "0x1817996D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601746F token=0x601746F RVA=0x17996D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003D3F")]
    [CompilerGenerated]
    private struct _003CInitSpeaker_003Ed__53 : IAsyncStateMachine
    {
        [Token(Token = "0x4013C4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013C4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013C4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string voice;

        [Token(Token = "0x4013C50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ControlSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013C51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass53_0 _003C_003E8__1;

        [Token(Token = "0x4013C52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BaseSpeaker speaker;

        [Token(Token = "0x4013C53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017470")]
        [Address(RVA = "0x1799730", Offset = "0x1798130", VA = "0x181799730", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017470 token=0x6017470 RVA=0x1799730");
        }

        [Token(Token = "0x6017471")]
        [Address(RVA = "0x1799EB0", Offset = "0x17988B0", VA = "0x181799EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017471 token=0x6017471 RVA=0x1799EB0");
        }
    }

    [Token(Token = "0x4013C23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CommandKeyPair _commandKeyPairTemplate;

    [Token(Token = "0x4013C24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CommandAxisPair _commandAxisPairTemplate;

    [Token(Token = "0x4013C25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _commandsContainer;

    [Token(Token = "0x4013C26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _sensitivityRoot;

    [Token(Token = "0x4013C27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private RectTransform _invertAxisRoot;

    [Token(Token = "0x4013C28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SettingToggle _toggleTemplate;

    [Token(Token = "0x4013C29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SettingFloatSlider _selectFloatSliderTemplate;

    [Token(Token = "0x4013C2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private SettingsTooltip _tooltip;

    [Token(Token = "0x4013C2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    [Space]
    private UIAnimatedToggleSpawner _controlButton;

    [Token(Token = "0x4013C2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _gesturesButton;

    [Token(Token = "0x4013C2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    [Space]
    private GameObject _controlPanel;

    [Token(Token = "0x4013C2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _gesturesPanel;

    [Token(Token = "0x4013C2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GesturesMenu _gesturesMenu;

    [Token(Token = "0x4013C30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly List<GameObject> _bindingGameObjects;

    [Token(Token = "0x4013C31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    protected List<CommandKeyPair> _keyControls;

    [Token(Token = "0x4013C32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    protected List<CommandAxisPair> _axisControls;

    [Token(Token = "0x4013C33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private ControlSettingsGroup _controlSettings;

    [Token(Token = "0x4013C34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private SoundSettingsGroup _soundSettings;

    [Token(Token = "0x4013C35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private readonly EGameKey[] _forbiddenKeys;

    [Token(Token = "0x4013C36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private readonly EGameKey[] _notInteractableKeys;

    [Token(Token = "0x4013C37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private readonly EAxis[] _forbiddenAxis;

    [Token(Token = "0x4013C38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private GesturesCommandsStorage _gesturesStorage;

    [Token(Token = "0x4013C39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private BaseSpeaker _speaker;

    [Token(Token = "0x4013C3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private bool _gesturesReady;

    [Token(Token = "0x4013C3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private ProfileInfo _profileInfo;

    [Token(Token = "0x4013C3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private BodyCustomization _customization;

    [Token(Token = "0x4013C3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private bool _isUiBlockersActive;

    [Token(Token = "0x4013C3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
    private int _currentControlIndex;

    [Token(Token = "0x4013C3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private bool CanPressEscape__BackingField;

    [Token(Token = "0x17003AFC")]
    public bool CanPressEscape
    {
        [Token(Token = "0x6017442")]
        [Address(RVA = "0x7774B0", Offset = "0x775EB0", VA = "0x1807774B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017442 nativeRVA=0x7774B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanPressEscape__BackingField;
        }
        [Token(Token = "0x6017443")]
        [Address(RVA = "0x12C9AD0", Offset = "0x12C84D0", VA = "0x1812C9AD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017443 nativeRVA=0x12C9AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanPressEscape__BackingField = value;
        }
    }

    [Token(Token = "0x6017444")]
    [Address(RVA = "0x1793E30", Offset = "0x1792830", VA = "0x181793E30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017444 token=0x6017444 RVA=0x1793E30");
    }

    [Token(Token = "0x6017445")]
    [Address(RVA = "0x1793F10", Offset = "0x1792910", VA = "0x181793F10", Slot = "27")]
    public virtual void Show(
        ControlSettingsGroup controlSettings,
        SoundSettingsGroup soundSettings,
        GesturesCommandsStorage gesturesStorage,
        ProfileInfo profileInfo,
        BodyCustomization customization,
        bool isUiBlockersActive
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017445 token=0x6017445 RVA=0x1793F10");
    }

    [Token(Token = "0x6017446")]
    [Address(RVA = "0x1794390", Offset = "0x1792D90", VA = "0x181794390")]
    private void RefreshBindingsOnLocaleUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017446 token=0x6017446 RVA=0x1794390");
    }

    [Token(Token = "0x6017447")]
    [Address(RVA = "0x17943B0", Offset = "0x1792DB0", VA = "0x1817943B0")]
    private void CreateControls()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017447 token=0x6017447 RVA=0x17943B0");
    }

    [Token(Token = "0x6017448")]
    [Address(RVA = "0x1794D70", Offset = "0x1793770", VA = "0x181794D70")]
    private void ShowMouseSensitivity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017448 token=0x6017448 RVA=0x1794D70");
    }

    [Token(Token = "0x6017449")]
    [Address(RVA = "0x1794F40", Offset = "0x1793940", VA = "0x181794F40")]
    private void ShowMouseSensitivityAiming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017449 token=0x6017449 RVA=0x1794F40");
    }

    [Token(Token = "0x601744A")]
    [Address(RVA = "0x1795110", Offset = "0x1793B10", VA = "0x181795110")]
    private void ShowDoubleClickTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601744A token=0x601744A RVA=0x1795110");
    }

    [Token(Token = "0x601744B")]
    [Address(RVA = "0x17952E0", Offset = "0x1793CE0", VA = "0x1817952E0")]
    private void ShowOpticSensitivity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601744B token=0x601744B RVA=0x17952E0");
    }

    [Token(Token = "0x601744C")]
    [Address(RVA = "0x17954B0", Offset = "0x1793EB0", VA = "0x1817954B0")]
    private void ShowInvertedX()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601744C token=0x601744C RVA=0x17954B0");
    }

    [Token(Token = "0x601744D")]
    [Address(RVA = "0x1795690", Offset = "0x1794090", VA = "0x181795690")]
    private void ShowInvertedY()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601744D token=0x601744D RVA=0x1795690");
    }

    [Token(Token = "0x601744E")]
    [Address(RVA = "0x1795870", Offset = "0x1794270", VA = "0x181795870")]
    private void HandleGesturesToggle(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601744E token=0x601744E RVA=0x1795870");
    }

    [Token(Token = "0x601744F")]
    [Address(RVA = "0x1795AE0", Offset = "0x17944E0", VA = "0x181795AE0", Slot = "28")]
    protected virtual void ShowBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601744F token=0x601744F RVA=0x1795AE0");
    }

    [Token(Token = "0x6017450")]
    [Address(RVA = "0x17969E0", Offset = "0x17953E0", VA = "0x1817969E0", Slot = "24")]
    public override Task TakeSettingsFrom(SettingsManager settingsManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017450 token=0x6017450 RVA=0x17969E0");
    }

    [Token(Token = "0x6017451")]
    [Address(RVA = "0x1796B30", Offset = "0x1795530", VA = "0x181796B30", Slot = "25")]
    protected override void OnFirstSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017451 token=0x6017451 RVA=0x1796B30");
    }

    [Token(Token = "0x6017452")]
    [Address(RVA = "0x1796B60", Offset = "0x1795560", VA = "0x181796B60", Slot = "26")]
    protected override void OnSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017452 token=0x6017452 RVA=0x1796B60");
    }

    [Token(Token = "0x6017453")]
    [Address(RVA = "0x1796DB0", Offset = "0x17957B0", VA = "0x181796DB0")]
    private void CreateAxisBinding(AxisGroup axis, bool positive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017453 token=0x6017453 RVA=0x1796DB0");
    }

    [Token(Token = "0x6017454")]
    [Address(RVA = "0x17971B0", Offset = "0x1795BB0", VA = "0x1817971B0")]
    private bool KeyChosen(KeyGroup keyGroup, InputSource input, bool full)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017454 token=0x6017454 RVA=0x17971B0");
    }

    [Token(Token = "0x6017455")]
    [Address(RVA = "0x1797770", Offset = "0x1796170", VA = "0x181797770")]
    private void AxisChosen(AxisGroup axisGroup, InputSource input, bool positive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017455 token=0x6017455 RVA=0x1797770");
    }

    [Token(Token = "0x6017456")]
    [Address(RVA = "0x1797B50", Offset = "0x1796550", VA = "0x181797B50", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017456 token=0x6017456 RVA=0x1797B50");
    }

    [Token(Token = "0x6017457")]
    [Address(RVA = "0x1797F00", Offset = "0x1796900", VA = "0x181797F00")]
    private void CleanUpBindingObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017457 token=0x6017457 RVA=0x1797F00");
    }

    [Token(Token = "0x6017458")]
    [Address(RVA = "0x1798190", Offset = "0x1796B90", VA = "0x181798190")]
    [AsyncStateMachine(typeof(_003CInitGestures_003Ed__52))]
    private Task InitGestures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017458 token=0x6017458 RVA=0x1798190");
    }

    [Token(Token = "0x6017459")]
    [Address(RVA = "0x1798340", Offset = "0x1796D40", VA = "0x181798340")]
    [AsyncStateMachine(typeof(_003CInitSpeaker_003Ed__53))]
    private Task InitSpeaker(BaseSpeaker speaker, string voice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017459 token=0x6017459 RVA=0x1798340");
    }

    [Token(Token = "0x601745A")]
    [Address(RVA = "0x17985C0", Offset = "0x1796FC0", VA = "0x1817985C0")]
    private static void OnPhraseToldHandler(EPhraseTrigger arg1, TaggedClip clip, TagBank arg3, BaseSpeaker arg4)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601745A token=0x601745A RVA=0x17985C0");
    }

    [Token(Token = "0x601745B")]
    [Address(RVA = "0x1798690", Offset = "0x1797090", VA = "0x181798690")]
    private void PlayPhrase(int item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601745B token=0x601745B RVA=0x1798690");
    }

    [Token(Token = "0x601745C")]
    [Address(RVA = "0x17987F0", Offset = "0x17971F0", VA = "0x1817987F0")]
    private static void SetLockGameObject(GameObject objectToLock, bool locked, string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601745C token=0x601745C RVA=0x17987F0");
    }

    [Token(Token = "0x601745D")]
    [Address(RVA = "0x17988B0", Offset = "0x17972B0", VA = "0x1817988B0")]
    public ControlSettingsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601745D token=0x601745D RVA=0x17988B0");
    }

    [Token(Token = "0x601745E")]
    [Address(RVA = "0x1798B70", Offset = "0x1797570", VA = "0x181798B70")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_0(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601745E token=0x601745E RVA=0x1798B70");
    }

    [Token(Token = "0x601745F")]
    [Address(RVA = "0x1798BA0", Offset = "0x17975A0", VA = "0x181798BA0")]
    [CompilerGenerated]
    private bool _003CShowBindings_003Eb__43_0(AxisGroup x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601745F token=0x601745F RVA=0x1798BA0");
    }

    [Token(Token = "0x6017460")]
    [Address(RVA = "0x1798C00", Offset = "0x1797600", VA = "0x181798C00")]
    [CompilerGenerated]
    private bool _003CShowBindings_003Eb__43_6(KeyGroup x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017460 token=0x6017460 RVA=0x1798C00");
    }

    [Token(Token = "0x6017461")]
    [Address(RVA = "0x1798C60", Offset = "0x1797660", VA = "0x181798C60")]
    [CompilerGenerated]
    private void _003CShowBindings_003Eb__43_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017461 token=0x6017461 RVA=0x1798C60");
    }

    [Token(Token = "0x6017462")]
    [Address(RVA = "0x1798C60", Offset = "0x1797660", VA = "0x181798C60")]
    [CompilerGenerated]
    private void _003CCreateAxisBinding_003Eb__47_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017462 token=0x6017462 RVA=0x1798C60");
    }

    [Token(Token = "0x6017463")]
    [Address(RVA = "0x1798C70", Offset = "0x1797670", VA = "0x181798C70")]
    [CompilerGenerated]
    private void _003CInitGestures_003Eb__52_0((int actionId, bool aggressive) x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017463 token=0x6017463 RVA=0x1798C70");
    }
}
