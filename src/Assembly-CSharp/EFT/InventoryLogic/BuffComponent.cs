// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D59")]
public sealed class BuffComponent : ItemComponent
{
    [Serializable]
    [Token(Token = "0x2002D5A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F4A3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F4A4")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__38_2;

        [Token(Token = "0x60118B5")]
        [Address(RVA = "0x1065CA0", Offset = "0x10646A0", VA = "0x181065CA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B5 token=0x60118B5 RVA=0x1065CA0");
        }

        [Token(Token = "0x60118B6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B6 token=0x60118B6 RVA=0x6C2000");
        }

        [Token(Token = "0x60118B7")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CUpdateModifiers_003Eb__38_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B7 token=0x60118B7 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x2002D5B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x400F4A5")]
        [FieldOffset(Offset = "0x10")]
        public int value;

        [Token(Token = "0x60118B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B8 token=0x60118B8 RVA=0x6C2000");
        }

        [Token(Token = "0x60118B9")]
        [Address(RVA = "0x1065D40", Offset = "0x1064740", VA = "0x181065D40")]
        internal float _003CUpdateModifiers_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B9 token=0x60118B9 RVA=0x1065D40");
        }

        [Token(Token = "0x60118BA")]
        [Address(RVA = "0x1065D50", Offset = "0x1064750", VA = "0x181065D50")]
        internal string _003CUpdateModifiers_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118BA token=0x60118BA RVA=0x1065D50");
        }
    }

    [Token(Token = "0x400F499")]
    private const float DURABILITY_THRESHOLD = 0.5f;

    [Token(Token = "0x400F49A")]
    [FieldOffset(Offset = "0x18")]
    private ERepairBuffType _buffType;

    [Token(Token = "0x400F49B")]
    [FieldOffset(Offset = "0x20")]
    private double _value;

    [Token(Token = "0x400F49C")]
    [FieldOffset(Offset = "0x28")]
    private double _thresholdDurability;

    [Token(Token = "0x400F49D")]
    [FieldOffset(Offset = "0x30")]
    private bool _isErrorIssues;

    [Token(Token = "0x400F49E")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("rarity")]
    [Diffable]
    public EBuffRarity Rarity;

    [Token(Token = "0x400F49F")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private EItemAttributeId BuffAttributeId__BackingField;

    [Token(Token = "0x400F4A0")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private double WeaponSpread__BackingField;

    [Token(Token = "0x400F4A1")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private double DamageReduction__BackingField;

    [Token(Token = "0x400F4A2")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private double MalfunctionProtections__BackingField;

    [Token(Token = "0x17002B31")]
    public bool IsActive
    {
        [Token(Token = "0x601189E")]
        [Address(RVA = "0x1064BE0", Offset = "0x10635E0", VA = "0x181064BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601189E token=0x601189E RVA=0x1064BE0"); }
    }

    [Token(Token = "0x17002B32")]
    public override bool Serialized
    {
        [Token(Token = "0x601189F")]
        [Address(RVA = "0x1064BE0", Offset = "0x10635E0", VA = "0x181064BE0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601189F token=0x601189F RVA=0x1064BE0"); }
    }

    [Token(Token = "0x17002B33")]
    [JsonProperty("buffType")]
    [Diffable]
    public ERepairBuffType BuffType
    {
        [Token(Token = "0x60118A0")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060118A0 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._buffType;
        }
        [Token(Token = "0x60118A1")]
        [Address(RVA = "0x1064C40", Offset = "0x1063640", VA = "0x181064C40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118A1 token=0x60118A1 RVA=0x1064C40"); }
    }

    [Token(Token = "0x17002B34")]
    [JsonProperty("value")]
    [Diffable]
    public double Value
    {
        [Token(Token = "0x60118A2")]
        [Address(RVA = "0xD45D90", Offset = "0xD44790", VA = "0x180D45D90")]
        get
        {
            // Reimplemented token=0x060118A2 nativeRVA=0xD45D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
        [Token(Token = "0x60118A3")]
        [Address(RVA = "0x1064C50", Offset = "0x1063650", VA = "0x181064C50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118A3 token=0x60118A3 RVA=0x1064C50"); }
    }

    [Token(Token = "0x17002B35")]
    [JsonProperty("thresholdDurability")]
    [Diffable]
    public double ThresholdDurability
    {
        [Token(Token = "0x60118A4")]
        [Address(RVA = "0x1064C60", Offset = "0x1063660", VA = "0x181064C60")]
        get
        {
            // Reimplemented token=0x060118A4 nativeRVA=0x1064C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._thresholdDurability;
        }
        [Token(Token = "0x60118A5")]
        [Address(RVA = "0x1064C70", Offset = "0x1063670", VA = "0x181064C70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118A5 token=0x60118A5 RVA=0x1064C70"); }
    }

    [Token(Token = "0x17002B36")]
    public EItemAttributeId BuffAttributeId
    {
        [Token(Token = "0x60118A6")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060118A6 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BuffAttributeId__BackingField;
        }
        [Token(Token = "0x60118A7")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060118A7 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BuffAttributeId__BackingField = value;
        }
    }

    [Token(Token = "0x17002B37")]
    public double WeaponSpread
    {
        [Token(Token = "0x60118A8")]
        [Address(RVA = "0xCE5AA0", Offset = "0xCE44A0", VA = "0x180CE5AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060118A8 nativeRVA=0xCE5AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponSpread__BackingField;
        }
        [Token(Token = "0x60118A9")]
        [Address(RVA = "0xCE5AB0", Offset = "0xCE44B0", VA = "0x180CE5AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060118A9 nativeRVA=0xCE5AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WeaponSpread__BackingField = value;
        }
    }

    [Token(Token = "0x17002B38")]
    public double DamageReduction
    {
        [Token(Token = "0x60118AA")]
        [Address(RVA = "0xCE5AC0", Offset = "0xCE44C0", VA = "0x180CE5AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060118AA nativeRVA=0xCE5AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DamageReduction__BackingField;
        }
        [Token(Token = "0x60118AB")]
        [Address(RVA = "0xCE5AD0", Offset = "0xCE44D0", VA = "0x180CE5AD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060118AB nativeRVA=0xCE5AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DamageReduction__BackingField = value;
        }
    }

    [Token(Token = "0x17002B39")]
    public double MalfunctionProtections
    {
        [Token(Token = "0x60118AC")]
        [Address(RVA = "0x1064C80", Offset = "0x1063680", VA = "0x181064C80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060118AC nativeRVA=0x1064C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MalfunctionProtections__BackingField;
        }
        [Token(Token = "0x60118AD")]
        [Address(RVA = "0x1064C90", Offset = "0x1063690", VA = "0x181064C90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060118AD nativeRVA=0x1064C90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MalfunctionProtections__BackingField = value;
        }
    }

    [Token(Token = "0x60118AE")]
    [Address(RVA = "0x1064CA0", Offset = "0x10636A0", VA = "0x181064CA0")]
    public BuffComponent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118AE token=0x60118AE RVA=0x1064CA0");
    }

    [Token(Token = "0x60118AF")]
    [Address(RVA = "0x1064D30", Offset = "0x1063730", VA = "0x181064D30")]
    public void DisableComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118AF token=0x60118AF RVA=0x1064D30");
    }

    [Token(Token = "0x60118B0")]
    [Address(RVA = "0x1064D70", Offset = "0x1063770", VA = "0x181064D70")]
    public void TryDisableComponent(float durability)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B0 token=0x60118B0 RVA=0x1064D70");
    }

    [Token(Token = "0x60118B1")]
    [Address(RVA = "0x1064E50", Offset = "0x1063850", VA = "0x181064E50")]
    private void UpdateModifiers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B1 token=0x60118B1 RVA=0x1064E50");
    }

    [Token(Token = "0x60118B2")]
    [Address(RVA = "0x1065610", Offset = "0x1064010", VA = "0x181065610")]
    private void ResetEnhancedAttribute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B2 token=0x60118B2 RVA=0x1065610");
    }

    [Token(Token = "0x60118B3")]
    [Address(RVA = "0x1065910", Offset = "0x1064310", VA = "0x181065910")]
    private void UpdateEnhancedAttribute(RepairBuffAttribute buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B3 token=0x60118B3 RVA=0x1065910");
    }

    [Token(Token = "0x60118B4")]
    [Address(RVA = "0x1065C80", Offset = "0x1064680", VA = "0x181065C80")]
    private bool TryGetEnhancedAttributeId(EItemAttributeId buffAttributeId, out EItemAttributeId enhancedAttributeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118B4 token=0x60118B4 RVA=0x1065C80");
    }
}
