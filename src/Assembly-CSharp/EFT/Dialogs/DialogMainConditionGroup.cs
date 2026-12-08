// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003426")]
public class DialogMainConditionGroup : BaseDialogConditionGroup
{
    [Token(Token = "0x4010AE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private RandomLineCondition Random__BackingField;

    [Token(Token = "0x170033C0")]
    [JsonProperty("Random", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public RandomLineCondition Random
    {
        [Token(Token = "0x6013C6B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C6B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Random__BackingField;
        }
        [Token(Token = "0x6013C6C")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C6C token=0x6013C6C RVA=0x759C30"); }
    }

    [Token(Token = "0x170033C1")]
    protected override ELogicalCompareMethod LogicalCompareMethod
    {
        [Token(Token = "0x6013C6D")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C6D token=0x6013C6D RVA=0xB5B000"); }
    }

    [Token(Token = "0x170033C2")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C6E")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C6E token=0x6013C6E RVA=0xB5BC10"); }
    }

    [Token(Token = "0x6013C69")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DialogMainConditionGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C69 token=0x6013C69 RVA=0x6C2000");
    }

    [Token(Token = "0x6013C6A")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public DialogMainConditionGroup(IReadOnlyList<DialogConditionSubGroup> conditions, [Optional] RandomLineCondition random)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C6A token=0x6013C6A RVA=0x6FF8D0");
    }

    [Token(Token = "0x6013C6F")]
    [Address(RVA = "0x129B5F0", Offset = "0x1299FF0", VA = "0x18129B5F0", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C6F token=0x6013C6F RVA=0x129B5F0");
    }
}
