// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C14")]
public sealed class GroupProfileVariable : BaseProfileVariable
{
    [Token(Token = "0x400A41B")]
    [FieldOffset(Offset = "0x18")]
    public readonly MongoID Id;

    [Token(Token = "0x400A41C")]
    [FieldOffset(Offset = "0x30")]
    public readonly IReadOnlyList<MongoID> VariableIds;

    [Token(Token = "0x400A41D")]
    [FieldOffset(Offset = "0x38")]
    private readonly ProfileVariablesStorage _storage;

    [Token(Token = "0x400A41E")]
    [FieldOffset(Offset = "0x40")]
    private int _currentValue;

    [Token(Token = "0x600BADE")]
    [Address(RVA = "0x8E37F0", Offset = "0x8E21F0", VA = "0x1808E37F0")]
    [JsonConstructor]
    private GroupProfileVariable([JsonProperty("id")] MongoID id, [JsonProperty("variables")] IReadOnlyList<MongoID> variableIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BADE token=0x600BADE RVA=0x8E37F0");
    }

    [Token(Token = "0x600BADF")]
    [Address(RVA = "0x8E39B0", Offset = "0x8E23B0", VA = "0x1808E39B0")]
    public GroupProfileVariable(MongoID id, IReadOnlyList<MongoID> variableIds, ProfileVariablesStorage storage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BADF token=0x600BADF RVA=0x8E39B0");
    }

    [Token(Token = "0x600BAE0")]
    [Address(RVA = "0x8E3C30", Offset = "0x8E2630", VA = "0x1808E3C30")]
    private void VariableChangedHandler(MongoID id, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAE0 token=0x600BAE0 RVA=0x8E3C30");
    }

    [Token(Token = "0x600BAE1")]
    [Address(RVA = "0x8E3CC0", Offset = "0x8E26C0", VA = "0x1808E3CC0")]
    private int CalculateValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAE1 token=0x600BAE1 RVA=0x8E3CC0");
    }

    [Token(Token = "0x600BAE2")]
    [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00", Slot = "4")]
    public override int GetValue()
    {
        // Reimplemented token=0x0600BAE2 nativeRVA=0x759E00.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentValue;
    }

    [Token(Token = "0x600BAE3")]
    [Address(RVA = "0x8E3EF0", Offset = "0x8E28F0", VA = "0x1808E3EF0", Slot = "5")]
    public override void SetValue(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAE3 token=0x600BAE3 RVA=0x8E3EF0");
    }
}
