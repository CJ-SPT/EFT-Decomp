// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NPC;

[Token(Token = "0x20022FA")]
public class AnimatorByEventsToggler : MonoBehaviour
{
    [Token(Token = "0x400C88D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _targetAnimator;

    [Token(Token = "0x400C88E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _triggerOnToggleOn;

    [Token(Token = "0x400C88F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private BaseEventFilter toggleOnEvent;

    [Token(Token = "0x400C890")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BaseEventFilter toggleOffEvent;

    [Token(Token = "0x600DFA9")]
    [Address(RVA = "0xC63530", Offset = "0xC61F30", VA = "0x180C63530")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA9 token=0x600DFA9 RVA=0xC63530");
    }

    [Token(Token = "0x600DFAA")]
    [Address(RVA = "0xC63610", Offset = "0xC62010", VA = "0x180C63610")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFAA token=0x600DFAA RVA=0xC63610");
    }

    [Token(Token = "0x600DFAB")]
    [Address(RVA = "0xC636F0", Offset = "0xC620F0", VA = "0x180C636F0")]
    private void OnToggleOnEvent(BaseEventFilter filter, BaseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFAB token=0x600DFAB RVA=0xC636F0");
    }

    [Token(Token = "0x600DFAC")]
    [Address(RVA = "0xC63740", Offset = "0xC62140", VA = "0x180C63740")]
    private void OnToggleOffEvent(BaseEventFilter filter, BaseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFAC token=0x600DFAC RVA=0xC63740");
    }

    [Token(Token = "0x600DFAD")]
    [Address(RVA = "0xC63770", Offset = "0xC62170", VA = "0x180C63770")]
    private void ToggleAnimator(bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFAD token=0x600DFAD RVA=0xC63770");
    }

    [Token(Token = "0x600DFAE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AnimatorByEventsToggler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFAE token=0x600DFAE RVA=0x6C3700");
    }
}
