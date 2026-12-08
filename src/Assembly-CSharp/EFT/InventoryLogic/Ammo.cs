// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JsonType;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E29")]
public class Ammo : StackableItem
{
    [Token(Token = "0x400F6E5")]
    [FieldOffset(Offset = "0x78")]
    public float buckshotDispersion;

    [Token(Token = "0x400F6E6")]
    [FieldOffset(Offset = "0x7C")]
    public SonicBulletSoundPlayer.SonicType SonicType;

    [Token(Token = "0x400F6E7")]
    [FieldOffset(Offset = "0x80")]
    [DefaultValue(false)]
    [Diffable]
    public bool IsUsed;

    [Token(Token = "0x17002C3C")]
    public override bool ImportantForCheckSpawnedInSession
    {
        [Token(Token = "0x6011C56")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "21")]
        get
        {
            // Reimplemented token=0x06011C56 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002C3D")]
    public override bool SpawnedInSession
    {
        [Token(Token = "0x6011C57")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "18")]
        get
        {
            // Reimplemented token=0x06011C57 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
        [Token(Token = "0x6011C58")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C58 token=0x6011C58 RVA=0x6C2000"); }
    }

    [Token(Token = "0x17002C3E")]
    public string Caliber
    {
        [Token(Token = "0x6011C59")]
        [Address(RVA = "0x1098310", Offset = "0x1096D10", VA = "0x181098310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C59 token=0x6011C59 RVA=0x1098310"); }
    }

    [Token(Token = "0x17002C3F")]
    public float GetBulletSpeed
    {
        [Token(Token = "0x6011C5A")]
        [Address(RVA = "0x10983A0", Offset = "0x1096DA0", VA = "0x1810983A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C5A token=0x6011C5A RVA=0x10983A0"); }
    }

    [Token(Token = "0x17002C40")]
    public float DurabilityBurnModificator
    {
        [Token(Token = "0x6011C5B")]
        [Address(RVA = "0x1098400", Offset = "0x1096E00", VA = "0x181098400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C5B token=0x6011C5B RVA=0x1098400"); }
    }

    [Token(Token = "0x17002C41")]
    public float HeatFactor
    {
        [Token(Token = "0x6011C5C")]
        [Address(RVA = "0x1098460", Offset = "0x1096E60", VA = "0x181098460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C5C token=0x6011C5C RVA=0x1098460"); }
    }

    [Token(Token = "0x17002C42")]
    public float BulletMassGram
    {
        [Token(Token = "0x6011C5D")]
        [Address(RVA = "0x10984C0", Offset = "0x1096EC0", VA = "0x1810984C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C5D token=0x6011C5D RVA=0x10984C0"); }
    }

    [Token(Token = "0x17002C43")]
    public float BulletDiameterMilimeters
    {
        [Token(Token = "0x6011C5E")]
        [Address(RVA = "0x1098520", Offset = "0x1096F20", VA = "0x181098520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C5E token=0x6011C5E RVA=0x1098520"); }
    }

    [Token(Token = "0x17002C44")]
    public AmmoTemplate AmmoTemplate
    {
        [Token(Token = "0x6011C5F")]
        [Address(RVA = "0x1098580", Offset = "0x1096F80", VA = "0x181098580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C5F token=0x6011C5F RVA=0x1098580"); }
    }

    [Token(Token = "0x17002C45")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6011C60")]
        [Address(RVA = "0x1098610", Offset = "0x1097010", VA = "0x181098610", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C60 token=0x6011C60 RVA=0x1098610"); }
    }

    [Token(Token = "0x17002C46")]
    public float AmmoFactor
    {
        [Token(Token = "0x6011C62")]
        [Address(RVA = "0x1098700", Offset = "0x1097100", VA = "0x181098700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C62 token=0x6011C62 RVA=0x1098700"); }
    }

    [Token(Token = "0x17002C47")]
    public string ammoType
    {
        [Token(Token = "0x6011C63")]
        [Address(RVA = "0x1098760", Offset = "0x1097160", VA = "0x181098760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C63 token=0x6011C63 RVA=0x1098760"); }
    }

    [Token(Token = "0x17002C48")]
    public int Damage
    {
        [Token(Token = "0x6011C64")]
        [Address(RVA = "0x10987C0", Offset = "0x10971C0", VA = "0x1810987C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C64 token=0x6011C64 RVA=0x10987C0"); }
    }

    [Token(Token = "0x17002C49")]
    public int ammoAccr
    {
        [Token(Token = "0x6011C65")]
        [Address(RVA = "0x1098810", Offset = "0x1097210", VA = "0x181098810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C65 token=0x6011C65 RVA=0x1098810"); }
    }

    [Token(Token = "0x17002C4A")]
    public int ammoRec
    {
        [Token(Token = "0x6011C66")]
        [Address(RVA = "0x1098860", Offset = "0x1097260", VA = "0x181098860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C66 token=0x6011C66 RVA=0x1098860"); }
    }

    [Token(Token = "0x17002C4B")]
    public int ArmorDamage
    {
        [Token(Token = "0x6011C67")]
        [Address(RVA = "0x10988B0", Offset = "0x10972B0", VA = "0x1810988B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C67 token=0x6011C67 RVA=0x10988B0"); }
    }

    [Token(Token = "0x17002C4C")]
    public float ArmorDamagePortion
    {
        [Token(Token = "0x6011C68")]
        [Address(RVA = "0x1098900", Offset = "0x1097300", VA = "0x181098900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C68 token=0x6011C68 RVA=0x1098900"); }
    }

    [Token(Token = "0x17002C4D")]
    public int ammoDist
    {
        [Token(Token = "0x6011C69")]
        [Address(RVA = "0x1098960", Offset = "0x1097360", VA = "0x181098960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C69 token=0x6011C69 RVA=0x1098960"); }
    }

    [Token(Token = "0x17002C4E")]
    public int buckshotBullets
    {
        [Token(Token = "0x6011C6A")]
        [Address(RVA = "0x10989B0", Offset = "0x10973B0", VA = "0x1810989B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C6A token=0x6011C6A RVA=0x10989B0"); }
    }

    [Token(Token = "0x17002C4F")]
    public int PenetrationPower
    {
        [Token(Token = "0x6011C6B")]
        [Address(RVA = "0x1098A00", Offset = "0x1097400", VA = "0x181098A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C6B token=0x6011C6B RVA=0x1098A00"); }
    }

    [Token(Token = "0x17002C50")]
    public float PenetrationPowerDiviation
    {
        [Token(Token = "0x6011C6C")]
        [Address(RVA = "0x1098A50", Offset = "0x1097450", VA = "0x181098A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C6C token=0x6011C6C RVA=0x1098A50"); }
    }

    [Token(Token = "0x17002C51")]
    public int ammoHear
    {
        [Token(Token = "0x6011C6D")]
        [Address(RVA = "0x1098AB0", Offset = "0x10974B0", VA = "0x181098AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C6D token=0x6011C6D RVA=0x1098AB0"); }
    }

    [Token(Token = "0x17002C52")]
    public string ammoSfx
    {
        [Token(Token = "0x6011C6E")]
        [Address(RVA = "0x1098B00", Offset = "0x1097500", VA = "0x181098B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C6E token=0x6011C6E RVA=0x1098B00"); }
    }

    [Token(Token = "0x17002C53")]
    public float MisfireChance
    {
        [Token(Token = "0x6011C6F")]
        [Address(RVA = "0x1098B60", Offset = "0x1097560", VA = "0x181098B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C6F token=0x6011C6F RVA=0x1098B60"); }
    }

    [Token(Token = "0x17002C54")]
    public int MinFragmentsCount
    {
        [Token(Token = "0x6011C70")]
        [Address(RVA = "0x1098BC0", Offset = "0x10975C0", VA = "0x181098BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C70 token=0x6011C70 RVA=0x1098BC0"); }
    }

    [Token(Token = "0x17002C55")]
    public int MaxFragmentsCount
    {
        [Token(Token = "0x6011C71")]
        [Address(RVA = "0x1098C10", Offset = "0x1097610", VA = "0x181098C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C71 token=0x6011C71 RVA=0x1098C10"); }
    }

    [Token(Token = "0x17002C56")]
    public int ammoShiftChance
    {
        [Token(Token = "0x6011C72")]
        [Address(RVA = "0x1098C60", Offset = "0x1097660", VA = "0x181098C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C72 token=0x6011C72 RVA=0x1098C60"); }
    }

    [Token(Token = "0x17002C57")]
    public string casingName
    {
        [Token(Token = "0x6011C73")]
        [Address(RVA = "0x1098CB0", Offset = "0x10976B0", VA = "0x181098CB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C73 token=0x6011C73 RVA=0x1098CB0"); }
    }

    [Token(Token = "0x17002C58")]
    public float casingEjectPower
    {
        [Token(Token = "0x6011C74")]
        [Address(RVA = "0x1098D10", Offset = "0x1097710", VA = "0x181098D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C74 token=0x6011C74 RVA=0x1098D10"); }
    }

    [Token(Token = "0x17002C59")]
    public float casingMass
    {
        [Token(Token = "0x6011C75")]
        [Address(RVA = "0x1098D70", Offset = "0x1097770", VA = "0x181098D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C75 token=0x6011C75 RVA=0x1098D70"); }
    }

    [Token(Token = "0x17002C5A")]
    public string casingSounds
    {
        [Token(Token = "0x6011C76")]
        [Address(RVA = "0x1098DD0", Offset = "0x10977D0", VA = "0x181098DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C76 token=0x6011C76 RVA=0x1098DD0"); }
    }

    [Token(Token = "0x17002C5B")]
    public int ProjectileCount
    {
        [Token(Token = "0x6011C77")]
        [Address(RVA = "0x1098E30", Offset = "0x1097830", VA = "0x181098E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C77 token=0x6011C77 RVA=0x1098E30"); }
    }

    [Token(Token = "0x17002C5C")]
    public float InitialSpeed
    {
        [Token(Token = "0x6011C78")]
        [Address(RVA = "0x1098E80", Offset = "0x1097880", VA = "0x181098E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C78 token=0x6011C78 RVA=0x1098E80"); }
    }

    [Token(Token = "0x17002C5D")]
    public float PenetrationDamageMod
    {
        [Token(Token = "0x6011C79")]
        [Address(RVA = "0x1098EE0", Offset = "0x10978E0", VA = "0x181098EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C79 token=0x6011C79 RVA=0x1098EE0"); }
    }

    [Token(Token = "0x17002C5E")]
    public float PenetrationChanceObstacle
    {
        [Token(Token = "0x6011C7A")]
        [Address(RVA = "0x1098F40", Offset = "0x1097940", VA = "0x181098F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C7A token=0x6011C7A RVA=0x1098F40"); }
    }

    [Token(Token = "0x17002C5F")]
    public float RicochetChance
    {
        [Token(Token = "0x6011C7B")]
        [Address(RVA = "0x1098FA0", Offset = "0x10979A0", VA = "0x181098FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C7B token=0x6011C7B RVA=0x1098FA0"); }
    }

    [Token(Token = "0x17002C60")]
    public float FragmentationChance
    {
        [Token(Token = "0x6011C7C")]
        [Address(RVA = "0x1099000", Offset = "0x1097A00", VA = "0x181099000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C7C token=0x6011C7C RVA=0x1099000"); }
    }

    [Token(Token = "0x17002C61")]
    public float BallisticCoeficient
    {
        [Token(Token = "0x6011C7D")]
        [Address(RVA = "0x1099060", Offset = "0x1097A60", VA = "0x181099060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C7D token=0x6011C7D RVA=0x1099060"); }
    }

    [Token(Token = "0x17002C62")]
    public bool Tracer
    {
        [Token(Token = "0x6011C7E")]
        [Address(RVA = "0x10990C0", Offset = "0x1097AC0", VA = "0x1810990C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C7E token=0x6011C7E RVA=0x10990C0"); }
    }

    [Token(Token = "0x17002C63")]
    public TaxonomyColor TracerColor
    {
        [Token(Token = "0x6011C7F")]
        [Address(RVA = "0x1099120", Offset = "0x1097B20", VA = "0x181099120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C7F token=0x6011C7F RVA=0x1099120"); }
    }

    [Token(Token = "0x17002C64")]
    public float TracerDistance
    {
        [Token(Token = "0x6011C80")]
        [Address(RVA = "0x1099170", Offset = "0x1097B70", VA = "0x181099170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C80 token=0x6011C80 RVA=0x1099170"); }
    }

    [Token(Token = "0x17002C65")]
    public float StaminaBurnRate
    {
        [Token(Token = "0x6011C81")]
        [Address(RVA = "0x10991D0", Offset = "0x1097BD0", VA = "0x1810991D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C81 token=0x6011C81 RVA=0x10991D0"); }
    }

    [Token(Token = "0x17002C66")]
    public float HeavyBleedingDelta
    {
        [Token(Token = "0x6011C82")]
        [Address(RVA = "0x1099230", Offset = "0x1097C30", VA = "0x181099230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C82 token=0x6011C82 RVA=0x1099230"); }
    }

    [Token(Token = "0x17002C67")]
    public float LightBleedingDelta
    {
        [Token(Token = "0x6011C83")]
        [Address(RVA = "0x1099290", Offset = "0x1097C90", VA = "0x181099290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C83 token=0x6011C83 RVA=0x1099290"); }
    }

    [Token(Token = "0x17002C68")]
    public bool ShowBullet
    {
        [Token(Token = "0x6011C84")]
        [Address(RVA = "0x10992F0", Offset = "0x1097CF0", VA = "0x1810992F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C84 token=0x6011C84 RVA=0x10992F0"); }
    }

    [Token(Token = "0x17002C69")]
    public float AmmoLifeTimeSec
    {
        [Token(Token = "0x6011C85")]
        [Address(RVA = "0x1099350", Offset = "0x1097D50", VA = "0x181099350")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C85 token=0x6011C85 RVA=0x1099350"); }
    }

    [Token(Token = "0x17002C6A")]
    public float MalfMisfireChance
    {
        [Token(Token = "0x6011C86")]
        [Address(RVA = "0x10993B0", Offset = "0x1097DB0", VA = "0x1810993B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C86 token=0x6011C86 RVA=0x10993B0"); }
    }

    [Token(Token = "0x17002C6B")]
    public float MalfFeedChance
    {
        [Token(Token = "0x6011C87")]
        [Address(RVA = "0x1099410", Offset = "0x1097E10", VA = "0x181099410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C87 token=0x6011C87 RVA=0x1099410"); }
    }

    [Token(Token = "0x6011C61")]
    [Address(RVA = "0x1098660", Offset = "0x1097060", VA = "0x181098660")]
    public Ammo(string id, AmmoTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C61 token=0x6011C61 RVA=0x1098660");
    }

    [Token(Token = "0x6011C88")]
    [Address(RVA = "0x1099470", Offset = "0x1097E70", VA = "0x181099470")]
    public static OperationResult<ISyncOperationResult> ApplyToAmmo(
        Item from,
        Item to,
        int count,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C88 token=0x6011C88 RVA=0x1099470");
    }

    [Token(Token = "0x6011C89")]
    [Address(RVA = "0x10999F0", Offset = "0x10983F0", VA = "0x1810999F0")]
    public static OperationResult<ISyncOperationResult> ApplyToAddress(
        Item from,
        ItemAddress toLocation,
        int count,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C89 token=0x6011C89 RVA=0x10999F0");
    }

    [Token(Token = "0x6011C8A")]
    [Address(RVA = "0x1099C40", Offset = "0x1098640", VA = "0x181099C40")]
    public Ammo Clone(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C8A token=0x6011C8A RVA=0x1099C40");
    }
}
