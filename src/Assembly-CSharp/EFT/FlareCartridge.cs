// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.PrefabSettings;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B7E")]
public class FlareCartridge : Throwable
{
    [Token(Token = "0x4009FE3")]
    private const float TIME_TO_END_FLARE = 3f;

    [Token(Token = "0x4009FE4")]
    private const float DISTANCE_FOR_SYNC_PLAYERS = 10f;

    [Token(Token = "0x4009FE5")]
    [FieldOffset(Offset = "0x80")]
    private readonly Vector3 BlindingParameters;

    [Token(Token = "0x4009FE6")]
    [FieldOffset(Offset = "0x0")]
    private static PhysicsMaterial _physicMaterial;

    [Token(Token = "0x4009FE7")]
    [FieldOffset(Offset = "0x8C")]
    private FlareColorType _flareColorType;

    [Token(Token = "0x4009FE8")]
    [FieldOffset(Offset = "0x90")]
    private FlareCartridgeSettings _flareCartridgeSettings;

    [Token(Token = "0x4009FE9")]
    [FieldOffset(Offset = "0x98")]
    private GameObject _flareEffectPrefab;

    [Token(Token = "0x4009FEA")]
    [FieldOffset(Offset = "0xA0")]
    private IPlayer _player;

    [Token(Token = "0x4009FEB")]
    [FieldOffset(Offset = "0xA8")]
    private Ammo _flareAmmo;

    [Token(Token = "0x4009FEC")]
    [FieldOffset(Offset = "0xB0")]
    private Weapon _weapon;

    [Token(Token = "0x4009FED")]
    [FieldOffset(Offset = "0xB8")]
    private CapsuleCollider _collisionCollider;

    [Token(Token = "0x4009FEE")]
    [FieldOffset(Offset = "0xC0")]
    private SphereCollider _triggerCollider;

    [Token(Token = "0x4009FEF")]
    [FieldOffset(Offset = "0xC8")]
    private bool _flareStarted;

    [Token(Token = "0x4009FF0")]
    [FieldOffset(Offset = "0xC9")]
    private bool _flareStoped;

    [Token(Token = "0x4009FF1")]
    [FieldOffset(Offset = "0xCA")]
    private bool _eventInvoked;

    [Token(Token = "0x4009FF2")]
    [FieldOffset(Offset = "0xCC")]
    private float _startTime;

    [Token(Token = "0x4009FF3")]
    [FieldOffset(Offset = "0xD0")]
    private Vector3 _playerPosOnStart;

    [Token(Token = "0x4009FF4")]
    [FieldOffset(Offset = "0xE0")]
    private GameObject _projectileAmmo;

    [Token(Token = "0x4009FF5")]
    [FieldOffset(Offset = "0xE8")]
    private float _succesfullHeight;

    [Token(Token = "0x4009FF6")]
    [FieldOffset(Offset = "0xEC")]
    private float _startHeight;

    [Token(Token = "0x4009FF7")]
    [FieldOffset(Offset = "0xF0")]
    private bool _succesfullShot;

    [Token(Token = "0x4009FF8")]
    [FieldOffset(Offset = "0xF1")]
    private bool _dragDroppedAfterCollision;

    [Token(Token = "0x4009FF9")]
    private const float MIN_COLLISION_THRESHOLD = 0.2f;

    [Token(Token = "0x4009FFA")]
    private const float TRAVEL_THROUGH_GLASS_THRESHOLD = 0.5f;

    [Token(Token = "0x17001AD5")]
    private static PhysicsMaterial LootPhysicMaterial
    {
        [Token(Token = "0x600B3D4")]
        [Address(RVA = "0x8587F0", Offset = "0x8571F0", VA = "0x1808587F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D4 token=0x600B3D4 RVA=0x8587F0"); }
    }

    [Token(Token = "0x17001AD6")]
    public override int Id
    {
        [Token(Token = "0x600B3D5")]
        [Address(RVA = "0x858A90", Offset = "0x857490", VA = "0x180858A90", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D5 token=0x600B3D5 RVA=0x858A90"); }
    }

    [Token(Token = "0x17001AD7")]
    public override bool HasNetData
    {
        [Token(Token = "0x600B3D6")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600B3D6 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600B3D7")]
    [Address(RVA = "0x858BC0", Offset = "0x8575C0", VA = "0x180858BC0")]
    public void Init(FlareCartridgeSettings flareCartridgeSettings, IPlayer player, Ammo flareCartridge, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D7 token=0x600B3D7 RVA=0x858BC0");
    }

    [Token(Token = "0x600B3D8")]
    [Address(RVA = "0x859550", Offset = "0x857F50", VA = "0x180859550")]
    private int GetId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D8 token=0x600B3D8 RVA=0x859550");
    }

    [Token(Token = "0x600B3D9")]
    [Address(RVA = "0x859680", Offset = "0x858080", VA = "0x180859680")]
    private bool ContactWithPlayer(Collider other, out bool contactWithOwnerPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D9 token=0x600B3D9 RVA=0x859680");
    }

    [Token(Token = "0x600B3DA")]
    [Address(RVA = "0x859BD0", Offset = "0x8585D0", VA = "0x180859BD0")]
    private void ProceedDamage(BodyPartCollider bodyPart, IPlayer player, RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3DA token=0x600B3DA RVA=0x859BD0");
    }

    [Token(Token = "0x600B3DB")]
    [Address(RVA = "0x85A820", Offset = "0x859220", VA = "0x18085A820")]
    private float CalculateDmgByVelocityAndBodyPart(BodyPartCollider bodyPart, RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3DB token=0x600B3DB RVA=0x85A820");
    }

    [Token(Token = "0x600B3DC")]
    [Address(RVA = "0x85AA80", Offset = "0x859480", VA = "0x18085AA80")]
    private bool GlassCollision(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3DC token=0x600B3DC RVA=0x85AA80");
    }

    [Token(Token = "0x600B3DD")]
    [Address(RVA = "0x85AE00", Offset = "0x859800", VA = "0x18085AE00")]
    public void Launch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3DD token=0x600B3DD RVA=0x85AE00");
    }

    [Token(Token = "0x600B3DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CastOnPlayerCollisionForSyncPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3DE token=0x600B3DE RVA=0x6C2000");
    }

    [Token(Token = "0x600B3DF")]
    [Address(RVA = "0x85AFA0", Offset = "0x8599A0", VA = "0x18085AFA0")]
    private new void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3DF token=0x600B3DF RVA=0x85AFA0");
    }

    [Token(Token = "0x600B3E0")]
    [Address(RVA = "0x85B4E0", Offset = "0x859EE0", VA = "0x18085B4E0")]
    private void StartFlare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E0 token=0x600B3E0 RVA=0x85B4E0");
    }

    [Token(Token = "0x600B3E1")]
    [Address(RVA = "0x85B6B0", Offset = "0x85A0B0", VA = "0x18085B6B0")]
    private void DestroyFlare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E1 token=0x600B3E1 RVA=0x85B6B0");
    }

    [Token(Token = "0x600B3E2")]
    [Address(RVA = "0x85B750", Offset = "0x85A150", VA = "0x18085B750")]
    private void AddCollisionCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E2 token=0x600B3E2 RVA=0x85B750");
    }

    [Token(Token = "0x600B3E3")]
    [Address(RVA = "0x85BC40", Offset = "0x85A640", VA = "0x18085BC40")]
    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E3 token=0x600B3E3 RVA=0x85BC40");
    }

    [Token(Token = "0x600B3E4")]
    [Address(RVA = "0x85BE70", Offset = "0x85A870", VA = "0x18085BE70", Slot = "7")]
    public override void OnCollisionHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E4 token=0x600B3E4 RVA=0x85BE70");
    }

    [Token(Token = "0x600B3E5")]
    [Address(RVA = "0x85BF80", Offset = "0x85A980", VA = "0x18085BF80")]
    public FlareCartridge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E5 token=0x600B3E5 RVA=0x85BF80");
    }
}
