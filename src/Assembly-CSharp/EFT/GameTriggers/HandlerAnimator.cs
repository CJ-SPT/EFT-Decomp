// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003302")]
public class HandlerAnimator : MonoBehaviour, ITriggerEntity
{
    [Serializable]
    [Token(Token = "0x2003303")]
    private struct AnimatorAction
    {
        [Token(Token = "0x4010699")]
        [FieldOffset(Offset = "0x0")]
        public string TriggerId;

        [Token(Token = "0x401069A")]
        [FieldOffset(Offset = "0x8")]
        public AnimatorActionBool BoolAction;

        [Token(Token = "0x401069B")]
        [FieldOffset(Offset = "0x18")]
        public AnimatorActionInt IntAction;

        [Token(Token = "0x401069C")]
        [FieldOffset(Offset = "0x28")]
        public AnimatorActionFloat FloatAction;

        [Token(Token = "0x401069D")]
        [FieldOffset(Offset = "0x38")]
        public AnimatorActionTrigger AnimationTriggerAction;

        [Token(Token = "0x601359A")]
        [Address(RVA = "0x122E0B0", Offset = "0x122CAB0", VA = "0x18122E0B0")]
        public void Execute(Animator animator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601359A token=0x601359A RVA=0x122E0B0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003304")]
    private struct AnimatorActionTrigger
    {
        [Token(Token = "0x401069E")]
        [FieldOffset(Offset = "0x0")]
        public string TriggerName;
    }

    [Serializable]
    [Token(Token = "0x2003305")]
    private struct AnimatorActionBool
    {
        [Token(Token = "0x401069F")]
        [FieldOffset(Offset = "0x0")]
        public string Name;

        [Token(Token = "0x40106A0")]
        [FieldOffset(Offset = "0x8")]
        public bool Value;
    }

    [Serializable]
    [Token(Token = "0x2003306")]
    private struct AnimatorActionInt
    {
        [Token(Token = "0x40106A1")]
        [FieldOffset(Offset = "0x0")]
        public string Name;

        [Token(Token = "0x40106A2")]
        [FieldOffset(Offset = "0x8")]
        public int Value;
    }

    [Serializable]
    [Token(Token = "0x2003307")]
    private struct AnimatorActionFloat
    {
        [Token(Token = "0x40106A3")]
        [FieldOffset(Offset = "0x0")]
        public string Name;

        [Token(Token = "0x40106A4")]
        [FieldOffset(Offset = "0x8")]
        public float Value;
    }

    [Serializable]
    [Token(Token = "0x2003308")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40106A5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40106A6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AnimatorAction, string> _003C_003E9__11_0;

        [Token(Token = "0x601359B")]
        [Address(RVA = "0x122E210", Offset = "0x122CC10", VA = "0x18122E210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601359B token=0x601359B RVA=0x122E210");
        }

        [Token(Token = "0x601359C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601359C token=0x601359C RVA=0x6C2000");
        }

        [Token(Token = "0x601359D")]
        [Address(RVA = "0x12044A0", Offset = "0x1202EA0", VA = "0x1812044A0")]
        internal string _003Cget_InputTriggerIds_003Eb__11_0(AnimatorAction animationAction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601359D token=0x601359D RVA=0x12044A0");
        }
    }

    [Token(Token = "0x2003309")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x40106A7")]
        [FieldOffset(Offset = "0x10")]
        public string oldId;

        [Token(Token = "0x601359E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601359E token=0x601359E RVA=0x6C2000");
        }

        [Token(Token = "0x601359F")]
        [Address(RVA = "0x122E2B0", Offset = "0x122CCB0", VA = "0x18122E2B0")]
        internal bool _003CTryRenameId_003Eb__0(AnimatorAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601359F token=0x601359F RVA=0x122E2B0");
        }
    }

    [Token(Token = "0x200330A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40106A8")]
        [FieldOffset(Offset = "0x10")]
        public AnimatorAction animatorAction;

        [Token(Token = "0x40106A9")]
        [FieldOffset(Offset = "0x50")]
        public HandlerAnimator _003C_003E4__this;

        [Token(Token = "0x60135A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A0 token=0x60135A0 RVA=0x6C2000");
        }

        [Token(Token = "0x60135A1")]
        [Address(RVA = "0x122E310", Offset = "0x122CD10", VA = "0x18122E310")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A1 token=0x60135A1 RVA=0x122E310");
        }
    }

    [Token(Token = "0x200330B")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__13
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40106AA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40106AB")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40106AC")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170031F0")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60135A5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A5 token=0x60135A5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170031F1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60135A7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A7 token=0x60135A7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60135A2")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A2 token=0x60135A2 RVA=0x76B320");
        }

        [Token(Token = "0x60135A3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A3 token=0x60135A3 RVA=0x6C2000");
        }

        [Token(Token = "0x60135A4")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A4 token=0x60135A4 RVA=0x117AC60");
        }

        [Token(Token = "0x60135A6")]
        [Address(RVA = "0x122E340", Offset = "0x122CD40", VA = "0x18122E340", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A6 token=0x60135A6 RVA=0x122E340");
        }

        [Token(Token = "0x60135A8")]
        [Address(RVA = "0x122E380", Offset = "0x122CD80", VA = "0x18122E380", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A8 token=0x60135A8 RVA=0x122E380");
        }

        [Token(Token = "0x60135A9")]
        [Address(RVA = "0x122E380", Offset = "0x122CD80", VA = "0x18122E380", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060135A9 token=0x60135A9 RVA=0x122E380");
        }
    }

    [Token(Token = "0x4010697")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimatorAction[] _animatorActions;

    [Token(Token = "0x4010698")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Animator _target;

    [Token(Token = "0x170031EC")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013594")]
        [Address(RVA = "0x122D970", Offset = "0x122C370", VA = "0x18122D970", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013594 token=0x6013594 RVA=0x122D970"); }
    }

    [Token(Token = "0x170031ED")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013595")]
        [Address(RVA = "0x122DAE0", Offset = "0x122C4E0", VA = "0x18122DAE0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__13))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013595 token=0x6013595 RVA=0x122DAE0"); }
    }

    [Token(Token = "0x170031EE")]
    public GameObject GameObject
    {
        [Token(Token = "0x6013597")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013597 token=0x6013597 RVA=0x1229920"); }
    }

    [Token(Token = "0x170031EF")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013598")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013598 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013591")]
    [Address(RVA = "0x122D2C0", Offset = "0x122BCC0", VA = "0x18122D2C0")]
    private bool ValidateTarget(Animator target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013591 token=0x6013591 RVA=0x122D2C0");
    }

    [Token(Token = "0x6013592")]
    [Address(RVA = "0x122D350", Offset = "0x122BD50", VA = "0x18122D350")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013592 token=0x6013592 RVA=0x122D350");
    }

    [Token(Token = "0x6013593")]
    [Address(RVA = "0x122D5D0", Offset = "0x122BFD0", VA = "0x18122D5D0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013593 token=0x6013593 RVA=0x122D5D0");
    }

    [Token(Token = "0x6013596")]
    [Address(RVA = "0x122DB30", Offset = "0x122C530", VA = "0x18122DB30", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013596 token=0x6013596 RVA=0x122DB30");
    }

    [Token(Token = "0x6013599")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013599 token=0x6013599 RVA=0x6C3700");
    }
}
