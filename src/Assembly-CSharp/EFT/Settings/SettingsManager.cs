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
using Bsg.GameSettings.Json;
using EFT.Settings.Control;
using EFT.Settings.Game;
using EFT.Settings.Graphics;
using EFT.Settings.PostFx;
using EFT.Settings.Sound;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Settings;

[Token(Token = "0x200225F")]
public sealed class SettingsManager
{
    [Token(Token = "0x2002260")]
    public sealed class SettingsWithController<T, TController> : SettingsWithProvider<T>
        where T : SettingsGroup<T>
        where TController : BaseSettingsController<T>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002261")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__2 : IAsyncStateMachine
        {
            [Token(Token = "0x400C5ED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400C5EE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400C5EF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public SettingsWithController<T, TController> _003C_003E4__this;

            [Token(Token = "0x400C5F0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public ISettingsProvider defaultProvider;

            [Token(Token = "0x400C5F1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600DD04")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD04 token=0x600DD04 RVA=unavailable");
            }

            [Token(Token = "0x600DD05")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD05 token=0x600DD05 RVA=unavailable");
            }
        }

        [Token(Token = "0x400C5EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [NotNull]
        public readonly TController Controller;

        [Token(Token = "0x600DD01")]
        public SettingsWithController(
            [NotNull] ISettingsProvider provider,
            [NotNull] TController controller,
            [Optional] [CanBeNull] PostLoadDelegate postLoadAction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD01 token=0x600DD01 RVA=unavailable");
        }

        [Token(Token = "0x600DD02")]
        [AsyncStateMachine(typeof(SettingsWithController<,>._003CLoad_003Ed__2))]
        public override Task Load([Optional] ISettingsProvider defaultProvider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD02 token=0x600DD02 RVA=unavailable");
        }

        [Token(Token = "0x600DD03")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task _003C_003En__0([Optional] ISettingsProvider defaultProvider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD03 token=0x600DD03 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002262")]
    public class SettingsWithProvider<T>
        where T : SettingsGroup<T>
    {
        [Token(Token = "0x2002263")]
        [CanBeNull]
        public delegate Task<bool> PostLoadDelegate(SettingsWithProvider<T> loadedSettings);

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002264")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__8 : IAsyncStateMachine
        {
            [Token(Token = "0x400C5F6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400C5F7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400C5F8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public ISettingsProvider defaultProvider;

            [Token(Token = "0x400C5F9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public SettingsWithProvider<T> _003C_003E4__this;

            [Token(Token = "0x400C5FA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private bool _003CneedSave_003E5__2;

            [Token(Token = "0x400C5FB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<T> _003C_003Eu__1;

            [Token(Token = "0x400C5FC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private bool _003C_003E7__wrap2;

            [Token(Token = "0x400C5FD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<bool> _003C_003Eu__2;

            [Token(Token = "0x400C5FE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__3;

            [Token(Token = "0x600DD10")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD10 token=0x600DD10 RVA=unavailable");
            }

            [Token(Token = "0x600DD11")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD11 token=0x600DD11 RVA=unavailable");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002265")]
        [CompilerGenerated]
        private struct _003CSave_003Ed__9 : IAsyncStateMachine
        {
            [Token(Token = "0x400C5FF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400C600")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400C601")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public SettingsWithProvider<T> _003C_003E4__this;

            [Token(Token = "0x400C602")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600DD12")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD12 token=0x600DD12 RVA=unavailable");
            }

            [Token(Token = "0x600DD13")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD13 token=0x600DD13 RVA=unavailable");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002266")]
        [CompilerGenerated]
        private struct _003CTakeSettingsFrom_003Ed__6 : IAsyncStateMachine
        {
            [Token(Token = "0x400C603")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400C604")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400C605")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public SettingsWithProvider<T> _003C_003E4__this;

            [Token(Token = "0x400C606")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public T otherGroup;

            [Token(Token = "0x400C607")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600DD14")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD14 token=0x600DD14 RVA=unavailable");
            }

            [Token(Token = "0x600DD15")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD15 token=0x600DD15 RVA=unavailable");
            }
        }

        [Token(Token = "0x400C5F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly T Settings;

        [Token(Token = "0x400C5F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly T Default;

        [Token(Token = "0x400C5F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly ISettingsProvider _provider;

        [Token(Token = "0x400C5F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly PostLoadDelegate _postLoadAction;

        [Token(Token = "0x600DD06")]
        public SettingsWithProvider(
            [NotNull] ISettingsProvider provider,
            [NotNull] ISettingsGroupFactory<T> groupFactory,
            [Optional] [CanBeNull] PostLoadDelegate postLoadAction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD06 token=0x600DD06 RVA=unavailable");
        }

        [Token(Token = "0x600DD07")]
        [AsyncStateMachine(typeof(SettingsWithProvider<>._003CTakeSettingsFrom_003Ed__6))]
        public Task TakeSettingsFrom(T otherGroup)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD07 token=0x600DD07 RVA=unavailable");
        }

        [Token(Token = "0x600DD08")]
        public Task RevertToDefault()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD08 token=0x600DD08 RVA=unavailable");
        }

        [Token(Token = "0x600DD09")]
        [AsyncStateMachine(typeof(SettingsWithProvider<>._003CLoad_003Ed__8))]
        public virtual Task Load([Optional] [CanBeNull] ISettingsProvider defaultProvider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD09 token=0x600DD09 RVA=unavailable");
        }

        [Token(Token = "0x600DD0A")]
        [AsyncStateMachine(typeof(SettingsWithProvider<>._003CSave_003Ed__9))]
        public Task Save()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD0A token=0x600DD0A RVA=unavailable");
        }

        [Token(Token = "0x600DD0B")]
        public static implicit operator T(SettingsWithProvider<T> settingsWithProvider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD0B token=0x600DD0B RVA=unavailable");
        }
    }

    [Token(Token = "0x2002267")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C608")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static SettingsWithProvider<ControlSettingsGroup>.PostLoadDelegate _003C0_003E__MergeControlWithDefault;

        [Token(Token = "0x400C609")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C1_003E__Quit;
    }

    [Token(Token = "0x2002268")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0<T>
    {
        [Token(Token = "0x400C60A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GameSetting<T> setting;

        [Token(Token = "0x400C60B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SettingsManager _003C_003E4__this;

        [Token(Token = "0x400C60C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string description;

        [Token(Token = "0x600DD16")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD16 token=0x600DD16 RVA=unavailable");
        }

        [Token(Token = "0x600DD17")]
        internal void _003CAddSettingToConsole_003Eg__AddCommand_007C0(string key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD17 token=0x600DD17 RVA=unavailable");
        }

        [Token(Token = "0x600DD18")]
        internal void _003CAddSettingToConsole_003Eb__1(T v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD18 token=0x600DD18 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002269")]
    [CompilerGenerated]
    private struct _003CInstantiateSingleton_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400C60D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C60E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<SettingsManager> _003C_003Et__builder;

        [Token(Token = "0x400C60F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private SettingsManager _003CsettingsManager_003E5__2;

        [Token(Token = "0x400C610")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DD19")]
        [Address(RVA = "0xC2C400", Offset = "0xC2AE00", VA = "0x180C2C400", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD19 token=0x600DD19 RVA=0xC2C400");
        }

        [Token(Token = "0x600DD1A")]
        [Address(RVA = "0xC2CAB0", Offset = "0xC2B4B0", VA = "0x180C2CAB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD1A token=0x600DD1A RVA=0xC2CAB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200226A")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400C611")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C612")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C613")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SettingsManager _003C_003E4__this;

        [Token(Token = "0x400C614")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DD1B")]
        [Address(RVA = "0xC2CB20", Offset = "0xC2B520", VA = "0x180C2CB20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD1B token=0x600DD1B RVA=0xC2CB20");
        }

        [Token(Token = "0x600DD1C")]
        [Address(RVA = "0xC2D420", Offset = "0xC2BE20", VA = "0x180C2D420", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD1C token=0x600DD1C RVA=0xC2D420");
        }
    }

    [Token(Token = "0x400C5E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly string OldSettingsFolderPath;

    [Token(Token = "0x400C5E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly string SettingsFolderPath;

    [Token(Token = "0x400C5E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly SimpleJsonSerializer _simpleJsonSerializer;

    [Token(Token = "0x400C5E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly SettingsWithController<GameSettingsGroup, GameSettingsController> Game;

    [Token(Token = "0x400C5E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly SettingsWithController<SoundSettingsGroup, SoundSettingsController> Sound;

    [Token(Token = "0x400C5E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly SettingsWithProvider<PostFxSettingsGroup> PostFx;

    [Token(Token = "0x400C5E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly SettingsWithController<GraphicsSettingsGroup, GraphicsSettingsController> Graphics;

    [Token(Token = "0x400C5E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public readonly SettingsWithController<ControlSettingsGroup, ControlSettingsController> Control;

    [Token(Token = "0x400C5EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly List<string> _registeredCommands;

    [Token(Token = "0x400C5EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly JsonResourceSettingsProvider _defaultResourceProvider;

    [Token(Token = "0x600DCF5")]
    [Address(RVA = "0xC2A850", Offset = "0xC29250", VA = "0x180C2A850")]
    static SettingsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCF5 token=0x600DCF5 RVA=0xC2A850");
    }

    [Token(Token = "0x600DCF6")]
    [Address(RVA = "0xC2ADB0", Offset = "0xC297B0", VA = "0x180C2ADB0")]
    private SettingsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCF6 token=0x600DCF6 RVA=0xC2ADB0");
    }

    [Token(Token = "0x600DCF7")]
    [Address(RVA = "0xC2BBD0", Offset = "0xC2A5D0", VA = "0x180C2BBD0")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__12))]
    private Task Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCF7 token=0x600DCF7 RVA=0xC2BBD0");
    }

    [Token(Token = "0x600DCF8")]
    private static ISettingsProvider BuildFileProvider<T>(
        string name,
        BaseJsonSettingsProvider[] fallbackProviders,
        [Optional] [CanBeNull] BaseJsonSettingsProvider.IJsonSerializer jsonSerializer
    )
        where T : SettingsGroup<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCF8 token=0x600DCF8 RVA=unavailable");
    }

    [Token(Token = "0x600DCF9")]
    [Address(RVA = "0xC2BD80", Offset = "0xC2A780", VA = "0x180C2BD80")]
    private void AddFloatSettingToConsole(GameSetting<float> setting, [Optional] string description, [Optional] string additionalKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCF9 token=0x600DCF9 RVA=0xC2BD80");
    }

    [Token(Token = "0x600DCFA")]
    [Address(RVA = "0xC2BE00", Offset = "0xC2A800", VA = "0x180C2BE00")]
    private void AddBoolSettingToConsole(GameSetting<bool> setting, [Optional] string description, [Optional] string additionalKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCFA token=0x600DCFA RVA=0xC2BE00");
    }

    [Token(Token = "0x600DCFB")]
    private void AddEnumSettingToConsole<T>(GameSetting<T> setting, [Optional] string description, [Optional] string additionalKey)
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCFB token=0x600DCFB RVA=unavailable");
    }

    [Token(Token = "0x600DCFC")]
    private void AddSettingToConsole<T>(GameSetting<T> setting, [Optional] string description, [Optional] string additionalKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCFC token=0x600DCFC RVA=unavailable");
    }

    [Token(Token = "0x600DCFD")]
    [Address(RVA = "0xC2BE80", Offset = "0xC2A880", VA = "0x180C2BE80")]
    private void PrintRegisteredCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCFD token=0x600DCFD RVA=0xC2BE80");
    }

    [Token(Token = "0x600DCFE")]
    [Address(RVA = "0xC2C000", Offset = "0xC2AA00", VA = "0x180C2C000")]
    private static Task<bool> MergeControlWithDefault(SettingsWithProvider<ControlSettingsGroup> loadedSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCFE token=0x600DCFE RVA=0xC2C000");
    }

    [Token(Token = "0x600DCFF")]
    [Address(RVA = "0xC2C240", Offset = "0xC2AC40", VA = "0x180C2C240")]
    [AsyncStateMachine(typeof(_003CInstantiateSingleton_003Ed__20))]
    public static Task<SettingsManager> InstantiateSingleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCFF token=0x600DCFF RVA=0xC2C240");
    }

    [Token(Token = "0x600DD00")]
    [Address(RVA = "0xC2C360", Offset = "0xC2AD60", VA = "0x180C2C360")]
    public static void ClearSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD00 token=0x600DD00 RVA=0xC2C360");
    }
}
