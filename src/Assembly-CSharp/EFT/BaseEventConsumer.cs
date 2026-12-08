// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BB8")]
public abstract class BaseEventConsumer : IPlayerEventsConsumer
{
    [Token(Token = "0x400A1A0")]
    [FieldOffset(Offset = "0x10")]
    protected Dictionary<int, Action<IAnimatorEventParameter>> _bindedFunctions;

    [Token(Token = "0x17001B48")]
    public Dictionary<int, Action<IAnimatorEventParameter>> BindedFunctions
    {
        [Token(Token = "0x600B601")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600B601 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bindedFunctions;
        }
    }

    [Token(Token = "0x600B602")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseEventConsumer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B602 token=0x600B602 RVA=0x6C2000");
    }
}
