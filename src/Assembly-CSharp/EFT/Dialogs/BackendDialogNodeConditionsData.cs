// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033DC")]
public sealed class BackendDialogNodeConditionsData
{
    [Token(Token = "0x40109F3")]
    [FieldOffset(Offset = "0x10")]
    public readonly ELogicalCompareMethod Operator;

    [Token(Token = "0x40109F4")]
    [FieldOffset(Offset = "0x18")]
    public readonly IReadOnlyList<BackendDialogNodeConditionData> List;

    [Token(Token = "0x6013AAF")]
    [Address(RVA = "0x1284280", Offset = "0x1282C80", VA = "0x181284280")]
    public BackendDialogNodeConditionsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AAF token=0x6013AAF RVA=0x1284280");
    }

    [Token(Token = "0x6013AB0")]
    [Address(RVA = "0x7604D0", Offset = "0x75EED0", VA = "0x1807604D0")]
    [JsonConstructor]
    private BackendDialogNodeConditionsData(
        [JsonProperty("operator")] ELogicalCompareMethod comparator,
        [JsonProperty("conditions")] IReadOnlyList<BackendDialogNodeConditionData> list
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB0 token=0x6013AB0 RVA=0x7604D0");
    }
}
