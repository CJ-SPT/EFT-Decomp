// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200342E")]
public sealed class RandomLineCondition
{
    [Token(Token = "0x4010AF4")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID VariableName__BackingField;

    [Token(Token = "0x4010AF5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private uint StartValue__BackingField;

    [Token(Token = "0x4010AF6")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private uint EndValue__BackingField;

    [Token(Token = "0x4010AF7")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private uint MaxValue__BackingField;

    [Token(Token = "0x4010AF8")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int GroupId__BackingField;

    [Token(Token = "0x170033D7")]
    [JsonProperty("VariableName")]
    public MongoID VariableName
    {
        [Token(Token = "0x6013CAC")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CAC token=0x6013CAC RVA=0x7FA000"); }
        [Token(Token = "0x6013CAD")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CAD token=0x6013CAD RVA=0x7FA020"); }
    }

    [Token(Token = "0x170033D8")]
    [JsonProperty("StartValue")]
    public uint StartValue
    {
        [Token(Token = "0x6013CAE")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CAE nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartValue__BackingField;
        }
        [Token(Token = "0x6013CAF")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CAF nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartValue__BackingField = value;
        }
    }

    [Token(Token = "0x170033D9")]
    [JsonProperty("EndValue")]
    public uint EndValue
    {
        [Token(Token = "0x6013CB0")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CB0 nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndValue__BackingField;
        }
        [Token(Token = "0x6013CB1")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CB1 nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EndValue__BackingField = value;
        }
    }

    [Token(Token = "0x170033DA")]
    [JsonProperty("MaxValue")]
    public uint MaxValue
    {
        [Token(Token = "0x6013CB2")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CB2 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxValue__BackingField;
        }
        [Token(Token = "0x6013CB3")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CB3 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxValue__BackingField = value;
        }
    }

    [Token(Token = "0x170033DB")]
    [JsonProperty("GroupId")]
    public int GroupId
    {
        [Token(Token = "0x6013CB4")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CB4 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupId__BackingField;
        }
        [Token(Token = "0x6013CB5")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CB5 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GroupId__BackingField = value;
        }
    }

    [Token(Token = "0x6013CA9")]
    [Address(RVA = "0x129CB90", Offset = "0x129B590", VA = "0x18129CB90")]
    public RandomLineCondition(MongoID variableName, uint testValue, uint maxValue, int groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CA9 token=0x6013CA9 RVA=0x129CB90");
    }

    [Token(Token = "0x6013CAA")]
    [Address(RVA = "0x129CC10", Offset = "0x129B610", VA = "0x18129CC10")]
    public RandomLineCondition(MongoID variableName, uint startValue, uint endValue, uint maxValue, int groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CAA token=0x6013CAA RVA=0x129CC10");
    }

    [Token(Token = "0x6013CAB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RandomLineCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CAB token=0x6013CAB RVA=0x6C2000");
    }

    [Token(Token = "0x6013CB6")]
    [Address(RVA = "0x129CC90", Offset = "0x129B690", VA = "0x18129CC90")]
    public bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CB6 token=0x6013CB6 RVA=0x129CC90");
    }

    [Token(Token = "0x6013CB7")]
    [Address(RVA = "0x129CDB0", Offset = "0x129B7B0", VA = "0x18129CDB0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CB7 token=0x6013CB7 RVA=0x129CDB0");
    }
}
