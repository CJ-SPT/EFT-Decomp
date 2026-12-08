// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000265")]
public class AILootPoint : IAICorePointLink
{
    [Token(Token = "0x4000C61")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private Vector3 _pos;

    [Token(Token = "0x4000C62")]
    [FieldOffset(Offset = "0x20")]
    private AICorePoint _core;

    [Token(Token = "0x4000C63")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _coreId;

    [Token(Token = "0x4000C64")]
    [FieldOffset(Offset = "0x30")]
    public LootableContainer LootableContainer;

    [Token(Token = "0x4000C65")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private string _lootableContainerId;

    [Token(Token = "0x4000C66")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private string _lootSpawnId;

    [Token(Token = "0x4000C67")]
    [FieldOffset(Offset = "0x48")]
    public LootPoint LootSpawn;

    [Token(Token = "0x4000C68")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    public Vector3 LookPoint;

    [Token(Token = "0x4000C69")]
    [FieldOffset(Offset = "0x5C")]
    public int Id;

    [Token(Token = "0x4000C6A")]
    [FieldOffset(Offset = "0x60")]
    private float _lockedUntile;

    [Token(Token = "0x4000C6B")]
    [FieldOffset(Offset = "0x64")]
    private bool _isLocked;

    [Token(Token = "0x4000C6C")]
    [FieldOffset(Offset = "0x68")]
    private int _lockerId;

    [Token(Token = "0x4000C6D")]
    [FieldOffset(Offset = "0x6C")]
    public int ClusterId;

    [Token(Token = "0x4000C6E")]
    [FieldOffset(Offset = "0x70")]
    private Item _spawnedItem;

    [Token(Token = "0x170003A7")]
    public string LootableContainerId
    {
        [Token(Token = "0x6000DCF")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000DCF nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lootableContainerId;
        }
    }

    [Token(Token = "0x170003A8")]
    public string LootSpawnId
    {
        [Token(Token = "0x6000DD0")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000DD0 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lootSpawnId;
        }
    }

    [Token(Token = "0x170003A9")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6000DD1")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000DD1 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._core;
        }
    }

    [Token(Token = "0x170003AA")]
    public Vector3 Position
    {
        [Token(Token = "0x6000DD2")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD2 token=0x6000DD2 RVA=0xBDCA10"); }
    }

    [Token(Token = "0x170003AB")]
    public Item SpawnedItem
    {
        [Token(Token = "0x6000DD3")]
        [Address(RVA = "0x2159410", Offset = "0x2157E10", VA = "0x182159410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD3 token=0x6000DD3 RVA=0x2159410"); }
    }

    [Token(Token = "0x170003AC")]
    public EAiLootPointType Type
    {
        [Token(Token = "0x6000DD4")]
        [Address(RVA = "0x2159440", Offset = "0x2157E40", VA = "0x182159440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD4 token=0x6000DD4 RVA=0x2159440"); }
    }

    [Token(Token = "0x6000DD5")]
    [Address(RVA = "0x21594A0", Offset = "0x2157EA0", VA = "0x1821594A0")]
    public AILootPoint(int id, Vector3 stayPoint, Vector3 lookPoint, LootableContainer lootable, AICorePoint core)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD5 token=0x6000DD5 RVA=0x21594A0");
    }

    [Token(Token = "0x6000DD6")]
    [Address(RVA = "0x2159600", Offset = "0x2158000", VA = "0x182159600")]
    public AILootPoint(int id, Vector3 stayPoint, Vector3 lookPoint, LootPoint lootable, AICorePoint core)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD6 token=0x6000DD6 RVA=0x2159600");
    }

    [Token(Token = "0x6000DD7")]
    [Address(RVA = "0x2159760", Offset = "0x2158160", VA = "0x182159760")]
    public void RestoreLoot(JsonLootItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD7 token=0x6000DD7 RVA=0x2159760");
    }

    [Token(Token = "0x6000DD8")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void RestoreContainer(LootableContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD8 token=0x6000DD8 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6000DD9")]
    [Address(RVA = "0x21597D0", Offset = "0x21581D0", VA = "0x1821597D0")]
    public void Restore(AICorePointHolder coresHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD9 token=0x6000DD9 RVA=0x21597D0");
    }

    [Token(Token = "0x6000DDA")]
    [Address(RVA = "0x2159850", Offset = "0x2158250", VA = "0x182159850")]
    public void DrawGizmos(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DDA token=0x6000DDA RVA=0x2159850");
    }

    [Token(Token = "0x6000DDB")]
    [Address(RVA = "0x2159B90", Offset = "0x2158590", VA = "0x182159B90")]
    public bool IsFree(int idBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DDB token=0x6000DDB RVA=0x2159B90");
    }

    [Token(Token = "0x6000DDC")]
    [Address(RVA = "0x2159C20", Offset = "0x2158620", VA = "0x182159C20")]
    public void LockFor(int ownerId, float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DDC token=0x6000DDC RVA=0x2159C20");
    }

    [Token(Token = "0x6000DDD")]
    [Address(RVA = "0x2159C90", Offset = "0x2158690", VA = "0x182159C90")]
    public void DisposeSpawnedItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DDD token=0x6000DDD RVA=0x2159C90");
    }
}
