// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003430")]
public sealed class TraderReputation : DialogCondition
{
    [Token(Token = "0x4010AFA")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID TraderId__BackingField;

    [Token(Token = "0x4010AFB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ECompareMethod CompareMethod__BackingField;

    [Token(Token = "0x4010AFC")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private double ReputationValue__BackingField;

    [Token(Token = "0x170033DE")]
    [JsonProperty("TraderId")]
    public MongoID TraderId
    {
        [Token(Token = "0x6013CC0")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CC0 token=0x6013CC0 RVA=0x7FA000"); }
        [Token(Token = "0x6013CC1")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CC1 token=0x6013CC1 RVA=0x7FA020"); }
    }

    [Token(Token = "0x170033DF")]
    [JsonProperty("Operator")]
    public ECompareMethod CompareMethod
    {
        [Token(Token = "0x6013CC2")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CC2 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompareMethod__BackingField;
        }
        [Token(Token = "0x6013CC3")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CC3 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CompareMethod__BackingField = value;
        }
    }

    [Token(Token = "0x170033E0")]
    [JsonProperty("ReputationValue")]
    public double ReputationValue
    {
        [Token(Token = "0x6013CC4")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CC4 nativeRVA=0x829800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReputationValue__BackingField;
        }
        [Token(Token = "0x6013CC5")]
        [Address(RVA = "0x829810", Offset = "0x828210", VA = "0x180829810")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CC5 nativeRVA=0x829810.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReputationValue__BackingField = value;
        }
    }

    [Token(Token = "0x170033E1")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013CC6")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CC6 token=0x6013CC6 RVA=0x90B070"); }
    }

    [Token(Token = "0x6013CBE")]
    [Address(RVA = "0x129D320", Offset = "0x129BD20", VA = "0x18129D320")]
    public TraderReputation(MongoID traderId, ECompareMethod compareMethod, double reputationValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CBE token=0x6013CBE RVA=0x129D320");
    }

    [Token(Token = "0x6013CBF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TraderReputation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CBF token=0x6013CBF RVA=0x6C2000");
    }

    [Token(Token = "0x6013CC7")]
    [Address(RVA = "0x129D390", Offset = "0x129BD90", VA = "0x18129D390", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CC7 token=0x6013CC7 RVA=0x129D390");
    }

    [Token(Token = "0x6013CC8")]
    [Address(RVA = "0x129D510", Offset = "0x129BF10", VA = "0x18129D510", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CC8 token=0x6013CC8 RVA=0x129D510");
    }
}
