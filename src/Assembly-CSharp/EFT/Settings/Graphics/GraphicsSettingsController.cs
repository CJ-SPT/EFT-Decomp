// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Settings.Graphics;

[Token(Token = "0x2002289")]
public sealed class GraphicsSettingsController : BaseSettingsController<GraphicsSettingsGroup>
{
    [Token(Token = "0x200228A")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C6AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<Task> _003C0_003E__HandleFinishedTask;

        [Token(Token = "0x400C6AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<int> _003C1_003E__ChangedShadowQuality;

        [Token(Token = "0x400C6AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action<float> _003C2_003E__ChangeLodBias;

        [Token(Token = "0x400C6AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action<AnisotropicFiltering> _003C3_003E__ChangeAnisotropicFiltering;

        [Token(Token = "0x400C6B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action<bool> _003C4_003E__ChangeHighQualityColor;

        [Token(Token = "0x400C6B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action<bool> _003C5_003E__RefreshSdMode;
    }

    [Serializable]
    [Token(Token = "0x200228B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C6B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C6B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<Task> _003C_003E9__6_0;

        [Token(Token = "0x400C6B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action<Task> _003C_003E9__8_0;

        [Token(Token = "0x400C6B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action<Task> _003C_003E9__9_0;

        [Token(Token = "0x400C6B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action<Task> _003C_003E9__10_0;

        [Token(Token = "0x400C6B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action<Task> _003C_003E9__13_0;

        [Token(Token = "0x600DE18")]
        [Address(RVA = "0xC42620", Offset = "0xC41020", VA = "0x180C42620")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE18 token=0x600DE18 RVA=0xC42620");
        }

        [Token(Token = "0x600DE19")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE19 token=0x600DE19 RVA=0x6C2000");
        }

        [Token(Token = "0x600DE1A")]
        [Address(RVA = "0xC426C0", Offset = "0xC410C0", VA = "0x180C426C0")]
        internal void _003CCheckAltTab_003Eb__6_0(Task _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE1A token=0x600DE1A RVA=0xC426C0");
        }

        [Token(Token = "0x600DE1B")]
        [Address(RVA = "0xC427E0", Offset = "0xC411E0", VA = "0x180C427E0")]
        internal void _003CCheckAltEnterFromWindow_003Eb__8_0(Task _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE1B token=0x600DE1B RVA=0xC427E0");
        }

        [Token(Token = "0x600DE1C")]
        [Address(RVA = "0xC42900", Offset = "0xC41300", VA = "0x180C42900")]
        internal void _003CCheckAltEnterToWindow_003Eb__9_0(Task _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE1C token=0x600DE1C RVA=0xC42900");
        }

        [Token(Token = "0x600DE1D")]
        [Address(RVA = "0xC42A20", Offset = "0xC41420", VA = "0x180C42A20")]
        internal void _003CValidateWindowMaxSize_003Eb__10_0(Task _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE1D token=0x600DE1D RVA=0xC42A20");
        }

        [Token(Token = "0x600DE1E")]
        [Address(RVA = "0xC42B40", Offset = "0xC41540", VA = "0x180C42B40")]
        internal void _003CDisplayOffCoroutine_003Eb__13_0(Task _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE1E token=0x600DE1E RVA=0xC42B40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200228C")]
    [CompilerGenerated]
    private struct _003CApplyDisplaySettings_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C6BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings settings;

        [Token(Token = "0x400C6BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public GraphicsSettingsController _003C_003E4__this;

        [Token(Token = "0x400C6BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<EftDisplaySettings> _003C_003Eu__1;

        [Token(Token = "0x600DE1F")]
        [Address(RVA = "0xC42C60", Offset = "0xC41660", VA = "0x180C42C60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE1F token=0x600DE1F RVA=0xC42C60");
        }

        [Token(Token = "0x600DE20")]
        [Address(RVA = "0xC43680", Offset = "0xC42080", VA = "0x180C43680", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE20 token=0x600DE20 RVA=0xC43680");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200228D")]
    [CompilerGenerated]
    private struct _003CChangeMode_003Ed__49 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C6BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings settings;

        [Token(Token = "0x400C6C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private EftResolution _003Cresolution_003E5__2;

        [Token(Token = "0x400C6C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DE21")]
        [Address(RVA = "0xC436F0", Offset = "0xC420F0", VA = "0x180C436F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE21 token=0x600DE21 RVA=0xC436F0");
        }

        [Token(Token = "0x600DE22")]
        [Address(RVA = "0xC43D00", Offset = "0xC42700", VA = "0x180C43D00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE22 token=0x600DE22 RVA=0xC43D00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200228E")]
    [CompilerGenerated]
    private struct _003CChangeResolution_003Ed__50 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C6C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings settings;

        [Token(Token = "0x400C6C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DE23")]
        [Address(RVA = "0xC43D70", Offset = "0xC42770", VA = "0x180C43D70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE23 token=0x600DE23 RVA=0xC43D70");
        }

        [Token(Token = "0x600DE24")]
        [Address(RVA = "0xC44240", Offset = "0xC42C40", VA = "0x180C44240", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE24 token=0x600DE24 RVA=0xC44240");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200228F")]
    [CompilerGenerated]
    private struct _003CCreateBindingsAsync_003Ed__42 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C6C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GraphicsSettingsController _003C_003E4__this;

        [Token(Token = "0x400C6C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DE25")]
        [Address(RVA = "0xC442B0", Offset = "0xC42CB0", VA = "0x180C442B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE25 token=0x600DE25 RVA=0xC442B0");
        }

        [Token(Token = "0x600DE26")]
        [Address(RVA = "0xC45410", Offset = "0xC43E10", VA = "0x180C45410", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE26 token=0x600DE26 RVA=0xC45410");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002290")]
    [CompilerGenerated]
    private struct _003CDisplayOffCoroutine_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C6CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GraphicsSettingsController _003C_003E4__this;

        [Token(Token = "0x400C6CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DE27")]
        [Address(RVA = "0xC45470", Offset = "0xC43E70", VA = "0x180C45470", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE27 token=0x600DE27 RVA=0xC45470");
        }

        [Token(Token = "0x600DE28")]
        [Address(RVA = "0xC45E10", Offset = "0xC44810", VA = "0x180C45E10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE28 token=0x600DE28 RVA=0xC45E10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002291")]
    [CompilerGenerated]
    private struct _003CSwitchDisplayExclusiveFullScreenMode_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C6D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings settings;

        [Token(Token = "0x400C6D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public DisplayInfo displayInfo;

        [Token(Token = "0x400C6D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private FullScreenMode _003Cmode_003E5__2;

        [Token(Token = "0x400C6D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400C6D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<EftDisplaySettings> _003C_003Eu__2;

        [Token(Token = "0x600DE29")]
        [Address(RVA = "0xC45E70", Offset = "0xC44870", VA = "0x180C45E70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE29 token=0x600DE29 RVA=0xC45E70");
        }

        [Token(Token = "0x600DE2A")]
        [Address(RVA = "0xC466D0", Offset = "0xC450D0", VA = "0x180C466D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE2A token=0x600DE2A RVA=0xC466D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002292")]
    [CompilerGenerated]
    private struct _003CSwitchDisplayFullScreenMode_003Ed__48 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C6D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings settings;

        [Token(Token = "0x400C6D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public DisplayInfo displayInfo;

        [Token(Token = "0x400C6D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400C6DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<EftDisplaySettings> _003C_003Eu__2;

        [Token(Token = "0x600DE2B")]
        [Address(RVA = "0xC46740", Offset = "0xC45140", VA = "0x180C46740", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE2B token=0x600DE2B RVA=0xC46740");
        }

        [Token(Token = "0x600DE2C")]
        [Address(RVA = "0xC46F90", Offset = "0xC45990", VA = "0x180C46F90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE2C token=0x600DE2C RVA=0xC46F90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002293")]
    [CompilerGenerated]
    private struct _003CSwitchDisplayWindowMode_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x400C6DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C6DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C6DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings settings;

        [Token(Token = "0x400C6DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public DisplayInfo displayInfo;

        [Token(Token = "0x400C6DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DE2D")]
        [Address(RVA = "0xC47000", Offset = "0xC45A00", VA = "0x180C47000", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE2D token=0x600DE2D RVA=0xC47000");
        }

        [Token(Token = "0x600DE2E")]
        [Address(RVA = "0xC47970", Offset = "0xC46370", VA = "0x180C47970", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE2E token=0x600DE2E RVA=0xC47970");
        }
    }

    [Token(Token = "0x400C697")]
    private const float CheckDelay = 1f;

    [Token(Token = "0x400C698")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private List<DisplayInfo> _displaysLayout;

    [Token(Token = "0x400C699")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private List<DisplayInfo> _displaysLayoutA;

    [Token(Token = "0x400C69A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private List<DisplayInfo> _displaysLayoutB;

    [Token(Token = "0x400C69B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _bindingsCreated;

    [Token(Token = "0x400C69C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private FullScreenMode _lastMode;

    [Token(Token = "0x400C69D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _lastCheckTime;

    [Token(Token = "0x400C69E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Task _displayOffCheck;

    [Token(Token = "0x400C69F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _userVSync;

    [Token(Token = "0x400C6A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private int _userTargetFrameRate;

    [Token(Token = "0x400C6A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private ENvidiaReflexMode _userReflexMode;

    [Token(Token = "0x400C6A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private bool _didDisableReflex;

    [Token(Token = "0x400C6A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static int MinFramerateLimit;

    [Token(Token = "0x400C6A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public static int MaxFramerateLobbyLimit;

    [Token(Token = "0x400C6A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static int MaxFramerateGameLimit;

    [Token(Token = "0x400C6A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    public static float MinSharpening;

    [Token(Token = "0x400C6A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static float MaxSharpening;

    [Token(Token = "0x400C6A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private static float MipStreamingMemoryBudget;

    [Token(Token = "0x400C6A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static int StreamingMipmapsMaxLevelReduction;

    [Token(Token = "0x400C6AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private static int SDModeLevel__BackingField;

    [Token(Token = "0x400C6AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private static bool ApplySDModeOnRuntime__BackingField;

    [Token(Token = "0x17001FC3")]
    private static TimeSpan ApplyDelay
    {
        [Token(Token = "0x600DDEB")]
        [Address(RVA = "0xC3DE10", Offset = "0xC3C810", VA = "0x180C3DE10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDEB token=0x600DDEB RVA=0xC3DE10"); }
    }

    [Token(Token = "0x17001FC4")]
    public static int SDModeLevel
    {
        [Token(Token = "0x600DDF4")]
        [Address(RVA = "0xC3F590", Offset = "0xC3DF90", VA = "0x180C3F590")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF4 token=0x600DDF4 RVA=0xC3F590"); }
        [Token(Token = "0x600DDF5")]
        [Address(RVA = "0xC3F5F0", Offset = "0xC3DFF0", VA = "0x180C3F5F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF5 token=0x600DDF5 RVA=0xC3F5F0"); }
    }

    [Token(Token = "0x17001FC5")]
    public static bool ApplySDModeOnRuntime
    {
        [Token(Token = "0x600DDF6")]
        [Address(RVA = "0xC3F650", Offset = "0xC3E050", VA = "0x180C3F650")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF6 token=0x600DDF6 RVA=0xC3F650"); }
        [Token(Token = "0x600DDF7")]
        [Address(RVA = "0xC3F6B0", Offset = "0xC3E0B0", VA = "0x180C3F6B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF7 token=0x600DDF7 RVA=0xC3F6B0"); }
    }

    [Token(Token = "0x17001FC6")]
    public static bool IsMipStreamingEnabled
    {
        [Token(Token = "0x600DDF8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF8 token=0x600DDF8 RVA=0x6C3680"); }
    }

    [Token(Token = "0x600DDEC")]
    [Address(RVA = "0xC3DEA0", Offset = "0xC3C8A0", VA = "0x180C3DEA0")]
    public void CheckAltTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDEC token=0x600DDEC RVA=0xC3DEA0");
    }

    [Token(Token = "0x600DDED")]
    [Address(RVA = "0xC3E1F0", Offset = "0xC3CBF0", VA = "0x180C3E1F0")]
    public void CheckAltEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDED token=0x600DDED RVA=0xC3E1F0");
    }

    [Token(Token = "0x600DDEE")]
    [Address(RVA = "0xC3E320", Offset = "0xC3CD20", VA = "0x180C3E320")]
    private void CheckAltEnterFromWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDEE token=0x600DDEE RVA=0xC3E320");
    }

    [Token(Token = "0x600DDEF")]
    [Address(RVA = "0xC3E6B0", Offset = "0xC3D0B0", VA = "0x180C3E6B0")]
    private void CheckAltEnterToWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDEF token=0x600DDEF RVA=0xC3E6B0");
    }

    [Token(Token = "0x600DDF0")]
    [Address(RVA = "0xC3EA90", Offset = "0xC3D490", VA = "0x180C3EA90")]
    private bool ValidateWindowMaxSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF0 token=0x600DDF0 RVA=0xC3EA90");
    }

    [Token(Token = "0x600DDF1")]
    [Address(RVA = "0xC3EF70", Offset = "0xC3D970", VA = "0x180C3EF70")]
    private static void UpdateWindowMaxSize(ref EftDisplaySettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF1 token=0x600DDF1 RVA=0xC3EF70");
    }

    [Token(Token = "0x600DDF2")]
    [Address(RVA = "0xC3F020", Offset = "0xC3DA20", VA = "0x180C3F020")]
    private void CheckDisplayOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF2 token=0x600DDF2 RVA=0xC3F020");
    }

    [Token(Token = "0x600DDF3")]
    [Address(RVA = "0xC3F3E0", Offset = "0xC3DDE0", VA = "0x180C3F3E0")]
    [AsyncStateMachine(typeof(_003CDisplayOffCoroutine_003Ed__13))]
    private Task DisplayOffCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF3 token=0x600DDF3 RVA=0xC3F3E0");
    }

    [Token(Token = "0x600DDF9")]
    [Address(RVA = "0xC3F710", Offset = "0xC3E110", VA = "0x180C3F710")]
    public static void SetFramerateLimits(ClientSettingsConfig.FramerateLimitSettings framerateLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDF9 token=0x600DDF9 RVA=0xC3F710");
    }

    [Token(Token = "0x600DDFA")]
    [Address(RVA = "0xC3F7F0", Offset = "0xC3E1F0", VA = "0x180C3F7F0", Slot = "7")]
    public override GraphicsSettingsGroup SettingsGroupFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDFA token=0x600DDFA RVA=0xC3F7F0");
    }

    [Token(Token = "0x600DDFB")]
    [Address(RVA = "0xC3F850", Offset = "0xC3E250", VA = "0x180C3F850", Slot = "6")]
    protected override void CreateBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDFB token=0x600DDFB RVA=0xC3F850");
    }

    [Token(Token = "0x600DDFC")]
    [Address(RVA = "0xC3FA90", Offset = "0xC3E490", VA = "0x180C3FA90")]
    [AsyncStateMachine(typeof(_003CCreateBindingsAsync_003Ed__42))]
    private Task CreateBindingsAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDFC token=0x600DDFC RVA=0xC3FA90");
    }

    [Token(Token = "0x600DDFD")]
    [Address(RVA = "0xC3FC40", Offset = "0xC3E640", VA = "0x180C3FC40")]
    [AsyncStateMachine(typeof(_003CApplyDisplaySettings_003Ed__43))]
    public Task<EftDisplaySettings> ApplyDisplaySettings(EftDisplaySettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDFD token=0x600DDFD RVA=0xC3FC40");
    }

    [Token(Token = "0x600DDFE")]
    [Address(RVA = "0xC3FDF0", Offset = "0xC3E7F0", VA = "0x180C3FDF0")]
    private static Task<EftDisplaySettings> SwitchDisplay(EftDisplaySettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDFE token=0x600DDFE RVA=0xC3FDF0");
    }

    [Token(Token = "0x600DDFF")]
    [Address(RVA = "0xC3FFE0", Offset = "0xC3E9E0", VA = "0x180C3FFE0")]
    private static Task<EftDisplaySettings> SwitchDisplay(EftDisplaySettings settings, DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDFF token=0x600DDFF RVA=0xC3FFE0");
    }

    [Token(Token = "0x600DE00")]
    [Address(RVA = "0xC40570", Offset = "0xC3EF70", VA = "0x180C40570")]
    [AsyncStateMachine(typeof(_003CSwitchDisplayWindowMode_003Ed__46))]
    private static Task<EftDisplaySettings> SwitchDisplayWindowMode(EftDisplaySettings settings, DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE00 token=0x600DE00 RVA=0xC40570");
    }

    [Token(Token = "0x600DE01")]
    [Address(RVA = "0xC40760", Offset = "0xC3F160", VA = "0x180C40760")]
    [AsyncStateMachine(typeof(_003CSwitchDisplayExclusiveFullScreenMode_003Ed__47))]
    private static Task<EftDisplaySettings> SwitchDisplayExclusiveFullScreenMode(EftDisplaySettings settings, DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE01 token=0x600DE01 RVA=0xC40760");
    }

    [Token(Token = "0x600DE02")]
    [Address(RVA = "0xC40940", Offset = "0xC3F340", VA = "0x180C40940")]
    [AsyncStateMachine(typeof(_003CSwitchDisplayFullScreenMode_003Ed__48))]
    private static Task<EftDisplaySettings> SwitchDisplayFullScreenMode(EftDisplaySettings settings, DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE02 token=0x600DE02 RVA=0xC40940");
    }

    [Token(Token = "0x600DE03")]
    [Address(RVA = "0xC40B30", Offset = "0xC3F530", VA = "0x180C40B30")]
    [AsyncStateMachine(typeof(_003CChangeMode_003Ed__49))]
    private static Task<EftDisplaySettings> ChangeMode(EftDisplaySettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE03 token=0x600DE03 RVA=0xC40B30");
    }

    [Token(Token = "0x600DE04")]
    [Address(RVA = "0xC40C70", Offset = "0xC3F670", VA = "0x180C40C70")]
    [AsyncStateMachine(typeof(_003CChangeResolution_003Ed__50))]
    private static Task<EftDisplaySettings> ChangeResolution(EftDisplaySettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE04 token=0x600DE04 RVA=0xC40C70");
    }

    [Token(Token = "0x600DE05")]
    [Address(RVA = "0xC40DB0", Offset = "0xC3F7B0", VA = "0x180C40DB0")]
    private static void RefreshSdMode(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE05 token=0x600DE05 RVA=0xC40DB0");
    }

    [Token(Token = "0x600DE06")]
    [Address(RVA = "0xC40E50", Offset = "0xC3F850", VA = "0x180C40E50")]
    private void ApplyQualityPreset(int? quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE06 token=0x600DE06 RVA=0xC40E50");
    }

    [Token(Token = "0x600DE07")]
    [Address(RVA = "0xC40EE0", Offset = "0xC3F8E0", VA = "0x180C40EE0")]
    private static void ChangedShadowQuality(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE07 token=0x600DE07 RVA=0xC40EE0");
    }

    [Token(Token = "0x600DE08")]
    [Address(RVA = "0xC410D0", Offset = "0xC3FAD0", VA = "0x180C410D0")]
    private void ChangeVSync(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE08 token=0x600DE08 RVA=0xC410D0");
    }

    [Token(Token = "0x600DE09")]
    [Address(RVA = "0xC411D0", Offset = "0xC3FBD0", VA = "0x180C411D0")]
    private void ChangeTexturesQuality(bool mipStreamingIsOn, int quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE09 token=0x600DE09 RVA=0xC411D0");
    }

    [Token(Token = "0x600DE0A")]
    [Address(RVA = "0xC41320", Offset = "0xC3FD20", VA = "0x180C41320")]
    private static void ChangeLodBias(float bias)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE0A token=0x600DE0A RVA=0xC41320");
    }

    [Token(Token = "0x600DE0B")]
    [Address(RVA = "0xC41380", Offset = "0xC3FD80", VA = "0x180C41380")]
    private static void ChangeAnisotropicFiltering(AnisotropicFiltering value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE0B token=0x600DE0B RVA=0xC41380");
    }

    [Token(Token = "0x600DE0C")]
    [Address(RVA = "0xC413D0", Offset = "0xC3FDD0", VA = "0x180C413D0")]
    public static void ChangeHighQualityColor(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE0C token=0x600DE0C RVA=0xC413D0");
    }

    [Token(Token = "0x600DE0D")]
    [Address(RVA = "0xC41520", Offset = "0xC3FF20", VA = "0x180C41520")]
    public void SetMipStreaming(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE0D token=0x600DE0D RVA=0xC41520");
    }

    [Token(Token = "0x600DE0E")]
    [Address(RVA = "0xC41620", Offset = "0xC40020", VA = "0x180C41620")]
    private void ChangeMipStreaming(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE0E token=0x600DE0E RVA=0xC41620");
    }

    [Token(Token = "0x600DE0F")]
    [Address(RVA = "0xC41670", Offset = "0xC40070", VA = "0x180C41670")]
    public void RefreshStreamingMemoryBudget(Vector4 budgets, [Optional] int? quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE0F token=0x600DE0F RVA=0xC41670");
    }

    [Token(Token = "0x600DE10")]
    [Address(RVA = "0xC41980", Offset = "0xC40380", VA = "0x180C41980")]
    public static float IncreaseMemoryBudgetForIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE10 token=0x600DE10 RVA=0xC41980");
    }

    [Token(Token = "0x600DE11")]
    [Address(RVA = "0xC41A80", Offset = "0xC40480", VA = "0x180C41A80")]
    public static void RestoreMemoryBudget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE11 token=0x600DE11 RVA=0xC41A80");
    }

    [Token(Token = "0x600DE12")]
    [Address(RVA = "0xC41B80", Offset = "0xC40580", VA = "0x180C41B80")]
    public void ChangeFramerate(bool inSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE12 token=0x600DE12 RVA=0xC41B80");
    }

    [Token(Token = "0x600DE13")]
    [Address(RVA = "0xC42150", Offset = "0xC40B50", VA = "0x180C42150")]
    public void EnableVSyncForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE13 token=0x600DE13 RVA=0xC42150");
    }

    [Token(Token = "0x600DE14")]
    [Address(RVA = "0xC42390", Offset = "0xC40D90", VA = "0x180C42390")]
    public void DisableVSyncForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE14 token=0x600DE14 RVA=0xC42390");
    }

    [Token(Token = "0x600DE15")]
    [Address(RVA = "0xC42510", Offset = "0xC40F10", VA = "0x180C42510")]
    public GraphicsSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE15 token=0x600DE15 RVA=0xC42510");
    }

    [Token(Token = "0x600DE16")]
    [Address(RVA = "0xC42550", Offset = "0xC40F50", VA = "0x180C42550")]
    static GraphicsSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE16 token=0x600DE16 RVA=0xC42550");
    }

    [Token(Token = "0x600DE17")]
    [Address(RVA = "0xC42610", Offset = "0xC41010", VA = "0x180C42610")]
    [CompilerGenerated]
    private void _003CCreateBindingsAsync_003Eb__42_0(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE17 token=0x600DE17 RVA=0xC42610");
    }
}
