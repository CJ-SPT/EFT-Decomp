// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x200036D")]
public class BigPipeBotWeaponSelector : BotWeaponSelector
{
    [Token(Token = "0x40011F0")]
    private const float MAX_DIST_GRENADE = 130f;

    [Token(Token = "0x40011F1")]
    private const float MIN_DIST_GRENADE = 27f;

    [Token(Token = "0x40011F2")]
    [FieldOffset(Offset = "0x70")]
    private bool _isSecondGrenade;

    [Token(Token = "0x40011F3")]
    [FieldOffset(Offset = "0x71")]
    private bool _isFirstGrenade;

    [Token(Token = "0x40011F4")]
    [FieldOffset(Offset = "0x74")]
    private float _periodCanChange;

    [Token(Token = "0x170004FD")]
    public bool IsGrenadeLauncher
    {
        [Token(Token = "0x6001684")]
        [Address(RVA = "0xC1F4D0", Offset = "0xC1DED0", VA = "0x180C1F4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001684 token=0x6001684 RVA=0xC1F4D0"); }
    }

    [Token(Token = "0x6001685")]
    [Address(RVA = "0xC1F4E0", Offset = "0xC1DEE0", VA = "0x180C1F4E0")]
    public BigPipeBotWeaponSelector(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001685 token=0x6001685 RVA=0xC1F4E0");
    }

    [Token(Token = "0x6001686")]
    [Address(RVA = "0xC1F550", Offset = "0xC1DF50", VA = "0x180C1F550", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001686 token=0x6001686 RVA=0xC1F550");
    }

    [Token(Token = "0x6001687")]
    [Address(RVA = "0xC1F6B0", Offset = "0xC1E0B0", VA = "0x180C1F6B0", Slot = "10")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001687 token=0x6001687 RVA=0xC1F6B0");
    }

    [Token(Token = "0x6001688")]
    [Address(RVA = "0xC1F900", Offset = "0xC1E300", VA = "0x180C1F900")]
    private bool CheckGrenadeLauncher(Item secondPrimaryWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001688 token=0x6001688 RVA=0xC1F900");
    }

    [Token(Token = "0x6001689")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private bool AlliesNearEnemy()
    {
        // Reimplemented token=0x06001689 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }
}
