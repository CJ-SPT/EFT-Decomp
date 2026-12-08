// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003429")]
public sealed class HasFreeSpecialSlotCondition : DialogCondition
{
    [Token(Token = "0x4010AE9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool HasFreeSlot__BackingField;

    [Token(Token = "0x170033C7")]
    [JsonProperty("hasFreeSlot")]
    public bool HasFreeSlot
    {
        [Token(Token = "0x6013C7D")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C7D nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasFreeSlot__BackingField;
        }
        [Token(Token = "0x6013C7E")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C7E nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasFreeSlot__BackingField = value;
        }
    }

    [Token(Token = "0x170033C8")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C7F")]
        [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C7F token=0x6013C7F RVA=0xDBF4E0"); }
    }

    [Token(Token = "0x6013C7B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HasFreeSpecialSlotCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C7B token=0x6013C7B RVA=0x6C2000");
    }

    [Token(Token = "0x6013C7C")]
    [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
    public HasFreeSpecialSlotCondition(bool hasFreeSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C7C token=0x6013C7C RVA=0x805040");
    }

    [Token(Token = "0x6013C80")]
    [Address(RVA = "0x129BA90", Offset = "0x129A490", VA = "0x18129BA90", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C80 token=0x6013C80 RVA=0x129BA90");
    }
}
