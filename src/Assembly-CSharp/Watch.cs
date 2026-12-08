// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000962")]
public class Watch : MonoBehaviour
{
    [Token(Token = "0x400375C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _hourHand;

    [Token(Token = "0x400375D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _minuteHand;

    [Token(Token = "0x400375E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _secondHand;

    [Token(Token = "0x400375F")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _curve;

    [Token(Token = "0x4003760")]
    [FieldOffset(Offset = "0x40")]
    private float _acceleration;

    [Token(Token = "0x4003761")]
    [FieldOffset(Offset = "0x48")]
    private DateTime _startingDateTime;

    [Token(Token = "0x4003762")]
    [FieldOffset(Offset = "0x50")]
    private TimeSpan _timeDifference;

    [Token(Token = "0x17000AEB")]
    private DateTime GetCurrentLocationTime
    {
        [Token(Token = "0x6004414")]
        [Address(RVA = "0x1D7EEE0", Offset = "0x1D7D8E0", VA = "0x181D7EEE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004414 token=0x6004414 RVA=0x1D7EEE0"); }
    }

    [Token(Token = "0x6004415")]
    [Address(RVA = "0x1D7EFD0", Offset = "0x1D7D9D0", VA = "0x181D7EFD0")]
    public void Init(TimeSpan timeDifference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004415 token=0x6004415 RVA=0x1D7EFD0");
    }

    [Token(Token = "0x6004416")]
    [Address(RVA = "0x1D7F250", Offset = "0x1D7DC50", VA = "0x181D7F250")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004416 token=0x6004416 RVA=0x1D7F250");
    }

    [Token(Token = "0x6004417")]
    [Address(RVA = "0x711DD0", Offset = "0x7107D0", VA = "0x180711DD0")]
    public Watch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004417 token=0x6004417 RVA=0x711DD0");
    }
}
