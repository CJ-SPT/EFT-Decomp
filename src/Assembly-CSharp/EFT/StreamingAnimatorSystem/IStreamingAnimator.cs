// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT.StreamingAnimatorSystem;

[Token(Token = "0x2002804")]
public interface IStreamingAnimator
{
    [Token(Token = "0x17002483")]
    IEventBehaviour[] EventBehaviours
    {
        [Token(Token = "0x600FA01")]
        get;
    }

    [Token(Token = "0x600FA02")]
    void SetDonorAnimator(IAnimator weaponAnimator);

    [Token(Token = "0x600FA03")]
    void ClearData();
}
