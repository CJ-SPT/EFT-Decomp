// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.BufferZone;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20034EC")]
public class BufferGateSwitcher : Switch
{
    [Token(Token = "0x20034ED")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010F1B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010F1C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010F1D")]
        [FieldOffset(Offset = "0x20")]
        public BufferGateSwitcher _003C_003E4__this;

        [Token(Token = "0x4010F1E")]
        [FieldOffset(Offset = "0x28")]
        public EDoorState state;

        [Token(Token = "0x4010F1F")]
        [FieldOffset(Offset = "0x29")]
        public bool isLocalInteraction;

        [Token(Token = "0x4010F20")]
        [FieldOffset(Offset = "0x2C")]
        public float speed;

        [Token(Token = "0x17003503")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014498")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014498 token=0x6014498 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003504")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601449A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601449A token=0x601449A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014495")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014495 token=0x6014495 RVA=0x6C2010");
        }

        [Token(Token = "0x6014496")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014496 token=0x6014496 RVA=0x6C2000");
        }

        [Token(Token = "0x6014497")]
        [Address(RVA = "0x134EEC0", Offset = "0x134D8C0", VA = "0x18134EEC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014497 token=0x6014497 RVA=0x134EEC0");
        }

        [Token(Token = "0x6014499")]
        [Address(RVA = "0x134F4F0", Offset = "0x134DEF0", VA = "0x18134F4F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014499 token=0x6014499 RVA=0x134F4F0");
        }
    }

    [Token(Token = "0x4010F13")]
    [FieldOffset(Offset = "0x230")]
    [SerializeField]
    private bool _isOpeningEntranceGates;

    [Token(Token = "0x4010F14")]
    [FieldOffset(Offset = "0x238")]
    [SerializeField]
    private AudioClip _successfulInteractionSound;

    [Token(Token = "0x4010F15")]
    [FieldOffset(Offset = "0x240")]
    [SerializeField]
    private AudioClip _rejectedInteractionSound;

    [Token(Token = "0x4010F16")]
    [FieldOffset(Offset = "0x248")]
    private BufferGates _gates;

    [Token(Token = "0x4010F17")]
    [FieldOffset(Offset = "0x250")]
    private BufferInnerZone _bufferInnerZone;

    [Token(Token = "0x4010F18")]
    [FieldOffset(Offset = "0x258")]
    private IPlayer _lastOpeningPlayer;

    [Token(Token = "0x4010F19")]
    [FieldOffset(Offset = "0x260")]
    private bool _interactionWithoutSound;

    [Token(Token = "0x4010F1A")]
    [FieldOffset(Offset = "0x268")]
    [CompilerGenerated]
    private Action<EInteractionType, bool, IPlayer> m_OnIntercatWithSwitch;

    [Token(Token = "0x17003501")]
    public bool Interactable
    {
        [Token(Token = "0x601448A")]
        [Address(RVA = "0x134E540", Offset = "0x134CF40", VA = "0x18134E540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601448A token=0x601448A RVA=0x134E540"); }
    }

    [Token(Token = "0x17003502")]
    public EDoorState BufferGatesState
    {
        [Token(Token = "0x601448B")]
        [Address(RVA = "0x134E570", Offset = "0x134CF70", VA = "0x18134E570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601448B token=0x601448B RVA=0x134E570"); }
    }

    [Token(Token = "0x14000418")]
    public event Action<EInteractionType, bool, IPlayer> OnIntercatWithSwitch
    {
        [Token(Token = "0x601448C")]
        [Address(RVA = "0x134E5A0", Offset = "0x134CFA0", VA = "0x18134E5A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601448C token=0x601448C RVA=0x134E5A0"); }
        [Token(Token = "0x601448D")]
        [Address(RVA = "0x134E6C0", Offset = "0x134D0C0", VA = "0x18134E6C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601448D token=0x601448D RVA=0x134E6C0"); }
    }

    [Token(Token = "0x601448E")]
    [Address(RVA = "0x134E7E0", Offset = "0x134D1E0", VA = "0x18134E7E0")]
    public void SetUpReferences(BufferZoneContainer bufferZoneContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601448E token=0x601448E RVA=0x134E7E0");
    }

    [Token(Token = "0x601448F")]
    [Address(RVA = "0x134E8D0", Offset = "0x134D2D0", VA = "0x18134E8D0")]
    public void SetNextInteractionWithoutSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601448F token=0x601448F RVA=0x134E8D0");
    }

    [Token(Token = "0x6014490")]
    [Address(RVA = "0x134E8E0", Offset = "0x134D2E0", VA = "0x18134E8E0", Slot = "53")]
    protected override bool CanStartInteraction(EDoorState state, bool logFalse = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014490 token=0x6014490 RVA=0x134E8E0");
    }

    [Token(Token = "0x6014491")]
    [Address(RVA = "0x134E910", Offset = "0x134D310", VA = "0x18134E910", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__17))]
    protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014491 token=0x6014491 RVA=0x134E910");
    }

    [Token(Token = "0x6014492")]
    [Address(RVA = "0x134E9E0", Offset = "0x134D3E0", VA = "0x18134E9E0")]
    private void PlayInteractionSound(bool isSuccessful)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014492 token=0x6014492 RVA=0x134E9E0");
    }

    [Token(Token = "0x6014493")]
    [Address(RVA = "0x134EDE0", Offset = "0x134D7E0", VA = "0x18134EDE0")]
    public BufferGateSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014493 token=0x6014493 RVA=0x134EDE0");
    }

    [Token(Token = "0x6014494")]
    [Address(RVA = "0x134EDF0", Offset = "0x134D7F0", VA = "0x18134EDF0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerator _003C_003En__0(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014494 token=0x6014494 RVA=0x134EDF0");
    }
}
