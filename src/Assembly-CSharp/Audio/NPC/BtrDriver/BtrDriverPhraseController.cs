// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Data;
using Audio.QueueSpeakerSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.NPC.BtrDriver;

[Token(Token = "0x2001115")]
public class BtrDriverPhraseController : PhraseController
{
    [Token(Token = "0x40068C8")]
    private const float MUTTER_PHRASES_MIN_COOLDOWN = 25f;

    [Token(Token = "0x40068C9")]
    private const float MUTTER_PHRASES_MAX_COOLDOWN = 30f;

    [Token(Token = "0x40068CA")]
    [FieldOffset(Offset = "0x10")]
    private readonly IQueueSpeaker _speaker;

    [Token(Token = "0x40068CB")]
    [FieldOffset(Offset = "0x18")]
    private readonly IDialogueEventHandler _eventHandler;

    [Token(Token = "0x40068CC")]
    [FieldOffset(Offset = "0x20")]
    private float _nextMutterPhrasePlayTime;

    [Token(Token = "0x40068CD")]
    [FieldOffset(Offset = "0x28")]
    private readonly BtrDriverSoundDataContainer _driverSoundDataContainer;

    [Token(Token = "0x600709E")]
    [Address(RVA = "0x21C77C0", Offset = "0x21C61C0", VA = "0x1821C77C0")]
    public BtrDriverPhraseController(BtrDriverSoundBankContainer soundContainer, Transform speakerTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600709E token=0x600709E RVA=0x21C77C0");
    }

    [Token(Token = "0x600709F")]
    [Address(RVA = "0x21C7B50", Offset = "0x21C6550", VA = "0x1821C7B50", Slot = "6")]
    protected override void OnUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600709F token=0x600709F RVA=0x21C7B50");
    }

    [Token(Token = "0x60070A0")]
    [Address(RVA = "0x21C7C60", Offset = "0x21C6660", VA = "0x1821C7C60")]
    private float CalculateMutterNextPlayingTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070A0 token=0x60070A0 RVA=0x21C7C60");
    }

    [Token(Token = "0x60070A1")]
    [Address(RVA = "0x21C7D10", Offset = "0x21C6710", VA = "0x1821C7D10")]
    private void OnEventReceived()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070A1 token=0x60070A1 RVA=0x21C7D10");
    }

    [Token(Token = "0x60070A2")]
    [Address(RVA = "0x21C7D20", Offset = "0x21C6720", VA = "0x1821C7D20")]
    private void ResetMutterCooldown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070A2 token=0x60070A2 RVA=0x21C7D20");
    }

    [Token(Token = "0x60070A3")]
    [Address(RVA = "0x21C7DD0", Offset = "0x21C67D0", VA = "0x1821C7DD0", Slot = "7")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070A3 token=0x60070A3 RVA=0x21C7DD0");
    }
}
