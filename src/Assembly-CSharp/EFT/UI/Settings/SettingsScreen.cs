// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.Settings;
using EFT.Settings.Control;
using EFT.Settings.Game;
using EFT.Settings.Graphics;
using EFT.Settings.PostFx;
using EFT.Settings.Sound;
using EFT.UI.Gestures;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D80")]
public sealed class SettingsScreen : EftScreen<SettingsScreen.SettingsScreenController, SettingsScreen>
{
    [Token(Token = "0x2003D81")]
    public enum ESettingsGroup
    {
        [Token(Token = "0x4013DC2")]
        Screen,

        [Token(Token = "0x4013DC3")]
        Game,

        [Token(Token = "0x4013DC4")]
        Sound,

        [Token(Token = "0x4013DC5")]
        Control,

        [Token(Token = "0x4013DC6")]
        PostFX,
    }

    [Token(Token = "0x2003D82")]
    public class SettingsScreenController : EftScreenManager.EftScreenController<SettingsScreenController, SettingsScreen>
    {
        [Token(Token = "0x2003D83")]
        public sealed class SettingsGroups
        {
            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2003D84")]
            [CompilerGenerated]
            private struct _003CApplyTo_003Ed__7 : IAsyncStateMachine
            {
                [Token(Token = "0x4013DD2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x4013DD3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x4013DD4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public SettingsManager manager;

                [Token(Token = "0x4013DD5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public SettingsGroups _003C_003E4__this;

                [Token(Token = "0x4013DD6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x601762A")]
                [Address(RVA = "0x17BC6E0", Offset = "0x17BB0E0", VA = "0x1817BC6E0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601762A token=0x601762A RVA=0x17BC6E0");
                }

                [Token(Token = "0x601762B")]
                [Address(RVA = "0x17BD060", Offset = "0x17BBA60", VA = "0x1817BD060", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601762B token=0x601762B RVA=0x17BD060");
                }
            }

            [Token(Token = "0x4013DCD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public GameSettingsGroup Game;

            [Token(Token = "0x4013DCE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public SoundSettingsGroup Sound;

            [Token(Token = "0x4013DCF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public PostFxSettingsGroup PostFx;

            [Token(Token = "0x4013DD0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public GraphicsSettingsGroup Graphics;

            [Token(Token = "0x4013DD1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public ControlSettingsGroup Control;

            [Token(Token = "0x6017626")]
            [Address(RVA = "0x17BC080", Offset = "0x17BAA80", VA = "0x1817BC080")]
            public static SettingsGroups CopyFromManager(SettingsManager manager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017626 token=0x6017626 RVA=0x17BC080");
            }

            [Token(Token = "0x6017627")]
            [Address(RVA = "0x17BC370", Offset = "0x17BAD70", VA = "0x1817BC370")]
            public bool HasSameSettings(SettingsManager manager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017627 token=0x6017627 RVA=0x17BC370");
            }

            [Token(Token = "0x6017628")]
            [Address(RVA = "0x17BC4E0", Offset = "0x17BAEE0", VA = "0x1817BC4E0")]
            [AsyncStateMachine(typeof(_003CApplyTo_003Ed__7))]
            public Task ApplyTo(SettingsManager manager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017628 token=0x6017628 RVA=0x17BC4E0");
            }

            [Token(Token = "0x6017629")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public SettingsGroups()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017629 token=0x6017629 RVA=0x6C2000");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003D85")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__18 : IAsyncStateMachine
        {
            [Token(Token = "0x4013DD7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013DD8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4013DD9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public SettingsScreenController _003C_003E4__this;

            [Token(Token = "0x4013DDA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x4013DDB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x601762C")]
            [Address(RVA = "0x17BD0C0", Offset = "0x17BBAC0", VA = "0x1817BD0C0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601762C token=0x601762C RVA=0x17BD0C0");
            }

            [Token(Token = "0x601762D")]
            [Address(RVA = "0x17BD530", Offset = "0x17BBF30", VA = "0x1817BD530", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601762D token=0x601762D RVA=0x17BD530");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003D86")]
        [CompilerGenerated]
        private struct _003CSaveSettings_003Ed__19 : IAsyncStateMachine
        {
            [Token(Token = "0x4013DDC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013DDD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4013DDE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public SettingsScreenController _003C_003E4__this;

            [Token(Token = "0x4013DDF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private EEnvironmentUIType _003CpreviousEnvironment_003E5__2;

            [Token(Token = "0x4013DE0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x4013DE1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<bool> _003C_003Eu__2;

            [Token(Token = "0x601762E")]
            [Address(RVA = "0x17BD5A0", Offset = "0x17BBFA0", VA = "0x1817BD5A0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601762E token=0x601762E RVA=0x17BD5A0");
            }

            [Token(Token = "0x601762F")]
            [Address(RVA = "0x17BDFB0", Offset = "0x17BC9B0", VA = "0x1817BDFB0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601762F token=0x601762F RVA=0x17BDFB0");
            }
        }

        [Token(Token = "0x4013DC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly IEftSession BackEndSession;

        [Token(Token = "0x4013DC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public SettingsGroups TempSettings;

        [Token(Token = "0x4013DC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public GesturesCommandsStorage GesturesStorage;

        [Token(Token = "0x4013DCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public ESettingsGroup CurrentGroup;

        [Token(Token = "0x4013DCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public bool IgnoreScreenInterruptionCheck;

        [Token(Token = "0x4013DCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private SettingsManager _settingsManager;

        [Token(Token = "0x17003B0D")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017617")]
            [Address(RVA = "0xF16F30", Offset = "0xF15930", VA = "0x180F16F30", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017617 token=0x6017617 RVA=0xF16F30"); }
        }

        [Token(Token = "0x17003B0E")]
        public SettingsManager OriginalSettings
        {
            [Token(Token = "0x6017618")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            get
            {
                // Reimplemented token=0x06017618 nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._settingsManager;
            }
        }

        [Token(Token = "0x17003B0F")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017619")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017619 token=0x6017619 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17003B10")]
        public virtual bool IsInRaidUiBlockersActive
        {
            [Token(Token = "0x601761A")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "51")]
            get
            {
                // Reimplemented token=0x0601761A nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003B11")]
        public virtual bool IsPostFxVisualizationEnable
        {
            [Token(Token = "0x601761B")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "52")]
            get
            {
                // Reimplemented token=0x0601761B nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x601761C")]
        [Address(RVA = "0x17BB4C0", Offset = "0x17B9EC0", VA = "0x1817BB4C0")]
        public SettingsScreenController(IEftSession backEndSession)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601761C token=0x601761C RVA=0x17BB4C0");
        }

        [Token(Token = "0x601761D")]
        [Address(RVA = "0x17BB560", Offset = "0x17B9F60", VA = "0x1817BB560")]
        public void InitSettings(SettingsManager settingsManager)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601761D token=0x601761D RVA=0x17BB560");
        }

        [Token(Token = "0x601761E")]
        [Address(RVA = "0x17BB710", Offset = "0x17BA110", VA = "0x1817BB710", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__18))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601761E token=0x601761E RVA=0x17BB710");
        }

        [Token(Token = "0x601761F")]
        [Address(RVA = "0x17BB8A0", Offset = "0x17BA2A0", VA = "0x1817BB8A0")]
        [AsyncStateMachine(typeof(_003CSaveSettings_003Ed__19))]
        public Task SaveSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601761F token=0x601761F RVA=0x17BB8A0");
        }

        [Token(Token = "0x6017620")]
        [Address(RVA = "0x17BBA50", Offset = "0x17BA450", VA = "0x1817BBA50")]
        public void TakeFromDefault()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017620 token=0x6017620 RVA=0x17BBA50");
        }

        [Token(Token = "0x6017621")]
        [Address(RVA = "0x17BBB00", Offset = "0x17BA500", VA = "0x1817BBB00")]
        private void ApplyOldSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017621 token=0x6017621 RVA=0x17BBB00");
        }

        [Token(Token = "0x6017622")]
        [Address(RVA = "0x17BBD70", Offset = "0x17BA770", VA = "0x1817BBD70")]
        private void UpdateTempSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017622 token=0x6017622 RVA=0x17BBD70");
        }

        [Token(Token = "0x6017623")]
        [Address(RVA = "0x17BBED0", Offset = "0x17BA8D0", VA = "0x1817BBED0")]
        [CompilerGenerated]
        private void _003CCloseScreenInterruption_003Eb__18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017623 token=0x6017623 RVA=0x17BBED0");
        }

        [Token(Token = "0x6017624")]
        [Address(RVA = "0x17BBFB0", Offset = "0x17BA9B0", VA = "0x1817BBFB0")]
        [CompilerGenerated]
        private void _003CCloseScreenInterruption_003Eb__18_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017624 token=0x6017624 RVA=0x17BBFB0");
        }

        [Token(Token = "0x6017625")]
        [Address(RVA = "0x17BC000", Offset = "0x17BAA00", VA = "0x1817BC000")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017625 token=0x6017625 RVA=0x17BC000");
        }
    }

    [Token(Token = "0x2003D87")]
    public sealed class RaidSettingsScreenController : SettingsScreenController
    {
        [Token(Token = "0x17003B12")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x6017630")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017630 token=0x6017630 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17003B13")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017631")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017631 token=0x6017631 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003B14")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6017632")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017632 token=0x6017632 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003B15")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6017633")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017633 token=0x6017633 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003B16")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6017634")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017634 token=0x6017634 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003B17")]
        public override bool IsInRaidUiBlockersActive
        {
            [Token(Token = "0x6017635")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "51")]
            get
            {
                // Reimplemented token=0x06017635 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003B18")]
        public override bool IsPostFxVisualizationEnable
        {
            [Token(Token = "0x6017636")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "52")]
            get
            {
                // Reimplemented token=0x06017636 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6017637")]
        [Address(RVA = "0x17BE010", Offset = "0x17BCA10", VA = "0x1817BE010")]
        public RaidSettingsScreenController(IEftSession backEndSession)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017637 token=0x6017637 RVA=0x17BE010");
        }
    }

    [Token(Token = "0x2003D88")]
    public sealed class SettingsInMatchingScreenController : SettingsScreenController
    {
        [Token(Token = "0x17003B19")]
        public override bool IsInRaidUiBlockersActive
        {
            [Token(Token = "0x6017639")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "51")]
            get
            {
                // Reimplemented token=0x06017639 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6017638")]
        [Address(RVA = "0x17BE010", Offset = "0x17BCA10", VA = "0x1817BE010")]
        public SettingsInMatchingScreenController(IEftSession backEndSession)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017638 token=0x6017638 RVA=0x17BE010");
        }
    }

    [Token(Token = "0x2003D89")]
    private readonly struct SettingsGroupObjects
    {
        [Token(Token = "0x4013DE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly SettingsTab Tab;

        [Token(Token = "0x4013DE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly UIAnimatedToggleSpawner Toggle;

        [Token(Token = "0x601763A")]
        [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
        public SettingsGroupObjects(SettingsTab tab, UIAnimatedToggleSpawner toggle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601763A token=0x601763A RVA=0x6F8190");
        }
    }

    [Serializable]
    [Token(Token = "0x2003D8A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013DE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013DE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__41_1;

        [Token(Token = "0x601763B")]
        [Address(RVA = "0x17BE020", Offset = "0x17BCA20", VA = "0x1817BE020")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601763B token=0x601763B RVA=0x17BE020");
        }

        [Token(Token = "0x601763C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601763C token=0x601763C RVA=0x6C2000");
        }

        [Token(Token = "0x601763D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CDisplayRevertMessage_003Eb__41_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601763D token=0x601763D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003D8B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x4013DE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ESettingsGroup key;

        [Token(Token = "0x4013DE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SettingsGroupObjects value;

        [Token(Token = "0x4013DE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SettingsScreen _003C_003E4__this;

        [Token(Token = "0x601763E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601763E token=0x601763E RVA=0x6C2000");
        }

        [Token(Token = "0x601763F")]
        [Address(RVA = "0x17BE0C0", Offset = "0x17BCAC0", VA = "0x1817BE0C0")]
        internal void _003CAwake_003Eb__1(bool isOn)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601763F token=0x601763F RVA=0x17BE0C0");
        }

        [Token(Token = "0x6017640")]
        [Address(RVA = "0x17BE0F0", Offset = "0x17BCAF0", VA = "0x1817BE0F0")]
        internal void _003CAwake_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017640 token=0x6017640 RVA=0x17BE0F0");
        }
    }

    [Token(Token = "0x2003D8C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4013DE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ProfileInfo profileInfo;

        [Token(Token = "0x4013DEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool toggleEnabled;

        [Token(Token = "0x6017641")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017641 token=0x6017641 RVA=0x6C2000");
        }

        [Token(Token = "0x6017642")]
        [Address(RVA = "0x17BE270", Offset = "0x17BCC70", VA = "0x1817BE270")]
        internal void _003CSettingsHandler_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017642 token=0x6017642 RVA=0x17BE270");
        }
    }

    [Token(Token = "0x2003D8D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x4013DEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ProfileInfo profileInfo;

        [Token(Token = "0x4013DEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EMemberCategory value;

        [Token(Token = "0x6017643")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017643 token=0x6017643 RVA=0x6C2000");
        }

        [Token(Token = "0x6017644")]
        [Address(RVA = "0x17BE2E0", Offset = "0x17BCCE0", VA = "0x1817BE2E0")]
        internal void _003CMemberCategoryHandler_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017644 token=0x6017644 RVA=0x17BE2E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003D8E")]
    [CompilerGenerated]
    private struct _003CSaveButtonAction_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x4013DED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013DEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013DEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SettingsScreen _003C_003E4__this;

        [Token(Token = "0x4013DF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017645")]
        [Address(RVA = "0x17BE350", Offset = "0x17BCD50", VA = "0x1817BE350", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017645 token=0x6017645 RVA=0x17BE350");
        }

        [Token(Token = "0x6017646")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017646 token=0x6017646 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x4013DAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4013DAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _saveButton;

    [Token(Token = "0x4013DAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4013DAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _defaultButton;

    [Token(Token = "0x4013DB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _creditsButton;

    [Token(Token = "0x4013DB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    [Space]
    private UIAnimatedToggleSpawner _gameButton;

    [Token(Token = "0x4013DB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _graphicsButton;

    [Token(Token = "0x4013DB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _postFXButton;

    [Token(Token = "0x4013DB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _soundButton;

    [Token(Token = "0x4013DB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _controlsButton;

    [Token(Token = "0x4013DB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    [Space]
    private GameSettingsTab _gameSettingsScreen;

    [Token(Token = "0x4013DB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GraphicsSettingsTab _graphicsSettingsScreen;

    [Token(Token = "0x4013DB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private PostFXSettingsTab _postFXSettingsScreen;

    [Token(Token = "0x4013DB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private SoundSettingsTab _soundSettingsScreen;

    [Token(Token = "0x4013DBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private ControlSettingsTab _controlsSettingsTabScreen;

    [Token(Token = "0x4013DBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private SettingsTab _currentTab;

    [Token(Token = "0x4013DBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private IEftSession _session;

    [Token(Token = "0x4013DBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private ProfileInfo _profileInfo;

    [Token(Token = "0x4013DBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private BodyCustomization _customization;

    [Token(Token = "0x4013DBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<ESettingsGroup, SettingsGroupObjects> _tabs;

    [Token(Token = "0x4013DC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private readonly HashSet<ESettingsGroup> _initializedTabs;

    [Token(Token = "0x6017600")]
    [Address(RVA = "0x17B8270", Offset = "0x17B6C70", VA = "0x1817B8270")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017600 token=0x6017600 RVA=0x17B8270");
    }

    [Token(Token = "0x6017601")]
    [Address(RVA = "0x17B92C0", Offset = "0x17B7CC0", VA = "0x1817B92C0", Slot = "25")]
    public override void Show(SettingsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017601 token=0x6017601 RVA=0x17B92C0");
    }

    [Token(Token = "0x6017602")]
    [Address(RVA = "0x17B93B0", Offset = "0x17B7DB0", VA = "0x1817B93B0")]
    private void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017602 token=0x6017602 RVA=0x17B93B0");
    }

    [Token(Token = "0x6017603")]
    [Address(RVA = "0x17B9850", Offset = "0x17B8250", VA = "0x1817B9850")]
    private void EnsureTabInitialized(ESettingsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017603 token=0x6017603 RVA=0x17B9850");
    }

    [Token(Token = "0x6017604")]
    [Address(RVA = "0x17B9CF0", Offset = "0x17B86F0", VA = "0x1817B9CF0")]
    private void SettingsHandler(bool toggleEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017604 token=0x6017604 RVA=0x17B9CF0");
    }

    [Token(Token = "0x6017605")]
    [Address(RVA = "0x17B9F00", Offset = "0x17B8900", VA = "0x1817B9F00")]
    private void MemberCategoryHandler(EMemberCategory value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017605 token=0x6017605 RVA=0x17B9F00");
    }

    [Token(Token = "0x6017606")]
    [Address(RVA = "0x17BA110", Offset = "0x17B8B10", VA = "0x1817BA110")]
    private void OnLoadingProgressHandler(bool inProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017606 token=0x6017606 RVA=0x17BA110");
    }

    [Token(Token = "0x6017607")]
    [Address(RVA = "0x17BA170", Offset = "0x17B8B70", VA = "0x1817BA170")]
    private void CloseAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017607 token=0x6017607 RVA=0x17BA170");
    }

    [Token(Token = "0x6017608")]
    [Address(RVA = "0x17BA380", Offset = "0x17B8D80", VA = "0x1817BA380", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017608 token=0x6017608 RVA=0x17BA380");
    }

    [Token(Token = "0x6017609")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017609 token=0x6017609 RVA=0x142C8A0");
    }

    [Token(Token = "0x601760A")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601760A token=0x601760A RVA=0x90B070");
    }

    [Token(Token = "0x601760B")]
    [Address(RVA = "0x17BA500", Offset = "0x17B8F00", VA = "0x1817BA500", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601760B token=0x601760B RVA=0x17BA500");
    }

    [Token(Token = "0x601760C")]
    [Address(RVA = "0x17BA670", Offset = "0x17B9070", VA = "0x1817BA670")]
    private void OpenGroup(ESettingsGroup desiredGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601760C token=0x601760C RVA=0x17BA670");
    }

    [Token(Token = "0x601760D")]
    [Address(RVA = "0x17BA7D0", Offset = "0x17B91D0", VA = "0x1817BA7D0")]
    private void ShowScreen(ESettingsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601760D token=0x601760D RVA=0x17BA7D0");
    }

    [Token(Token = "0x601760E")]
    [Address(RVA = "0x17BAA20", Offset = "0x17B9420", VA = "0x1817BAA20")]
    private void SetSaveButtonActive(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601760E token=0x601760E RVA=0x17BAA20");
    }

    [Token(Token = "0x601760F")]
    [Address(RVA = "0x17BAA80", Offset = "0x17B9480", VA = "0x1817BAA80")]
    private void DisplayRevertMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601760F token=0x601760F RVA=0x17BAA80");
    }

    [Token(Token = "0x6017610")]
    [Address(RVA = "0x17BACC0", Offset = "0x17B96C0", VA = "0x1817BACC0")]
    private void DisplayNoSaveMessage(Action accept, Action cancel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017610 token=0x6017610 RVA=0x17BACC0");
    }

    [Token(Token = "0x6017611")]
    [Address(RVA = "0x17BAE00", Offset = "0x17B9800", VA = "0x1817BAE00")]
    [AsyncStateMachine(typeof(_003CSaveButtonAction_003Ed__43))]
    private void SaveButtonAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017611 token=0x6017611 RVA=0x17BAE00");
    }

    [Token(Token = "0x6017612")]
    [Address(RVA = "0x17BAFC0", Offset = "0x17B99C0", VA = "0x1817BAFC0")]
    private void ShowCreditsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017612 token=0x6017612 RVA=0x17BAFC0");
    }

    [Token(Token = "0x6017613")]
    [Address(RVA = "0x17BB030", Offset = "0x17B9A30", VA = "0x1817BB030")]
    public SettingsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017613 token=0x6017613 RVA=0x17BB030");
    }

    [Token(Token = "0x6017614")]
    [Address(RVA = "0x17BB1D0", Offset = "0x17B9BD0", VA = "0x1817BB1D0")]
    static SettingsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017614 token=0x6017614 RVA=0x17BB1D0");
    }

    [Token(Token = "0x6017615")]
    [Address(RVA = "0x17BB380", Offset = "0x17B9D80", VA = "0x1817BB380")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017615 token=0x6017615 RVA=0x17BB380");
    }

    [Token(Token = "0x6017616")]
    [Address(RVA = "0x17BB3D0", Offset = "0x17B9DD0", VA = "0x1817BB3D0")]
    [CompilerGenerated]
    private void _003CDisplayRevertMessage_003Eb__41_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017616 token=0x6017616 RVA=0x17BB3D0");
    }
}
