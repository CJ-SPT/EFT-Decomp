// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling;

[Token(Token = "0x2001625")]
public class ArtilleryProjectileExplosiveItem : IExplosiveItem
{
    [Token(Token = "0x40084DA")]
    [FieldOffset(Offset = "0x0")]
    private static string ARTILLERY_FRAGMENT_TEMPLATE_ID;

    [Token(Token = "0x40084DB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly bool IsDummy__BackingField;

    [Token(Token = "0x40084DC")]
    [FieldOffset(Offset = "0x14")]
    private Vector3 _blindness;

    [Token(Token = "0x40084DD")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _contusion;

    [Token(Token = "0x40084DE")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _armorDistanceDistanceDamage;

    [Token(Token = "0x40084DF")]
    [FieldOffset(Offset = "0x38")]
    private float _deadlyDistance;

    [Token(Token = "0x40084E0")]
    [FieldOffset(Offset = "0x3C")]
    private float _minExplosionDistance;

    [Token(Token = "0x40084E1")]
    [FieldOffset(Offset = "0x40")]
    private float _maxExplosionDistance;

    [Token(Token = "0x40084E2")]
    [FieldOffset(Offset = "0x44")]
    private int _fragmentsCount;

    [Token(Token = "0x40084E3")]
    [FieldOffset(Offset = "0x48")]
    private float _strength;

    [Token(Token = "0x40084E4")]
    [FieldOffset(Offset = "0x50")]
    private string _tag;

    [Token(Token = "0x40084E5")]
    [FieldOffset(Offset = "0x58")]
    private float _armorDamage;

    [Token(Token = "0x40084E6")]
    [FieldOffset(Offset = "0x5C")]
    private float _staminaBurnRate;

    [Token(Token = "0x40084E7")]
    [FieldOffset(Offset = "0x60")]
    private float _penetrationPower;

    [Token(Token = "0x40084E8")]
    [FieldOffset(Offset = "0x68")]
    private string _fragmentType;

    [Token(Token = "0x40084E9")]
    [FieldOffset(Offset = "0x70")]
    private string _fxName;

    [Token(Token = "0x40084EA")]
    [FieldOffset(Offset = "0x78")]
    private WildSpawnType _ignoreRole;

    [Token(Token = "0x40084EB")]
    [FieldOffset(Offset = "0x7C")]
    private float _directionalDamageAngle;

    [Token(Token = "0x40084EC")]
    [FieldOffset(Offset = "0x80")]
    private float _directionalDamageMultiplier;

    [Token(Token = "0x40084ED")]
    [FieldOffset(Offset = "0x84")]
    private float _maxShakeEffectDistance;

    [Token(Token = "0x40084EE")]
    [FieldOffset(Offset = "0x88")]
    private float _shakeEffectExponentValue;

    [Token(Token = "0x40084EF")]
    [FieldOffset(Offset = "0x90")]
    private CustomExplosionShakeSettings _customExplosionShakeSettings;

    [Token(Token = "0x170014B5")]
    public Vector3 Blindness
    {
        [Token(Token = "0x6008E36")]
        [Address(RVA = "0xE7E5C0", Offset = "0xE7CFC0", VA = "0x180E7E5C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E36 token=0x6008E36 RVA=0xE7E5C0"); }
    }

    [Token(Token = "0x170014B6")]
    public Vector3 Contusion
    {
        [Token(Token = "0x6008E37")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E37 token=0x6008E37 RVA=0xBC81E0"); }
    }

    [Token(Token = "0x170014B7")]
    public Vector3 ArmorDistanceDistanceDamage
    {
        [Token(Token = "0x6008E38")]
        [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E38 token=0x6008E38 RVA=0xE3D2E0"); }
    }

    [Token(Token = "0x170014B8")]
    public float DeadlyDistance
    {
        [Token(Token = "0x6008E39")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06008E39 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._deadlyDistance;
        }
    }

    [Token(Token = "0x170014B9")]
    public float MinExplosionDistance
    {
        [Token(Token = "0x6008E3A")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "7")]
        get
        {
            // Reimplemented token=0x06008E3A nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minExplosionDistance;
        }
    }

    [Token(Token = "0x170014BA")]
    public float MaxExplosionDistance
    {
        [Token(Token = "0x6008E3B")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "8")]
        get
        {
            // Reimplemented token=0x06008E3B nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxExplosionDistance;
        }
    }

    [Token(Token = "0x170014BB")]
    public int FragmentsCount
    {
        [Token(Token = "0x6008E3C")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0", Slot = "9")]
        get
        {
            // Reimplemented token=0x06008E3C nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fragmentsCount;
        }
    }

    [Token(Token = "0x170014BC")]
    public float GetStrength
    {
        [Token(Token = "0x6008E3D")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06008E3D nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._strength;
        }
    }

    [Token(Token = "0x170014BD")]
    public string FragmentType
    {
        [Token(Token = "0x6008E3E")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06008E3E nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fragmentType;
        }
    }

    [Token(Token = "0x170014BE")]
    public float ArmorDamage
    {
        [Token(Token = "0x6008E3F")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06008E3F nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._armorDamage;
        }
    }

    [Token(Token = "0x170014BF")]
    public float StaminaBurnRate
    {
        [Token(Token = "0x6008E40")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06008E40 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._staminaBurnRate;
        }
    }

    [Token(Token = "0x170014C0")]
    public float PenetrationPower
    {
        [Token(Token = "0x6008E41")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06008E41 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._penetrationPower;
        }
    }

    [Token(Token = "0x170014C1")]
    public float GetDirectionalDamageAngle
    {
        [Token(Token = "0x6008E42")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x06008E42 nativeRVA=0xBE6AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._directionalDamageAngle;
        }
    }

    [Token(Token = "0x170014C2")]
    public float GetDirectionalDamageMultiplier
    {
        [Token(Token = "0x6008E43")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x06008E43 nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._directionalDamageMultiplier;
        }
    }

    [Token(Token = "0x170014C3")]
    public float MaxShakeEffectDistance
    {
        [Token(Token = "0x6008E44")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x06008E44 nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxShakeEffectDistance;
        }
    }

    [Token(Token = "0x170014C4")]
    public float ShakeEffectExponentValue
    {
        [Token(Token = "0x6008E45")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get
        {
            // Reimplemented token=0x06008E45 nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shakeEffectExponentValue;
        }
    }

    [Token(Token = "0x170014C5")]
    public CustomExplosionShakeSettings CustomExplosionShakeSettings
    {
        [Token(Token = "0x6008E46")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06008E46 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._customExplosionShakeSettings;
        }
    }

    [Token(Token = "0x170014C6")]
    public bool IsDummy
    {
        [Token(Token = "0x6008E48")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008E48 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDummy__BackingField;
        }
    }

    [Token(Token = "0x6008E47")]
    [Address(RVA = "0x247DF00", Offset = "0x247C900", VA = "0x18247DF00", Slot = "11")]
    public Ammo CreateFragment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E47 token=0x6008E47 RVA=0x247DF00");
    }

    [Token(Token = "0x6008E49")]
    [Address(RVA = "0x247E1D0", Offset = "0x247CBD0", VA = "0x18247E1D0")]
    public void SetExplosiveItemParams(ArtilleryProjectileExplosionParams explosiveParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E49 token=0x6008E49 RVA=0x247E1D0");
    }

    [Token(Token = "0x6008E4A")]
    [Address(RVA = "0x247E3B0", Offset = "0x247CDB0", VA = "0x18247E3B0")]
    public ArtilleryProjectileExplosiveItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E4A token=0x6008E4A RVA=0x247E3B0");
    }

    [Token(Token = "0x6008E4B")]
    [Address(RVA = "0x247E430", Offset = "0x247CE30", VA = "0x18247E430")]
    static ArtilleryProjectileExplosiveItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E4B token=0x6008E4B RVA=0x247E430");
    }
}
