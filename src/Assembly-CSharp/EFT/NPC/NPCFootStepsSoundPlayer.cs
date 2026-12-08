// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NPC;

[Token(Token = "0x20022FF")]
public class NPCFootStepsSoundPlayer : MonoBehaviour
{
    [Token(Token = "0x2002300")]
    [CompilerGenerated]
    private sealed class _003CCheckWalkCoroutine_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C8A3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C8A4")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400C8A5")]
        [FieldOffset(Offset = "0x20")]
        public NPCFootStepsSoundPlayer _003C_003E4__this;

        [Token(Token = "0x17001FE8")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600DFFA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFFA token=0x600DFFA RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001FE9")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600DFFC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFFC token=0x600DFFC RVA=0x765DD0"); }
        }

        [Token(Token = "0x600DFF7")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCheckWalkCoroutine_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF7 token=0x600DFF7 RVA=0x6C2010");
        }

        [Token(Token = "0x600DFF8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF8 token=0x600DFF8 RVA=0x6C2000");
        }

        [Token(Token = "0x600DFF9")]
        [Address(RVA = "0xC64F00", Offset = "0xC63900", VA = "0x180C64F00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF9 token=0x600DFF9 RVA=0xC64F00");
        }

        [Token(Token = "0x600DFFB")]
        [Address(RVA = "0xC65110", Offset = "0xC63B10", VA = "0x180C65110", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFFB token=0x600DFFB RVA=0xC65110");
        }
    }

    [Token(Token = "0x400C89E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _npcAnimator;

    [Token(Token = "0x400C89F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSource _stepAudioSource;

    [Token(Token = "0x400C8A0")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<AudioClip> _footstepClips;

    [Token(Token = "0x400C8A1")]
    [FieldOffset(Offset = "0x38")]
    private bool _footStepPlayed;

    [Token(Token = "0x400C8A2")]
    [FieldOffset(Offset = "0x40")]
    private Coroutine _checkWalkCoroutine;

    [Token(Token = "0x600DFF2")]
    [Address(RVA = "0xC64AD0", Offset = "0xC634D0", VA = "0x180C64AD0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF2 token=0x600DFF2 RVA=0xC64AD0");
    }

    [Token(Token = "0x600DFF3")]
    [Address(RVA = "0xC64BE0", Offset = "0xC635E0", VA = "0x180C64BE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF3 token=0x600DFF3 RVA=0xC64BE0");
    }

    [Token(Token = "0x600DFF4")]
    [Address(RVA = "0xC64C60", Offset = "0xC63660", VA = "0x180C64C60")]
    private void PlayStepSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF4 token=0x600DFF4 RVA=0xC64C60");
    }

    [Token(Token = "0x600DFF5")]
    [Address(RVA = "0xC64D60", Offset = "0xC63760", VA = "0x180C64D60")]
    [IteratorStateMachine(typeof(_003CCheckWalkCoroutine_003Ed__8))]
    private IEnumerator CheckWalkCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF5 token=0x600DFF5 RVA=0xC64D60");
    }

    [Token(Token = "0x600DFF6")]
    [Address(RVA = "0xC64E00", Offset = "0xC63800", VA = "0x180C64E00")]
    public NPCFootStepsSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF6 token=0x600DFF6 RVA=0xC64E00");
    }
}
