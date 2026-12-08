// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200341A")]
public sealed class VariableDataDto
{
    [Token(Token = "0x4010ACB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x4010ACC")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int Value__BackingField;

    [Token(Token = "0x170033A7")]
    [JsonProperty("id")]
    public MongoID Id
    {
        [Token(Token = "0x6013C2A")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C2A token=0x6013C2A RVA=0x7FA000"); }
        [Token(Token = "0x6013C2B")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C2B token=0x6013C2B RVA=0x7FA020"); }
    }

    [Token(Token = "0x170033A8")]
    [JsonProperty("value")]
    public int Value
    {
        [Token(Token = "0x6013C2C")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C2C nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x6013C2D")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C2D nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x6013C29")]
    [Address(RVA = "0x8E6B10", Offset = "0x8E5510", VA = "0x1808E6B10")]
    public VariableDataDto(MongoID id, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C29 token=0x6013C29 RVA=0x8E6B10");
    }
}
