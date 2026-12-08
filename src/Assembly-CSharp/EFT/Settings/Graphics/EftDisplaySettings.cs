// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Settings.Graphics;

[Token(Token = "0x2002280")]
public struct EftDisplaySettings : IEquatable<EftDisplaySettings>
{
    [Token(Token = "0x400C66B")]
    [FieldOffset(Offset = "0x0")]
    public byte Display;

    [Token(Token = "0x400C66C")]
    [FieldOffset(Offset = "0x4")]
    [JsonConverter(typeof(FullScreenModeJsonConverter))]
    public FullScreenMode FullScreenMode;

    [Token(Token = "0x400C66D")]
    [FieldOffset(Offset = "0x8")]
    public EftResolution Resolution;

    [Token(Token = "0x400C66E")]
    [FieldOffset(Offset = "0x10")]
    public AspectRatio AspectRatio;

    [Token(Token = "0x600DDBB")]
    [Address(RVA = "0xC39A00", Offset = "0xC38400", VA = "0x180C39A00", Slot = "4")]
    public bool Equals(EftDisplaySettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDBB token=0x600DDBB RVA=0xC39A00");
    }

    [Token(Token = "0x600DDBC")]
    [Address(RVA = "0xC39A70", Offset = "0xC38470", VA = "0x180C39A70", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDBC token=0x600DDBC RVA=0xC39A70");
    }

    [Token(Token = "0x600DDBD")]
    [Address(RVA = "0xC39B60", Offset = "0xC38560", VA = "0x180C39B60", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDBD token=0x600DDBD RVA=0xC39B60");
    }
}
