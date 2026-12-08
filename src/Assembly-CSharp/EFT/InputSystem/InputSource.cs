// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InputSystem;

[Serializable]
[Token(Token = "0x200234A")]
public sealed class InputSource
{
    [Token(Token = "0x400CA9D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly KeyCode[] ValidKeyCodes;

    [Token(Token = "0x400CA9E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly string[] ValidAxes;

    [Token(Token = "0x400CA9F")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<EGameKey, List<KeyCode>> ForbiddenForAxisWithDefaultKey;

    [Token(Token = "0x400CAA0")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool isAxis;

    [Token(Token = "0x400CAA1")]
    [FieldOffset(Offset = "0x18")]
    public List<KeyCode> keyCode;

    [Token(Token = "0x400CAA2")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public string axisName;

    [Token(Token = "0x400CAA3")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool positiveAxis;

    [Token(Token = "0x400CAA4")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public float deadZone;

    [Token(Token = "0x400CAA5")]
    [FieldOffset(Offset = "0x30")]
    [DefaultValue(1f)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public float sensitivity;

    [Token(Token = "0x17002007")]
    [JsonIgnore]
    public bool IsEmpty
    {
        [Token(Token = "0x600E12A")]
        [Address(RVA = "0xC79B10", Offset = "0xC78510", VA = "0x180C79B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E12A token=0x600E12A RVA=0xC79B10"); }
    }

    [Token(Token = "0x600E12B")]
    [Address(RVA = "0xC79B70", Offset = "0xC78570", VA = "0x180C79B70")]
    public static InputSource NewKeyInputSource(params KeyCode[] keys)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E12B token=0x600E12B RVA=0xC79B70");
    }

    [Token(Token = "0x600E12C")]
    [Address(RVA = "0xC79C70", Offset = "0xC78670", VA = "0x180C79C70", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E12C token=0x600E12C RVA=0xC79C70");
    }

    [Token(Token = "0x600E12D")]
    [Address(RVA = "0xC79E60", Offset = "0xC78860", VA = "0x180C79E60")]
    public string ToShortString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E12D token=0x600E12D RVA=0xC79E60");
    }

    [Token(Token = "0x600E12E")]
    [Address(RVA = "0xC79FB0", Offset = "0xC789B0", VA = "0x180C79FB0")]
    public InputSource Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E12E token=0x600E12E RVA=0xC79FB0");
    }

    [Token(Token = "0x600E12F")]
    [Address(RVA = "0xC7A140", Offset = "0xC78B40", VA = "0x180C7A140")]
    public void AddKey(KeyCode key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E12F token=0x600E12F RVA=0xC7A140");
    }

    [Token(Token = "0x600E130")]
    [Address(RVA = "0xC7A230", Offset = "0xC78C30", VA = "0x180C7A230")]
    public bool Check(EGameKey gameKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E130 token=0x600E130 RVA=0xC7A230");
    }

    [Token(Token = "0x600E131")]
    [Address(RVA = "0xC6A010", Offset = "0xC68A10", VA = "0x180C6A010", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E131 token=0x600E131 RVA=0xC6A010");
    }

    [Token(Token = "0x600E132")]
    [Address(RVA = "0xC7A3C0", Offset = "0xC78DC0", VA = "0x180C7A3C0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E132 token=0x600E132 RVA=0xC7A3C0");
    }

    [Token(Token = "0x600E133")]
    [Address(RVA = "0xC7A5D0", Offset = "0xC78FD0", VA = "0x180C7A5D0")]
    public static EKeyPress Listen(ref InputSource inputSource, EGameKey gameKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E133 token=0x600E133 RVA=0xC7A5D0");
    }

    [Token(Token = "0x600E134")]
    [Address(RVA = "0xC7A8B0", Offset = "0xC792B0", VA = "0x180C7A8B0")]
    public void MoveControlButtonsToStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E134 token=0x600E134 RVA=0xC7A8B0");
    }

    [Token(Token = "0x600E135")]
    [Address(RVA = "0xC7AF50", Offset = "0xC79950", VA = "0x180C7AF50")]
    public InputSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E135 token=0x600E135 RVA=0xC7AF50");
    }

    [Token(Token = "0x600E136")]
    [Address(RVA = "0xC7B010", Offset = "0xC79A10", VA = "0x180C7B010")]
    static InputSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E136 token=0x600E136 RVA=0xC7B010");
    }
}
