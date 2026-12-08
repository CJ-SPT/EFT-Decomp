// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200344B")]
public interface ITraderAnimationController
{
    [Token(Token = "0x170033F1")]
    NPCObject Animator
    {
        [Token(Token = "0x6013D46")]
        get;
    }

    [Token(Token = "0x170033F2")]
    ClientDialogController ClientDialogController
    {
        [Token(Token = "0x6013D47")]
        get;
    }

    [Token(Token = "0x6013D45")]
    Task ExecuteDialogOption(CombinedAnimationData animationData);

    [Token(Token = "0x6013D48")]
    void SkipAnimation();
}
