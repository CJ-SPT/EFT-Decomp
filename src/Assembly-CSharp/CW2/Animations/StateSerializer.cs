// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace CW2.Animations;

[Token(Token = "0x2001021")]
public class StateSerializer
{
    [Token(Token = "0x2001022")]
    public enum ActionState
    {
        [Token(Token = "0x400646B")]
        Idle,

        [Token(Token = "0x400646C")]
        Fire,

        [Token(Token = "0x400646D")]
        Reload,

        [Token(Token = "0x400646E")]
        GetPistol,

        [Token(Token = "0x400646F")]
        GetRifle,

        [Token(Token = "0x4006470")]
        Misfire,
    }

    [Token(Token = "0x2001023")]
    public enum PoseState
    {
        [Token(Token = "0x4006472")]
        Stay,

        [Token(Token = "0x4006473")]
        Sit,

        [Token(Token = "0x4006474")]
        Lay,

        [Token(Token = "0x4006475")]
        Jump,
    }

    [Token(Token = "0x2001024")]
    public enum SpeedState
    {
        [Token(Token = "0x4006477")]
        Walk,

        [Token(Token = "0x4006478")]
        Run,

        [Token(Token = "0x4006479")]
        Sprint,
    }

    [Token(Token = "0x400645F")]
    [FieldOffset(Offset = "0x10")]
    public ActionState Action;

    [Token(Token = "0x4006460")]
    [FieldOffset(Offset = "0x14")]
    public bool Aim;

    [Token(Token = "0x4006461")]
    [FieldOffset(Offset = "0x18")]
    public int EquipedItem;

    [Token(Token = "0x4006462")]
    [FieldOffset(Offset = "0x1C")]
    public int Ammo;

    [Token(Token = "0x4006463")]
    [FieldOffset(Offset = "0x20")]
    public bool Forvard;

    [Token(Token = "0x4006464")]
    [FieldOffset(Offset = "0x21")]
    public bool Backward;

    [Token(Token = "0x4006465")]
    [FieldOffset(Offset = "0x22")]
    public bool Right;

    [Token(Token = "0x4006466")]
    [FieldOffset(Offset = "0x23")]
    public bool Left;

    [Token(Token = "0x4006467")]
    [FieldOffset(Offset = "0x24")]
    public PoseState Pose;

    [Token(Token = "0x4006468")]
    [FieldOffset(Offset = "0x28")]
    public SpeedState Speed;

    [Token(Token = "0x4006469")]
    [FieldOffset(Offset = "0x2C")]
    public bool IsHit;

    [Token(Token = "0x6006C0B")]
    [Address(RVA = "0x217DC50", Offset = "0x217C650", VA = "0x18217DC50")]
    public void ReadState(int state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C0B token=0x6006C0B RVA=0x217DC50");
    }

    [Token(Token = "0x6006C0C")]
    [Address(RVA = "0x217DC70", Offset = "0x217C670", VA = "0x18217DC70")]
    public int WriteState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C0C token=0x6006C0C RVA=0x217DC70");
    }

    [Token(Token = "0x6006C0D")]
    [Address(RVA = "0x217DD10", Offset = "0x217C710", VA = "0x18217DD10")]
    private void Serialize(bool write, ref int state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C0D token=0x6006C0D RVA=0x217DD10");
    }

    [Token(Token = "0x6006C0E")]
    [Address(RVA = "0x217DE90", Offset = "0x217C890", VA = "0x18217DE90")]
    private static void Serialize(bool write, ref int state, ref int position, ref bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C0E token=0x6006C0E RVA=0x217DE90");
    }

    [Token(Token = "0x6006C0F")]
    [Address(RVA = "0x217DED0", Offset = "0x217C8D0", VA = "0x18217DED0")]
    private static void Serialize(bool write, ref int state, ref int position, ref int value, int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C0F token=0x6006C0F RVA=0x217DED0");
    }

    [Token(Token = "0x6006C10")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StateSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C10 token=0x6006C10 RVA=0x6C2000");
    }
}
