// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x20032F3")]
[Obfuscation(Exclude = true)]
public class HandlerPlayQueueSound : MonoBehaviour, ITriggerEntity
{
    [Serializable]
    [Token(Token = "0x20032F4")]
    private struct QueuedSoundConfig
    {
        [Token(Token = "0x401066F")]
        [FieldOffset(Offset = "0x0")]
        public AudioClip Clip;

        [Token(Token = "0x4010670")]
        [FieldOffset(Offset = "0x8")]
        [Range(0f, 100f)]
        public float Weight;

        [Token(Token = "0x4010671")]
        [FieldOffset(Offset = "0xC")]
        public bool NeedSubtitles;

        [Token(Token = "0x4010672")]
        [FieldOffset(Offset = "0x10")]
        public string SubtitlesId;
    }

    [Token(Token = "0x20032F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4010673")]
        [FieldOffset(Offset = "0x10")]
        public QueuedSoundConfig captured;

        [Token(Token = "0x4010674")]
        [FieldOffset(Offset = "0x28")]
        public HandlerPlayQueueSound _003C_003E4__this;

        [Token(Token = "0x6013555")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013555 token=0x6013555 RVA=0x6C2000");
        }

        [Token(Token = "0x6013556")]
        [Address(RVA = "0x122B3E0", Offset = "0x1229DE0", VA = "0x18122B3E0")]
        internal void _003CStart_003Eb__0(TriggerEvent _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013556 token=0x6013556 RVA=0x122B3E0");
        }
    }

    [Token(Token = "0x20032F6")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__15
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010675")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010676")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4010677")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010678")]
        [FieldOffset(Offset = "0x28")]
        public HandlerPlayQueueSound _003C_003E4__this;

        [Token(Token = "0x170031E0")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601355A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601355A token=0x601355A RVA=0x765DD0"); }
        }

        [Token(Token = "0x170031E1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601355C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601355C token=0x601355C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013557")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013557 token=0x6013557 RVA=0x76B320");
        }

        [Token(Token = "0x6013558")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013558 token=0x6013558 RVA=0x6C2000");
        }

        [Token(Token = "0x6013559")]
        [Address(RVA = "0x1229930", Offset = "0x1228330", VA = "0x181229930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013559 token=0x6013559 RVA=0x1229930");
        }

        [Token(Token = "0x601355B")]
        [Address(RVA = "0x122B5C0", Offset = "0x1229FC0", VA = "0x18122B5C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601355B token=0x601355B RVA=0x122B5C0");
        }

        [Token(Token = "0x601355D")]
        [Address(RVA = "0x122B600", Offset = "0x122A000", VA = "0x18122B600", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601355D token=0x601355D RVA=0x122B600");
        }

        [Token(Token = "0x601355E")]
        [Address(RVA = "0x122B600", Offset = "0x122A000", VA = "0x18122B600", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601355E token=0x601355E RVA=0x122B600");
        }
    }

    [Token(Token = "0x20032F7")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__17
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010679")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401067A")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x401067B")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170031E2")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013562")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013562 token=0x6013562 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170031E3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013564")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013564 token=0x6013564 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601355F")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601355F token=0x601355F RVA=0x76B320");
        }

        [Token(Token = "0x6013560")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013560 token=0x6013560 RVA=0x6C2000");
        }

        [Token(Token = "0x6013561")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013561 token=0x6013561 RVA=0x117AC60");
        }

        [Token(Token = "0x6013563")]
        [Address(RVA = "0x122B6D0", Offset = "0x122A0D0", VA = "0x18122B6D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013563 token=0x6013563 RVA=0x122B6D0");
        }

        [Token(Token = "0x6013565")]
        [Address(RVA = "0x122B710", Offset = "0x122A110", VA = "0x18122B710", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013565 token=0x6013565 RVA=0x122B710");
        }

        [Token(Token = "0x6013566")]
        [Address(RVA = "0x122B710", Offset = "0x122A110", VA = "0x18122B710", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013566 token=0x6013566 RVA=0x122B710");
        }
    }

    [Token(Token = "0x401066C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _inputTriggerId;

    [Token(Token = "0x401066D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private QueuedSoundConfig[] _sounds;

    [Token(Token = "0x401066E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private QueuePlayer _queuePlayer;

    [Token(Token = "0x170031DC")]
    public GameObject GameObject
    {
        [Token(Token = "0x6013549")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013549 token=0x6013549 RVA=0x1229920"); }
    }

    [Token(Token = "0x170031DD")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x601354A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x0601354A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170031DE")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013551")]
        [Address(RVA = "0x122B250", Offset = "0x1229C50", VA = "0x18122B250", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__15))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013551 token=0x6013551 RVA=0x122B250"); }
    }

    [Token(Token = "0x170031DF")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013552")]
        [Address(RVA = "0x122B300", Offset = "0x1229D00", VA = "0x18122B300", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__17))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013552 token=0x6013552 RVA=0x122B300"); }
    }

    [Token(Token = "0x601354B")]
    [Address(RVA = "0x122A820", Offset = "0x1229220", VA = "0x18122A820")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601354B token=0x601354B RVA=0x122A820");
    }

    [Token(Token = "0x601354C")]
    [Address(RVA = "0x122AA40", Offset = "0x1229440", VA = "0x18122AA40")]
    private void OnInputTrigger(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601354C token=0x601354C RVA=0x122AA40");
    }

    [Token(Token = "0x601354D")]
    [Address(RVA = "0x122ACD0", Offset = "0x12296D0", VA = "0x18122ACD0")]
    private string GetPlayTriggerId(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601354D token=0x601354D RVA=0x122ACD0");
    }

    [Token(Token = "0x601354E")]
    [Address(RVA = "0x122AD80", Offset = "0x1229780", VA = "0x18122AD80")]
    private static bool IsPickable(in QueuedSoundConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601354E token=0x601354E RVA=0x122AD80");
    }

    [Token(Token = "0x601354F")]
    [Address(RVA = "0x122AD90", Offset = "0x1229790", VA = "0x18122AD90")]
    private void OnPlayClip(QueuedSoundConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601354F token=0x601354F RVA=0x122AD90");
    }

    [Token(Token = "0x6013550")]
    [Address(RVA = "0x122AF70", Offset = "0x1229970", VA = "0x18122AF70")]
    private static void PlaySubtitles(QueuedSoundConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013550 token=0x6013550 RVA=0x122AF70");
    }

    [Token(Token = "0x6013553")]
    [Address(RVA = "0x122B350", Offset = "0x1229D50", VA = "0x18122B350", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013553 token=0x6013553 RVA=0x122B350");
    }

    [Token(Token = "0x6013554")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerPlayQueueSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013554 token=0x6013554 RVA=0x6C3700");
    }
}
