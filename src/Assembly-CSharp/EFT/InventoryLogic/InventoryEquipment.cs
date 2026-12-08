// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FF6")]
public sealed class InventoryEquipment : CompoundItem
{
    [Serializable]
    [Token(Token = "0x2002FF7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FBB1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FBB2")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, string> _003C_003E9__20_0;

        [Token(Token = "0x400FBB3")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Slot, float> _003C_003E9__21_0;

        [Token(Token = "0x60124F1")]
        [Address(RVA = "0x11165E0", Offset = "0x1114FE0", VA = "0x1811165E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F1 token=0x60124F1 RVA=0x11165E0");
        }

        [Token(Token = "0x60124F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F2 token=0x60124F2 RVA=0x6C2000");
        }

        [Token(Token = "0x60124F3")]
        [Address(RVA = "0x108CB20", Offset = "0x108B520", VA = "0x18108CB20")]
        internal string _003C_002Ector_003Eb__20_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F3 token=0x60124F3 RVA=0x108CB20");
        }

        [Token(Token = "0x60124F4")]
        [Address(RVA = "0x1116680", Offset = "0x1115080", VA = "0x181116680")]
        internal float _003CGetTotalWeight_003Eb__21_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F4 token=0x60124F4 RVA=0x1116680");
        }
    }

    [Token(Token = "0x400FBA8")]
    [FieldOffset(Offset = "0x0")]
    public static readonly EquipmentSlot[] AllSlotNames;

    [Token(Token = "0x400FBA9")]
    [FieldOffset(Offset = "0x8")]
    public static readonly EquipmentSlot[] AllVisualSlotNames;

    [Token(Token = "0x400FBAA")]
    [FieldOffset(Offset = "0x10")]
    public static readonly EquipmentSlot[] TraderServicesEligibleSlots;

    [Token(Token = "0x400FBAB")]
    [FieldOffset(Offset = "0x90")]
    private readonly Slot[] _cachedSlots;

    [Token(Token = "0x400FBAC")]
    [FieldOffset(Offset = "0x98")]
    private readonly EquipmentSlot[] _eliteStrengthNoWeaponsWeight;

    [Token(Token = "0x400FBAD")]
    [FieldOffset(Offset = "0xA0")]
    private IReadOnlyList<Slot> _containerSlots;

    [Token(Token = "0x400FBAE")]
    [FieldOffset(Offset = "0xA8")]
    private IReadOnlyList<Slot> _paymentSlots;

    [Token(Token = "0x400FBAF")]
    [FieldOffset(Offset = "0xB0")]
    private IReadOnlyList<Slot> _grenadeThrowingSlots;

    [Token(Token = "0x400FBB0")]
    [FieldOffset(Offset = "0xB8")]
    public ThrowWeap TopPriorityGrenade;

    [Token(Token = "0x17002F0F")]
    public override bool IsContainer
    {
        [Token(Token = "0x60124E6")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x060124E6 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002F10")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x60124E7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x060124E7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002F11")]
    public IReadOnlyList<Slot> ContainerSlots
    {
        [Token(Token = "0x60124E9")]
        [Address(RVA = "0x11156C0", Offset = "0x11140C0", VA = "0x1811156C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124E9 token=0x60124E9 RVA=0x11156C0"); }
    }

    [Token(Token = "0x17002F12")]
    public IReadOnlyList<Slot> PaymentSlots
    {
        [Token(Token = "0x60124EA")]
        [Address(RVA = "0x1115820", Offset = "0x1114220", VA = "0x181115820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124EA token=0x60124EA RVA=0x1115820"); }
    }

    [Token(Token = "0x17002F13")]
    public IReadOnlyList<Slot> GrenadeThrowingSlots
    {
        [Token(Token = "0x60124EB")]
        [Address(RVA = "0x11159A0", Offset = "0x11143A0", VA = "0x1811159A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124EB token=0x60124EB RVA=0x11159A0"); }
    }

    [Token(Token = "0x60124E8")]
    [Address(RVA = "0x1115690", Offset = "0x1114090", VA = "0x181115690")]
    public Slot GetSlot(EquipmentSlot slotName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124E8 token=0x60124E8 RVA=0x1115690");
    }

    [Token(Token = "0x60124EC")]
    [Address(RVA = "0x1115AE0", Offset = "0x11144E0", VA = "0x181115AE0")]
    public InventoryEquipment(string id, InventoryEquipmentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124EC token=0x60124EC RVA=0x1115AE0");
    }

    [Token(Token = "0x60124ED")]
    [Address(RVA = "0x1115FB0", Offset = "0x11149B0", VA = "0x181115FB0")]
    private static float GetTotalWeight(IEnumerable<Slot> slots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124ED token=0x60124ED RVA=0x1115FB0");
    }

    [Token(Token = "0x60124EE")]
    [Address(RVA = "0x1116140", Offset = "0x1114B40", VA = "0x181116140")]
    public float GetEquipmentWeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124EE token=0x60124EE RVA=0x1116140");
    }

    [Token(Token = "0x60124EF")]
    [Address(RVA = "0x11161A0", Offset = "0x1114BA0", VA = "0x1811161A0")]
    public float GetEquipmentWeightEliteSkill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124EF token=0x60124EF RVA=0x11161A0");
    }

    [Token(Token = "0x60124F0")]
    [Address(RVA = "0x1116280", Offset = "0x1114C80", VA = "0x181116280")]
    static InventoryEquipment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124F0 token=0x60124F0 RVA=0x1116280");
    }
}
