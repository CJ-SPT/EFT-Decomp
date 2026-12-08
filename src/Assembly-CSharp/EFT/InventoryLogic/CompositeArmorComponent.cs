// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D5E")]
public class CompositeArmorComponent : ArmorComponent
{
    [Token(Token = "0x400F4A7")]
    [FieldOffset(Offset = "0x30")]
    [CanBeNull]
    public readonly TogglableComponent Togglable;

    [Token(Token = "0x60118BF")]
    [Address(RVA = "0x1065FD0", Offset = "0x10649D0", VA = "0x181065FD0")]
    public CompositeArmorComponent(
        Item item,
        IArmorComponentTemplate template,
        RepairableComponent repairable,
        TogglableComponent togglable,
        BuffComponent buff
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118BF token=0x60118BF RVA=0x1065FD0");
    }

    [Token(Token = "0x60118C0")]
    [Address(RVA = "0x1066050", Offset = "0x1064A50", VA = "0x181066050", Slot = "6")]
    public override bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C0 token=0x60118C0 RVA=0x1066050");
    }
}
