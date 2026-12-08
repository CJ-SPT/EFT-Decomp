// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CCF")]
public sealed class PlayerQuestsWindow : Window<DialogWindowContext>
{
    [Token(Token = "0x2003CD0")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4013A4A")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Quest, bool> _003C0_003E__IsRegularQuest;

        [Token(Token = "0x4013A4B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Quest, bool> _003C1_003E__IsDailyQuest;
    }

    [Token(Token = "0x4013A46")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _defaultQuestsToggleSpawner;

    [Token(Token = "0x4013A47")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _dailyQuestsToggleSpawner;

    [Token(Token = "0x4013A48")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TasksPanel _tasksPanel;

    [Token(Token = "0x4013A49")]
    [FieldOffset(Offset = "0xD8")]
    private Func<Quest, bool> _questsAdditionalFilter;

    [Token(Token = "0x60171ED")]
    [Address(RVA = "0x176DDF0", Offset = "0x176C7F0", VA = "0x18176DDF0", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171ED token=0x60171ED RVA=0x176DDF0");
    }

    [Token(Token = "0x60171EE")]
    [Address(RVA = "0x176DF70", Offset = "0x176C970", VA = "0x18176DF70")]
    public DialogWindowContext Show(InventoryController inventoryController, IEftSession session, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171EE token=0x60171EE RVA=0x176DF70");
    }

    [Token(Token = "0x60171EF")]
    [Address(RVA = "0x176E180", Offset = "0x176CB80", VA = "0x18176E180", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171EF token=0x60171EF RVA=0x176E180");
    }

    [Token(Token = "0x60171F0")]
    [Address(RVA = "0x176E1F0", Offset = "0x176CBF0", VA = "0x18176E1F0")]
    public PlayerQuestsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F0 token=0x60171F0 RVA=0x176E1F0");
    }

    [Token(Token = "0x60171F1")]
    [Address(RVA = "0x176E230", Offset = "0x176CC30", VA = "0x18176E230")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F1 token=0x60171F1 RVA=0x176E230");
    }

    [Token(Token = "0x60171F2")]
    [Address(RVA = "0x176E470", Offset = "0x176CE70", VA = "0x18176E470")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F2 token=0x60171F2 RVA=0x176E470");
    }
}
