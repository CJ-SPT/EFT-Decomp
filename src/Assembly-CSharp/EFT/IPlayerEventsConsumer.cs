// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BB9")]
public interface IPlayerEventsConsumer
{
    [Token(Token = "0x17001B49")]
    Dictionary<int, Action<IAnimatorEventParameter>> BindedFunctions
    {
        [Token(Token = "0x600B603")]
        get;
    }
}
