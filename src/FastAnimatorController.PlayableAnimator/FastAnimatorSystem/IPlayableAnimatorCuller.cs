// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x2000006")]
public interface IPlayableAnimatorCuller
{
    [Token(Token = "0x17000005")]
    bool IsImportantParameterChanged
    {
        [Token(Token = "0x6000011")]
        get;
        [Token(Token = "0x6000012")]
        set;
    }

    [Token(Token = "0x6000013")]
    bool ProcessAnimator(bool isVisible);
}
