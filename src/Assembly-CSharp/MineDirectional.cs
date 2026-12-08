// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000876")]
public class MineDirectional : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x2000877")]
    public class MineDirectionSerializer
    {
        [Token(Token = "0x4003120")]
        [FieldOffset(Offset = "0x10")]
        private ArrayPool<byte> _serializationPool;

        [Token(Token = "0x6003C01")]
        [Address(RVA = "0x1CC3000", Offset = "0x1CC1A00", VA = "0x181CC3000")]
        public MineDirectionSerializer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C01 token=0x6003C01 RVA=0x1CC3000");
        }

        [Token(Token = "0x6003C02")]
        [Address(RVA = "0x1CC30F0", Offset = "0x1CC1AF0", VA = "0x181CC30F0")]
        public byte[] Serialize(MineDirectional mineDirectional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C02 token=0x6003C02 RVA=0x1CC30F0");
        }

        [Token(Token = "0x6003C03")]
        [Address(RVA = "0x1CC3270", Offset = "0x1CC1C70", VA = "0x181CC3270")]
        public static Vector3 Deserialize(byte[] data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C03 token=0x6003C03 RVA=0x1CC3270");
        }
    }

    [Serializable]
    [Token(Token = "0x2000878")]
    public struct MineSettings : IExplosiveItem
    {
        [Token(Token = "0x4003121")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private Vector3 _blindness;

        [Token(Token = "0x4003122")]
        [FieldOffset(Offset = "0xC")]
        [SerializeField]
        private Vector3 _contusion;

        [Token(Token = "0x4003123")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Vector3 _armorDistanceDistanceDamage;

        [Token(Token = "0x4003124")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        private float _minExplosionDistance;

        [Token(Token = "0x4003125")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private float _maxExplosionDistance;

        [Token(Token = "0x4003126")]
        [FieldOffset(Offset = "0x2C")]
        [SerializeField]
        private int _fragmentsCount;

        [Token(Token = "0x4003127")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private float _strength;

        [Token(Token = "0x4003128")]
        [FieldOffset(Offset = "0x38")]
        [SerializeField]
        private string _tag;

        [Token(Token = "0x4003129")]
        [FieldOffset(Offset = "0x40")]
        [SerializeField]
        private float _armorDamage;

        [Token(Token = "0x400312A")]
        [FieldOffset(Offset = "0x44")]
        [SerializeField]
        private float _staminaBurnRate;

        [Token(Token = "0x400312B")]
        [FieldOffset(Offset = "0x48")]
        [SerializeField]
        private float _penetrationPower;

        [Token(Token = "0x400312C")]
        [FieldOffset(Offset = "0x50")]
        [SerializeField]
        private string _fragmentType;

        [Token(Token = "0x400312D")]
        [FieldOffset(Offset = "0x58")]
        [SerializeField]
        private string _fxName;

        [Token(Token = "0x400312E")]
        [FieldOffset(Offset = "0x60")]
        [SerializeField]
        private WildSpawnType _ignoreRole;

        [Token(Token = "0x400312F")]
        [FieldOffset(Offset = "0x64")]
        [SerializeField]
        private float _directionalDamageAngle;

        [Token(Token = "0x4003130")]
        [FieldOffset(Offset = "0x68")]
        [SerializeField]
        private float _directionalDamageMultiplier;

        [Token(Token = "0x4003131")]
        [FieldOffset(Offset = "0x6C")]
        [CompilerGenerated]
        private readonly bool IsDummy__BackingField;

        [Token(Token = "0x170009AB")]
        public WildSpawnType IgnoreRole
        {
            [Token(Token = "0x6003C04")]
            [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C04 token=0x6003C04 RVA=0x73A000"); }
        }

        [Token(Token = "0x170009AC")]
        public float ArmorDamage
        {
            [Token(Token = "0x6003C05")]
            [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C05 token=0x6003C05 RVA=0x715F40"); }
        }

        [Token(Token = "0x170009AD")]
        public float StaminaBurnRate
        {
            [Token(Token = "0x6003C06")]
            [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C06 token=0x6003C06 RVA=0xE16DA0"); }
        }

        [Token(Token = "0x170009AE")]
        public float PenetrationPower
        {
            [Token(Token = "0x6003C07")]
            [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C07 token=0x6003C07 RVA=0xCCD1F0"); }
        }

        [Token(Token = "0x170009AF")]
        public string FXName
        {
            [Token(Token = "0x6003C08")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C08 token=0x6003C08 RVA=0x722750"); }
        }

        [Token(Token = "0x170009B0")]
        public Vector3 Blindness
        {
            [Token(Token = "0x6003C09")]
            [Address(RVA = "0xBE4030", Offset = "0xBE2A30", VA = "0x180BE4030", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C09 token=0x6003C09 RVA=0xBE4030"); }
        }

        [Token(Token = "0x170009B1")]
        public Vector3 Contusion
        {
            [Token(Token = "0x6003C0A")]
            [Address(RVA = "0xE91BF0", Offset = "0xE905F0", VA = "0x180E91BF0", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C0A token=0x6003C0A RVA=0xE91BF0"); }
        }

        [Token(Token = "0x170009B2")]
        public Vector3 ArmorDistanceDistanceDamage
        {
            [Token(Token = "0x6003C0B")]
            [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C0B token=0x6003C0B RVA=0xE833D0"); }
        }

        [Token(Token = "0x170009B3")]
        public float MinExplosionDistance
        {
            [Token(Token = "0x6003C0C")]
            [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C0C token=0x6003C0C RVA=0x8CD1E0"); }
        }

        [Token(Token = "0x170009B4")]
        public float MaxExplosionDistance
        {
            [Token(Token = "0x6003C0D")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "8")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C0D token=0x6003C0D RVA=0x8BCB50"); }
        }

        [Token(Token = "0x170009B5")]
        public int FragmentsCount
        {
            [Token(Token = "0x6003C0E")]
            [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C0E token=0x6003C0E RVA=0x871A50"); }
        }

        [Token(Token = "0x170009B6")]
        public float GetStrength
        {
            [Token(Token = "0x6003C0F")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C0F token=0x6003C0F RVA=0x8AF510"); }
        }

        [Token(Token = "0x170009B7")]
        public float GetDirectionalDamageAngle
        {
            [Token(Token = "0x6003C10")]
            [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C10 token=0x6003C10 RVA=0x78D420"); }
        }

        [Token(Token = "0x170009B8")]
        public float GetDirectionalDamageMultiplier
        {
            [Token(Token = "0x6003C11")]
            [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C11 token=0x6003C11 RVA=0xBE6AB0"); }
        }

        [Token(Token = "0x170009B9")]
        public string Tag
        {
            [Token(Token = "0x6003C12")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C12 token=0x6003C12 RVA=0x72C150"); }
        }

        [Token(Token = "0x170009BA")]
        public string FragmentType
        {
            [Token(Token = "0x6003C14")]
            [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C14 token=0x6003C14 RVA=0x7226E0"); }
        }

        [Token(Token = "0x170009BB")]
        public readonly bool IsDummy
        {
            [Token(Token = "0x6003C15")]
            [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80", Slot = "12")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C15 token=0x6003C15 RVA=0x8F0E80"); }
        }

        [Token(Token = "0x6003C13")]
        [Address(RVA = "0x1CC3400", Offset = "0x1CC1E00", VA = "0x181CC3400", Slot = "11")]
        public Ammo CreateFragment()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C13 token=0x6003C13 RVA=0x1CC3400");
        }
    }

    [Token(Token = "0x400311B")]
    [FieldOffset(Offset = "0x0")]
    private static int GlobalFragmentNumber;

    [Token(Token = "0x400311C")]
    [FieldOffset(Offset = "0x8")]
    public static List<MineDirectional> Mines;

    [Token(Token = "0x400311D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private MineSettings _mineData;

    [Token(Token = "0x400311E")]
    [FieldOffset(Offset = "0x90")]
    private bool _cleared;

    [Token(Token = "0x400311F")]
    [FieldOffset(Offset = "0x91")]
    private bool _exploded;

    [Token(Token = "0x170009A8")]
    private static IBallisticsCalculator Calculator
    {
        [Token(Token = "0x6003BF1")]
        [Address(RVA = "0x1CC1F40", Offset = "0x1CC0940", VA = "0x181CC1F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF1 token=0x6003BF1 RVA=0x1CC1F40"); }
    }

    [Token(Token = "0x170009A9")]
    public string Tag
    {
        [Token(Token = "0x6003BF2")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF2 token=0x6003BF2 RVA=0x722750"); }
    }

    [Token(Token = "0x170009AA")]
    public string Description
    {
        [Token(Token = "0x6003BF3")]
        [Address(RVA = "0x1CC1FD0", Offset = "0x1CC09D0", VA = "0x181CC1FD0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF3 token=0x6003BF3 RVA=0x1CC1FD0"); }
    }

    [Token(Token = "0x6003BF4")]
    [Address(RVA = "0x1CC2010", Offset = "0x1CC0A10", VA = "0x181CC2010")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF4 token=0x6003BF4 RVA=0x1CC2010");
    }

    [Token(Token = "0x6003BF5")]
    [Address(RVA = "0x1CC20D0", Offset = "0x1CC0AD0", VA = "0x181CC20D0")]
    private bool ShouldIgnorePlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF5 token=0x6003BF5 RVA=0x1CC20D0");
    }

    [Token(Token = "0x6003BF6")]
    [Address(RVA = "0x1CC22B0", Offset = "0x1CC0CB0", VA = "0x181CC22B0", Slot = "4")]
    public void OnTriggerEnter(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF6 token=0x6003BF6 RVA=0x1CC22B0");
    }

    [Token(Token = "0x6003BF7")]
    [Address(RVA = "0x1CC2360", Offset = "0x1CC0D60", VA = "0x181CC2360")]
    private bool ShouldIgnore(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF7 token=0x6003BF7 RVA=0x1CC2360");
    }

    [Token(Token = "0x6003BF8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnTriggerExit(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF8 token=0x6003BF8 RVA=0x6C2000");
    }

    [Token(Token = "0x6003BF9")]
    [Address(RVA = "0x1CC25B0", Offset = "0x1CC0FB0", VA = "0x181CC25B0")]
    public void SetArmed(bool isArmed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BF9 token=0x6003BF9 RVA=0x1CC25B0");
    }

    [Token(Token = "0x6003BFA")]
    [Address(RVA = "0x1CC25C0", Offset = "0x1CC0FC0", VA = "0x181CC25C0")]
    public void Explosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BFA token=0x6003BFA RVA=0x1CC25C0");
    }

    [Token(Token = "0x6003BFB")]
    [Address(RVA = "0x1CC2BF0", Offset = "0x1CC15F0", VA = "0x181CC2BF0")]
    private void Explosion(MineSettings mineData, Vector3 explosionPosition, IBallisticsCalculator ballisticsCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BFB token=0x6003BFB RVA=0x1CC2BF0");
    }

    [Token(Token = "0x6003BFC")]
    [Address(RVA = "0x1CC2E40", Offset = "0x1CC1840", VA = "0x181CC2E40")]
    private DamageInfo GetDamageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BFC token=0x6003BFC RVA=0x1CC2E40");
    }

    [Token(Token = "0x6003BFD")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public MineDirectional()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BFD token=0x6003BFD RVA=0x6C3700");
    }

    [Token(Token = "0x6003BFE")]
    [Address(RVA = "0x1CC2F20", Offset = "0x1CC1920", VA = "0x181CC2F20")]
    static MineDirectional()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BFE token=0x6003BFE RVA=0x1CC2F20");
    }

    [Token(Token = "0x6003BFF")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BFF token=0x6003BFF RVA=0x8209B0");
    }

    [Token(Token = "0x6003C00")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C00 token=0x6003C00 RVA=0x820A50");
    }
}
