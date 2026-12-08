// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x20006C7")]
public class NavMeshCutElement : MonoBehaviour
{
    [Token(Token = "0x40028B3")]
    [FieldOffset(Offset = "0x20")]
    public NavMeshCutGroup Group;

    [Token(Token = "0x40028B4")]
    [FieldOffset(Offset = "0x28")]
    public NavMeshObstacle Obstacle;

    [Token(Token = "0x40028B5")]
    [FieldOffset(Offset = "0x30")]
    public BoxCollider Collider;

    [Token(Token = "0x40028B6")]
    [FieldOffset(Offset = "0x38")]
    private float _unCutTime;

    [Token(Token = "0x40028B7")]
    [FieldOffset(Offset = "0x3C")]
    public float CutPeriodSec;

    [Token(Token = "0x1700085B")]
    public bool IsCut
    {
        [Token(Token = "0x600325B")]
        [Address(RVA = "0x1BECCA0", Offset = "0x1BEB6A0", VA = "0x181BECCA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600325B token=0x600325B RVA=0x1BECCA0"); }
    }

    [Token(Token = "0x1700085C")]
    public Vector3 Position
    {
        [Token(Token = "0x600325C")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600325C token=0x600325C RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x600325D")]
    [Address(RVA = "0x1BECD40", Offset = "0x1BEB740", VA = "0x181BECD40")]
    public bool TryCut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600325D token=0x600325D RVA=0x1BECD40");
    }

    [Token(Token = "0x600325E")]
    [Address(RVA = "0x1BECF70", Offset = "0x1BEB970", VA = "0x181BECF70")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600325E token=0x600325E RVA=0x1BECF70");
    }

    [Token(Token = "0x600325F")]
    [Address(RVA = "0x1BED0E0", Offset = "0x1BEBAE0", VA = "0x181BED0E0")]
    public bool HaveFreeToCut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600325F token=0x600325F RVA=0x1BED0E0");
    }

    [Token(Token = "0x6003260")]
    [Address(RVA = "0x1BED1F0", Offset = "0x1BEBBF0", VA = "0x181BED1F0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003260 token=0x6003260 RVA=0x1BED1F0");
    }

    [Token(Token = "0x6003261")]
    [Address(RVA = "0x1BED2D0", Offset = "0x1BEBCD0", VA = "0x181BED2D0")]
    public bool IsInside(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003261 token=0x6003261 RVA=0x1BED2D0");
    }

    [Token(Token = "0x6003262")]
    [Address(RVA = "0x1BED350", Offset = "0x1BEBD50", VA = "0x181BED350")]
    public void SetUncutTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003262 token=0x6003262 RVA=0x1BED350");
    }

    [Token(Token = "0x6003263")]
    [Address(RVA = "0x1BED3B0", Offset = "0x1BEBDB0", VA = "0x181BED3B0")]
    public NavMeshCutElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003263 token=0x6003263 RVA=0x1BED3B0");
    }
}
