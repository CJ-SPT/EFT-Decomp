// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B5A")]
public struct ReloadWithAmmo
{
    [Token(Token = "0x2001B5B")]
    public enum EReloadWithAmmoStatus
    {
        [Token(Token = "0x4009F52")]
        None,

        [Token(Token = "0x4009F53")]
        StartReload,

        [Token(Token = "0x4009F54")]
        EndReload,

        [Token(Token = "0x4009F55")]
        AbortReload,
    }

    [Token(Token = "0x4009F49")]
    private const int MAX_AMMO_IDS = 63;

    [Token(Token = "0x4009F4A")]
    private const int MAX_RELOAD_STATUS = 3;

    [Token(Token = "0x4009F4B")]
    [FieldOffset(Offset = "0x0")]
    public bool Reload;

    [Token(Token = "0x4009F4C")]
    [FieldOffset(Offset = "0x1")]
    public bool FastReload;

    [Token(Token = "0x4009F4D")]
    [FieldOffset(Offset = "0x4")]
    public EReloadWithAmmoStatus ReloadWithAmmoStatus;

    [Token(Token = "0x4009F4E")]
    [FieldOffset(Offset = "0x8")]
    public int AmmoLoadedToMag;

    [Token(Token = "0x4009F4F")]
    [FieldOffset(Offset = "0x10")]
    public string[] AmmoIds;

    [Token(Token = "0x4009F50")]
    [FieldOffset(Offset = "0x18")]
    public int[] ShellsIds;

    [Token(Token = "0x600B2A8")]
    [Address(RVA = "0x837150", Offset = "0x835B50", VA = "0x180837150")]
    public static void Serialize(IBitStream serializer, ref ReloadWithAmmo reloadWithAmmoPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A8 token=0x600B2A8 RVA=0x837150");
    }

    [Token(Token = "0x600B2A9")]
    [Address(RVA = "0x837440", Offset = "0x835E40", VA = "0x180837440", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A9 token=0x600B2A9 RVA=0x837440");
    }
}
