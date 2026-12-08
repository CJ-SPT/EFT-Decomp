// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006DC")]
public class ServerSpatialPortal : MonoBehaviour, ISpatialPortal
{
    [Token(Token = "0x400293A")]
    [FieldOffset(Offset = "0x20")]
    public List<int> ConnectedRoomsId;

    [Token(Token = "0x400293B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _id;

    [Token(Token = "0x400293C")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _alwaysOpen;

    [Token(Token = "0x400293D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private NavMeshDoorLink _connectedDoor;

    [Token(Token = "0x17000884")]
    public int Id
    {
        [Token(Token = "0x600331E")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x0600331E nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x600331F")]
    [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "4")]
    public Vector3 Center()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600331F token=0x600331F RVA=0x11FD4B0");
    }

    [Token(Token = "0x6003320")]
    [Address(RVA = "0x1C02190", Offset = "0x1C00B90", VA = "0x181C02190")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003320 token=0x6003320 RVA=0x1C02190");
    }

    [Token(Token = "0x6003321")]
    [Address(RVA = "0x1C02260", Offset = "0x1C00C60", VA = "0x181C02260", Slot = "5")]
    public bool IsOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003321 token=0x6003321 RVA=0x1C02260");
    }

    [Token(Token = "0x6003322")]
    [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
    public void SetId(int portalId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003322 token=0x6003322 RVA=0x75EBA0");
    }

    [Token(Token = "0x6003323")]
    [Address(RVA = "0x1C022B0", Offset = "0x1C00CB0", VA = "0x181C022B0")]
    public void SetPosition(Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003323 token=0x6003323 RVA=0x1C022B0");
    }

    [Token(Token = "0x6003324")]
    [Address(RVA = "0x1C02370", Offset = "0x1C00D70", VA = "0x181C02370")]
    public void AlwaysOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003324 token=0x6003324 RVA=0x1C02370");
    }

    [Token(Token = "0x6003325")]
    [Address(RVA = "0x1C02380", Offset = "0x1C00D80", VA = "0x181C02380")]
    public void SetDoorConnector(NavMeshDoorLink possibleDoor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003325 token=0x6003325 RVA=0x1C02380");
    }

    [Token(Token = "0x6003326")]
    [Address(RVA = "0x1C023E0", Offset = "0x1C00DE0", VA = "0x181C023E0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003326 token=0x6003326 RVA=0x1C023E0");
    }

    [Token(Token = "0x6003327")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ServerSpatialPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003327 token=0x6003327 RVA=0x6C3700");
    }
}
