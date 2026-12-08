// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DA8")]
public class RepairableComponent : ItemComponent, IRelativeComponent, IItemComponent
{
    [Serializable]
    [Token(Token = "0x2002DA9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F559")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F55A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__11_1;

        [Token(Token = "0x400F55B")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__11_4;

        [Token(Token = "0x60119F0")]
        [Address(RVA = "0x1075060", Offset = "0x1073A60", VA = "0x181075060")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119F0 token=0x60119F0 RVA=0x1075060");
        }

        [Token(Token = "0x60119F1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119F1 token=0x60119F1 RVA=0x6C2000");
        }

        [Token(Token = "0x60119F2")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__11_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119F2 token=0x60119F2 RVA=0x6C36F0");
        }

        [Token(Token = "0x60119F3")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__11_4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119F3 token=0x60119F3 RVA=0x6C36F0");
        }
    }

    [Token(Token = "0x2002DAA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400F55C")]
        [FieldOffset(Offset = "0x10")]
        public RangedItemAttribute maxDurabilityAttribute;

        [Token(Token = "0x400F55D")]
        [FieldOffset(Offset = "0x18")]
        public RepairableComponent _003C_003E4__this;

        [Token(Token = "0x60119F4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119F4 token=0x60119F4 RVA=0x6C2000");
        }

        [Token(Token = "0x60119F5")]
        [Address(RVA = "0x1075100", Offset = "0x1073B00", VA = "0x181075100")]
        internal float _003C_002Ector_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119F5 token=0x60119F5 RVA=0x1075100");
        }
    }

    [Token(Token = "0x400F556")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public float MaxDurability;

    [Token(Token = "0x400F557")]
    [FieldOffset(Offset = "0x1C")]
    [Diffable]
    public float Durability;

    [Token(Token = "0x400F558")]
    [FieldOffset(Offset = "0x20")]
    private readonly IRepairableComponentTemplate _template;

    [Token(Token = "0x17002BB6")]
    public int TemplateDurability
    {
        [Token(Token = "0x60119E9")]
        [Address(RVA = "0x1074450", Offset = "0x1072E50", VA = "0x181074450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119E9 token=0x60119E9 RVA=0x1074450"); }
    }

    [Token(Token = "0x17002BB7")]
    public Vector2 RepairDegradation
    {
        [Token(Token = "0x60119EA")]
        [Address(RVA = "0x10744A0", Offset = "0x1072EA0", VA = "0x1810744A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119EA token=0x60119EA RVA=0x10744A0"); }
    }

    [Token(Token = "0x17002BB8")]
    public Vector2 RepairKitDegradation
    {
        [Token(Token = "0x60119EB")]
        [Address(RVA = "0x1074630", Offset = "0x1073030", VA = "0x181074630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119EB token=0x60119EB RVA=0x1074630"); }
    }

    [Token(Token = "0x17002BB9")]
    public float RelativeValue
    {
        [Token(Token = "0x60119EC")]
        [Address(RVA = "0x10747C0", Offset = "0x10731C0", VA = "0x1810747C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119EC token=0x60119EC RVA=0x10747C0"); }
    }

    [Token(Token = "0x60119ED")]
    [Address(RVA = "0x10747D0", Offset = "0x10731D0", VA = "0x1810747D0")]
    public RepairableComponent(Item item, IRepairableComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119ED token=0x60119ED RVA=0x10747D0");
    }

    [Token(Token = "0x60119EE")]
    [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__11_0()
    {
        // Reimplemented token=0x060119EE nativeRVA=0x8B9A90.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.MaxDurability;
    }

    [Token(Token = "0x60119EF")]
    [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__11_2()
    {
        // Reimplemented token=0x060119EF nativeRVA=0x8ADD10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Durability;
    }
}
