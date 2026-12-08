// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B6E")]
public abstract class BaseQuestListDisplayView : UIElement
{
    [Token(Token = "0x40132C9")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private QuestListDisplayContext _context__BackingField;

    [Token(Token = "0x170039CD")]
    protected QuestListDisplayContext _context
    {
        [Token(Token = "0x60169B6")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060169B6 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._context__BackingField;
        }
        [Token(Token = "0x60169B7")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B7 token=0x60169B7 RVA=0x7228A0"); }
    }

    [Token(Token = "0x60169B8")]
    [Address(RVA = "0x1695010", Offset = "0x1693A10", VA = "0x181695010", Slot = "19")]
    public virtual void Show(QuestListDisplayContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B8 token=0x60169B8 RVA=0x1695010");
    }

    [Token(Token = "0x60169B9")]
    public abstract void ApplyFilters(IReadOnlyList<EQuestStatus> excludeFilter, bool showCompleted);

    [Token(Token = "0x60169BA")]
    public abstract IEnumerable<QuestListItemView> GetSelectableQuestViews();

    [Token(Token = "0x60169BB")]
    [Address(RVA = "0x1695090", Offset = "0x1693A90", VA = "0x181695090", Slot = "22")]
    public virtual void RefreshStatuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169BB token=0x60169BB RVA=0x1695090");
    }

    [Token(Token = "0x60169BC")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "23")]
    public virtual bool TryRevealQuestView(string questId, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169BC token=0x60169BC RVA=0x90B010");
    }

    [Token(Token = "0x60169BD")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "24")]
    public virtual bool TryRevealFirstQuestView(ETierAccessoryType category, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169BD token=0x60169BD RVA=0x90B010");
    }

    [Token(Token = "0x60169BE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected BaseQuestListDisplayView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169BE token=0x60169BE RVA=0xBD6320");
    }
}
