// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E37")]
public class ArmoredEquipment : Equipment
{
    [Serializable]
    [Token(Token = "0x2002E38")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F71A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F71B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, bool> _003C_003E9__8_0;

        [Token(Token = "0x400F71C")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__8_3;

        [Token(Token = "0x6011CD0")]
        [Address(RVA = "0x109CA90", Offset = "0x109B490", VA = "0x18109CA90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CD0 token=0x6011CD0 RVA=0x109CA90");
        }

        [Token(Token = "0x6011CD1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CD1 token=0x6011CD1 RVA=0x6C2000");
        }

        [Token(Token = "0x6011CD2")]
        [Address(RVA = "0x109CB30", Offset = "0x109B530", VA = "0x18109CB30")]
        internal bool _003C_002Ector_003Eb__8_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CD2 token=0x6011CD2 RVA=0x109CB30");
        }

        [Token(Token = "0x6011CD3")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__8_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CD3 token=0x6011CD3 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F714")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly RepairableComponent Repairable;

    [Token(Token = "0x400F715")]
    [FieldOffset(Offset = "0x98")]
    [Component]
    public readonly ArmorComponent Armor;

    [Token(Token = "0x400F716")]
    [FieldOffset(Offset = "0xA0")]
    [Component]
    public readonly TogglableComponent Togglable;

    [Token(Token = "0x400F717")]
    [FieldOffset(Offset = "0xA8")]
    [Component]
    public readonly FaceShieldComponent FaceShield;

    [Token(Token = "0x400F718")]
    [FieldOffset(Offset = "0xB0")]
    [Component]
    public BuffComponent Buff;

    [Token(Token = "0x400F719")]
    [FieldOffset(Offset = "0xB8")]
    private ArmoredEquipmentTemplate _template;

    [Token(Token = "0x17002C89")]
    public float BlindnessProtection
    {
        [Token(Token = "0x6011CCB")]
        [Address(RVA = "0x109BF90", Offset = "0x109A990", VA = "0x18109BF90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CCB token=0x6011CCB RVA=0x109BF90"); }
    }

    [Token(Token = "0x6011CCC")]
    [Address(RVA = "0x109BFC0", Offset = "0x109A9C0", VA = "0x18109BFC0")]
    public ArmoredEquipment(string id, ArmoredEquipmentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CCC token=0x6011CCC RVA=0x109BFC0");
    }

    [Token(Token = "0x6011CCD")]
    [Address(RVA = "0x109C990", Offset = "0x109B390", VA = "0x18109C990")]
    [OnDeserializing]
    private void OnDeserializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CCD token=0x6011CCD RVA=0x109C990");
    }

    [Token(Token = "0x6011CCE")]
    [Address(RVA = "0x109BF90", Offset = "0x109A990", VA = "0x18109BF90")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__8_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CCE token=0x6011CCE RVA=0x109BF90");
    }

    [Token(Token = "0x6011CCF")]
    [Address(RVA = "0x109C9E0", Offset = "0x109B3E0", VA = "0x18109C9E0")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__8_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CCF token=0x6011CCF RVA=0x109C9E0");
    }
}
