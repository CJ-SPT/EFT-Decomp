// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.NPC;

[Token(Token = "0x20022FE")]
public class NPCEventWithActionManager
{
    [Token(Token = "0x400C89C")]
    [FieldOffset(Offset = "0x0")]
    private static NPCEventWithActionManager _instance;

    [Token(Token = "0x400C89D")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<int, Action<string>> actionsOnEndFeedback;

    [Token(Token = "0x17001FE7")]
    public static NPCEventWithActionManager Instance
    {
        [Token(Token = "0x600DFEE")]
        [Address(RVA = "0xC64810", Offset = "0xC63210", VA = "0x180C64810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFEE token=0x600DFEE RVA=0xC64810"); }
    }

    [Token(Token = "0x600DFEF")]
    [Address(RVA = "0xC64990", Offset = "0xC63390", VA = "0x180C64990")]
    public Action<string> GetActionOnEndFeedback(int eventID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFEF token=0x600DFEF RVA=0xC64990");
    }

    [Token(Token = "0x600DFF0")]
    public T CreateEventWithActionOnEndFeedback<T>(Action<string> actionOnEndFeedback)
        where T : BaseEvent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF0 token=0x600DFF0 RVA=unavailable");
    }

    [Token(Token = "0x600DFF1")]
    [Address(RVA = "0xC64A10", Offset = "0xC63410", VA = "0x180C64A10")]
    public NPCEventWithActionManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFF1 token=0x600DFF1 RVA=0xC64A10");
    }
}
