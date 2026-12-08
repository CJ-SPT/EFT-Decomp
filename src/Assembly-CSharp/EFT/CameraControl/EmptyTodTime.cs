// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.CameraControl;

[Token(Token = "0x20034AA")]
public class EmptyTodTime : ITOD_Time
{
    [Token(Token = "0x4010D3B")]
    [FieldOffset(Offset = "0x10")]
    private GameDateTime _gameDateTime;

    [Token(Token = "0x4010D3C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool LockCurrentTime__BackingField;

    [Token(Token = "0x1700346B")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x6013FB2")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013FB2 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gameDateTime;
        }
        [Token(Token = "0x6013FB3")]
        [Address(RVA = "0x12D3230", Offset = "0x12D1C30", VA = "0x1812D3230", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FB3 token=0x6013FB3 RVA=0x12D3230"); }
    }

    [Token(Token = "0x1700346C")]
    public bool LockCurrentTime
    {
        [Token(Token = "0x6013FB4")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013FB4 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LockCurrentTime__BackingField;
        }
        [Token(Token = "0x6013FB5")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013FB5 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LockCurrentTime__BackingField = value;
        }
    }

    [Token(Token = "0x6013FB6")]
    [Address(RVA = "0x12D33B0", Offset = "0x12D1DB0", VA = "0x1812D33B0", Slot = "8")]
    public void AddSeconds(float i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FB6 token=0x6013FB6 RVA=0x12D33B0");
    }

    [Token(Token = "0x6013FB7")]
    [Address(RVA = "0x12D3410", Offset = "0x12D1E10", VA = "0x1812D3410")]
    public EmptyTodTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FB7 token=0x6013FB7 RVA=0x12D3410");
    }
}
