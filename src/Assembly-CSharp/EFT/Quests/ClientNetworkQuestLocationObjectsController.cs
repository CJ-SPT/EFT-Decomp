// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20042AE")]
public sealed class ClientNetworkQuestLocationObjectsController : QuestLocationObjectsController
{
    [Token(Token = "0x401584C")]
    [FieldOffset(Offset = "0x38")]
    private readonly bool _hideQuestLocationObjects;

    [Token(Token = "0x401584D")]
    [FieldOffset(Offset = "0x39")]
    private bool _suppressBreakEffects;

    [Token(Token = "0x401584E")]
    [FieldOffset(Offset = "0x40")]
    private Action _unsubscribe;

    [Token(Token = "0x401584F")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<int, QuestLocationObject> _locationObjects;

    [Token(Token = "0x60194C6")]
    [Address(RVA = "0x1A19C90", Offset = "0x1A18690", VA = "0x181A19C90")]
    public ClientNetworkQuestLocationObjectsController(
        IPlayer player,
        QuestController questController,
        IReadOnlyList<QuestLocationObject> questObjects,
        bool hideQuestLocationObjects
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C6 token=0x60194C6 RVA=0x1A19C90");
    }

    [Token(Token = "0x60194C7")]
    [Address(RVA = "0x1A19D90", Offset = "0x1A18790", VA = "0x181A19D90", Slot = "5")]
    public override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C7 token=0x60194C7 RVA=0x1A19D90");
    }

    [Token(Token = "0x60194C8")]
    [Address(RVA = "0x1A1A3B0", Offset = "0x1A18DB0", VA = "0x181A1A3B0")]
    private void OnQuestObjectStateEvent(QuestLocationObjectStateEvent evt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C8 token=0x60194C8 RVA=0x1A1A3B0");
    }

    [Token(Token = "0x60194C9")]
    [Address(RVA = "0x1A1A470", Offset = "0x1A18E70", VA = "0x181A1A470")]
    private void RefreshAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C9 token=0x60194C9 RVA=0x1A1A470");
    }

    [Token(Token = "0x60194CA")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
    public override bool TryCompleteQuestObjectCondition(QuestLocationObject questLocationObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194CA token=0x60194CA RVA=0x6C3680");
    }

    [Token(Token = "0x60194CB")]
    [Address(RVA = "0x1A1A6A0", Offset = "0x1A190A0", VA = "0x181A1A6A0", Slot = "6")]
    protected override void ApplyVisibility(QuestLocationObject questLocationObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194CB token=0x60194CB RVA=0x1A1A6A0");
    }

    [Token(Token = "0x60194CC")]
    [Address(RVA = "0x1A1A840", Offset = "0x1A19240", VA = "0x181A1A840", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194CC token=0x60194CC RVA=0x1A1A840");
    }
}
