// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DAE")]
public class SideEffectComponent : StimulatorBuffsComponent, IResourceComponent, IItemComponent, IRelativeComponent
{
    [Serializable]
    [Token(Token = "0x2002DAF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F563")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F564")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<ItemAttribute> _003C_003E9__3_0;

        [Token(Token = "0x400F565")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EffectsSettings.StimulatorSettings.StimulatorBuffSettings, bool> _003C_003E9__9_0;

        [Token(Token = "0x400F566")]
        [FieldOffset(Offset = "0x18")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__9_2;

        [Token(Token = "0x6011A02")]
        [Address(RVA = "0x10761A0", Offset = "0x1074BA0", VA = "0x1810761A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A02 token=0x6011A02 RVA=0x10761A0");
        }

        [Token(Token = "0x6011A03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A03 token=0x6011A03 RVA=0x6C2000");
        }

        [Token(Token = "0x6011A04")]
        [Address(RVA = "0x1076240", Offset = "0x1074C40", VA = "0x181076240")]
        internal bool _003Cset_Value_003Eb__3_0(ItemAttribute attribute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A04 token=0x6011A04 RVA=0x1076240");
        }

        [Token(Token = "0x6011A05")]
        [Address(RVA = "0x1076290", Offset = "0x1074C90", VA = "0x181076290")]
        internal bool _003C_002Ector_003Eb__9_0(EffectsSettings.StimulatorSettings.StimulatorBuffSettings x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A05 token=0x6011A05 RVA=0x1076290");
        }

        [Token(Token = "0x6011A06")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__9_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A06 token=0x6011A06 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F561")]
    [FieldOffset(Offset = "0x20")]
    private float _value;

    [Token(Token = "0x400F562")]
    [FieldOffset(Offset = "0x28")]
    private readonly IPoisonComponentTemplate _template;

    [Token(Token = "0x17002BBA")]
    [Diffable]
    public float Value
    {
        [Token(Token = "0x60119FB")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "7")]
        get
        {
            // Reimplemented token=0x060119FB nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
        [Token(Token = "0x60119FC")]
        [Address(RVA = "0x10756F0", Offset = "0x10740F0", VA = "0x1810756F0", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119FC token=0x60119FC RVA=0x10756F0"); }
    }

    [Token(Token = "0x17002BBB")]
    public float MaxResource
    {
        [Token(Token = "0x60119FD")]
        [Address(RVA = "0x1075920", Offset = "0x1074320", VA = "0x181075920", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119FD token=0x60119FD RVA=0x1075920"); }
    }

    [Token(Token = "0x17002BBC")]
    public float RelativeValue
    {
        [Token(Token = "0x60119FE")]
        [Address(RVA = "0x1075970", Offset = "0x1074370", VA = "0x181075970", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119FE token=0x60119FE RVA=0x1075970"); }
    }

    [Token(Token = "0x17002BBD")]
    public bool IsEmpty
    {
        [Token(Token = "0x6011A00")]
        [Address(RVA = "0x1075FA0", Offset = "0x10749A0", VA = "0x181075FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A00 token=0x6011A00 RVA=0x1075FA0"); }
    }

    [Token(Token = "0x60119FF")]
    [Address(RVA = "0x10759E0", Offset = "0x10743E0", VA = "0x1810759E0")]
    public SideEffectComponent(Item item, IPoisonComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119FF token=0x60119FF RVA=0x10759E0");
    }

    [Token(Token = "0x6011A01")]
    [Address(RVA = "0x1076090", Offset = "0x1074A90", VA = "0x181076090")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__9_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A01 token=0x6011A01 RVA=0x1076090");
    }
}
