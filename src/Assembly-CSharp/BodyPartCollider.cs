// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.GameRandoms;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000779")]
public class BodyPartCollider : BallisticCollider
{
    [Token(Token = "0x200077A")]
    public interface IObserverToPlayerBridge
    {
        [Token(Token = "0x170008FB")]
        IPlayer iPlayer
        {
            [Token(Token = "0x60035F4")]
            get;
        }

        [Token(Token = "0x170008FC")]
        float WorldTime
        {
            [Token(Token = "0x60035F5")]
            get;
        }

        [Token(Token = "0x170008FD")]
        bool UsingSimplifiedSkeleton
        {
            [Token(Token = "0x60035F6")]
            get;
        }

        [Token(Token = "0x60035F7")]
        PlayerHitInfo ApplyShot(
            DamageInfo damageInfo,
            EBodyPart bodyPart,
            EBodyPartColliderType bodyPartCollider,
            EArmorPlateCollider armorPlateCollider,
            ShotId shotId
        );

        [Token(Token = "0x60035F8")]
        void ApplyDamageInfo(DamageInfo damageInfo, EBodyPart bodyPartType, EBodyPartColliderType bodyPartCollider, float absorbed);

        [Token(Token = "0x60035F9")]
        bool TryGetArmorResistData(BodyPartCollider bodyPart, float penetrationPower, out ArmorResistanceData armorResistanceData);

        [Token(Token = "0x60035FA")]
        bool SetShotStatus(BodyPartCollider bodypart, Shot shot, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection);

        [Token(Token = "0x60035FB")]
        bool CheckArmorHitByDirection(BodyPartCollider bodypart, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection);

        [Token(Token = "0x60035FC")]
        bool IsShotDeflectedByHeavyArmor(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, int shotSeed);
    }

    [Token(Token = "0x200077B")]
    protected class PlayerBridge : IObserverToPlayerBridge
    {
        [Token(Token = "0x4002C4E")]
        [FieldOffset(Offset = "0x10")]
        private Player _player;

        [Token(Token = "0x170008FE")]
        public IPlayer iPlayer
        {
            [Token(Token = "0x60035FD")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035FD token=0x60035FD RVA=0x747140"); }
        }

        [Token(Token = "0x170008FF")]
        public float WorldTime
        {
            [Token(Token = "0x60035FE")]
            [Address(RVA = "0x1C41680", Offset = "0x1C40080", VA = "0x181C41680", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035FE token=0x60035FE RVA=0x1C41680"); }
        }

        [Token(Token = "0x17000900")]
        public bool UsingSimplifiedSkeleton
        {
            [Token(Token = "0x60035FF")]
            [Address(RVA = "0x1C41700", Offset = "0x1C40100", VA = "0x181C41700", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035FF token=0x60035FF RVA=0x1C41700"); }
        }

        [Token(Token = "0x6003600")]
        [Address(RVA = "0x1C41720", Offset = "0x1C40120", VA = "0x181C41720", Slot = "7")]
        public PlayerHitInfo ApplyShot(
            DamageInfo damageInfo,
            EBodyPart bodyPart,
            EBodyPartColliderType bodyPartCollider,
            EArmorPlateCollider armorPlateCollider,
            ShotId shotId
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003600 token=0x6003600 RVA=0x1C41720");
        }

        [Token(Token = "0x6003601")]
        [Address(RVA = "0x1C41800", Offset = "0x1C40200", VA = "0x181C41800", Slot = "8")]
        public void ApplyDamageInfo(DamageInfo damageInfo, EBodyPart bodyPartType, EBodyPartColliderType bodyPartCollider, float absorbed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003601 token=0x6003601 RVA=0x1C41800");
        }

        [Token(Token = "0x6003602")]
        [Address(RVA = "0x1C418D0", Offset = "0x1C402D0", VA = "0x181C418D0", Slot = "9")]
        public bool TryGetArmorResistData(BodyPartCollider bodyPart, float penetrationPower, out ArmorResistanceData armorResistanceData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003602 token=0x6003602 RVA=0x1C418D0");
        }

        [Token(Token = "0x6003603")]
        [Address(RVA = "0x1C41900", Offset = "0x1C40300", VA = "0x181C41900", Slot = "10")]
        public bool SetShotStatus(BodyPartCollider bodypart, Shot shot, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003603 token=0x6003603 RVA=0x1C41900");
        }

        [Token(Token = "0x6003604")]
        [Address(RVA = "0x1C41990", Offset = "0x1C40390", VA = "0x181C41990", Slot = "11")]
        public bool CheckArmorHitByDirection(BodyPartCollider bodypart, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003604 token=0x6003604 RVA=0x1C41990");
        }

        [Token(Token = "0x6003605")]
        [Address(RVA = "0x1C419B0", Offset = "0x1C403B0", VA = "0x181C419B0", Slot = "12")]
        public bool IsShotDeflectedByHeavyArmor(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, int shotSeed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003605 token=0x6003605 RVA=0x1C419B0");
        }

        [Token(Token = "0x6003606")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public PlayerBridge(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003606 token=0x6003606 RVA=0x700780");
        }
    }

    [Token(Token = "0x200077C")]
    protected class ObserverBridge : IObserverToPlayerBridge
    {
        [Token(Token = "0x4002C4F")]
        [FieldOffset(Offset = "0x10")]
        private ObservedPlayerView _observedPlayer;

        [Token(Token = "0x4002C50")]
        [FieldOffset(Offset = "0x18")]
        private PrecalculatedFloatRandoms _heavyVestsDeflectRandoms;

        [Token(Token = "0x17000901")]
        public IPlayer iPlayer
        {
            [Token(Token = "0x6003607")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003607 token=0x6003607 RVA=0x747140"); }
        }

        [Token(Token = "0x17000902")]
        public float WorldTime
        {
            [Token(Token = "0x6003608")]
            [Address(RVA = "0x1C419E0", Offset = "0x1C403E0", VA = "0x181C419E0", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003608 token=0x6003608 RVA=0x1C419E0"); }
        }

        [Token(Token = "0x17000903")]
        public bool UsingSimplifiedSkeleton
        {
            [Token(Token = "0x6003609")]
            [Address(RVA = "0x1C41A00", Offset = "0x1C40400", VA = "0x181C41A00", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003609 token=0x6003609 RVA=0x1C41A00"); }
        }

        [Token(Token = "0x17000904")]
        private IEnumerable<ObservedPlayerArmorInfo> ObservedPlayerArmorInfo
        {
            [Token(Token = "0x6003610")]
            [Address(RVA = "0x1C42A60", Offset = "0x1C41460", VA = "0x181C42A60")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003610 token=0x6003610 RVA=0x1C42A60"); }
        }

        [Token(Token = "0x600360A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
        public void ApplyDamageInfo(
            DamageInfo damageInfo,
            EBodyPart bodyPartType,
            EBodyPartColliderType bodyPartColliderType,
            float absorbed
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600360A token=0x600360A RVA=0x6C2000");
        }

        [Token(Token = "0x600360B")]
        [Address(RVA = "0x1C41A20", Offset = "0x1C40420", VA = "0x181C41A20", Slot = "9")]
        public bool TryGetArmorResistData(BodyPartCollider bodyPart, float penetrationPower, out ArmorResistanceData armorResistanceData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600360B token=0x600360B RVA=0x1C41A20");
        }

        [Token(Token = "0x600360C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        public bool CheckArmorHitByDirection(BodyPartCollider bodypart, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600360C token=0x600360C RVA=0x6C3680");
        }

        [Token(Token = "0x600360D")]
        [Address(RVA = "0x1C41D40", Offset = "0x1C40740", VA = "0x181C41D40", Slot = "7")]
        public PlayerHitInfo ApplyShot(
            DamageInfo damageInfo,
            EBodyPart bodyPartType,
            EBodyPartColliderType colliderType,
            EArmorPlateCollider armorPlateCollider,
            ShotId shotId
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600360D token=0x600360D RVA=0x1C41D40");
        }

        [Token(Token = "0x600360E")]
        [Address(RVA = "0x1C42190", Offset = "0x1C40B90", VA = "0x181C42190", Slot = "10")]
        public bool SetShotStatus(BodyPartCollider bodypart, Shot shot, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600360E token=0x600360E RVA=0x1C42190");
        }

        [Token(Token = "0x600360F")]
        [Address(RVA = "0x1C42790", Offset = "0x1C41190", VA = "0x181C42790", Slot = "12")]
        public bool IsShotDeflectedByHeavyArmor(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, int shotSeed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600360F token=0x600360F RVA=0x1C42790");
        }

        [Token(Token = "0x6003611")]
        [Address(RVA = "0x1C42AD0", Offset = "0x1C414D0", VA = "0x181C42AD0")]
        public ObserverBridge(ObservedPlayerView player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003611 token=0x6003611 RVA=0x1C42AD0");
        }
    }

    [Token(Token = "0x4002C3A")]
    private const float SLICE_LENGTH_TO_RESET = 0.5f;

    [Token(Token = "0x4002C3B")]
    private const float SLICE_DAMAGE_PER_METER = 2f;

    [Token(Token = "0x4002C3C")]
    private const float MIN_SLICE_DAMAGE_TO_APPLY = 1f;

    [Token(Token = "0x4002C3D")]
    private const float FLAME_DAMAGE = 7.5f;

    [Token(Token = "0x4002C3E")]
    private const float FLAME_CALL_DELAY = 0.5f;

    [Token(Token = "0x4002C3F")]
    private const float PLATFORM_IMPACT_PERIOD = 1f;

    [Token(Token = "0x4002C40")]
    private const float INSTANT_KILL_DAMAGE = 9999f;

    [Token(Token = "0x4002C41")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 1f)]
    public float penetrationDamageMod;

    [Token(Token = "0x4002C42")]
    [FieldOffset(Offset = "0x5C")]
    private float _barbDamage;

    [Token(Token = "0x4002C43")]
    [FieldOffset(Offset = "0x60")]
    private float _flameTimer;

    [Token(Token = "0x4002C44")]
    [FieldOffset(Offset = "0x64")]
    private float _platformImpactTimer;

    [Token(Token = "0x4002C45")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _lastBardCutPosition;

    [Token(Token = "0x4002C46")]
    [FieldOffset(Offset = "0x74")]
    public EBodyPart BodyPartType;

    [Token(Token = "0x4002C47")]
    [FieldOffset(Offset = "0x78")]
    public EBodyPartColliderType BodyPartColliderType;

    [Token(Token = "0x4002C48")]
    [FieldOffset(Offset = "0x80")]
    public Collider Collider;

    [Token(Token = "0x4002C49")]
    [FieldOffset(Offset = "0x88")]
    public IObserverToPlayerBridge playerBridge;

    [Token(Token = "0x4002C4A")]
    [FieldOffset(Offset = "0x90")]
    public string PlayerProfileID;

    [Token(Token = "0x4002C4B")]
    [FieldOffset(Offset = "0x98")]
    public Transform ColliderTransformCached;

    [Token(Token = "0x4002C4C")]
    [FieldOffset(Offset = "0xA0")]
    public Transform TransformCached;

    [Token(Token = "0x4002C4D")]
    [FieldOffset(Offset = "0xA8")]
    private Func<Vector3> ColliderCenter;

    [Token(Token = "0x170008F8")]
    public IPlayer Player
    {
        [Token(Token = "0x60035E1")]
        [Address(RVA = "0x1C3ED80", Offset = "0x1C3D780", VA = "0x181C3ED80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E1 token=0x60035E1 RVA=0x1C3ED80"); }
    }

    [Token(Token = "0x170008F9")]
    public Vector3 Center
    {
        [Token(Token = "0x60035E2")]
        [Address(RVA = "0x1C3EDE0", Offset = "0x1C3D7E0", VA = "0x181C3EDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E2 token=0x60035E2 RVA=0x1C3EDE0"); }
    }

    [Token(Token = "0x170008FA")]
    public Vector3 RealCenter
    {
        [Token(Token = "0x60035E3")]
        [Address(RVA = "0x1C3EEC0", Offset = "0x1C3D8C0", VA = "0x181C3EEC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E3 token=0x60035E3 RVA=0x1C3EEC0"); }
    }

    [Token(Token = "0x60035E0")]
    [Address(RVA = "0x1C3E590", Offset = "0x1C3CF90", VA = "0x181C3E590")]
    private static Bounds GetBounds(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E0 token=0x60035E0 RVA=0x1C3E590");
    }

    [Token(Token = "0x60035E4")]
    [Address(RVA = "0x1C3F270", Offset = "0x1C3DC70", VA = "0x181C3F270", Slot = "7")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E4 token=0x60035E4 RVA=0x1C3F270");
    }

    [Token(Token = "0x60035E5")]
    [Address(RVA = "0x1C3F440", Offset = "0x1C3DE40", VA = "0x181C3F440")]
    public void SetUpPlayer(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E5 token=0x60035E5 RVA=0x1C3F440");
    }

    [Token(Token = "0x60035E6")]
    [Address(RVA = "0x1C3F780", Offset = "0x1C3E180", VA = "0x181C3F780", Slot = "12")]
    protected virtual void InitColliderSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E6 token=0x60035E6 RVA=0x1C3F780");
    }

    [Token(Token = "0x60035E7")]
    [Address(RVA = "0x1C3F850", Offset = "0x1C3E250", VA = "0x181C3F850", Slot = "8")]
    public override PlayerHitInfo ApplyHit(DamageInfo damageInfo, ShotId shotID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E7 token=0x60035E7 RVA=0x1C3F850");
    }

    [Token(Token = "0x60035E8")]
    [Address(RVA = "0x1C3FA20", Offset = "0x1C3E420", VA = "0x181C3FA20")]
    public void ApplyEnvironmentalDamage(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E8 token=0x60035E8 RVA=0x1C3FA20");
    }

    [Token(Token = "0x60035E9")]
    [Address(RVA = "0x1C3FB30", Offset = "0x1C3E530", VA = "0x181C3FB30")]
    public void ApplyInstantKill(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035E9 token=0x60035E9 RVA=0x1C3FB30");
    }

    [Token(Token = "0x60035EA")]
    [Address(RVA = "0x1C3FC40", Offset = "0x1C3E640", VA = "0x181C3FC40")]
    public bool ProceedBarb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035EA token=0x60035EA RVA=0x1C3FC40");
    }

    [Token(Token = "0x60035EB")]
    [Address(RVA = "0x1C40160", Offset = "0x1C3EB60", VA = "0x181C40160")]
    public void ProceedFlame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035EB token=0x60035EB RVA=0x1C40160");
    }

    [Token(Token = "0x60035EC")]
    [Address(RVA = "0x1C40480", Offset = "0x1C3EE80", VA = "0x181C40480")]
    public void ProceedPlatformImpact(float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035EC token=0x60035EC RVA=0x1C40480");
    }

    [Token(Token = "0x60035ED")]
    [Address(RVA = "0x1C407F0", Offset = "0x1C3F1F0", VA = "0x181C407F0")]
    public void ProceedInstantKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035ED token=0x60035ED RVA=0x1C407F0");
    }

    [Token(Token = "0x60035EE")]
    [Address(RVA = "0x1C40B90", Offset = "0x1C3F590", VA = "0x181C40B90", Slot = "10")]
    public override bool IsPenetrated(Shot shot, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035EE token=0x60035EE RVA=0x1C40B90");
    }

    [Token(Token = "0x60035EF")]
    [Address(RVA = "0x1C40CE0", Offset = "0x1C3F6E0", VA = "0x181C40CE0", Slot = "6")]
    public override void TakeSettingsFrom(BaseBallistic collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035EF token=0x60035EF RVA=0x1C40CE0");
    }

    [Token(Token = "0x60035F0")]
    [Address(RVA = "0x1C40DE0", Offset = "0x1C3F7E0", VA = "0x181C40DE0", Slot = "9")]
    public override bool Deflects(float _hitCosDirectionToNormal, Shot shot, Vector3 hitPoint, Vector3 shotNormal, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035F0 token=0x60035F0 RVA=0x1C40DE0");
    }

    [Token(Token = "0x60035F1")]
    [Address(RVA = "0x1C41080", Offset = "0x1C3FA80", VA = "0x181C41080")]
    public bool IsHitToArmor(Vector3 hitPoint, Vector3 shotNormal, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035F1 token=0x60035F1 RVA=0x1C41080");
    }

    [Token(Token = "0x60035F2")]
    [Address(RVA = "0x1C411D0", Offset = "0x1C3FBD0", VA = "0x181C411D0")]
    public Vector3 GetRandomPointToCastLocal(Vector3 lookFromPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035F2 token=0x60035F2 RVA=0x1C411D0");
    }

    [Token(Token = "0x60035F3")]
    [Address(RVA = "0x1405500", Offset = "0x1403F00", VA = "0x181405500")]
    public BodyPartCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035F3 token=0x60035F3 RVA=0x1405500");
    }
}
