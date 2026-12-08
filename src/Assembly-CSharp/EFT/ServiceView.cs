// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20021FF")]
public abstract class ServiceView : UIElement
{
    [Token(Token = "0x600DAF5")]
    public abstract bool CheckAvailable(Trader trader);

    [Token(Token = "0x600DAF6")]
    public abstract void Show(
        Trader trader,
        Profile profile,
        InventoryController controller,
        OfflineHealthController healthController,
        QuestBook quests,
        AchievementsBook achievements,
        ItemUiContext context,
        IEftSession session
    );

    [Token(Token = "0x600DAF7")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAF7 token=0x600DAF7 RVA=0xBD95E0");
    }

    [Token(Token = "0x600DAF8")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected ServiceView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAF8 token=0x600DAF8 RVA=0xBD6320");
    }
}
