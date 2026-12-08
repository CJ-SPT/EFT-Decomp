// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x2002857")]
public class VaultingGameplayRestrictions : IVaultingGameplayRestrictions
{
    [Token(Token = "0x400E141")]
    [FieldOffset(Offset = "0x10")]
    private readonly Player _player;

    [Token(Token = "0x400E142")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVaultingParameters _vaultingParameters;

    [Token(Token = "0x400E143")]
    [FieldOffset(Offset = "0x20")]
    private readonly IVaultingSettings _vaultingSettings;

    [Token(Token = "0x400E144")]
    [FieldOffset(Offset = "0x28")]
    private EVaultingStrategy _currentStrategy;

    [Token(Token = "0x17002569")]
    private float maxVaultWithoutHandsHeight
    {
        [Token(Token = "0x600FC61")]
        [Address(RVA = "0xE94D60", Offset = "0xE93760", VA = "0x180E94D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC61 token=0x600FC61 RVA=0xE94D60"); }
    }

    [Token(Token = "0x1700256A")]
    private float maxClimbWithoutHandsHeight
    {
        [Token(Token = "0x600FC62")]
        [Address(RVA = "0xE94E00", Offset = "0xE93800", VA = "0x180E94E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC62 token=0x600FC62 RVA=0xE94E00"); }
    }

    [Token(Token = "0x600FC63")]
    [Address(RVA = "0xE94EB0", Offset = "0xE938B0", VA = "0x180E94EB0")]
    public VaultingGameplayRestrictions(Player player, IVaultingParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC63 token=0x600FC63 RVA=0xE94EB0");
    }

    [Token(Token = "0x600FC64")]
    [Address(RVA = "0xE95030", Offset = "0xE93A30", VA = "0x180E95030", Slot = "4")]
    public bool CanVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC64 token=0x600FC64 RVA=0xE95030");
    }

    [Token(Token = "0x600FC65")]
    [Address(RVA = "0xE95310", Offset = "0xE93D10", VA = "0x180E95310")]
    private void CalculateStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC65 token=0x600FC65 RVA=0xE95310");
    }

    [Token(Token = "0x600FC66")]
    [Address(RVA = "0xE95390", Offset = "0xE93D90", VA = "0x180E95390")]
    private bool CheckInventoryOperations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC66 token=0x600FC66 RVA=0xE95390");
    }

    [Token(Token = "0x600FC67")]
    [Address(RVA = "0xE954E0", Offset = "0xE93EE0", VA = "0x180E954E0")]
    private bool CheckMedsAndFoodOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC67 token=0x600FC67 RVA=0xE954E0");
    }

    [Token(Token = "0x600FC68")]
    [Address(RVA = "0xE95600", Offset = "0xE94000", VA = "0x180E95600")]
    private bool CheckBlindFireCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC68 token=0x600FC68 RVA=0xE95600");
    }

    [Token(Token = "0x600FC69")]
    [Address(RVA = "0xE95630", Offset = "0xE94030", VA = "0x180E95630")]
    private bool CheckPoseLevelCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC69 token=0x600FC69 RVA=0xE95630");
    }

    [Token(Token = "0x600FC6A")]
    [Address(RVA = "0xE95660", Offset = "0xE94060", VA = "0x180E95660")]
    private bool CheckWeaponOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC6A token=0x600FC6A RVA=0xE95660");
    }

    [Token(Token = "0x600FC6B")]
    [Address(RVA = "0xE959B0", Offset = "0xE943B0", VA = "0x180E959B0")]
    private bool CheckGrenadeOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC6B token=0x600FC6B RVA=0xE959B0");
    }
}
