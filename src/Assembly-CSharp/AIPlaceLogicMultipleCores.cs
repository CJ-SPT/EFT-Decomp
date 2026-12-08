// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006A7")]
public class AIPlaceLogicMultipleCores : AIPlaceInfoLogic
{
    [Token(Token = "0x4002856")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EAIPlaceMultipleCoresMarker _marker;

    [Token(Token = "0x4002857")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<AIPlaceCorePointMarker> _corePoints;

    [Token(Token = "0x4002858")]
    [FieldOffset(Offset = "0x30")]
    private AIPlaceInfo _placeInfo;

    [Token(Token = "0x4002859")]
    [FieldOffset(Offset = "0x38")]
    private bool[] _occupied;

    [Token(Token = "0x17000854")]
    public EAIPlaceMultipleCoresMarker Marker
    {
        [Token(Token = "0x60031E4")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x060031E4 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._marker;
        }
    }

    [Token(Token = "0x17000855")]
    public int PlaceId
    {
        [Token(Token = "0x60031E5")]
        [Address(RVA = "0x1BDB400", Offset = "0x1BD9E00", VA = "0x181BDB400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E5 token=0x60031E5 RVA=0x1BDB400"); }
    }

    [Token(Token = "0x60031E6")]
    [Address(RVA = "0x1BDB4F0", Offset = "0x1BD9EF0", VA = "0x181BDB4F0")]
    public bool HasMarker(EAIPlaceMultipleCoresMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E6 token=0x60031E6 RVA=0x1BDB4F0");
    }

    [Token(Token = "0x60031E7")]
    [Address(RVA = "0x1BDB500", Offset = "0x1BD9F00", VA = "0x181BDB500", Slot = "4")]
    public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E7 token=0x60031E7 RVA=0x1BDB500");
    }

    [Token(Token = "0x60031E8")]
    [Address(RVA = "0x1BDB560", Offset = "0x1BD9F60", VA = "0x181BDB560", Slot = "6")]
    public override void EditorCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E8 token=0x60031E8 RVA=0x1BDB560");
    }

    [Token(Token = "0x60031E9")]
    [Address(RVA = "0x1BDB660", Offset = "0x1BDA060", VA = "0x181BDB660", Slot = "7")]
    public override void EditorCheck(AIPlaceInfo aIPlace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E9 token=0x60031E9 RVA=0x1BDB660");
    }

    [Token(Token = "0x60031EA")]
    [Address(RVA = "0x1BDB670", Offset = "0x1BDA070", VA = "0x181BDB670")]
    private void ValidateCorePoints(AIPlaceInfo placeInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031EA token=0x60031EA RVA=0x1BDB670");
    }

    [Token(Token = "0x60031EB")]
    [Address(RVA = "0x1BDBB80", Offset = "0x1BDA580", VA = "0x181BDBB80")]
    public bool TryTakeFreePoint(Vector3 from, float maxDist, int personsCount, out Vector3 position, out bool isIndoor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031EB token=0x60031EB RVA=0x1BDBB80");
    }

    [Token(Token = "0x60031EC")]
    [Address(RVA = "0x1BDBF20", Offset = "0x1BDA920", VA = "0x181BDBF20")]
    public float GetSqrDistanceTo(Vector3 from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031EC token=0x60031EC RVA=0x1BDBF20");
    }

    [Token(Token = "0x60031ED")]
    [Address(RVA = "0x1BDC030", Offset = "0x1BDAA30", VA = "0x181BDC030")]
    [ContextMenu("Collect Child AIPlaceCorePointMarker")]
    public void CollectChildCorePointMarkers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031ED token=0x60031ED RVA=0x1BDC030");
    }

    [Token(Token = "0x60031EE")]
    [Address(RVA = "0x1BDC270", Offset = "0x1BDAC70", VA = "0x181BDC270")]
    private void EnsureOccupiedArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031EE token=0x60031EE RVA=0x1BDC270");
    }

    [Token(Token = "0x60031EF")]
    [Address(RVA = "0x1BDC330", Offset = "0x1BDAD30", VA = "0x181BDC330")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031EF token=0x60031EF RVA=0x1BDC330");
    }

    [Token(Token = "0x60031F0")]
    [Address(RVA = "0x1BDC7A0", Offset = "0x1BDB1A0", VA = "0x181BDC7A0")]
    public AIPlaceLogicMultipleCores()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F0 token=0x60031F0 RVA=0x1BDC7A0");
    }
}
