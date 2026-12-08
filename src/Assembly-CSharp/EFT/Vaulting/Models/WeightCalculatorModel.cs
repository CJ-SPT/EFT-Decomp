// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028B1")]
public class WeightCalculatorModel : IWeightCalculatorModel, IWeightCalculatorModelDebug
{
    [Token(Token = "0x400E2BD")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E2BE")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVaulingMovesModel _movesModel;

    [Token(Token = "0x400E2BF")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private VaultingPoint MaxWeightPoint__BackingField;

    [Token(Token = "0x1700267A")]
    public VaultingPoint MaxWeightPoint
    {
        [Token(Token = "0x600FFB5")]
        [Address(RVA = "0xEBE560", Offset = "0xEBCF60", VA = "0x180EBE560", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFB5 token=0x600FFB5 RVA=0xEBE560"); }
        [Token(Token = "0x600FFB6")]
        [Address(RVA = "0xEBE580", Offset = "0xEBCF80", VA = "0x180EBE580")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFB6 token=0x600FFB6 RVA=0xEBE580"); }
    }

    [Token(Token = "0x600FFB7")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public WeightCalculatorModel(Transform gridRoot, IVaulingMovesModel movesModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFB7 token=0x600FFB7 RVA=0x6FF8D0");
    }

    [Token(Token = "0x600FFB8")]
    [Address(RVA = "0xEBE5F0", Offset = "0xEBCFF0", VA = "0x180EBE5F0", Slot = "5")]
    public void CalculateWeights(List<VaultingPoint> hits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFB8 token=0x600FFB8 RVA=0xEBE5F0");
    }

    [Token(Token = "0x600FFB9")]
    [Address(RVA = "0xEBEA40", Offset = "0xEBD440", VA = "0x180EBEA40")]
    private bool CheckHeightRestriction(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFB9 token=0x600FFB9 RVA=0xEBEA40");
    }
}
