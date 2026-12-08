// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x2001050")]
public class InteractiveObjectCutsceneTrigger : BaseCutsceneTrigger
{
    [Serializable]
    [Token(Token = "0x2001051")]
    private class StartCutsceneCondition
    {
        [Token(Token = "0x4006559")]
        [FieldOffset(Offset = "0x10")]
        public EDoorState prevObjectState;

        [Token(Token = "0x400655A")]
        [FieldOffset(Offset = "0x11")]
        public EDoorState nextObjectState;

        [Token(Token = "0x6006CE6")]
        [Address(RVA = "0x218EDD0", Offset = "0x218D7D0", VA = "0x18218EDD0")]
        public bool IsPassingCondition(EDoorState prevState, EDoorState nextState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE6 token=0x6006CE6 RVA=0x218EDD0");
        }

        [Token(Token = "0x6006CE7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StartCutsceneCondition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE7 token=0x6006CE7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4006557")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private WorldInteractiveObject interactiveObject;

    [Token(Token = "0x4006558")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private StartCutsceneCondition condition;

    [Token(Token = "0x6006CE2")]
    [Address(RVA = "0x218EBE0", Offset = "0x218D5E0", VA = "0x18218EBE0", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE2 token=0x6006CE2 RVA=0x218EBE0");
    }

    [Token(Token = "0x6006CE3")]
    [Address(RVA = "0x218EC90", Offset = "0x218D690", VA = "0x18218EC90")]
    private void OnDoorStateChanged(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE3 token=0x6006CE3 RVA=0x218EC90");
    }

    [Token(Token = "0x6006CE4")]
    [Address(RVA = "0x218ED40", Offset = "0x218D740", VA = "0x18218ED40")]
    private void OnDoorStartOpening()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE4 token=0x6006CE4 RVA=0x218ED40");
    }

    [Token(Token = "0x6006CE5")]
    [Address(RVA = "0x1F7DF90", Offset = "0x1F7C990", VA = "0x181F7DF90")]
    public InteractiveObjectCutsceneTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CE5 token=0x6006CE5 RVA=0x1F7DF90");
    }
}
