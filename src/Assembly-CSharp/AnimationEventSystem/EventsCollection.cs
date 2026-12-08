// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationEventSystem;

[Serializable]
[Token(Token = "0x200148D")]
public class EventsCollection
{
    [Token(Token = "0x4007CFA")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private List<AnimationEvent> _animationEvents;

    [Token(Token = "0x17001382")]
    public List<AnimationEvent> AnimationEvents
    {
        [Token(Token = "0x6008442")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06008442 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animationEvents;
        }
    }

    [Token(Token = "0x6008441")]
    [Address(RVA = "0x236A920", Offset = "0x2369320", VA = "0x18236A920")]
    public EventsCollection(IEnumerable<AnimationEvent> animationEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008441 token=0x6008441 RVA=0x236A920");
    }

    [Token(Token = "0x6008443")]
    [Address(RVA = "0x236A9F0", Offset = "0x23693F0", VA = "0x18236A9F0")]
    private static void FixEvents(EventsCollection eventsCollection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008443 token=0x6008443 RVA=0x236A9F0");
    }
}
