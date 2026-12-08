// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200427F")]
public class AutoStartConnectorsManagerLocalGame : AutoStartConnectorsManager
{
    [Token(Token = "0x40157BE")]
    [FieldOffset(Offset = "0x40")]
    private QuestControllerClientLocalGame _questController;

    [Token(Token = "0x601940F")]
    [Address(RVA = "0x1A0B660", Offset = "0x1A0A060", VA = "0x181A0B660")]
    public AutoStartConnectorsManagerLocalGame(
        QuestBook quests,
        Profile profile,
        InventoryController inventoryController,
        QuestControllerClientLocalGame questController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601940F token=0x601940F RVA=0x1A0B660");
    }

    [Token(Token = "0x6019410")]
    [Address(RVA = "0x1A0B6D0", Offset = "0x1A0A0D0", VA = "0x181A0B6D0", Slot = "4")]
    protected override IEnumerable<IQuestAutoStarter> CreateStartersInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019410 token=0x6019410 RVA=0x1A0B6D0");
    }
}
