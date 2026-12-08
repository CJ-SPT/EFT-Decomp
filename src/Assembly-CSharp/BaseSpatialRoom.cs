// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006D9")]
public class BaseSpatialRoom : MonoBehaviour, ISpatialRoom
{
    [Token(Token = "0x400292D")]
    [FieldOffset(Offset = "0x20")]
    public List<ServerRoomColliderArea> Areas;

    [Token(Token = "0x400292E")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, uint> _playersEnteredAreasCount;

    [Token(Token = "0x400292F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private short _id;

    [Token(Token = "0x4002930")]
    [FieldOffset(Offset = "0x38")]
    private List<ISpatialPortal> _portals;

    [Token(Token = "0x17000880")]
    public short ID
    {
        [Token(Token = "0x60032FE")]
        [Address(RVA = "0xCC8780", Offset = "0xCC7180", VA = "0x180CC8780", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032FE token=0x60032FE RVA=0xCC8780"); }
    }

    [Token(Token = "0x60032FF")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "5")]
    public List<ISpatialPortal> GetPortals()
    {
        // Reimplemented token=0x060032FF nativeRVA=0x72C150.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._portals;
    }

    [Token(Token = "0x6003300")]
    [Address(RVA = "0x1BFEC50", Offset = "0x1BFD650", VA = "0x181BFEC50")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003300 token=0x6003300 RVA=0x1BFEC50");
    }

    [Token(Token = "0x6003301")]
    [Address(RVA = "0x1BFEE10", Offset = "0x1BFD810", VA = "0x181BFEE10")]
    public void AddPortal(ServerSpatialPortal serverSpatialPortal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003301 token=0x6003301 RVA=0x1BFEE10");
    }

    [Token(Token = "0x6003302")]
    [Address(RVA = "0xCC8790", Offset = "0xCC7190", VA = "0x180CC8790")]
    public void SetId(short servRoomId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003302 token=0x6003302 RVA=0xCC8790");
    }

    [Token(Token = "0x6003303")]
    [Address(RVA = "0x1BFEE70", Offset = "0x1BFD870", VA = "0x181BFEE70")]
    private void AudioTriggerAreaEventArgsHandle(object sender, AudioTriggerAreaEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003303 token=0x6003303 RVA=0x1BFEE70");
    }

    [Token(Token = "0x6003304")]
    [Address(RVA = "0x1BFF220", Offset = "0x1BFDC20", VA = "0x181BFF220")]
    public void SetPosition(Transform transformPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003304 token=0x6003304 RVA=0x1BFF220");
    }

    [Token(Token = "0x6003305")]
    [Address(RVA = "0x1BFF610", Offset = "0x1BFE010", VA = "0x181BFF610")]
    public void AddColliders(List<AudioTriggerArea> roomColliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003305 token=0x6003305 RVA=0x1BFF610");
    }

    [Token(Token = "0x6003306")]
    [Address(RVA = "0x1C00690", Offset = "0x1BFF090", VA = "0x181C00690")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003306 token=0x6003306 RVA=0x1C00690");
    }

    [Token(Token = "0x6003307")]
    [Address(RVA = "0x1C006A0", Offset = "0x1BFF0A0", VA = "0x181C006A0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003307 token=0x6003307 RVA=0x1C006A0");
    }

    [Token(Token = "0x6003308")]
    [Address(RVA = "0x1C00860", Offset = "0x1BFF260", VA = "0x181C00860")]
    public BaseSpatialRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003308 token=0x6003308 RVA=0x1C00860");
    }
}
