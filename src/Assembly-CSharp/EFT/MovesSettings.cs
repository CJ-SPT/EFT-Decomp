// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x200176D")]
public sealed class MovesSettings : IMovesSettings
{
    [Token(Token = "0x4008C26")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("VaultSettings")]
    public readonly VaultSettings VaultSettings;

    [Token(Token = "0x4008C27")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ClimbSettings")]
    public readonly ClimbSettings ClimbSettings;

    [Token(Token = "0x17001713")]
    private IVaultSettings EFT_002EVaulting_002EIMovesSettings_002EVaultSettings
    {
        [Token(Token = "0x600985F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600985F token=0x600985F RVA=0x747140"); }
    }

    [Token(Token = "0x17001714")]
    private IClimbSettings EFT_002EVaulting_002EIMovesSettings_002EClimbSettings
    {
        [Token(Token = "0x6009860")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009860 token=0x6009860 RVA=0x765DD0"); }
    }

    [Token(Token = "0x6009861")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MovesSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009861 token=0x6009861 RVA=0x6C2000");
    }
}
