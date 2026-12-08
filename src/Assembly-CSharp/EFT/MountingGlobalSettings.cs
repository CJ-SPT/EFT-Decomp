// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001777")]
public sealed class MountingGlobalSettings
{
    [Token(Token = "0x4008C52")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("PointDetectionSettings")]
    public MountingPointDetectionSettings PointDetectionSettings;

    [Token(Token = "0x4008C53")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("MovementSettings")]
    public MountingMovementSettings MovementSettings;

    [Token(Token = "0x6009880")]
    [Address(RVA = "0x2525780", Offset = "0x2524180", VA = "0x182525780")]
    public MountingGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009880 token=0x6009880 RVA=0x2525780");
    }
}
