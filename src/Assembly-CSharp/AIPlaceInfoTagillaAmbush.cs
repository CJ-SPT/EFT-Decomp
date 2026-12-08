// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200069F")]
public class AIPlaceInfoTagillaAmbush : AIPlaceInfo
{
    [Token(Token = "0x20006A0")]
    public enum EPointSearchType
    {
        [Token(Token = "0x4002838")]
        Random = 1,

        [Token(Token = "0x4002839")]
        Nearest,
    }

    [Token(Token = "0x4002834")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private readonly List<Transform> _ambushPoints;

    [Token(Token = "0x4002835")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private readonly EPointSearchType _pointSearchType;

    [Token(Token = "0x4002836")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    private readonly float _maxAmbushDistance;

    [Token(Token = "0x60031C4")]
    [Address(RVA = "0x1BD86B0", Offset = "0x1BD70B0", VA = "0x181BD86B0", Slot = "10")]
    protected override void OnEnterPlace(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031C4 token=0x60031C4 RVA=0x1BD86B0");
    }

    [Token(Token = "0x60031C5")]
    [Address(RVA = "0x1BD86F0", Offset = "0x1BD70F0", VA = "0x181BD86F0", Slot = "11")]
    protected override void OnLeavePlace(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031C5 token=0x60031C5 RVA=0x1BD86F0");
    }

    [Token(Token = "0x60031C6")]
    [Address(RVA = "0x1BD8770", Offset = "0x1BD7170", VA = "0x181BD8770")]
    private void DoTagillaAmbush(Player player, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031C6 token=0x60031C6 RVA=0x1BD8770");
    }

    [Token(Token = "0x60031C7")]
    [Address(RVA = "0x1BD8970", Offset = "0x1BD7370", VA = "0x181BD8970")]
    private Transform GetAmbushPoint(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031C7 token=0x60031C7 RVA=0x1BD8970");
    }

    [Token(Token = "0x60031C8")]
    [Address(RVA = "0x1BD8DE0", Offset = "0x1BD77E0", VA = "0x181BD8DE0")]
    private void DoAmbush(BotOwner ambushOwner, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031C8 token=0x60031C8 RVA=0x1BD8DE0");
    }

    [Token(Token = "0x60031C9")]
    [Address(RVA = "0x1BD8E10", Offset = "0x1BD7810", VA = "0x181BD8E10")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031C9 token=0x60031C9 RVA=0x1BD8E10");
    }

    [Token(Token = "0x60031CA")]
    [Address(RVA = "0x1BD93B0", Offset = "0x1BD7DB0", VA = "0x181BD93B0")]
    public AIPlaceInfoTagillaAmbush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031CA token=0x60031CA RVA=0x1BD93B0");
    }
}
