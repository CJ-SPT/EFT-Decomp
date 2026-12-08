// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Audio;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using EFT.GameTriggers;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game;

[Token(Token = "0x200156F")]
public class SyncableLoopSoundPlayer : HandlerStateBase, ITriggerEntity
{
    [Token(Token = "0x2001570")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__11
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400820D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400820E")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x400820F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4008210")]
        [FieldOffset(Offset = "0x28")]
        public SyncableLoopSoundPlayer _003C_003E4__this;

        [Token(Token = "0x17001443")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6008AE0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE0 token=0x6008AE0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001444")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008AE2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE2 token=0x6008AE2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008ADD")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ADD token=0x6008ADD RVA=0x76B320");
        }

        [Token(Token = "0x6008ADE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ADE token=0x6008ADE RVA=0x6C2000");
        }

        [Token(Token = "0x6008ADF")]
        [Address(RVA = "0x1230C20", Offset = "0x122F620", VA = "0x181230C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ADF token=0x6008ADF RVA=0x1230C20");
        }

        [Token(Token = "0x6008AE1")]
        [Address(RVA = "0x24211E0", Offset = "0x241FBE0", VA = "0x1824211E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE1 token=0x6008AE1 RVA=0x24211E0");
        }

        [Token(Token = "0x6008AE3")]
        [Address(RVA = "0x2421220", Offset = "0x241FC20", VA = "0x182421220", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE3 token=0x6008AE3 RVA=0x2421220");
        }

        [Token(Token = "0x6008AE4")]
        [Address(RVA = "0x2421220", Offset = "0x241FC20", VA = "0x182421220", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE4 token=0x6008AE4 RVA=0x2421220");
        }
    }

    [Token(Token = "0x2001571")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__14
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4008211")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008212")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4008213")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x17001445")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6008AE8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE8 token=0x6008AE8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001446")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008AEA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AEA token=0x6008AEA RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008AE5")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE5 token=0x6008AE5 RVA=0x76B320");
        }

        [Token(Token = "0x6008AE6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE6 token=0x6008AE6 RVA=0x6C2000");
        }

        [Token(Token = "0x6008AE7")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE7 token=0x6008AE7 RVA=0x117AC60");
        }

        [Token(Token = "0x6008AE9")]
        [Address(RVA = "0x24212F0", Offset = "0x241FCF0", VA = "0x1824212F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AE9 token=0x6008AE9 RVA=0x24212F0");
        }

        [Token(Token = "0x6008AEB")]
        [Address(RVA = "0x2421330", Offset = "0x241FD30", VA = "0x182421330", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AEB token=0x6008AEB RVA=0x2421330");
        }

        [Token(Token = "0x6008AEC")]
        [Address(RVA = "0x2421330", Offset = "0x241FD30", VA = "0x182421330", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AEC token=0x6008AEC RVA=0x2421330");
        }
    }

    [Token(Token = "0x4008209")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _playTriggerId;

    [Token(Token = "0x400820A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _stopTriggerId;

    [Token(Token = "0x400820B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SyncLoopSoundPlayer _loopSoundPlayer;

    [Token(Token = "0x400820C")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private new Action<bool> m_StateChanged;

    [Token(Token = "0x1700143F")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6008AD5")]
        [Address(RVA = "0x24210D0", Offset = "0x241FAD0", VA = "0x1824210D0", Slot = "7")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__11))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD5 token=0x6008AD5 RVA=0x24210D0"); }
    }

    [Token(Token = "0x17001440")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6008AD7")]
        [Address(RVA = "0x2421180", Offset = "0x241FB80", VA = "0x182421180", Slot = "8")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__14))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD7 token=0x6008AD7 RVA=0x2421180"); }
    }

    [Token(Token = "0x17001441")]
    public GameObject GameObject
    {
        [Token(Token = "0x6008AD8")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD8 token=0x6008AD8 RVA=0x1229920"); }
    }

    [Token(Token = "0x17001442")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6008AD9")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get
        {
            // Reimplemented token=0x06008AD9 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x14000162")]
    public override event Action<bool> StateChanged
    {
        [Token(Token = "0x6008ACF")]
        [Address(RVA = "0x2420C80", Offset = "0x241F680", VA = "0x182420C80", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ACF token=0x6008ACF RVA=0x2420C80"); }
        [Token(Token = "0x6008AD0")]
        [Address(RVA = "0x2420D90", Offset = "0x241F790", VA = "0x182420D90", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD0 token=0x6008AD0 RVA=0x2420D90"); }
    }

    [Token(Token = "0x6008AD1")]
    [Address(RVA = "0x2420EA0", Offset = "0x241F8A0", VA = "0x182420EA0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD1 token=0x6008AD1 RVA=0x2420EA0");
    }

    [Token(Token = "0x6008AD2")]
    [Address(RVA = "0x2420FB0", Offset = "0x241F9B0", VA = "0x182420FB0")]
    private void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD2 token=0x6008AD2 RVA=0x2420FB0");
    }

    [Token(Token = "0x6008AD3")]
    [Address(RVA = "0x2421000", Offset = "0x241FA00", VA = "0x182421000")]
    private void StopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD3 token=0x6008AD3 RVA=0x2421000");
    }

    [Token(Token = "0x6008AD4")]
    [Address(RVA = "0x2421070", Offset = "0x241FA70", VA = "0x182421070", Slot = "6")]
    public override void ApplyState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD4 token=0x6008AD4 RVA=0x2421070");
    }

    [Token(Token = "0x6008AD6")]
    [Address(RVA = "0x1230210", Offset = "0x122EC10", VA = "0x181230210", Slot = "9")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AD6 token=0x6008AD6 RVA=0x1230210");
    }

    [Token(Token = "0x6008ADA")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SyncableLoopSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ADA token=0x6008ADA RVA=0x6C3700");
    }

    [Token(Token = "0x6008ADB")]
    [Address(RVA = "0x2420FB0", Offset = "0x241F9B0", VA = "0x182420FB0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__6_0(TriggerEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ADB token=0x6008ADB RVA=0x2420FB0");
    }

    [Token(Token = "0x6008ADC")]
    [Address(RVA = "0x24211D0", Offset = "0x241FBD0", VA = "0x1824211D0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__6_1(TriggerEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ADC token=0x6008ADC RVA=0x24211D0");
    }
}
