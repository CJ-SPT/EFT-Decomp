// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003580")]
public sealed class MaterialColor : MaterialData
{
    [Token(Token = "0x40111FD")]
    [FieldOffset(Offset = "0x28")]
    public string ParemeterName;

    [Token(Token = "0x40111FE")]
    [FieldOffset(Offset = "0x30")]
    [ColorUsage(true, true)]
    public Color ColorOn;

    [Token(Token = "0x40111FF")]
    [FieldOffset(Offset = "0x40")]
    [ColorUsage(true, true)]
    public Color ColorOff;

    [Token(Token = "0x6014844")]
    [Address(RVA = "0x13960E0", Offset = "0x1394AE0", VA = "0x1813960E0", Slot = "5")]
    public override void TurnLights(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014844 token=0x6014844 RVA=0x13960E0");
    }

    [Token(Token = "0x6014845")]
    [Address(RVA = "0x1396310", Offset = "0x1394D10", VA = "0x181396310", Slot = "6")]
    public override void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014845 token=0x6014845 RVA=0x1396310");
    }

    [Token(Token = "0x6014846")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MaterialColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014846 token=0x6014846 RVA=0x6C2000");
    }
}
