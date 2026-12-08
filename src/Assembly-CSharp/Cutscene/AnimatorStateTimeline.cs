// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x2001040")]
public class AnimatorStateTimeline
{
    [Token(Token = "0x2001041")]
    public enum ESyncTime
    {
        [Token(Token = "0x40064F5")]
        Animation,

        [Token(Token = "0x40064F6")]
        AudioSystem,
    }

    [Token(Token = "0x40064EF")]
    [FieldOffset(Offset = "0x10")]
    private AnimationEvent[] events;

    [Token(Token = "0x40064F0")]
    [FieldOffset(Offset = "0x18")]
    private AnimationEvent lastEvent;

    [Token(Token = "0x40064F1")]
    [FieldOffset(Offset = "0x20")]
    private AnimationEvent _lastSavedPlayedEvent;

    [Token(Token = "0x40064F2")]
    [FieldOffset(Offset = "0x28")]
    private ESyncTime syncTime;

    [Token(Token = "0x40064F3")]
    [FieldOffset(Offset = "0x30")]
    private LipSyncPlayer player;

    [Token(Token = "0x6006C6F")]
    [Address(RVA = "0x2184720", Offset = "0x2183120", VA = "0x182184720")]
    public AnimatorStateTimeline(GameObject target, ESyncTime syncTime, AnimationEvent[] events)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C6F token=0x6006C6F RVA=0x2184720");
    }

    [Token(Token = "0x6006C70")]
    [Address(RVA = "0x2184800", Offset = "0x2183200", VA = "0x182184800")]
    public void OnStateExit(float normalizedTime, float stateDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C70 token=0x6006C70 RVA=0x2184800");
    }

    [Token(Token = "0x6006C71")]
    [Address(RVA = "0x2184890", Offset = "0x2183290", VA = "0x182184890")]
    public void OnStateUpdate(float normalizedTime, float stateDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C71 token=0x6006C71 RVA=0x2184890");
    }

    [Token(Token = "0x6006C72")]
    [Address(RVA = "0x21848A0", Offset = "0x21832A0", VA = "0x1821848A0")]
    private void CheckEventsTime(float normalizedTime, float stateDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C72 token=0x6006C72 RVA=0x21848A0");
    }

    [Token(Token = "0x6006C73")]
    [Address(RVA = "0x2184B60", Offset = "0x2183560", VA = "0x182184B60")]
    private float CalculateEventNormalizedTime(AnimationEvent @event, float normalizedTime, float stateDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C73 token=0x6006C73 RVA=0x2184B60");
    }
}
