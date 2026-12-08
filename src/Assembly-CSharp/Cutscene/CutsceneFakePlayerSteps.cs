// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x200104C")]
public class CutsceneFakePlayerSteps : MonoBehaviour
{
    [Token(Token = "0x200104D")]
    [CompilerGenerated]
    private sealed class _003CFakeFootStepsPlayingCoroutine_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400653F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006540")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006541")]
        [FieldOffset(Offset = "0x20")]
        public CutsceneFakePlayerSteps _003C_003E4__this;

        [Token(Token = "0x4006542")]
        [FieldOffset(Offset = "0x28")]
        private float _003CnormalizedTime_003E5__2;

        [Token(Token = "0x17001094")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006CCB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CCB token=0x6006CCB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001095")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006CCD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CCD token=0x6006CCD RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006CC8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFakeFootStepsPlayingCoroutine_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC8 token=0x6006CC8 RVA=0x6C2010");
        }

        [Token(Token = "0x6006CC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC9 token=0x6006CC9 RVA=0x6C2000");
        }

        [Token(Token = "0x6006CCA")]
        [Address(RVA = "0x218A130", Offset = "0x2188B30", VA = "0x18218A130", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CCA token=0x6006CCA RVA=0x218A130");
        }

        [Token(Token = "0x6006CCC")]
        [Address(RVA = "0x218A320", Offset = "0x2188D20", VA = "0x18218A320", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CCC token=0x6006CCC RVA=0x218A320");
        }
    }

    [Token(Token = "0x400653A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _timeBetweenSteps;

    [Token(Token = "0x400653B")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _maxStepsCount;

    [Token(Token = "0x400653C")]
    [FieldOffset(Offset = "0x28")]
    private Coroutine _fakeFootStepsPlayingCoroutine;

    [Token(Token = "0x400653D")]
    [FieldOffset(Offset = "0x30")]
    private Player _player;

    [Token(Token = "0x400653E")]
    [FieldOffset(Offset = "0x38")]
    private int _currentStepsCount;

    [Token(Token = "0x6006CC3")]
    [Address(RVA = "0x2189DE0", Offset = "0x21887E0", VA = "0x182189DE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC3 token=0x6006CC3 RVA=0x2189DE0");
    }

    [Token(Token = "0x6006CC4")]
    [Address(RVA = "0x2189E60", Offset = "0x2188860", VA = "0x182189E60")]
    public void ToggleFakeStepsSound(Player onPlayer, bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC4 token=0x6006CC4 RVA=0x2189E60");
    }

    [Token(Token = "0x6006CC5")]
    [Address(RVA = "0x218A050", Offset = "0x2188A50", VA = "0x18218A050")]
    private void PlayFakeStepSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC5 token=0x6006CC5 RVA=0x218A050");
    }

    [Token(Token = "0x6006CC6")]
    [Address(RVA = "0x218A090", Offset = "0x2188A90", VA = "0x18218A090")]
    [IteratorStateMachine(typeof(_003CFakeFootStepsPlayingCoroutine_003Ed__8))]
    private IEnumerator FakeFootStepsPlayingCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC6 token=0x6006CC6 RVA=0x218A090");
    }

    [Token(Token = "0x6006CC7")]
    [Address(RVA = "0x1DCCE60", Offset = "0x1DCB860", VA = "0x181DCCE60")]
    public CutsceneFakePlayerSteps()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC7 token=0x6006CC7 RVA=0x1DCCE60");
    }
}
