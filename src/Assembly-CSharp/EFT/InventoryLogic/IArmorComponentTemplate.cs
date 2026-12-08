// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D48")]
public interface IArmorComponentTemplate : IEquipmentPenaltyComponentTemplate
{
    [Token(Token = "0x17002B07")]
    EBodyPartColliderType[] ArmorColliders
    {
        [Token(Token = "0x6011822")]
        get;
    }

    [Token(Token = "0x17002B08")]
    EArmorPlateCollider ArmorPlateColliders
    {
        [Token(Token = "0x6011823")]
        get;
    }

    [Token(Token = "0x17002B09")]
    int ArmorClass
    {
        [Token(Token = "0x6011824")]
        get;
    }

    [Token(Token = "0x17002B0A")]
    MaterialType Material
    {
        [Token(Token = "0x6011825")]
        get;
    }

    [Token(Token = "0x17002B0B")]
    EDeafStrength Deaf
    {
        [Token(Token = "0x6011826")]
        get;
    }

    [Token(Token = "0x17002B0C")]
    float BluntThroughput
    {
        [Token(Token = "0x6011827")]
        get;
    }

    [Token(Token = "0x17002B0D")]
    Vector3 RicochetVals
    {
        [Token(Token = "0x6011828")]
        get;
    }

    [Token(Token = "0x17002B0E")]
    EArmorMaterial ArmorMaterial
    {
        [Token(Token = "0x6011829")]
        get;
    }

    [Token(Token = "0x17002B0F")]
    EArmorType ArmorType
    {
        [Token(Token = "0x601182A")]
        get;
    }
}
