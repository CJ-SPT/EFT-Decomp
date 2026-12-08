// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000004")]
public sealed class DriveStateIconController : MonoBehaviour
{
    [Token(Token = "0x2000005")]
    private enum STATE
    {
        [Token(Token = "0x400000D")]
        OFF,

        [Token(Token = "0x400000E")]
        NOINFO,

        [Token(Token = "0x400000F")]
        GREEN,

        [Token(Token = "0x4000010")]
        ORANGE,

        [Token(Token = "0x4000011")]
        RED,

        [Token(Token = "0x4000012")]
        BLOODY,
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x20")]
    public Texture2D StorageGreen;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x28")]
    public Texture2D StorageOrange;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x30")]
    public Texture2D StorageRed;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x38")]
    public Texture2D StorageBloody;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x40")]
    public Texture2D StorageNoInfo;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x48")]
    private RawImage _image;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x0")]
    public static bool ShowIcon;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x4")]
    private static int NoInfoBusyLevel;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x8")]
    private static int HideIconBusyLevel;

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x50")]
    private STATE _state;

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x6C20A0", Offset = "0x6C0AA0", VA = "0x1806C20A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x6C20A0");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x6C2150", Offset = "0x6C0B50", VA = "0x1806C2150")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x6C2150");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x6C2250", Offset = "0x6C0C50", VA = "0x1806C2250")]
    private STATE PercentToState(int percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x6C2250");
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x6C2310", Offset = "0x6C0D10", VA = "0x1806C2310")]
    private Texture2D StateToImage(STATE state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x6C2310");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x6C23F0", Offset = "0x6C0DF0", VA = "0x1806C23F0")]
    public void SetDriveLoadState(int busyPercent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x6C23F0");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x6C2590", Offset = "0x6C0F90", VA = "0x1806C2590")]
    public DriveStateIconController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x6C2590");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x6C25E0", Offset = "0x6C0FE0", VA = "0x1806C25E0")]
    static DriveStateIconController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x6C25E0");
    }
}
