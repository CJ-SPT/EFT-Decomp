// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Vehicle;

[Serializable]
[Token(Token = "0x2003213")]
public struct BTRMapPath
{
    [Token(Token = "0x40103A0")]
    [FieldOffset(Offset = "0x0")]
    public string mapID;

    [Token(Token = "0x40103A1")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("pathsConfigurations")]
    public PathConfig[] pathsConfigurations;

    [Token(Token = "0x40103A2")]
    [FieldOffset(Offset = "0x10")]
    public float DiameterWheel;

    [Token(Token = "0x40103A3")]
    [FieldOffset(Offset = "0x14")]
    public float HeightWheel;

    [Token(Token = "0x40103A4")]
    [FieldOffset(Offset = "0x18")]
    public float HeightWheelMaxPosLimit;

    [Token(Token = "0x40103A5")]
    [FieldOffset(Offset = "0x1C")]
    public float HeightWheelMinPosLimit;

    [Token(Token = "0x40103A6")]
    [FieldOffset(Offset = "0x20")]
    public float SnapToSurfaceWheelsSpeed;

    [Token(Token = "0x40103A7")]
    [FieldOffset(Offset = "0x24")]
    public float CheckSurfaceForWheelsTimer;

    [Token(Token = "0x40103A8")]
    [FieldOffset(Offset = "0x28")]
    public float HeightWheelOffset;

    [Token(Token = "0x40103A9")]
    [FieldOffset(Offset = "0x30")]
    public string BtrSkin;

    [Token(Token = "0x40103AA")]
    [FieldOffset(Offset = "0x38")]
    public float SuspensionRestLength;

    [Token(Token = "0x40103AB")]
    [FieldOffset(Offset = "0x3C")]
    public float SuspensionTravel;

    [Token(Token = "0x40103AC")]
    [FieldOffset(Offset = "0x40")]
    public float SuspensionSpringStiffness;

    [Token(Token = "0x40103AD")]
    [FieldOffset(Offset = "0x44")]
    public float SuspensionDamperStiffness;

    [Token(Token = "0x40103AE")]
    [FieldOffset(Offset = "0x48")]
    public float SuspensionWheelRadius;
}
