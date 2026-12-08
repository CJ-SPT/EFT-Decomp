// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.ScreenWaterStructure;
using RenderStackStructure.RainfallDropsStructure;

namespace EFT.CameraControl;

[Token(Token = "0x20034B8")]
public class ScreenWaterController : IScreenWater
{
    [Token(Token = "0x4010D8D")]
    [FieldOffset(Offset = "0x10")]
    private readonly CameraType _cameraType;

    [Token(Token = "0x4010D8E")]
    [FieldOffset(Offset = "0x18")]
    private IRainfallDrops _precipitationOcclusion;

    [Token(Token = "0x4010D8F")]
    [FieldOffset(Offset = "0x20")]
    private RenderStackStructure.ImageEffects.ScreenWaterStructure.ScreenWater _effect;

    [Token(Token = "0x17003493")]
    public bool IsEnabled
    {
        [Token(Token = "0x6014041")]
        [Address(RVA = "0x12DB7E0", Offset = "0x12DA1E0", VA = "0x1812DB7E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014041 token=0x6014041 RVA=0x12DB7E0"); }
        [Token(Token = "0x6014042")]
        [Address(RVA = "0x12DB7F0", Offset = "0x12DA1F0", VA = "0x1812DB7F0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014042 token=0x6014042 RVA=0x12DB7F0"); }
    }

    [Token(Token = "0x6014043")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ScreenWaterController(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014043 token=0x6014043 RVA=0x700780");
    }

    [Token(Token = "0x6014044")]
    [Address(RVA = "0x12DB800", Offset = "0x12DA200", VA = "0x1812DB800")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014044 token=0x6014044 RVA=0x12DB800");
    }

    [Token(Token = "0x6014045")]
    [Address(RVA = "0x12DB890", Offset = "0x12DA290", VA = "0x1812DB890", Slot = "6")]
    public void ChangeGlassesState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014045 token=0x6014045 RVA=0x12DB890");
    }

    [Token(Token = "0x6014046")]
    [Address(RVA = "0x12DB8A0", Offset = "0x12DA2A0", VA = "0x1812DB8A0", Slot = "7")]
    public void SetInitialIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014046 token=0x6014046 RVA=0x12DB8A0");
    }

    [Token(Token = "0x6014047")]
    [Address(RVA = "0x12DB8B0", Offset = "0x12DA2B0", VA = "0x1812DB8B0", Slot = "8")]
    public void SetSpeed(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014047 token=0x6014047 RVA=0x12DB8B0");
    }

    [Token(Token = "0x6014048")]
    [Address(RVA = "0x12DB8C0", Offset = "0x12DA2C0", VA = "0x1812DB8C0", Slot = "9")]
    public void SetIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014048 token=0x6014048 RVA=0x12DB8C0");
    }

    [Token(Token = "0x6014049")]
    [Address(RVA = "0x12DB8E0", Offset = "0x12DA2E0", VA = "0x1812DB8E0", Slot = "10")]
    public void ChangeUnderRainState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014049 token=0x6014049 RVA=0x12DB8E0");
    }
}
