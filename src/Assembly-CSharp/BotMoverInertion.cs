// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200051F")]
public class BotMoverInertion : BotData
{
    [Token(Token = "0x4001C62")]
    public const float MAX_INERTION = 0.3f;

    [Token(Token = "0x4001C63")]
    public const float CLAMP_ANG = 85f;

    [Token(Token = "0x4001C64")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _lastInertion;

    [Token(Token = "0x4001C65")]
    [FieldOffset(Offset = "0x28")]
    private BotPathController _pathController;

    [Token(Token = "0x4001C66")]
    [FieldOffset(Offset = "0x30")]
    private float _collectedAng;

    [Token(Token = "0x4001C67")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _currentOffset;

    [Token(Token = "0x1700061F")]
    public float InertionDownSpeed
    {
        [Token(Token = "0x6002651")]
        [Address(RVA = "0x1AD1550", Offset = "0x1ACFF50", VA = "0x181AD1550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002651 token=0x6002651 RVA=0x1AD1550"); }
    }

    [Token(Token = "0x17000620")]
    public float _collectedAngDownSpeed
    {
        [Token(Token = "0x6002652")]
        [Address(RVA = "0x1AD1570", Offset = "0x1ACFF70", VA = "0x181AD1570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002652 token=0x6002652 RVA=0x1AD1570"); }
    }

    [Token(Token = "0x6002653")]
    [Address(RVA = "0x1AD1590", Offset = "0x1ACFF90", VA = "0x181AD1590")]
    public BotMoverInertion(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002653 token=0x6002653 RVA=0x1AD1590");
    }

    [Token(Token = "0x6002654")]
    [Address(RVA = "0x1AD1680", Offset = "0x1AD0080", VA = "0x181AD1680")]
    public void Activate(BotPathController pathController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002654 token=0x6002654 RVA=0x1AD1680");
    }

    [Token(Token = "0x6002655")]
    [Address(RVA = "0x1AD17B0", Offset = "0x1AD01B0", VA = "0x181AD17B0")]
    public void DropOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002655 token=0x6002655 RVA=0x1AD17B0");
    }

    [Token(Token = "0x6002656")]
    [Address(RVA = "0x1AD1840", Offset = "0x1AD0240", VA = "0x181AD1840")]
    public Vector3 AddToInertion(Vector3 realDelta, Vector3 curPos, out Vector3 currentOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002656 token=0x6002656 RVA=0x1AD1840");
    }

    [Token(Token = "0x6002657")]
    [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
    public Vector3 GetOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002657 token=0x6002657 RVA=0xDC7250");
    }

    [Token(Token = "0x6002658")]
    [Address(RVA = "0x1AD17B0", Offset = "0x1AD01B0", VA = "0x181AD17B0")]
    private void OnWayChanged(bool havePrevWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002658 token=0x6002658 RVA=0x1AD17B0");
    }

    [Token(Token = "0x6002659")]
    [Address(RVA = "0x1AD1EE0", Offset = "0x1AD08E0", VA = "0x181AD1EE0")]
    private void DownGradeCollected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002659 token=0x6002659 RVA=0x1AD1EE0");
    }

    [Token(Token = "0x600265A")]
    [Address(RVA = "0x1AD1F90", Offset = "0x1AD0990", VA = "0x181AD1F90")]
    private void AddcollectedAng(float ang, bool isLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600265A token=0x600265A RVA=0x1AD1F90");
    }

    [Token(Token = "0x600265B")]
    [Address(RVA = "0x1AD1FD0", Offset = "0x1AD09D0", VA = "0x181AD1FD0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600265B token=0x600265B RVA=0x1AD1FD0");
    }

    [Token(Token = "0x600265C")]
    [Address(RVA = "0x1AD2070", Offset = "0x1AD0A70", VA = "0x181AD2070")]
    public void UpdateOnCoef(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600265C token=0x600265C RVA=0x1AD2070");
    }
}
