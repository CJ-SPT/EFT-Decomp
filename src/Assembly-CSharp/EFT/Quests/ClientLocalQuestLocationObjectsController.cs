// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20042AD")]
public sealed class ClientLocalQuestLocationObjectsController : QuestLocationObjectsController
{
    [Token(Token = "0x401584A")]
    [FieldOffset(Offset = "0x38")]
    private readonly bool _showQuestLocationObjects;

    [Token(Token = "0x401584B")]
    [FieldOffset(Offset = "0x39")]
    private bool _suppressBreakEffects;

    [Token(Token = "0x60194C2")]
    [Address(RVA = "0x1A19510", Offset = "0x1A17F10", VA = "0x181A19510")]
    public ClientLocalQuestLocationObjectsController(
        IPlayer player,
        QuestController questController,
        IReadOnlyList<QuestLocationObject> questObjects,
        bool showQuestLocationObjects
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C2 token=0x60194C2 RVA=0x1A19510");
    }

    [Token(Token = "0x60194C3")]
    [Address(RVA = "0x1A19540", Offset = "0x1A17F40", VA = "0x181A19540", Slot = "5")]
    public override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C3 token=0x60194C3 RVA=0x1A19540");
    }

    [Token(Token = "0x60194C4")]
    [Address(RVA = "0x1A198C0", Offset = "0x1A182C0", VA = "0x181A198C0")]
    private void RefreshAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C4 token=0x60194C4 RVA=0x1A198C0");
    }

    [Token(Token = "0x60194C5")]
    [Address(RVA = "0x1A19AF0", Offset = "0x1A184F0", VA = "0x181A19AF0", Slot = "6")]
    protected override void ApplyVisibility(QuestLocationObject questLocationObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C5 token=0x60194C5 RVA=0x1A19AF0");
    }
}
