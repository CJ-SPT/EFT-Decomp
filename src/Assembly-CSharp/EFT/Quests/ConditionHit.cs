// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20041B8")]
[Obfuscation(Exclude = true)]
public class ConditionHit : Condition
{
    [Token(Token = "0x20041B9")]
    private enum EHitTagTypes
    {
        [Token(Token = "0x401550B")]
        Target,

        [Token(Token = "0x401550C")]
        Distance,

        [Token(Token = "0x401550D")]
        Weapon,

        [Token(Token = "0x401550E")]
        WeaponType,

        [Token(Token = "0x401550F")]
        BodyPart,

        [Token(Token = "0x4015510")]
        OneSession,

        [Token(Token = "0x4015511")]
        BotRole,
    }

    [Serializable]
    [Token(Token = "0x20041BA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015512")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015513")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__20_0;

        [Token(Token = "0x6019068")]
        [Address(RVA = "0x19DC3A0", Offset = "0x19DADA0", VA = "0x1819DC3A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019068 token=0x6019068 RVA=0x19DC3A0");
        }

        [Token(Token = "0x6019069")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019069 token=0x6019069 RVA=0x6C2000");
        }

        [Token(Token = "0x601906A")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CGenerateFormattedDescription_003Eb__20_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601906A token=0x601906A RVA=0x1455930");
        }
    }

    [Token(Token = "0x20041BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4015514")]
        [FieldOffset(Offset = "0x10")]
        public string localeKey;

        [Token(Token = "0x601906B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601906B token=0x601906B RVA=0x6C2000");
        }

        [Token(Token = "0x601906C")]
        [Address(RVA = "0x19DC440", Offset = "0x19DAE40", VA = "0x1819DC440")]
        internal string _003CGenerateFormattedDescription_003Eb__1(EBodyPart x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601906C token=0x601906C RVA=0x19DC440");
        }
    }

    [Token(Token = "0x40154FB")]
    [FieldOffset(Offset = "0xE0")]
    public string target;

    [Token(Token = "0x40154FC")]
    [FieldOffset(Offset = "0xE8")]
    public ConditionComparer distance;

    [Token(Token = "0x40154FD")]
    [FieldOffset(Offset = "0xF0")]
    public string[] weapon;

    [Token(Token = "0x40154FE")]
    [FieldOffset(Offset = "0xF8")]
    public string[] weaponCaliber;

    [Token(Token = "0x40154FF")]
    [FieldOffset(Offset = "0x100")]
    public string[] weaponCategories;

    [Token(Token = "0x4015500")]
    [FieldOffset(Offset = "0x108")]
    public string[][] weaponModsInclusive;

    [Token(Token = "0x4015501")]
    [FieldOffset(Offset = "0x110")]
    public string[][] weaponModsExclusive;

    [Token(Token = "0x4015502")]
    [FieldOffset(Offset = "0x118")]
    public EBodyPart[] bodyPart;

    [Token(Token = "0x4015503")]
    [FieldOffset(Offset = "0x120")]
    public string[] savageRole;

    [Token(Token = "0x4015504")]
    [FieldOffset(Offset = "0x128")]
    public ConditionTimeComparer daytime;

    [Token(Token = "0x4015505")]
    [FieldOffset(Offset = "0x130")]
    public bool resetOnSessionEnd;

    [Token(Token = "0x4015506")]
    [FieldOffset(Offset = "0x138")]
    public string[][] enemyEquipmentInclusive;

    [Token(Token = "0x4015507")]
    [FieldOffset(Offset = "0x140")]
    public string[][] enemyEquipmentExclusive;

    [Token(Token = "0x4015508")]
    [FieldOffset(Offset = "0x148")]
    public BodyPartsWithEffects[] enemyHealthEffects;

    [Token(Token = "0x4015509")]
    [FieldOffset(Offset = "0x150")]
    public string[] enemyHealthBuffs;

    [Token(Token = "0x17003E87")]
    protected virtual string LocalizationKey
    {
        [Token(Token = "0x6019064")]
        [Address(RVA = "0x19DB890", Offset = "0x19DA290", VA = "0x1819DB890", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019064 token=0x6019064 RVA=0x19DB890"); }
    }

    [Token(Token = "0x17003E88")]
    public override string FormattedDescription
    {
        [Token(Token = "0x6019065")]
        [Address(RVA = "0x19DB8D0", Offset = "0x19DA2D0", VA = "0x1819DB8D0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019065 token=0x6019065 RVA=0x19DB8D0"); }
    }

    [Token(Token = "0x6019066")]
    [Address(RVA = "0x19DB8F0", Offset = "0x19DA2F0", VA = "0x1819DB8F0")]
    private string GenerateFormattedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019066 token=0x6019066 RVA=0x19DB8F0");
    }

    [Token(Token = "0x6019067")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019067 token=0x6019067 RVA=0x19D0F40");
    }
}
