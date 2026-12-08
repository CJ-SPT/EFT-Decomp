// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015E7")]
public class CutsceneProcess
{
    [Token(Token = "0x40083A4")]
    [FieldOffset(Offset = "0x10")]
    public MapTimelineData currentTimelineData;

    [Token(Token = "0x40083A5")]
    [FieldOffset(Offset = "0x68")]
    public string currentCutsceneId;

    [Token(Token = "0x40083A6")]
    [FieldOffset(Offset = "0x70")]
    public int processId;

    [Token(Token = "0x40083A7")]
    [FieldOffset(Offset = "0x78")]
    public List<int> playersInCurrentView;

    [Token(Token = "0x40083A8")]
    [FieldOffset(Offset = "0x80")]
    public int playersCutsceneViewed;

    [Token(Token = "0x40083A9")]
    [FieldOffset(Offset = "0x88")]
    public HashSet<int> playersViewedIds;

    [Token(Token = "0x40083AA")]
    [FieldOffset(Offset = "0x90")]
    public float afterStartTimeElapsed;

    [Token(Token = "0x40083AB")]
    [FieldOffset(Offset = "0x94")]
    public float syncEventTimer;

    [Token(Token = "0x40083AC")]
    [FieldOffset(Offset = "0x98")]
    public bool fixedTimeOn;

    [Token(Token = "0x6008D41")]
    [Address(RVA = "0x2469F70", Offset = "0x2468970", VA = "0x182469F70")]
    public CutsceneProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D41 token=0x6008D41 RVA=0x2469F70");
    }
}
