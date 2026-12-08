// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F9F")]
public sealed class GesturesQuickPanel : UIElement
{
    [Token(Token = "0x2003FA0")]
    private sealed class SituationPhrase
    {
        [Token(Token = "0x4014A45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EPhraseTrigger Phrase;

        [Token(Token = "0x4014A46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float Expires;

        [Token(Token = "0x601847C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SituationPhrase()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601847C token=0x601847C RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2003FA1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014A47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014A48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EPhraseTrigger, int>, int> _003C_003E9__16_0;

        [Token(Token = "0x4014A49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EPhraseTrigger, int>, string> _003C_003E9__16_1;

        [Token(Token = "0x4014A4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Comparison<SituationPhrase> _003C_003E9__29_0;

        [Token(Token = "0x601847D")]
        [Address(RVA = "0x18E9EE0", Offset = "0x18E88E0", VA = "0x1818E9EE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601847D token=0x601847D RVA=0x18E9EE0");
        }

        [Token(Token = "0x601847E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601847E token=0x601847E RVA=0x6C2000");
        }

        [Token(Token = "0x601847F")]
        [Address(RVA = "0x18E9F80", Offset = "0x18E8980", VA = "0x1818E9F80")]
        internal int _003Cget_PrioritizedCommand_003Eb__16_0(KeyValuePair<EPhraseTrigger, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601847F token=0x601847F RVA=0x18E9F80");
        }

        [Token(Token = "0x6018480")]
        [Address(RVA = "0x18E9FC0", Offset = "0x18E89C0", VA = "0x1818E9FC0")]
        internal string _003Cget_PrioritizedCommand_003Eb__16_1(KeyValuePair<EPhraseTrigger, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018480 token=0x6018480 RVA=0x18E9FC0");
        }

        [Token(Token = "0x6018481")]
        [Address(RVA = "0x18EA040", Offset = "0x18E8A40", VA = "0x1818EA040")]
        internal int _003CPlayerPhraseSituation_003Eb__29_0(SituationPhrase p1, SituationPhrase p2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018481 token=0x6018481 RVA=0x18EA040");
        }
    }

    [Token(Token = "0x2003FA2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4014A4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GesturesQuickPanel _003C_003E4__this;

        [Token(Token = "0x4014A4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GamePlayerOwner owner;

        [Token(Token = "0x6018482")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018482 token=0x6018482 RVA=0x6C2000");
        }

        [Token(Token = "0x6018483")]
        [Address(RVA = "0x18EA0C0", Offset = "0x18E8AC0", VA = "0x1818EA0C0")]
        internal void _003CShow_003Eb__0((int actionId, bool aggressive) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018483 token=0x6018483 RVA=0x18EA0C0");
        }

        [Token(Token = "0x6018484")]
        [Address(RVA = "0x18EA100", Offset = "0x18E8B00", VA = "0x1818EA100")]
        internal void _003CShow_003Eb__1((int actionId, bool aggressive) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018484 token=0x6018484 RVA=0x18EA100");
        }
    }

    [Token(Token = "0x2003FA3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4014A4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GesturesQuickPanel _003C_003E4__this;

        [Token(Token = "0x4014A4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EPhraseTrigger trigger;

        [Token(Token = "0x6018485")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018485 token=0x6018485 RVA=0x6C2000");
        }

        [Token(Token = "0x6018486")]
        [Address(RVA = "0x18EA200", Offset = "0x18E8C00", VA = "0x1818EA200")]
        internal bool? _003CTryNotifyPhrasePlayed_003Eb__0(Task _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018486 token=0x6018486 RVA=0x18EA200");
        }

        [Token(Token = "0x6018487")]
        [Address(RVA = "0x18EA290", Offset = "0x18E8C90", VA = "0x1818EA290")]
        internal bool _003CTryNotifyPhrasePlayed_003Eb__1(SituationPhrase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018487 token=0x6018487 RVA=0x18EA290");
        }

        [Token(Token = "0x6018488")]
        [Address(RVA = "0x18EA290", Offset = "0x18E8C90", VA = "0x1818EA290")]
        internal bool _003CTryNotifyPhrasePlayed_003Eb__2(SituationPhrase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018488 token=0x6018488 RVA=0x18EA290");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FA4")]
    [CompilerGenerated]
    private struct _003CTryNotifyPhrasePlayed_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x4014A4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014A50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014A51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GesturesQuickPanel _003C_003E4__this;

        [Token(Token = "0x4014A52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EPhraseTrigger trigger;

        [Token(Token = "0x4014A53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float time;

        [Token(Token = "0x4014A54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass47_0 _003C_003E8__1;

        [Token(Token = "0x4014A55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018489")]
        [Address(RVA = "0x18EA2B0", Offset = "0x18E8CB0", VA = "0x1818EA2B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018489 token=0x6018489 RVA=0x18EA2B0");
        }

        [Token(Token = "0x601848A")]
        [Address(RVA = "0x18EAC60", Offset = "0x18E9660", VA = "0x1818EAC60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601848A token=0x601848A RVA=0x18EAC60");
        }
    }

    [Token(Token = "0x4014A32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ActionPanel _actionPanel;

    [Token(Token = "0x4014A33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _textField;

    [Token(Token = "0x4014A34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _quickCommandObject;

    [Token(Token = "0x4014A35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GesturesMenu _gesturesMenu;

    [Token(Token = "0x4014A36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GesturesVoipPanel _gesturesVoipPanel;

    [Token(Token = "0x4014A37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GesturesDropdownPanel _dropdownPanel;

    [Token(Token = "0x4014A38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Animation _animation;

    [Token(Token = "0x4014A39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4014A3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI Hotkey;

    [Token(Token = "0x4014A3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI DropdownHotkey;

    [Token(Token = "0x4014A3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private EPhraseTrigger _lastCommand;

    [Token(Token = "0x4014A3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Dictionary<EPhraseTrigger, int> PhrasePriorities;

    [Token(Token = "0x4014A3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly Dictionary<EPhraseTrigger, int> _activeCommandsList;

    [Token(Token = "0x4014A3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private IHealthController _healthController;

    [Token(Token = "0x4014A40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Player _player;

    [Token(Token = "0x4014A41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private readonly List<SituationPhrase> _phraseEvents;

    [Token(Token = "0x4014A42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private HashSet<EPhraseTrigger> _availablePhrases;

    [Token(Token = "0x4014A43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private TaskCompletionSource<bool> _phraseTask;

    [Token(Token = "0x4014A44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private bool _phrasePlaying;

    [Token(Token = "0x17003CBE")]
    public GesturesDropdownPanel DropdownPanel
    {
        [Token(Token = "0x601845A")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x0601845A nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dropdownPanel;
        }
    }

    [Token(Token = "0x17003CBF")]
    public GesturesMenu GesturesMenu
    {
        [Token(Token = "0x601845B")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x0601845B nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gesturesMenu;
        }
    }

    [Token(Token = "0x17003CC0")]
    private EPhraseTrigger PrioritizedCommand
    {
        [Token(Token = "0x601845C")]
        [Address(RVA = "0x18E5B10", Offset = "0x18E4510", VA = "0x1818E5B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601845C token=0x601845C RVA=0x18E5B10"); }
    }

    [Token(Token = "0x17003CC1")]
    public bool DropdownPanelActive
    {
        [Token(Token = "0x601845D")]
        [Address(RVA = "0x18E5FD0", Offset = "0x18E49D0", VA = "0x1818E5FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601845D token=0x601845D RVA=0x18E5FD0"); }
    }

    [Token(Token = "0x601845E")]
    [Address(RVA = "0x18E6080", Offset = "0x18E4A80", VA = "0x1818E6080")]
    public void Show(GamePlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601845E token=0x601845E RVA=0x18E6080");
    }

    [Token(Token = "0x601845F")]
    [Address(RVA = "0x18E6AE0", Offset = "0x18E54E0", VA = "0x1818E6AE0")]
    private void PlayerPhraseSituation(EPhraseTrigger ePhraseTrigger, int delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601845F token=0x601845F RVA=0x18E6AE0");
    }

    [Token(Token = "0x6018460")]
    [Address(RVA = "0x18E6FB0", Offset = "0x18E59B0", VA = "0x1818E6FB0")]
    public static bool IsSituationalPhrase(EPhraseTrigger phrase)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018460 token=0x6018460 RVA=0x18E6FB0");
    }

    [Token(Token = "0x6018461")]
    [Address(RVA = "0x18E7060", Offset = "0x18E5A60", VA = "0x1818E7060")]
    public bool IsPhraseAvailable(EPhraseTrigger phrase)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018461 token=0x6018461 RVA=0x18E7060");
    }

    [Token(Token = "0x6018462")]
    [Address(RVA = "0x18E7120", Offset = "0x18E5B20", VA = "0x1818E7120")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018462 token=0x6018462 RVA=0x18E7120");
    }

    [Token(Token = "0x6018463")]
    [Address(RVA = "0x18E72C0", Offset = "0x18E5CC0", VA = "0x1818E72C0")]
    public void ToggleBindPanel(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018463 token=0x6018463 RVA=0x18E72C0");
    }

    [Token(Token = "0x6018464")]
    [Address(RVA = "0x18E73A0", Offset = "0x18E5DA0", VA = "0x1818E73A0")]
    public void CloseBindPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018464 token=0x6018464 RVA=0x18E73A0");
    }

    [Token(Token = "0x6018465")]
    [Address(RVA = "0x18E73F0", Offset = "0x18E5DF0", VA = "0x1818E73F0")]
    public EPhraseTrigger ActivateCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018465 token=0x6018465 RVA=0x18E73F0");
    }

    [Token(Token = "0x6018466")]
    [Address(RVA = "0x18E7510", Offset = "0x18E5F10", VA = "0x1818E7510")]
    private void OnPossibleInteractionChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018466 token=0x6018466 RVA=0x18E7510");
    }

    [Token(Token = "0x6018467")]
    [Address(RVA = "0x18E7F00", Offset = "0x18E6900", VA = "0x1818E7F00")]
    private void OnHealthChangedHandler(
        [Optional] [MetadataOffset(Offset = "0x11297D")] EBodyPart bodyPart,
        [Optional] [DefaultParameterValue(0f)] float diff,
        [Optional] DamageInfo damageStats
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018467 token=0x6018467 RVA=0x18E7F00");
    }

    [Token(Token = "0x6018468")]
    [Address(RVA = "0x18E8060", Offset = "0x18E6A60", VA = "0x1818E8060")]
    private void EffectChangedHandler([Optional] IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018468 token=0x6018468 RVA=0x18E8060");
    }

    [Token(Token = "0x6018469")]
    private bool IsActiveEffect<TEffect>()
        where TEffect : class, IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018469 token=0x6018469 RVA=unavailable");
    }

    [Token(Token = "0x601846A")]
    private bool IsActiveEffect<TEffect>(params EBodyPart[] bodyParts)
        where TEffect : class, IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601846A token=0x601846A RVA=unavailable");
    }

    [Token(Token = "0x601846B")]
    [Address(RVA = "0x18E8390", Offset = "0x18E6D90", VA = "0x1818E8390")]
    private void OnExitTriggerInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601846B token=0x601846B RVA=0x18E8390");
    }

    [Token(Token = "0x601846C")]
    [Address(RVA = "0x18E83C0", Offset = "0x18E6DC0", VA = "0x1818E83C0")]
    private void SetPhraseActive(EPhraseTrigger phrase, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601846C token=0x601846C RVA=0x18E83C0");
    }

    [Token(Token = "0x601846D")]
    [Address(RVA = "0x18E85D0", Offset = "0x18E6FD0", VA = "0x1818E85D0")]
    public void AddQuickCommand(EPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601846D token=0x601846D RVA=0x18E85D0");
    }

    [Token(Token = "0x601846E")]
    [Address(RVA = "0x18E8930", Offset = "0x18E7330", VA = "0x1818E8930")]
    public void RemoveQuickCommand(EPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601846E token=0x601846E RVA=0x18E8930");
    }

    [Token(Token = "0x601846F")]
    [Address(RVA = "0x18E8AB0", Offset = "0x18E74B0", VA = "0x1818E8AB0")]
    public void ShowDropdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601846F token=0x601846F RVA=0x18E8AB0");
    }

    [Token(Token = "0x6018470")]
    [Address(RVA = "0x18E8B00", Offset = "0x18E7500", VA = "0x1818E8B00")]
    public void CloseDropdown(Action<EPhraseTrigger> onPhraseSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018470 token=0x6018470 RVA=0x18E8B00");
    }

    [Token(Token = "0x6018471")]
    [Address(RVA = "0x18E8BF0", Offset = "0x18E75F0", VA = "0x1818E8BF0")]
    [AsyncStateMachine(typeof(_003CTryNotifyPhrasePlayed_003Ed__47))]
    public Task TryNotifyPhrasePlayed(EPhraseTrigger trigger, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018471 token=0x6018471 RVA=0x18E8BF0");
    }

    [Token(Token = "0x6018472")]
    [Address(RVA = "0x18E8DD0", Offset = "0x18E77D0", VA = "0x1818E8DD0")]
    private void UpdateQuickPanelLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018472 token=0x6018472 RVA=0x18E8DD0");
    }

    [Token(Token = "0x6018473")]
    [Address(RVA = "0x18E8E50", Offset = "0x18E7850", VA = "0x1818E8E50")]
    private void RemoveListeners()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018473 token=0x6018473 RVA=0x18E8E50");
    }

    [Token(Token = "0x6018474")]
    [Address(RVA = "0x18E92B0", Offset = "0x18E7CB0", VA = "0x1818E92B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018474 token=0x6018474 RVA=0x18E92B0");
    }

    [Token(Token = "0x6018475")]
    [Address(RVA = "0x18E9320", Offset = "0x18E7D20", VA = "0x1818E9320", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018475 token=0x6018475 RVA=0x18E9320");
    }

    [Token(Token = "0x6018476")]
    [Address(RVA = "0x18E9400", Offset = "0x18E7E00", VA = "0x1818E9400")]
    private void RefreshHealthHandlers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018476 token=0x6018476 RVA=0x18E9400");
    }

    [Token(Token = "0x6018477")]
    [Address(RVA = "0x18E9560", Offset = "0x18E7F60", VA = "0x1818E9560")]
    private void GesturesMenuShowHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018477 token=0x6018477 RVA=0x18E9560");
    }

    [Token(Token = "0x6018478")]
    [Address(RVA = "0x18E9600", Offset = "0x18E8000", VA = "0x1818E9600")]
    private void GestureMenuCloseHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018478 token=0x6018478 RVA=0x18E9600");
    }

    [Token(Token = "0x6018479")]
    [Address(RVA = "0x18E96C0", Offset = "0x18E80C0", VA = "0x1818E96C0")]
    public GesturesQuickPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018479 token=0x6018479 RVA=0x18E96C0");
    }

    [Token(Token = "0x601847A")]
    [Address(RVA = "0x18E9840", Offset = "0x18E8240", VA = "0x1818E9840")]
    static GesturesQuickPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601847A token=0x601847A RVA=0x18E9840");
    }

    [Token(Token = "0x601847B")]
    [CompilerGenerated]
    private bool _003CIsActiveEffect_003Eb__40_0<TEffect>(EBodyPart bp)
        where TEffect : class, IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601847B token=0x601847B RVA=unavailable");
    }
}
