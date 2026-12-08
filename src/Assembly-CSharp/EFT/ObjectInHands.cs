// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.AssetsManager;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B84")]
public class ObjectInHands : IPoolComponent
{
    [Token(Token = "0x400A01B")]
    [FieldOffset(Offset = "0x10")]
    protected WeaponPrefab _weaponPrefab;

    [Token(Token = "0x400A01C")]
    [FieldOffset(Offset = "0x18")]
    protected EPointOfView _pointOfView;

    [Token(Token = "0x400A01D")]
    [FieldOffset(Offset = "0x1C")]
    protected bool _isYourPlayer;

    [Token(Token = "0x400A01E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ProceduralWeaponAnimation ProceduralWeaponAnimation__BackingField;

    [Token(Token = "0x400A01F")]
    [FieldOffset(Offset = "0x28")]
    protected ContainerCollectionView ContainerCollectionView;

    [Token(Token = "0x400A020")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool enabled__BackingField;

    [Token(Token = "0x17001AEB")]
    public WeaponPrefab WeaponPrefab
    {
        [Token(Token = "0x600B425")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600B425 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponPrefab;
        }
    }

    [Token(Token = "0x17001AEC")]
    public ProceduralWeaponAnimation ProceduralWeaponAnimation
    {
        [Token(Token = "0x600B426")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B426 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProceduralWeaponAnimation__BackingField;
        }
        [Token(Token = "0x600B427")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B427 token=0x600B427 RVA=0x710A20"); }
    }

    [Token(Token = "0x17001AED")]
    public virtual bool enabled
    {
        [Token(Token = "0x600B430")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B430 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.enabled__BackingField;
        }
        [Token(Token = "0x600B431")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60", Slot = "20")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B431 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.enabled__BackingField = value;
        }
    }

    [Token(Token = "0x600B428")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "11")]
    public virtual void OnCreatePoolObjectInit(WeaponPrefab weaponPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B428 token=0x600B428 RVA=0x700780");
    }

    [Token(Token = "0x600B429")]
    [Address(RVA = "0x85FFC0", Offset = "0x85E9C0", VA = "0x18085FFC0", Slot = "12")]
    public virtual void AfterGetFromPoolInit(
        ProceduralWeaponAnimation proceduralWeaponAnimation,
        ContainerCollectionView containerCollectionView,
        bool isYourPlayer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B429 token=0x600B429 RVA=0x85FFC0");
    }

    [Token(Token = "0x600B42A")]
    [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760", Slot = "13")]
    public virtual void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B42A token=0x600B42A RVA=0x7D6760");
    }

    [Token(Token = "0x600B42B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public virtual void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B42B token=0x600B42B RVA=0x6C2000");
    }

    [Token(Token = "0x600B42C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public virtual void OnCreatePoolObject(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B42C token=0x600B42C RVA=0x6C2000");
    }

    [Token(Token = "0x600B42D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public virtual void OnGetFromPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B42D token=0x600B42D RVA=0x6C2000");
    }

    [Token(Token = "0x600B42E")]
    [Address(RVA = "0x860080", Offset = "0x85EA80", VA = "0x180860080", Slot = "17")]
    public virtual void OnReturnToPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B42E token=0x600B42E RVA=0x860080");
    }

    [Token(Token = "0x600B42F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public virtual void InheritRoleModelData(IPoolComponent roleModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B42F token=0x600B42F RVA=0x6C2000");
    }

    [Token(Token = "0x600B432")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public virtual void OnWeaponInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B432 token=0x600B432 RVA=0x6C2000");
    }

    [Token(Token = "0x600B433")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ObjectInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B433 token=0x600B433 RVA=0x6C2000");
    }
}
