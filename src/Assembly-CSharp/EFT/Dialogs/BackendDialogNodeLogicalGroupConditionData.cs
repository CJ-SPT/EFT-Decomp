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

[Token(Token = "0x20033D1")]
public sealed class BackendDialogNodeLogicalGroupConditionData
{
    [Token(Token = "0x40109D5")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x40109D6")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ELogicalCompareMethod CompareMethod__BackingField;

    [Token(Token = "0x40109D7")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IReadOnlyList<BackendDialogNodeConditionData> Conditions__BackingField;

    [Token(Token = "0x17003318")]
    [JsonProperty("id")]
    public MongoID Id
    {
        [Token(Token = "0x6013A6A")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A6A token=0x6013A6A RVA=0x7FA000"); }
        [Token(Token = "0x6013A6B")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A6B token=0x6013A6B RVA=0x7FA020"); }
    }

    [Token(Token = "0x17003319")]
    [JsonProperty("operator")]
    public ELogicalCompareMethod CompareMethod
    {
        [Token(Token = "0x6013A6C")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A6C nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompareMethod__BackingField;
        }
        [Token(Token = "0x6013A6D")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A6D nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CompareMethod__BackingField = value;
        }
    }

    [Token(Token = "0x1700331A")]
    [JsonProperty("conditions")]
    public IReadOnlyList<BackendDialogNodeConditionData> Conditions
    {
        [Token(Token = "0x6013A6E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A6E nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
        [Token(Token = "0x6013A6F")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A6F token=0x6013A6F RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6013A69")]
    [Address(RVA = "0x1283AA0", Offset = "0x12824A0", VA = "0x181283AA0")]
    [JsonConstructor]
    public BackendDialogNodeLogicalGroupConditionData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("operator")] ELogicalCompareMethod compareMethod,
        [JsonProperty("conditions")] IReadOnlyList<BackendDialogNodeConditionData> conditions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A69 token=0x6013A69 RVA=0x1283AA0");
    }
}
