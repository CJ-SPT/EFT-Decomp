// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x20006CB")]
public class NavMeshDoorLink : MonoBehaviour
{
    [Token(Token = "0x40028C0")]
    private const float COEF_AFFECTED = 9999f;

    [Token(Token = "0x40028C1")]
    [FieldOffset(Offset = "0x20")]
    public int Id;

    [Token(Token = "0x40028C2")]
    [FieldOffset(Offset = "0x28")]
    public string DoorId;

    [Token(Token = "0x40028C3")]
    [FieldOffset(Offset = "0x30")]
    public BotOwner Opening;

    [Token(Token = "0x40028C4")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 Close1;

    [Token(Token = "0x40028C5")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 Close2_Normal;

    [Token(Token = "0x40028C6")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 Close2_Breach;

    [Token(Token = "0x40028C7")]
    [FieldOffset(Offset = "0x5C")]
    public Vector3 FarestClosePoint;

    [Token(Token = "0x40028C8")]
    [FieldOffset(Offset = "0x68")]
    public Vector3 Open1;

    [Token(Token = "0x40028C9")]
    [FieldOffset(Offset = "0x74")]
    public Vector3 Open2;

    [Token(Token = "0x40028CA")]
    [FieldOffset(Offset = "0x80")]
    public float BottomY;

    [Token(Token = "0x40028CB")]
    [FieldOffset(Offset = "0x84")]
    public Vector3 MidOpen;

    [Token(Token = "0x40028CC")]
    [FieldOffset(Offset = "0x90")]
    public Vector3 MidClose;

    [Token(Token = "0x40028CD")]
    [FieldOffset(Offset = "0xA0")]
    public NavMeshObstacle Carver_Opened;

    [Token(Token = "0x40028CE")]
    [FieldOffset(Offset = "0xA8")]
    public NavMeshObstacle Carver_Breached;

    [Token(Token = "0x40028CF")]
    [FieldOffset(Offset = "0xB0")]
    public NavMeshObstacle Carver_Closed;

    [Token(Token = "0x40028D0")]
    [FieldOffset(Offset = "0xB8")]
    public bool ShallTryInteract;

    [Token(Token = "0x40028D1")]
    [FieldOffset(Offset = "0xBC")]
    public int ConnectedNavGraphPathOpenStateId;

    [Token(Token = "0x40028D2")]
    [FieldOffset(Offset = "0xC0")]
    public int ConnectedNavGraphPathCloseStateId;

    [Token(Token = "0x40028D3")]
    [FieldOffset(Offset = "0xC8")]
    public NavGraphEditorPath ConnectedNavGraphOpenStatePath;

    [Token(Token = "0x40028D4")]
    [FieldOffset(Offset = "0xD0")]
    public NavGraphEditorPath ConnectedNavGraphCloseStatePath;

    [Token(Token = "0x40028D5")]
    [FieldOffset(Offset = "0xD8")]
    private SegmentPoints segmentOpen;

    [Token(Token = "0x40028D6")]
    [FieldOffset(Offset = "0xE0")]
    private SegmentPoints segmentClose;

    [Token(Token = "0x40028D7")]
    [FieldOffset(Offset = "0xE8")]
    private BotsController _botsController;

    [Token(Token = "0x40028D8")]
    [FieldOffset(Offset = "0xF0")]
    private bool _wantCarve;

    [Token(Token = "0x40028D9")]
    [FieldOffset(Offset = "0xF4")]
    private float _nextPosibleCarveTime;

    [Token(Token = "0x40028DA")]
    [FieldOffset(Offset = "0xF8")]
    private bool _isAffectedByPlayer;

    [Token(Token = "0x40028DB")]
    [FieldOffset(Offset = "0xFC")]
    [CompilerGenerated]
    private float LastOpenByBotTime__BackingField;

    [Token(Token = "0x40028DC")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private float LastInteractByBotTime__BackingField;

    [Token(Token = "0x40028DD")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Door Door__BackingField;

    [Token(Token = "0x1700085E")]
    public float LastOpenByBotTime
    {
        [Token(Token = "0x600326E")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600326E nativeRVA=0x776870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastOpenByBotTime__BackingField;
        }
        [Token(Token = "0x600326F")]
        [Address(RVA = "0x77E260", Offset = "0x77CC60", VA = "0x18077E260")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600326F nativeRVA=0x77E260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastOpenByBotTime__BackingField = value;
        }
    }

    [Token(Token = "0x1700085F")]
    public float LastInteractByBotTime
    {
        [Token(Token = "0x6003270")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003270 nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastInteractByBotTime__BackingField;
        }
        [Token(Token = "0x6003271")]
        [Address(RVA = "0x16FE9D0", Offset = "0x16FD3D0", VA = "0x1816FE9D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003271 nativeRVA=0x16FE9D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastInteractByBotTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000860")]
    public Door Door
    {
        [Token(Token = "0x6003272")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003272 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Door__BackingField;
        }
        [Token(Token = "0x6003273")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003273 token=0x6003273 RVA=0x723090"); }
    }

    [Token(Token = "0x17000861")]
    public SegmentPoints SegmentOpen
    {
        [Token(Token = "0x6003274")]
        [Address(RVA = "0x1BEDD30", Offset = "0x1BEC730", VA = "0x181BEDD30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003274 token=0x6003274 RVA=0x1BEDD30"); }
    }

    [Token(Token = "0x17000862")]
    public SegmentPoints SegmentClose
    {
        [Token(Token = "0x6003275")]
        [Address(RVA = "0x1BEDE20", Offset = "0x1BEC820", VA = "0x181BEDE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003275 token=0x6003275 RVA=0x1BEDE20"); }
    }

    [Token(Token = "0x6003276")]
    [Address(RVA = "0x1BEDF10", Offset = "0x1BEC910", VA = "0x181BEDF10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003276 token=0x6003276 RVA=0x1BEDF10");
    }

    [Token(Token = "0x6003277")]
    [Address(RVA = "0x1BEDFB0", Offset = "0x1BEC9B0", VA = "0x181BEDFB0")]
    public void SetDoor(Door door, bool withSubscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003277 token=0x6003277 RVA=0x1BEDFB0");
    }

    [Token(Token = "0x6003278")]
    [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
    public void Init(BotsController bc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003278 token=0x6003278 RVA=0x722ED0");
    }

    [Token(Token = "0x6003279")]
    [Address(RVA = "0x1BEE260", Offset = "0x1BECC60", VA = "0x181BEE260")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003279 token=0x6003279 RVA=0x1BEE260");
    }

    [Token(Token = "0x600327A")]
    [Address(RVA = "0x1BEE2C0", Offset = "0x1BECCC0", VA = "0x181BEE2C0")]
    public bool ShallInteract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600327A token=0x600327A RVA=0x1BEE2C0");
    }

    [Token(Token = "0x600327B")]
    [Address(RVA = "0x1BEE320", Offset = "0x1BECD20", VA = "0x181BEE320")]
    public void TryCreateCrave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600327B token=0x600327B RVA=0x1BEE320");
    }

    [Token(Token = "0x600327C")]
    [Address(RVA = "0x1BEF3B0", Offset = "0x1BEDDB0", VA = "0x181BEF3B0")]
    public void CheckAfterCreatedCarver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600327C token=0x600327C RVA=0x1BEF3B0");
    }

    [Token(Token = "0x600327D")]
    [Address(RVA = "0x1BEFFA0", Offset = "0x1BEE9A0", VA = "0x181BEFFA0")]
    public void CarveOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600327D token=0x600327D RVA=0x1BEFFA0");
    }

    [Token(Token = "0x600327E")]
    [Address(RVA = "0x1BF0200", Offset = "0x1BEEC00", VA = "0x181BF0200")]
    public void SetAllCarvers(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600327E token=0x600327E RVA=0x1BF0200");
    }

    [Token(Token = "0x600327F")]
    [Address(RVA = "0x1BF02B0", Offset = "0x1BEECB0", VA = "0x181BF02B0")]
    public void SetCoef()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600327F token=0x600327F RVA=0x1BF02B0");
    }

    [Token(Token = "0x6003280")]
    [Address(RVA = "0x1BF0350", Offset = "0x1BEED50", VA = "0x181BF0350")]
    public void DropCoef()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003280 token=0x6003280 RVA=0x1BF0350");
    }

    [Token(Token = "0x6003281")]
    [Address(RVA = "0x1BF03A0", Offset = "0x1BEEDA0", VA = "0x181BF03A0")]
    private void OnDoorStateChanged(WorldInteractiveObject obj, EDoorState prevstate, EDoorState nextstate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003281 token=0x6003281 RVA=0x1BF03A0");
    }

    [Token(Token = "0x6003282")]
    [Address(RVA = "0x1BF0420", Offset = "0x1BEEE20", VA = "0x181BF0420")]
    private void TryCarve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003282 token=0x6003282 RVA=0x1BF0420");
    }

    [Token(Token = "0x6003283")]
    [Address(RVA = "0x1BF06C0", Offset = "0x1BEF0C0", VA = "0x181BF06C0")]
    private void Carve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003283 token=0x6003283 RVA=0x1BF06C0");
    }

    [Token(Token = "0x6003284")]
    [Address(RVA = "0x1BF0710", Offset = "0x1BEF110", VA = "0x181BF0710")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003284 token=0x6003284 RVA=0x1BF0710");
    }

    [Token(Token = "0x6003285")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NavMeshDoorLink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003285 token=0x6003285 RVA=0x6C3700");
    }
}
