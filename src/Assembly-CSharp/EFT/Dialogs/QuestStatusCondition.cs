// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200342D")]
public sealed class QuestStatusCondition : DialogCondition
{
    [Token(Token = "0x4010AF2")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string QuestId__BackingField;

    [Token(Token = "0x4010AF3")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private IReadOnlyList<EQuestStatus> Statuses__BackingField;

    [Token(Token = "0x170033D4")]
    [JsonProperty("QuestId")]
    public string QuestId
    {
        [Token(Token = "0x6013CA1")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CA1 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestId__BackingField;
        }
        [Token(Token = "0x6013CA2")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA2 token=0x6013CA2 RVA=0x700780"); }
    }

    [Token(Token = "0x170033D5")]
    [JsonProperty("Status")]
    public IReadOnlyList<EQuestStatus> Statuses
    {
        [Token(Token = "0x6013CA3")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CA3 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Statuses__BackingField;
        }
        [Token(Token = "0x6013CA4")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA4 token=0x6013CA4 RVA=0x759C30"); }
    }

    [Token(Token = "0x170033D6")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013CA5")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA5 token=0x6013CA5 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6013C9F")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public QuestStatusCondition(string questId, IReadOnlyList<EQuestStatus> statuses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C9F token=0x6013C9F RVA=0x6FF8D0");
    }

    [Token(Token = "0x6013CA0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QuestStatusCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA0 token=0x6013CA0 RVA=0x6C2000");
    }

    [Token(Token = "0x6013CA6")]
    [Address(RVA = "0x129C910", Offset = "0x129B310", VA = "0x18129C910", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA6 token=0x6013CA6 RVA=0x129C910");
    }

    [Token(Token = "0x6013CA7")]
    [Address(RVA = "0x129CA90", Offset = "0x129B490", VA = "0x18129CA90", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA7 token=0x6013CA7 RVA=0x129CA90");
    }

    [Token(Token = "0x6013CA8")]
    [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
    [CompilerGenerated]
    private bool _003CTest_003Eb__12_0(QuestStatusData q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA8 token=0x6013CA8 RVA=0x966AF0");
    }
}
