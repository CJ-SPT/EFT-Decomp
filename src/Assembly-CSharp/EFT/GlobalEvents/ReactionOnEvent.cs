// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Cutscene;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Serializable]
[Token(Token = "0x20032D1")]
public class ReactionOnEvent
{
    [Token(Token = "0x401060E")]
    [FieldOffset(Offset = "0x10")]
    public List<string> animationBoolNames;

    [Token(Token = "0x401060F")]
    [FieldOffset(Offset = "0x18")]
    public List<string> animationTriggerNames;

    [Token(Token = "0x4010610")]
    [FieldOffset(Offset = "0x20")]
    public NPCGlobalEventsReacting.AnimationInt animationInt;

    [Token(Token = "0x4010611")]
    [FieldOffset(Offset = "0x28")]
    public AnimationTrack lipSyncData;

    [Token(Token = "0x4010612")]
    [FieldOffset(Offset = "0x30")]
    public bool clearReactionQueue;

    [Token(Token = "0x601343B")]
    [Address(RVA = "0x1226810", Offset = "0x1225210", VA = "0x181226810")]
    public ReactionOnEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601343B token=0x601343B RVA=0x1226810");
    }
}
