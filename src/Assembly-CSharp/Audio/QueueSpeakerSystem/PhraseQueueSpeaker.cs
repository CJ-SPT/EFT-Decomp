// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.QueueSpeakerSystem;

[Token(Token = "0x200110F")]
public class PhraseQueueSpeaker : QueueSpeakerBase
{
    [Token(Token = "0x2001110")]
    private readonly struct QueueData
    {
        [Token(Token = "0x40068C0")]
        [FieldOffset(Offset = "0x0")]
        public readonly SoundBankWithSettings Bank;

        [Token(Token = "0x40068C1")]
        [FieldOffset(Offset = "0x8")]
        public readonly bool Stereo;

        [Token(Token = "0x6007082")]
        [Address(RVA = "0x819810", Offset = "0x818210", VA = "0x180819810")]
        public QueueData(SoundBankWithSettings bank, bool stereo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007082 token=0x6007082 RVA=0x819810");
        }
    }

    [Token(Token = "0x40068BA")]
    private const float DELAY_BETWEEN_CLIPS = 1f;

    [Token(Token = "0x40068BB")]
    [FieldOffset(Offset = "0x18")]
    private readonly Queue<QueueData> _phraseQueue;

    [Token(Token = "0x40068BC")]
    [FieldOffset(Offset = "0x20")]
    private readonly Transform _transform;

    [Token(Token = "0x40068BD")]
    [FieldOffset(Offset = "0x28")]
    private readonly BetterSource _source;

    [Token(Token = "0x40068BE")]
    [FieldOffset(Offset = "0x30")]
    private float _timeToPlayNextClip;

    [Token(Token = "0x40068BF")]
    [FieldOffset(Offset = "0x34")]
    private int _lastBankImportance;

    [Token(Token = "0x1700110E")]
    public override bool IsPlaying
    {
        [Token(Token = "0x600707C")]
        [Address(RVA = "0x21C5F00", Offset = "0x21C4900", VA = "0x1821C5F00", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600707C token=0x600707C RVA=0x21C5F00"); }
    }

    [Token(Token = "0x600707D")]
    [Address(RVA = "0x21C5F20", Offset = "0x21C4920", VA = "0x1821C5F20")]
    public PhraseQueueSpeaker(Transform speakerTransform, BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600707D token=0x600707D RVA=0x21C5F20");
    }

    [Token(Token = "0x600707E")]
    [Address(RVA = "0x21C6190", Offset = "0x21C4B90", VA = "0x1821C6190", Slot = "10")]
    protected override void OnPlay(SoundBankWithSettings bank, bool stereo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600707E token=0x600707E RVA=0x21C6190");
    }

    [Token(Token = "0x600707F")]
    [Address(RVA = "0x21C6270", Offset = "0x21C4C70", VA = "0x1821C6270", Slot = "11")]
    protected override void OnUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600707F token=0x600707F RVA=0x21C6270");
    }

    [Token(Token = "0x6007080")]
    [Address(RVA = "0x21C67B0", Offset = "0x21C51B0", VA = "0x1821C67B0", Slot = "12")]
    protected override void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007080 token=0x6007080 RVA=0x21C67B0");
    }

    [Token(Token = "0x6007081")]
    [Address(RVA = "0x21C67E0", Offset = "0x21C51E0", VA = "0x1821C67E0", Slot = "13")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007081 token=0x6007081 RVA=0x21C67E0");
    }
}
