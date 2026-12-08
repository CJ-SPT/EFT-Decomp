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

[Token(Token = "0x2003428")]
public abstract class BaseDialogConditionGroup : DialogCondition
{
    [Token(Token = "0x4010AE8")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private IReadOnlyList<DialogCondition> Conditions__BackingField;

    [Token(Token = "0x170033C5")]
    protected abstract ELogicalCompareMethod LogicalCompareMethod
    {
        [Token(Token = "0x6013C76")]
        get;
    }

    [Token(Token = "0x170033C6")]
    [JsonProperty("Conditions")]
    public IReadOnlyList<DialogCondition> Conditions
    {
        [Token(Token = "0x6013C77")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C77 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
        [Token(Token = "0x6013C78")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C78 token=0x6013C78 RVA=0x700780"); }
    }

    [Token(Token = "0x6013C74")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseDialogConditionGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C74 token=0x6013C74 RVA=0x6C2000");
    }

    [Token(Token = "0x6013C75")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected BaseDialogConditionGroup(IReadOnlyList<DialogCondition> conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C75 token=0x6013C75 RVA=0x700780");
    }

    [Token(Token = "0x6013C79")]
    [Address(RVA = "0x129B860", Offset = "0x129A260", VA = "0x18129B860", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C79 token=0x6013C79 RVA=0x129B860");
    }

    [Token(Token = "0x6013C7A")]
    [Address(RVA = "0x129B950", Offset = "0x129A350", VA = "0x18129B950", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C7A token=0x6013C7A RVA=0x129B950");
    }
}
