// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace AnimationEventSystem;

[Token(Token = "0x2001489")]
public class AnimationEventsSequenceData
{
    [Token(Token = "0x200148A")]
    public readonly struct DebugQueueData
    {
        [Token(Token = "0x4007CF1")]
        [FieldOffset(Offset = "0x0")]
        public readonly string EventName;

        [Token(Token = "0x4007CF2")]
        [FieldOffset(Offset = "0x8")]
        public readonly int StateNameShortHash;

        [Token(Token = "0x4007CF3")]
        [FieldOffset(Offset = "0xC")]
        public readonly bool ConditionPassed;

        [Token(Token = "0x6008434")]
        [Address(RVA = "0x236A340", Offset = "0x2368D40", VA = "0x18236A340")]
        public DebugQueueData(string eventName, int stateHash, bool condsPassed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008434 token=0x6008434 RVA=0x236A340");
        }
    }

    [Token(Token = "0x4007CEF")]
    private const int MAX_QUEUE_SIZE = 15;

    [Token(Token = "0x4007CF0")]
    [FieldOffset(Offset = "0x10")]
    public readonly Queue<DebugQueueData> AnimationEventsDebugQueue;

    [Token(Token = "0x6008432")]
    [Address(RVA = "0x236A030", Offset = "0x2368A30", VA = "0x18236A030")]
    public void AddAnimationEventToDebugQueue(string eventName, int stateShortNameHash, bool conditionPassed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008432 token=0x6008432 RVA=0x236A030");
    }

    [Token(Token = "0x6008433")]
    [Address(RVA = "0x236A210", Offset = "0x2368C10", VA = "0x18236A210")]
    public AnimationEventsSequenceData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008433 token=0x6008433 RVA=0x236A210");
    }
}
