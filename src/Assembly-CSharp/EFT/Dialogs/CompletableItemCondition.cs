// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003421")]
public sealed class CompletableItemCondition : DialogCondition
{
    [Token(Token = "0x4010AD7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID CompletableItemId__BackingField;

    [Token(Token = "0x4010AD8")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsCompleted__BackingField;

    [Token(Token = "0x170033B9")]
    [JsonProperty("completableItemId")]
    public MongoID CompletableItemId
    {
        [Token(Token = "0x6013C55")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C55 token=0x6013C55 RVA=0x7FA000"); }
        [Token(Token = "0x6013C56")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C56 token=0x6013C56 RVA=0x7FA020"); }
    }

    [Token(Token = "0x170033BA")]
    [JsonProperty("isCompleted")]
    public bool IsCompleted
    {
        [Token(Token = "0x6013C57")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C57 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCompleted__BackingField;
        }
        [Token(Token = "0x6013C58")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C58 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCompleted__BackingField = value;
        }
    }

    [Token(Token = "0x170033BB")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C59")]
        [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C59 token=0x6013C59 RVA=0xDBAAC0"); }
    }

    [Token(Token = "0x6013C53")]
    [Address(RVA = "0x129ACA0", Offset = "0x12996A0", VA = "0x18129ACA0")]
    public CompletableItemCondition(MongoID completableItemId, bool isCompleted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C53 token=0x6013C53 RVA=0x129ACA0");
    }

    [Token(Token = "0x6013C54")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CompletableItemCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C54 token=0x6013C54 RVA=0x6C2000");
    }

    [Token(Token = "0x6013C5A")]
    [Address(RVA = "0x129AD10", Offset = "0x1299710", VA = "0x18129AD10", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C5A token=0x6013C5A RVA=0x129AD10");
    }

    [Token(Token = "0x6013C5B")]
    [Address(RVA = "0x129AE60", Offset = "0x1299860", VA = "0x18129AE60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C5B token=0x6013C5B RVA=0x129AE60");
    }
}
