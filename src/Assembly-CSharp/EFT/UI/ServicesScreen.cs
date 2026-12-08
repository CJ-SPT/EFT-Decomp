// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003BDB")]
public class ServicesScreen : UIElement
{
    [Serializable]
    [Token(Token = "0x2003BDC")]
    public sealed class ServicesDictionary : SerializableEnumDictionary<Profile.ETraderType, ServiceView>
    {
        [Token(Token = "0x6016C83")]
        [Address(RVA = "0x16D2B60", Offset = "0x16D1560", VA = "0x1816D2B60")]
        public ServicesDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C83 token=0x6016C83 RVA=0x16D2B60");
        }
    }

    [Token(Token = "0x4013558")]
    [FieldOffset(Offset = "0x70")]
    public ServicesDictionary Services;

    [Token(Token = "0x4013559")]
    [FieldOffset(Offset = "0x78")]
    private ServiceView _currentServiceView;

    [Token(Token = "0x6016C7F")]
    [Address(RVA = "0x16D2540", Offset = "0x16D0F40", VA = "0x1816D2540")]
    public void Show(
        Trader trader,
        Profile profile,
        InventoryController inventoryController,
        IHealthController healthController,
        QuestBook quests,
        AchievementsBook achievements,
        ItemUiContext context,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C7F token=0x6016C7F RVA=0x16D2540");
    }

    [Token(Token = "0x6016C80")]
    [Address(RVA = "0x16D2880", Offset = "0x16D1280", VA = "0x1816D2880")]
    public bool CheckAvailableServices(Trader trader, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C80 token=0x6016C80 RVA=0x16D2880");
    }

    [Token(Token = "0x6016C81")]
    [Address(RVA = "0x14BE660", Offset = "0x14BD060", VA = "0x1814BE660", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C81 token=0x6016C81 RVA=0x14BE660");
    }

    [Token(Token = "0x6016C82")]
    [Address(RVA = "0x16D2A80", Offset = "0x16D1480", VA = "0x1816D2A80")]
    public ServicesScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C82 token=0x6016C82 RVA=0x16D2A80");
    }
}
