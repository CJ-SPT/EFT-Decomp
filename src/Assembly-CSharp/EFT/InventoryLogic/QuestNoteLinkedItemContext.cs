// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030ED")]
public sealed class QuestNoteLinkedItemContext : ItemContext
{
    [Token(Token = "0x400FF9C")]
    private const string OFFER_REWARD_TOOLTIP = "UI/MainQuest/LinkedOfferTooltip{0}{1}";

    [Token(Token = "0x400FF9D")]
    private const string CRAFT_REWARD_TOOLTIP = "UI/MainQuest/LinkedCraftTooltip{0}{1}";

    [Token(Token = "0x400FF9E")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private LocalizedError Error__BackingField;

    [Token(Token = "0x400FF9F")]
    [FieldOffset(Offset = "0x70")]
    public readonly QuestNoteLinkItemBase LinkedItem;

    [Token(Token = "0x17002FF8")]
    public override LocalizedError Error
    {
        [Token(Token = "0x6012A99")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012A99 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Error__BackingField;
        }
        [Token(Token = "0x6012A9A")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840", Slot = "7")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A9A token=0x6012A9A RVA=0x722840"); }
    }

    [Token(Token = "0x17002FF9")]
    public string Tooltip
    {
        [Token(Token = "0x6012A9B")]
        [Address(RVA = "0x117B5E0", Offset = "0x1179FE0", VA = "0x18117B5E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A9B token=0x6012A9B RVA=0x117B5E0"); }
    }

    [Token(Token = "0x6012A9C")]
    [Address(RVA = "0x117B840", Offset = "0x117A240", VA = "0x18117B840")]
    public QuestNoteLinkedItemContext(QuestNoteLinkItemBase linkedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A9C token=0x6012A9C RVA=0x117B840");
    }

    [Token(Token = "0x6012A9D")]
    [Address(RVA = "0x117B930", Offset = "0x117A330", VA = "0x18117B930")]
    private QuestNoteLinkedItemContext(Item item, QuestNoteLinkedItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A9D token=0x6012A9D RVA=0x117B930");
    }

    [Token(Token = "0x6012A9E")]
    [Address(RVA = "0x117BA20", Offset = "0x117A420", VA = "0x18117BA20", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A9E token=0x6012A9E RVA=0x117BA20");
    }
}
