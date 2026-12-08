// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003346")]
public class HandlerInteractable : BaseTriggerHandler
{
    [Token(Token = "0x4010780")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private WorldInteractiveObject _interactable;

    [Token(Token = "0x4010781")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private string _interactableId;

    [Token(Token = "0x4010782")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private EInteractionType _interactionType;

    [Token(Token = "0x4010783")]
    [FieldOffset(Offset = "0x3C")]
    [Header("Need to consider door state")]
    [SerializeField]
    private bool _considerInteractableState;

    [Token(Token = "0x4010784")]
    [FieldOffset(Offset = "0x3D")]
    [SerializeField]
    private EDoorState _stateForInteraction;

    [Token(Token = "0x60136D1")]
    [Address(RVA = "0x1237B00", Offset = "0x1236500", VA = "0x181237B00")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136D1 token=0x60136D1 RVA=0x1237B00");
    }

    [Token(Token = "0x60136D2")]
    [Address(RVA = "0x1237B00", Offset = "0x1236500", VA = "0x181237B00", Slot = "9")]
    protected override void OnRename()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136D2 token=0x60136D2 RVA=0x1237B00");
    }

    [Token(Token = "0x60136D3")]
    [Address(RVA = "0x1237C40", Offset = "0x1236640", VA = "0x181237C40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136D3 token=0x60136D3 RVA=0x1237C40");
    }

    [Token(Token = "0x60136D4")]
    [Address(RVA = "0x1237CF0", Offset = "0x12366F0", VA = "0x181237CF0")]
    private void OnTriggerEvent(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136D4 token=0x60136D4 RVA=0x1237CF0");
    }

    [Token(Token = "0x60136D5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerInteractable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136D5 token=0x60136D5 RVA=0x6C3700");
    }
}
