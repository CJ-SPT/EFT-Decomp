// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CFC")]
public class TutorialPlayerHealthController : PlayerHealthController
{
    [Token(Token = "0x400F31E")]
    private const float TUTORIAL_MIN_PART_HEALTH = 20f;

    [Token(Token = "0x400F31F")]
    private const float TUTORIAL_MIN_TOTAL_HEALTH = 85f;

    [Token(Token = "0x6011651")]
    [Address(RVA = "0x103ECB0", Offset = "0x103D6B0", VA = "0x18103ECB0")]
    public TutorialPlayerHealthController(
        Profile.HealthInfo healthInfo,
        Player player,
        InventoryController inventoryController,
        SkillManager skillManager,
        bool aiHealth
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011651 token=0x6011651 RVA=0x103ECB0");
    }

    [Token(Token = "0x6011652")]
    [Address(RVA = "0x103ECD0", Offset = "0x103D6D0", VA = "0x18103ECD0", Slot = "139")]
    public override void ChangeHealth(EBodyPart bodyPart, float value, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011652 token=0x6011652 RVA=0x103ECD0");
    }

    [Token(Token = "0x6011653")]
    [Address(RVA = "0x103EE70", Offset = "0x103D870", VA = "0x18103EE70")]
    private void ValidateTutorialHealthChange(EBodyPart bodyPart, ref float value, DamageInfo damageInfo, out bool ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011653 token=0x6011653 RVA=0x103EE70");
    }

    [Token(Token = "0x6011654")]
    [Address(RVA = "0x103F1E0", Offset = "0x103DBE0", VA = "0x18103F1E0", Slot = "137")]
    protected override bool IsBodyPartCanBeDamaged(EBodyPart bodyPart, BodyPartState partState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011654 token=0x6011654 RVA=0x103F1E0");
    }

    [Token(Token = "0x6011655")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "138")]
    public override void Kill(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011655 token=0x6011655 RVA=0x6C2000");
    }
}
