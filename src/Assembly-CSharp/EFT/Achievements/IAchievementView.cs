// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Achievements;

[Token(Token = "0x20042C4")]
public interface IAchievementView : IUIView, IDisposable
{
    [Token(Token = "0x17003F45")]
    Achievement Achievement
    {
        [Token(Token = "0x6019544")]
        get;
    }

    [Token(Token = "0x6019545")]
    void Show(
        Achievement model,
        AchievementsController achievementsController,
        NotesTaskDescriptionShort description,
        IClientSession session
    );
}
