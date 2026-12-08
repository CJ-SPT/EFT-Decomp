// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace AnimationEventSystem;

[Token(Token = "0x200148B")]
public interface IEventBehaviour : IStateBehaviour
{
    [Token(Token = "0x1700137D")]
    AnimationEventsContainer EventsContainer
    {
        [Token(Token = "0x6008435")]
        get;
        [Token(Token = "0x6008436")]
        set;
    }

    [Token(Token = "0x1700137E")]
    int FullNameHash
    {
        [Token(Token = "0x6008437")]
        get;
    }
}
