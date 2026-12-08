// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AnimationEventSystem;
using Comfort.Common;
using EFT.GameTriggers;
using EFT.Quests;
using EFT.UI.Screens;
using Game.Tutorial;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200206B")]
public class StartMissionController
{
    [Serializable]
    [Token(Token = "0x200206C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BBFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BBFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Callback<IEmptyHandsController> _003C_003E9__14_0;

        [Token(Token = "0x400BBFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Quest, bool> _003C_003E9__25_0;

        [Token(Token = "0x600D0F7")]
        [Address(RVA = "0xB1F860", Offset = "0xB1E260", VA = "0x180B1F860")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F7 token=0x600D0F7 RVA=0xB1F860");
        }

        [Token(Token = "0x600D0F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F8 token=0x600D0F8 RVA=0x6C2000");
        }

        [Token(Token = "0x600D0F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003COnStartRaising_003Eb__14_0(Result<IEmptyHandsController> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F9 token=0x600D0F9 RVA=0x6C2000");
        }

        [Token(Token = "0x600D0FA")]
        [Address(RVA = "0xB1F900", Offset = "0xB1E300", VA = "0x180B1F900")]
        internal bool _003CShowMainQuestNotification_003Eb__25_0(Quest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0FA token=0x600D0FA RVA=0xB1F900");
        }
    }

    [Token(Token = "0x200206D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200206E")]
        private struct _003C_003CBattleUiOpenedHandler_003Eg__DelayedTriggerTutorialHint_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400BC02")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400BC03")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400BC04")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass19_0 _003C_003E4__this;

            [Token(Token = "0x400BC05")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

            [Token(Token = "0x600D0FD")]
            [Address(RVA = "0xB1FB00", Offset = "0xB1E500", VA = "0x180B1FB00", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0FD token=0x600D0FD RVA=0xB1FB00");
            }

            [Token(Token = "0x600D0FE")]
            [Address(RVA = "0xB1FD10", Offset = "0xB1E710", VA = "0x180B1FD10", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0FE token=0x600D0FE RVA=0xB1FD10");
            }
        }

        [Token(Token = "0x400BC00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public StartMissionController _003C_003E4__this;

        [Token(Token = "0x400BC01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TutorialHintData lastHint;

        [Token(Token = "0x600D0FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0FB token=0x600D0FB RVA=0x6C2000");
        }

        [Token(Token = "0x600D0FC")]
        [Address(RVA = "0xB1F950", Offset = "0xB1E350", VA = "0x180B1F950")]
        [AsyncStateMachine(typeof(_003C_003CBattleUiOpenedHandler_003Eg__DelayedTriggerTutorialHint_007C0_003Ed))]
        internal Task _003CBattleUiOpenedHandler_003Eg__DelayedTriggerTutorialHint_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0FC token=0x600D0FC RVA=0xB1F950");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200206F")]
    [CompilerGenerated]
    private struct _003CPreloadSounds_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BC07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BC08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StartMissionController _003C_003E4__this;

        [Token(Token = "0x400BC09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D0FF")]
        [Address(RVA = "0xB1FD70", Offset = "0xB1E770", VA = "0x180B1FD70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0FF token=0x600D0FF RVA=0xB1FD70");
        }

        [Token(Token = "0x600D100")]
        [Address(RVA = "0xB20200", Offset = "0xB1EC00", VA = "0x180B20200", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D100 token=0x600D100 RVA=0xB20200");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002070")]
    [CompilerGenerated]
    private struct _003CShowMainQuestNotification_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BC0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BC0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StartMissionController _003C_003E4__this;

        [Token(Token = "0x400BC0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Quest _003Cquest_003E5__2;

        [Token(Token = "0x400BC0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string _003Cmessage_003E5__3;

        [Token(Token = "0x400BC0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private MainQuest _003CmainQuest_003E5__4;

        [Token(Token = "0x400BC10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private QuestChapter _003Cchapter_003E5__5;

        [Token(Token = "0x400BC11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D101")]
        [Address(RVA = "0xB20260", Offset = "0xB1EC60", VA = "0x180B20260", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D101 token=0x600D101 RVA=0xB20260");
        }

        [Token(Token = "0x600D102")]
        [Address(RVA = "0xB20D00", Offset = "0xB1F700", VA = "0x180B20D00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D102 token=0x600D102 RVA=0xB20D00");
        }
    }

    [Token(Token = "0x400BBF2")]
    private const string EXAMINATION_BOT_TRIGGER = "bot_in_examination_zone_enter";

    [Token(Token = "0x400BBF3")]
    private const string FINAL_BOT_TRIGGER = "bot_in_final_zone_enter";

    [Token(Token = "0x400BBF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Action _dispose;

    [Token(Token = "0x400BBF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Player _player;

    [Token(Token = "0x400BBF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private StartZoneTriggersConfig _hintsConfig;

    [Token(Token = "0x400BBF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<string, int> _triggerActivationsLeft;

    [Token(Token = "0x400BBF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private TutorialHintData _lastActivatedHint;

    [Token(Token = "0x400BBF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private TutorialHintData _activeTriggerZoneHint;

    [Token(Token = "0x400BBFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private DateTime _lastHintActivationTime;

    [Token(Token = "0x400BBFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<IDisposable> _hintControllers;

    [Token(Token = "0x400BBFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly StartMissionAudioController _audioController;

    [Token(Token = "0x600D0E5")]
    [Address(RVA = "0xB1CA70", Offset = "0xB1B470", VA = "0x180B1CA70")]
    public void Init(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E5 token=0x600D0E5 RVA=0xB1CA70");
    }

    [Token(Token = "0x600D0E6")]
    [Address(RVA = "0xB1D5F0", Offset = "0xB1BFF0", VA = "0x180B1D5F0")]
    [AsyncStateMachine(typeof(_003CPreloadSounds_003Ed__12))]
    public Task PreloadSounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E6 token=0x600D0E6 RVA=0xB1D5F0");
    }

    [Token(Token = "0x600D0E7")]
    [Address(RVA = "0xB1D7A0", Offset = "0xB1C1A0", VA = "0x180B1D7A0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E7 token=0x600D0E7 RVA=0xB1D7A0");
    }

    [Token(Token = "0x600D0E8")]
    [Address(RVA = "0xB1D960", Offset = "0xB1C360", VA = "0x180B1D960")]
    private void OnStartRaising(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E8 token=0x600D0E8 RVA=0xB1D960");
    }

    [Token(Token = "0x600D0E9")]
    [Address(RVA = "0xB1DCC0", Offset = "0xB1C6C0", VA = "0x180B1DCC0")]
    private void OnFinishRaising(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E9 token=0x600D0E9 RVA=0xB1DCC0");
    }

    [Token(Token = "0x600D0EA")]
    [Address(RVA = "0xB1DFC0", Offset = "0xB1C9C0", VA = "0x180B1DFC0")]
    private void OnPlaySound(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0EA token=0x600D0EA RVA=0xB1DFC0");
    }

    [Token(Token = "0x600D0EB")]
    [Address(RVA = "0xB1DFE0", Offset = "0xB1C9E0", VA = "0x180B1DFE0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0EB token=0x600D0EB RVA=0xB1DFE0");
    }

    [Token(Token = "0x600D0EC")]
    [Address(RVA = "0xB1E1A0", Offset = "0xB1CBA0", VA = "0x180B1E1A0")]
    private void StartTutorialAnimationHandler(EEftScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0EC token=0x600D0EC RVA=0xB1E1A0");
    }

    [Token(Token = "0x600D0ED")]
    [Address(RVA = "0xB1E360", Offset = "0xB1CD60", VA = "0x180B1E360")]
    private void BattleUiOpenedHandler(EEftScreenType screen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0ED token=0x600D0ED RVA=0xB1E360");
    }

    [Token(Token = "0x600D0EE")]
    [Address(RVA = "0xB1E680", Offset = "0xB1D080", VA = "0x180B1E680")]
    private bool CanReactivateLastHint(out TutorialHintData lastHint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0EE token=0x600D0EE RVA=0xB1E680");
    }

    [Token(Token = "0x600D0EF")]
    [Address(RVA = "0xB1E860", Offset = "0xB1D260", VA = "0x180B1E860")]
    private void TriggerZoneEventHandler(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0EF token=0x600D0EF RVA=0xB1E860");
    }

    [Token(Token = "0x600D0F0")]
    [Address(RVA = "0xB1EAE0", Offset = "0xB1D4E0", VA = "0x180B1EAE0")]
    private void CloseHint(TutorialHintData hint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F0 token=0x600D0F0 RVA=0xB1EAE0");
    }

    [Token(Token = "0x600D0F1")]
    [Address(RVA = "0xB1ED20", Offset = "0xB1D720", VA = "0x180B1ED20")]
    private bool CanActivateHint(TutorialHintData hint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F1 token=0x600D0F1 RVA=0xB1ED20");
    }

    [Token(Token = "0x600D0F2")]
    [Address(RVA = "0xB1EE20", Offset = "0xB1D820", VA = "0x180B1EE20")]
    private void TryActivateHint(TutorialHintData hint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F2 token=0x600D0F2 RVA=0xB1EE20");
    }

    [Token(Token = "0x600D0F3")]
    [Address(RVA = "0xB1F0D0", Offset = "0xB1DAD0", VA = "0x180B1F0D0")]
    [AsyncStateMachine(typeof(_003CShowMainQuestNotification_003Ed__25))]
    private Task ShowMainQuestNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F3 token=0x600D0F3 RVA=0xB1F0D0");
    }

    [Token(Token = "0x600D0F4")]
    [Address(RVA = "0xB1F290", Offset = "0xB1DC90", VA = "0x180B1F290")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F4 token=0x600D0F4 RVA=0xB1F290");
    }

    [Token(Token = "0x600D0F5")]
    [Address(RVA = "0xB1F560", Offset = "0xB1DF60", VA = "0x180B1F560")]
    public StartMissionController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F5 token=0x600D0F5 RVA=0xB1F560");
    }

    [Token(Token = "0x600D0F6")]
    [Address(RVA = "0xB1F7B0", Offset = "0xB1E1B0", VA = "0x180B1F7B0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0F6 token=0x600D0F6 RVA=0xB1F7B0");
    }
}
