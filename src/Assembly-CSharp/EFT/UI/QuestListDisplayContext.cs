// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B89")]
public sealed class QuestListDisplayContext
{
    [Token(Token = "0x4013355")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private QuestController QuestController__BackingField;

    [Token(Token = "0x4013356")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Trader Trader__BackingField;

    [Token(Token = "0x4013357")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private IReadOnlyList<EQuestStatus> ExcludeFilter__BackingField;

    [Token(Token = "0x4013358")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<QuestListItemView> OnQuestSelected__BackingField;

    [Token(Token = "0x4013359")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<Quest> OnQuestRemovedFromList__BackingField;

    [Token(Token = "0x401335A")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action OnRequestAutoSelect__BackingField;

    [Token(Token = "0x401335B")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<int, int> OnCounterChanged__BackingField;

    [Token(Token = "0x170039DB")]
    public QuestController QuestController
    {
        [Token(Token = "0x6016A72")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A72 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestController__BackingField;
        }
        [Token(Token = "0x6016A73")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A73 token=0x6016A73 RVA=0x700780"); }
    }

    [Token(Token = "0x170039DC")]
    public Trader Trader
    {
        [Token(Token = "0x6016A74")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A74 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Trader__BackingField;
        }
        [Token(Token = "0x6016A75")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A75 token=0x6016A75 RVA=0x759C30"); }
    }

    [Token(Token = "0x170039DD")]
    public IReadOnlyList<EQuestStatus> ExcludeFilter
    {
        [Token(Token = "0x6016A76")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A76 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExcludeFilter__BackingField;
        }
        [Token(Token = "0x6016A77")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A77 token=0x6016A77 RVA=0x710A20"); }
    }

    [Token(Token = "0x170039DE")]
    public Action<QuestListItemView> OnQuestSelected
    {
        [Token(Token = "0x6016A78")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A78 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnQuestSelected__BackingField;
        }
        [Token(Token = "0x6016A79")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A79 token=0x6016A79 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170039DF")]
    public Action<Quest> OnQuestRemovedFromList
    {
        [Token(Token = "0x6016A7A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A7A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnQuestRemovedFromList__BackingField;
        }
        [Token(Token = "0x6016A7B")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A7B token=0x6016A7B RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x170039E0")]
    public Action OnRequestAutoSelect
    {
        [Token(Token = "0x6016A7C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A7C nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnRequestAutoSelect__BackingField;
        }
        [Token(Token = "0x6016A7D")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A7D token=0x6016A7D RVA=0x72C160"); }
    }

    [Token(Token = "0x170039E1")]
    public Action<int, int> OnCounterChanged
    {
        [Token(Token = "0x6016A7E")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A7E nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnCounterChanged__BackingField;
        }
        [Token(Token = "0x6016A7F")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A7F token=0x6016A7F RVA=0x7397B0"); }
    }

    [Token(Token = "0x6016A80")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QuestListDisplayContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A80 token=0x6016A80 RVA=0x6C2000");
    }
}
