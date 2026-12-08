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
using EFT.GlobalEvents;
using EFT.InputSystem;
using EFT.NextObservedPlayer;
using EFT.UI.Screens;
using EFT.UI.Settings;
using Il2CppDummyDll;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A9B")]
public sealed class SpectatorScreen : EftScreen<SpectatorScreen.SpectatorScreenController, SpectatorScreen>
{
    [Serializable]
    [Token(Token = "0x2003A9C")]
    public class BodyPartViewContainer
    {
        [Token(Token = "0x4012EB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Image Icon;

        [Token(Token = "0x4012EB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EBodyPart BodyPart;

        [Token(Token = "0x60165F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BodyPartViewContainer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F9 token=0x60165F9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003A9D")]
    private sealed class SpectatorViewController : IDisposable
    {
        [Token(Token = "0x2003A9E")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass23_0
        {
            [Token(Token = "0x4012EC1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public TaskCompletionSource completionSource;

            [Token(Token = "0x4012EC2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public ItemIcon icon;

            [Token(Token = "0x4012EC3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Sprite defaultIcon;

            [Token(Token = "0x4012EC4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public SpectatorViewController _003C_003E4__this;

            [Token(Token = "0x4012EC5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public Dictionary<int, Sprite> iconsCache;

            [Token(Token = "0x6016606")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass23_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016606 token=0x6016606 RVA=0x6C2000");
            }

            [Token(Token = "0x6016607")]
            [Address(RVA = "0x1647F50", Offset = "0x1646950", VA = "0x181647F50")]
            internal void _003CLoadIcon_003Eg__Complete_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016607 token=0x6016607 RVA=0x1647F50");
            }

            [Token(Token = "0x6016608")]
            [Address(RVA = "0x1648140", Offset = "0x1646B40", VA = "0x181648140")]
            internal void _003CLoadIcon_003Eg__CancelLoading_007C1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016608 token=0x6016608 RVA=0x1648140");
            }

            [Token(Token = "0x6016609")]
            [Address(RVA = "0x16481F0", Offset = "0x1646BF0", VA = "0x1816481F0")]
            internal void _003CLoadIcon_003Eg__SetSprite_007C2(Sprite iconSprite)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016609 token=0x6016609 RVA=0x16481F0");
            }
        }

        [Token(Token = "0x4012EB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly int RaidID;

        [Token(Token = "0x4012EB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly string Nickname;

        [Token(Token = "0x4012EB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly EMemberCategory SelectedMemberCategory;

        [Token(Token = "0x4012EB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public readonly int PrestigeLevel;

        [Token(Token = "0x4012EBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<EBodyPart, float> NormalizedHealthDict;

        [Token(Token = "0x4012EBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Dictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> HealthEffects;

        [Token(Token = "0x4012EBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private bool IsAlive__BackingField;

        [Token(Token = "0x4012EBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private Sprite Icon__BackingField;

        [Token(Token = "0x4012EBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private SpectatorPlayerView View__BackingField;

        [Token(Token = "0x4012EBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ISpectatorController _spectatorController;

        [Token(Token = "0x4012EC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private readonly CompositeDisposable _dispose;

        [Token(Token = "0x17003995")]
        public bool IsAlive
        {
            [Token(Token = "0x60165FA")]
            [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060165FA nativeRVA=0x73CB70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsAlive__BackingField;
            }
            [Token(Token = "0x60165FB")]
            [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060165FB nativeRVA=0x73CB80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsAlive__BackingField = value;
            }
        }

        [Token(Token = "0x17003996")]
        public Sprite Icon
        {
            [Token(Token = "0x60165FC")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060165FC nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Icon__BackingField;
            }
            [Token(Token = "0x60165FD")]
            [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165FD token=0x60165FD RVA=0x7397B0"); }
        }

        [Token(Token = "0x17003997")]
        public SpectatorPlayerView View
        {
            [Token(Token = "0x60165FE")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060165FE nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.View__BackingField;
            }
            [Token(Token = "0x60165FF")]
            [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165FF token=0x60165FF RVA=0x718790"); }
        }

        [Token(Token = "0x6016600")]
        [Address(RVA = "0x1646DB0", Offset = "0x16457B0", VA = "0x181646DB0")]
        public SpectatorViewController(StartSpectatingForTeammateEvent.SpectatingTeammateInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016600 token=0x6016600 RVA=0x1646DB0");
        }

        [Token(Token = "0x6016601")]
        [Address(RVA = "0x1647020", Offset = "0x1645A20", VA = "0x181647020")]
        public void ValidateHealthEffects()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016601 token=0x6016601 RVA=0x1647020");
        }

        [Token(Token = "0x6016602")]
        [Address(RVA = "0x16472F0", Offset = "0x1645CF0", VA = "0x1816472F0")]
        public Task Load(
            SpectatorPlayerView view,
            Dictionary<int, Sprite> iconsCache,
            ISpectatorController spectatorController,
            CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016602 token=0x6016602 RVA=0x16472F0");
        }

        [Token(Token = "0x6016603")]
        [Address(RVA = "0x1647450", Offset = "0x1645E50", VA = "0x181647450")]
        private Task LoadIcon(
            Dictionary<int, Sprite> iconsCache,
            ISpectatorController spectatorController,
            CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016603 token=0x6016603 RVA=0x1647450");
        }

        [Token(Token = "0x6016604")]
        [Address(RVA = "0x1647EF0", Offset = "0x16468F0", VA = "0x181647EF0")]
        public void SetDead(bool dead)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016604 token=0x6016604 RVA=0x1647EF0");
        }

        [Token(Token = "0x6016605")]
        [Address(RVA = "0x1647F30", Offset = "0x1646930", VA = "0x181647F30", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016605 token=0x6016605 RVA=0x1647F30");
        }
    }

    [Token(Token = "0x2003A9F")]
    public sealed class SpectatorScreenController : EftScreenManager.EftScreenController<SpectatorScreenController, SpectatorScreen>
    {
        [Token(Token = "0x4012EC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly IList<StartSpectatingForTeammateEvent.SpectatingTeammateInfo> PlayersInfo__BackingField;

        [Token(Token = "0x4012EC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private int CurrentPlayerRaidId__BackingField;

        [Token(Token = "0x4012EC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly Dictionary<int, Sprite> IconsCache;

        [Token(Token = "0x4012EC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private readonly MenuScreen.RaidMainMenuScreenController _mainMenuScreenController;

        [Token(Token = "0x4012ECA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly ISpectatorController SpectatorController;

        [Token(Token = "0x4012ECB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly ISpectatorAudio Audio;

        [Token(Token = "0x17003998")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x601660A")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601660A token=0x601660A RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003999")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601660B")]
            [Address(RVA = "0xF0C880", Offset = "0xF0B280", VA = "0x180F0C880", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601660B token=0x601660B RVA=0xF0C880"); }
        }

        [Token(Token = "0x1700399A")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x601660C")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601660C token=0x601660C RVA=0x90B070"); }
        }

        [Token(Token = "0x1700399B")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601660D")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601660D token=0x601660D RVA=0x90B070"); }
        }

        [Token(Token = "0x1700399C")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601660E")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601660E token=0x601660E RVA=0x90B070"); }
        }

        [Token(Token = "0x1700399D")]
        public IList<StartSpectatingForTeammateEvent.SpectatingTeammateInfo> PlayersInfo
        {
            [Token(Token = "0x601660F")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601660F nativeRVA=0x722750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.PlayersInfo__BackingField;
            }
        }

        [Token(Token = "0x1700399E")]
        public int CurrentPlayerRaidId
        {
            [Token(Token = "0x6016610")]
            [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016610 nativeRVA=0x73A000.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CurrentPlayerRaidId__BackingField;
            }
            [Token(Token = "0x6016611")]
            [Address(RVA = "0x1648390", Offset = "0x1646D90", VA = "0x181648390")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06016611 nativeRVA=0x1648390.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.CurrentPlayerRaidId__BackingField = value;
            }
        }

        [Token(Token = "0x1700399F")]
        public bool DelayOnShow
        {
            [Token(Token = "0x6016612")]
            [Address(RVA = "0x16483A0", Offset = "0x1646DA0", VA = "0x1816483A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016612 token=0x6016612 RVA=0x16483A0"); }
        }

        [Token(Token = "0x6016613")]
        [Address(RVA = "0x1648440", Offset = "0x1646E40", VA = "0x181648440")]
        public SpectatorScreenController(
            ISpectatorController spectatorController,
            ISpectatorAudio audio,
            IList<StartSpectatingForTeammateEvent.SpectatingTeammateInfo> playersInfo,
            int firstPlayerRaidId
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016613 token=0x6016613 RVA=0x1648440");
        }

        [Token(Token = "0x6016614")]
        [Address(RVA = "0x1648730", Offset = "0x1647130", VA = "0x181648730")]
        public void SwapPlayer(bool next)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016614 token=0x6016614 RVA=0x1648730");
        }

        [Token(Token = "0x6016615")]
        [Address(RVA = "0x16487F0", Offset = "0x16471F0", VA = "0x1816487F0")]
        public void ShowLeaveScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016615 token=0x6016615 RVA=0x16487F0");
        }

        [Token(Token = "0x6016616")]
        [Address(RVA = "0x1648820", Offset = "0x1647220", VA = "0x181648820")]
        public void StopAudio()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016616 token=0x6016616 RVA=0x1648820");
        }

        [Token(Token = "0x6016617")]
        [Address(RVA = "0x16488A0", Offset = "0x16472A0", VA = "0x1816488A0")]
        private void LeaveHandler()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016617 token=0x6016617 RVA=0x16488A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AA0")]
    [CompilerGenerated]
    private struct _003C_003CAwaitIconsLoading_003Eg__WaitSafely_007C42_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4012ECC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012ECD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012ECE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task task;

        [Token(Token = "0x4012ECF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016618")]
        [Address(RVA = "0x1648A40", Offset = "0x1647440", VA = "0x181648A40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016618 token=0x6016618 RVA=0x1648A40");
        }

        [Token(Token = "0x6016619")]
        [Address(RVA = "0x1648D80", Offset = "0x1647780", VA = "0x181648D80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016619 token=0x6016619 RVA=0x1648D80");
        }
    }

    [Token(Token = "0x2003AA1")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4012ED0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Task, Task> _003C0_003E__WaitSafely;
    }

    [Serializable]
    [Token(Token = "0x2003AA2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012ED1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012ED2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<StartSpectatingForTeammateEvent.SpectatingTeammateInfo, SpectatorViewController> _003C_003E9__40_0;

        [Token(Token = "0x4012ED3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<SpectatorViewController, int> _003C_003E9__40_1;

        [Token(Token = "0x4012ED4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<SpectatorViewController, SpectatorViewController> _003C_003E9__40_2;

        [Token(Token = "0x601661A")]
        [Address(RVA = "0x1648DE0", Offset = "0x16477E0", VA = "0x181648DE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601661A token=0x601661A RVA=0x1648DE0");
        }

        [Token(Token = "0x601661B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601661B token=0x601661B RVA=0x6C2000");
        }

        [Token(Token = "0x601661C")]
        [Address(RVA = "0x1648E80", Offset = "0x1647880", VA = "0x181648E80")]
        internal SpectatorViewController _003CShow_003Eb__40_0(StartSpectatingForTeammateEvent.SpectatingTeammateInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601661C token=0x601661C RVA=0x1648E80");
        }

        [Token(Token = "0x601661D")]
        [Address(RVA = "0xAD7380", Offset = "0xAD5D80", VA = "0x180AD7380")]
        internal int _003CShow_003Eb__40_1(SpectatorViewController k)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601661D token=0x601661D RVA=0xAD7380");
        }

        [Token(Token = "0x601661E")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal SpectatorViewController _003CShow_003Eb__40_2(SpectatorViewController v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601661E token=0x601661E RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x2003AA3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x4012ED5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ISpectatorController spectatorController;

        [Token(Token = "0x4012ED6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SpectatorScreen _003C_003E4__this;

        [Token(Token = "0x601661F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601661F token=0x601661F RVA=0x6C2000");
        }

        [Token(Token = "0x6016620")]
        [Address(RVA = "0x1648EF0", Offset = "0x16478F0", VA = "0x181648EF0")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016620 token=0x6016620 RVA=0x1648EF0");
        }

        [Token(Token = "0x6016621")]
        [Address(RVA = "0x1648FA0", Offset = "0x16479A0", VA = "0x181648FA0")]
        internal void _003CShow_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016621 token=0x6016621 RVA=0x1648FA0");
        }

        [Token(Token = "0x6016622")]
        [Address(RVA = "0x1649050", Offset = "0x1647A50", VA = "0x181649050")]
        internal void _003CShow_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016622 token=0x6016622 RVA=0x1649050");
        }

        [Token(Token = "0x6016623")]
        [Address(RVA = "0x1649100", Offset = "0x1647B00", VA = "0x181649100")]
        internal void _003CShow_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016623 token=0x6016623 RVA=0x1649100");
        }

        [Token(Token = "0x6016624")]
        [Address(RVA = "0x16491B0", Offset = "0x1647BB0", VA = "0x1816491B0")]
        internal void _003CShow_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016624 token=0x6016624 RVA=0x16491B0");
        }
    }

    [Token(Token = "0x2003AA4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003AA5")]
        private struct _003C_003CSpectatorChangedHandler_003Eg__WaitForMinTime_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4012EDA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012EDB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4012EDC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass43_0 _003C_003E4__this;

            [Token(Token = "0x4012EDD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6016629")]
            [Address(RVA = "0x1649530", Offset = "0x1647F30", VA = "0x181649530", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016629 token=0x6016629 RVA=0x1649530");
            }

            [Token(Token = "0x601662A")]
            [Address(RVA = "0x1649920", Offset = "0x1648320", VA = "0x181649920", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601662A token=0x601662A RVA=0x1649920");
            }
        }

        [Token(Token = "0x4012ED7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SpectatorScreen _003C_003E4__this;

        [Token(Token = "0x4012ED8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double timeLeftTillRequest;

        [Token(Token = "0x4012ED9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int raidId;

        [Token(Token = "0x6016625")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016625 token=0x6016625 RVA=0x6C2000");
        }

        [Token(Token = "0x6016626")]
        [Address(RVA = "0x1649260", Offset = "0x1647C60", VA = "0x181649260")]
        [AsyncStateMachine(typeof(_003C_003CSpectatorChangedHandler_003Eg__WaitForMinTime_007C0_003Ed))]
        internal Task _003CSpectatorChangedHandler_003Eg__WaitForMinTime_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016626 token=0x6016626 RVA=0x1649260");
        }

        [Token(Token = "0x6016627")]
        [Address(RVA = "0x1649410", Offset = "0x1647E10", VA = "0x181649410")]
        internal void _003CSpectatorChangedHandler_003Eg__Swap_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016627 token=0x6016627 RVA=0x1649410");
        }

        [Token(Token = "0x6016628")]
        [Address(RVA = "0x1649460", Offset = "0x1647E60", VA = "0x181649460")]
        internal void _003CSpectatorChangedHandler_003Eg__FinishSwap_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016628 token=0x6016628 RVA=0x1649460");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AA6")]
    [CompilerGenerated]
    private struct _003CAwaitIconsLoading_003Ed__42 : IAsyncStateMachine
    {
        [Token(Token = "0x4012EDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012EDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012EE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpectatorScreen _003C_003E4__this;

        [Token(Token = "0x4012EE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<Task> tasks;

        [Token(Token = "0x4012EE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601662B")]
        [Address(RVA = "0x1649980", Offset = "0x1648380", VA = "0x181649980", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601662B token=0x601662B RVA=0x1649980");
        }

        [Token(Token = "0x601662C")]
        [Address(RVA = "0x1649EB0", Offset = "0x16488B0", VA = "0x181649EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601662C token=0x601662C RVA=0x1649EB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AA7")]
    [CompilerGenerated]
    private struct _003CRequestSwap_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x4012EE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012EE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012EE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpectatorScreen _003C_003E4__this;

        [Token(Token = "0x4012EE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool next;

        [Token(Token = "0x4012EE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601662D")]
        [Address(RVA = "0x1649F10", Offset = "0x1648910", VA = "0x181649F10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601662D token=0x601662D RVA=0x1649F10");
        }

        [Token(Token = "0x601662E")]
        [Address(RVA = "0x164A400", Offset = "0x1648E00", VA = "0x18164A400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601662E token=0x601662E RVA=0x164A400");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AA8")]
    [CompilerGenerated]
    private struct _003CShowAsync_003Ed__41 : IAsyncStateMachine
    {
        [Token(Token = "0x4012EE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012EE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012EEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpectatorScreen _003C_003E4__this;

        [Token(Token = "0x4012EEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601662F")]
        [Address(RVA = "0x164A460", Offset = "0x1648E60", VA = "0x18164A460", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601662F token=0x601662F RVA=0x164A460");
        }

        [Token(Token = "0x6016630")]
        [Address(RVA = "0x164B530", Offset = "0x1649F30", VA = "0x18164B530", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016630 token=0x6016630 RVA=0x164B530");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AA9")]
    [CompilerGenerated]
    private struct _003CStopInfiniteNoSignal_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x4012EEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012EED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012EEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpectatorScreen _003C_003E4__this;

        [Token(Token = "0x4012EEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4012EF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016631")]
        [Address(RVA = "0x164B590", Offset = "0x1649F90", VA = "0x18164B590", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016631 token=0x6016631 RVA=0x164B590");
        }

        [Token(Token = "0x6016632")]
        [Address(RVA = "0x164BA20", Offset = "0x164A420", VA = "0x18164BA20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016632 token=0x6016632 RVA=0x164BA20");
        }
    }

    [Token(Token = "0x4012E90")]
    private const float BODY_PART_SATURATION = 0.5f;

    [Token(Token = "0x4012E91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SpectatorPlayerView _viewTemplate;

    [Token(Token = "0x4012E92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _selectorRoot;

    [Token(Token = "0x4012E93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SpectatorPlayerView _currentPlayerView;

    [Token(Token = "0x4012E94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TMP_Text _nickname;

    [Token(Token = "0x4012E95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SpectatorNoSignalEffectController _noSignal;

    [Token(Token = "0x4012E96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _prestigeLevelImage;

    [Token(Token = "0x4012E97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _noSignalLineDelay;

    [Token(Token = "0x4012E98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject[] _swapEnableObjects;

    [Token(Token = "0x4012E99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject[] _swapDisableObjects;

    [Token(Token = "0x4012E9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Button _nextButton;

    [Token(Token = "0x4012E9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Button _prevButton;

    [Token(Token = "0x4012E9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private BodyPartViewContainer[] _bodyParts;

    [Token(Token = "0x4012E9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private SpectatorScreenSoundHandler _soundHandler;

    [Token(Token = "0x4012E9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private RectTransform _healthEffectPanel;

    [Token(Token = "0x4012E9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private SimpleEffectIcon _healthEffectIconTemplate;

    [Token(Token = "0x4012EA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Image _recIcon;

    [Token(Token = "0x4012EA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private float _recLoopTime;

    [Token(Token = "0x4012EA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    [SerializeField]
    private float _recAlpha;

    [Token(Token = "0x4012EA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _noSignalIcon;

    [Token(Token = "0x4012EA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _currentPlayerRoot;

    [Token(Token = "0x4012EA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private SpectatorScreenController _screenController;

    [Token(Token = "0x4012EA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private Dictionary<int, SpectatorViewController> _viewsControllers;

    [Token(Token = "0x4012EA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private int _activeRaidId;

    [Token(Token = "0x4012EA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private bool _isSwapping;

    [Token(Token = "0x4012EA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14D")]
    private bool _canSwapping;

    [Token(Token = "0x4012EAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private DateTime _noSignalStartTime;

    [Token(Token = "0x4012EAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private EHealthColorScheme _colorScheme;

    [Token(Token = "0x4012EAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private Dictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, SimpleEffectIcon> _healthEffectIcons;

    [Token(Token = "0x4012EAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private List<EffectOnPlayerStatusCommandMessage.EHealthEffectType> _effectsToHide;

    [Token(Token = "0x4012EAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Tween _recTween;

    [Token(Token = "0x4012EAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private CancellationTokenSource _stopInfiniteNoSignalCancellation;

    [Token(Token = "0x4012EB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private CancellationTokenSource _initCancellation;

    [Token(Token = "0x4012EB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private bool _soundStarted;

    [Token(Token = "0x4012EB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private SpectatingGlobalSettings _globalSettings;

    [Token(Token = "0x4012EB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private bool _infiniteNoSignalActive;

    [Token(Token = "0x60165D3")]
    [Address(RVA = "0x16411D0", Offset = "0x163FBD0", VA = "0x1816411D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D3 token=0x60165D3 RVA=0x16411D0");
    }

    [Token(Token = "0x60165D4")]
    [Address(RVA = "0x16412E0", Offset = "0x163FCE0", VA = "0x1816412E0", Slot = "25")]
    public override void Show(SpectatorScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D4 token=0x60165D4 RVA=0x16412E0");
    }

    [Token(Token = "0x60165D5")]
    [Address(RVA = "0x16422E0", Offset = "0x1640CE0", VA = "0x1816422E0")]
    [AsyncStateMachine(typeof(_003CShowAsync_003Ed__41))]
    private Task ShowAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D5 token=0x60165D5 RVA=0x16422E0");
    }

    [Token(Token = "0x60165D6")]
    [Address(RVA = "0x1642490", Offset = "0x1640E90", VA = "0x181642490")]
    [AsyncStateMachine(typeof(_003CAwaitIconsLoading_003Ed__42))]
    private Task AwaitIconsLoading(IEnumerable<Task> tasks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D6 token=0x60165D6 RVA=0x1642490");
    }

    [Token(Token = "0x60165D7")]
    [Address(RVA = "0x1642690", Offset = "0x1641090", VA = "0x181642690")]
    private void SpectatorChangedHandler(
        int raidId,
        Dictionary<EBodyPart, float> healthDict,
        Dictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> healthEffects
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D7 token=0x60165D7 RVA=0x1642690");
    }

    [Token(Token = "0x60165D8")]
    [Address(RVA = "0x1642C70", Offset = "0x1641670", VA = "0x181642C70")]
    private void SelectPlayer(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D8 token=0x60165D8 RVA=0x1642C70");
    }

    [Token(Token = "0x60165D9")]
    [Address(RVA = "0x1643100", Offset = "0x1641B00", VA = "0x181643100")]
    private void UpdateHealth(int raidId, EBodyPart bodyPart, float normalizedValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165D9 token=0x60165D9 RVA=0x1643100");
    }

    [Token(Token = "0x60165DA")]
    [Address(RVA = "0x1643200", Offset = "0x1641C00", VA = "0x181643200")]
    private void UpdateHealth(EBodyPart bodyPart, float normalizedValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165DA token=0x60165DA RVA=0x1643200");
    }

    [Token(Token = "0x60165DB")]
    [Address(RVA = "0x1643380", Offset = "0x1641D80", VA = "0x181643380")]
    private void TeammateDeathHandler(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165DB token=0x60165DB RVA=0x1643380");
    }

    [Token(Token = "0x60165DC")]
    [Address(RVA = "0x1643420", Offset = "0x1641E20", VA = "0x181643420")]
    private void InfiniteNoSignalActiveChangedHandler(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165DC token=0x60165DC RVA=0x1643420");
    }

    [Token(Token = "0x60165DD")]
    [Address(RVA = "0x1643480", Offset = "0x1641E80", VA = "0x181643480")]
    private void ValidateCanSwapFlag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165DD token=0x60165DD RVA=0x1643480");
    }

    [Token(Token = "0x60165DE")]
    [Address(RVA = "0x1643740", Offset = "0x1642140", VA = "0x181643740")]
    private void ValidateSwapObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165DE token=0x60165DE RVA=0x1643740");
    }

    [Token(Token = "0x60165DF")]
    [Address(RVA = "0x1643940", Offset = "0x1642340", VA = "0x181643940", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165DF token=0x60165DF RVA=0x1643940");
    }

    [Token(Token = "0x60165E0")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E0 token=0x60165E0 RVA=0xB5B000");
    }

    [Token(Token = "0x60165E1")]
    [Address(RVA = "0x1643BD0", Offset = "0x16425D0", VA = "0x181643BD0")]
    private void PlaySwapSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E1 token=0x60165E1 RVA=0x1643BD0");
    }

    [Token(Token = "0x60165E2")]
    [Address(RVA = "0x1643C10", Offset = "0x1642610", VA = "0x181643C10")]
    private void SelectNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E2 token=0x60165E2 RVA=0x1643C10");
    }

    [Token(Token = "0x60165E3")]
    [Address(RVA = "0x1643CF0", Offset = "0x16426F0", VA = "0x181643CF0")]
    private void SelectPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E3 token=0x60165E3 RVA=0x1643CF0");
    }

    [Token(Token = "0x60165E4")]
    [Address(RVA = "0x1643DD0", Offset = "0x16427D0", VA = "0x181643DD0")]
    [AsyncStateMachine(typeof(_003CRequestSwap_003Ed__56))]
    private Task RequestSwap(bool next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E4 token=0x60165E4 RVA=0x1643DD0");
    }

    [Token(Token = "0x60165E5")]
    [Address(RVA = "0x1643F90", Offset = "0x1642990", VA = "0x181643F90")]
    private void PlayRecTween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E5 token=0x60165E5 RVA=0x1643F90");
    }

    [Token(Token = "0x60165E6")]
    [Address(RVA = "0x1644140", Offset = "0x1642B40", VA = "0x181644140")]
    private void StopRecTween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E6 token=0x60165E6 RVA=0x1644140");
    }

    [Token(Token = "0x60165E7")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private bool TryDebugSwap(bool next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E7 token=0x60165E7 RVA=0x6C3680");
    }

    [Token(Token = "0x60165E8")]
    [Address(RVA = "0x1644160", Offset = "0x1642B60", VA = "0x181644160")]
    private void HealthEffectDisplayChangedHandler(
        int raidId,
        bool clear,
        EffectOnPlayerStatusCommandMessage.EHealthEffectType effect,
        int count
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E8 token=0x60165E8 RVA=0x1644160");
    }

    [Token(Token = "0x60165E9")]
    [Address(RVA = "0x16442F0", Offset = "0x1642CF0", VA = "0x1816442F0")]
    private void RedrawEffects(SpectatorViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165E9 token=0x60165E9 RVA=0x16442F0");
    }

    [Token(Token = "0x60165EA")]
    [Address(RVA = "0x1644860", Offset = "0x1643260", VA = "0x181644860")]
    private void SetEffectCount(EffectOnPlayerStatusCommandMessage.EHealthEffectType effect, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165EA token=0x60165EA RVA=0x1644860");
    }

    [Token(Token = "0x60165EB")]
    [Address(RVA = "0x1644C00", Offset = "0x1643600", VA = "0x181644C00")]
    private void HideEffect(EffectOnPlayerStatusCommandMessage.EHealthEffectType effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165EB token=0x60165EB RVA=0x1644C00");
    }

    [Token(Token = "0x60165EC")]
    [Address(RVA = "0x1644DB0", Offset = "0x16437B0", VA = "0x181644DB0")]
    private void HideAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165EC token=0x60165EC RVA=0x1644DB0");
    }

    [Token(Token = "0x60165ED")]
    [Address(RVA = "0x1645190", Offset = "0x1643B90", VA = "0x181645190")]
    private void ClearEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165ED token=0x60165ED RVA=0x1645190");
    }

    [Token(Token = "0x60165EE")]
    [Address(RVA = "0x16455A0", Offset = "0x1643FA0", VA = "0x1816455A0")]
    private static bool TryGetEffectType(EffectOnPlayerStatusCommandMessage.EHealthEffectType effectType, out Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165EE token=0x60165EE RVA=0x16455A0");
    }

    [Token(Token = "0x60165EF")]
    [Address(RVA = "0x1645630", Offset = "0x1644030", VA = "0x181645630")]
    private static Type GetEffectType(EffectOnPlayerStatusCommandMessage.EHealthEffectType effectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165EF token=0x60165EF RVA=0x1645630");
    }

    [Token(Token = "0x60165F0")]
    [Address(RVA = "0x1645BD0", Offset = "0x16445D0", VA = "0x181645BD0")]
    private void SetNoSignal(bool active, bool infinite = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F0 token=0x60165F0 RVA=0x1645BD0");
    }

    [Token(Token = "0x60165F1")]
    [Address(RVA = "0x1645C30", Offset = "0x1644630", VA = "0x181645C30")]
    private void SetNoSignalVisual(bool active, bool infinite = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F1 token=0x60165F1 RVA=0x1645C30");
    }

    [Token(Token = "0x60165F2")]
    [Address(RVA = "0x1645FE0", Offset = "0x16449E0", VA = "0x181645FE0")]
    [AsyncStateMachine(typeof(_003CStopInfiniteNoSignal_003Ed__70))]
    private Task StopInfiniteNoSignal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F2 token=0x60165F2 RVA=0x1645FE0");
    }

    [Token(Token = "0x60165F3")]
    [Address(RVA = "0x1646190", Offset = "0x1644B90", VA = "0x181646190")]
    private bool TryGetBodyPartImage(EBodyPart bodyPart, out Image icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F3 token=0x60165F3 RVA=0x1646190");
    }

    [Token(Token = "0x60165F4")]
    [Address(RVA = "0x1646250", Offset = "0x1644C50", VA = "0x181646250")]
    public void StopAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F4 token=0x60165F4 RVA=0x1646250");
    }

    [Token(Token = "0x60165F5")]
    [Address(RVA = "0x16462D0", Offset = "0x1644CD0", VA = "0x1816462D0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F5 token=0x60165F5 RVA=0x16462D0");
    }

    [Token(Token = "0x60165F6")]
    [Address(RVA = "0x1646980", Offset = "0x1645380", VA = "0x181646980")]
    public SpectatorScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F6 token=0x60165F6 RVA=0x1646980");
    }

    [Token(Token = "0x60165F7")]
    [Address(RVA = "0x1646BA0", Offset = "0x16455A0", VA = "0x181646BA0")]
    [AsyncStateMachine(typeof(_003C_003CAwaitIconsLoading_003Eg__WaitSafely_007C42_0_003Ed))]
    [CompilerGenerated]
    internal static Task _003CAwaitIconsLoading_003Eg__WaitSafely_007C42_0(Task task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F7 token=0x60165F7 RVA=0x1646BA0");
    }

    [Token(Token = "0x60165F8")]
    [Address(RVA = "0x1646D50", Offset = "0x1645750", VA = "0x181646D50")]
    [CompilerGenerated]
    private void _003CSetNoSignalVisual_003Eb__69_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165F8 token=0x60165F8 RVA=0x1646D50");
    }
}
