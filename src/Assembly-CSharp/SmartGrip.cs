// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

[Token(Token = "0x2000B58")]
public class SmartGrip : GripPose
{
    [Token(Token = "0x4004404")]
    [FieldOffset(Offset = "0x48")]
    public Quaternion _initial;

    [Token(Token = "0x4004405")]
    [FieldOffset(Offset = "0x58")]
    public Transform Targets;

    [Token(Token = "0x4004406")]
    [FieldOffset(Offset = "0x60")]
    public Transform Pivot;

    [Token(Token = "0x4004407")]
    [FieldOffset(Offset = "0x68")]
    public bool IkEnabled;

    [Token(Token = "0x4004408")]
    [FieldOffset(Offset = "0x70")]
    private LimbIK[] _fingers;

    [Token(Token = "0x4004409")]
    [FieldOffset(Offset = "0x78")]
    public Transform DEBUG_TARGET;

    [Token(Token = "0x400440A")]
    [FieldOffset(Offset = "0x80")]
    public float Weight;

    [Token(Token = "0x6005066")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public override void CacheAndDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005066 token=0x6005066 RVA=0x6C2000");
    }

    [Token(Token = "0x6005067")]
    [Address(RVA = "0x1E86DF0", Offset = "0x1E857F0", VA = "0x181E86DF0", Slot = "10")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005067 token=0x6005067 RVA=0x1E86DF0");
    }

    [Token(Token = "0x6005068")]
    [Address(RVA = "0x1E87530", Offset = "0x1E85F30", VA = "0x181E87530")]
    public void LookAt(Vector3 target, bool debug = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005068 token=0x6005068 RVA=0x1E87530");
    }

    [Token(Token = "0x6005069")]
    [Address(RVA = "0x1E87820", Offset = "0x1E86220", VA = "0x181E87820")]
    public void EnableIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005069 token=0x6005069 RVA=0x1E87820");
    }

    [Token(Token = "0x600506A")]
    [Address(RVA = "0x1E87920", Offset = "0x1E86320", VA = "0x181E87920")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600506A token=0x600506A RVA=0x1E87920");
    }

    [Token(Token = "0x600506B")]
    [Address(RVA = "0x1E87AD0", Offset = "0x1E864D0", VA = "0x181E87AD0")]
    public SmartGrip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600506B token=0x600506B RVA=0x1E87AD0");
    }
}
