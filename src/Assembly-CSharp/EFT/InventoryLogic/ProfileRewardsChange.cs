// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030BC")]
public sealed class ProfileRewardsChange
{
    [Token(Token = "0x400FEDF")]
    [FieldOffset(Offset = "0x10")]
    private readonly Profile _profile;

    [Token(Token = "0x400FEE0")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _experience;

    [Token(Token = "0x400FEE1")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<string, float> _standings;

    [Token(Token = "0x400FEE2")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<MongoID, int> _previousVariables;

    [Token(Token = "0x60129BF")]
    [Address(RVA = "0x116EF80", Offset = "0x116D980", VA = "0x18116EF80")]
    private ProfileRewardsChange(
        Profile profile,
        int experience,
        Dictionary<string, float> standings,
        Dictionary<MongoID, int> previousVariables
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129BF token=0x60129BF RVA=0x116EF80");
    }

    [Token(Token = "0x60129C0")]
    [Address(RVA = "0x116F090", Offset = "0x116DA90", VA = "0x18116F090")]
    public static ProfileRewardsChange Apply(
        Profile profile,
        int experience,
        Dictionary<string, float> standings,
        Dictionary<MongoID, int> variables
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C0 token=0x60129C0 RVA=0x116F090");
    }

    [Token(Token = "0x60129C1")]
    [Address(RVA = "0x116F930", Offset = "0x116E330", VA = "0x18116F930")]
    public void Revert()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C1 token=0x60129C1 RVA=0x116F930");
    }
}
