// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D8")]
public sealed class BackendCompletableItemConditionData : BackendDialogNodeConditionData
{
    [Token(Token = "0x40109E5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private MongoID CompletableItemId__BackingField;

    [Token(Token = "0x40109E6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsCompleted__BackingField;

    [Token(Token = "0x1700332E")]
    [JsonProperty("completableItemId")]
    public MongoID CompletableItemId
    {
        [Token(Token = "0x6013A9C")]
        [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A9C token=0x6013A9C RVA=0x90B890"); }
        [Token(Token = "0x6013A9D")]
        [Address(RVA = "0x11942C0", Offset = "0x1192CC0", VA = "0x1811942C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A9D token=0x6013A9D RVA=0x11942C0"); }
    }

    [Token(Token = "0x1700332F")]
    [JsonProperty("isCompleted")]
    public bool IsCompleted
    {
        [Token(Token = "0x6013A9E")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A9E nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCompleted__BackingField;
        }
        [Token(Token = "0x6013A9F")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A9F nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCompleted__BackingField = value;
        }
    }

    [Token(Token = "0x17003330")]
    public override EConditionType Type
    {
        [Token(Token = "0x6013AA0")]
        [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA0 token=0x6013AA0 RVA=0xDBA9E0"); }
    }

    [Token(Token = "0x6013AA1")]
    [Address(RVA = "0x12840E0", Offset = "0x1282AE0", VA = "0x1812840E0", Slot = "5")]
    public override DialogCondition ToDialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA1 token=0x6013AA1 RVA=0x12840E0");
    }

    [Token(Token = "0x6013AA2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendCompletableItemConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA2 token=0x6013AA2 RVA=0x6C2000");
    }
}
