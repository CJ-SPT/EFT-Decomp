// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FastAnimatorSystem.TestAnimatorEnvironment;

[Token(Token = "0x20013FE")]
public class TestAnimatorBenchmarkMover : MonoBehaviour
{
    [Token(Token = "0x4007993")]
    [FieldOffset(Offset = "0x20")]
    public TestAnimatorSkeleton fastSkeletonPrefab;

    [Token(Token = "0x4007994")]
    [FieldOffset(Offset = "0x28")]
    public TestAnimatorSkeleton origSkeletonPrefab;

    [Token(Token = "0x4007995")]
    [FieldOffset(Offset = "0x30")]
    public float speed;

    [Token(Token = "0x4007996")]
    [FieldOffset(Offset = "0x34")]
    public float deltaTreshhold;

    [Token(Token = "0x4007997")]
    [FieldOffset(Offset = "0x38")]
    public float actualDelta;

    [Token(Token = "0x4007998")]
    [FieldOffset(Offset = "0x3C")]
    public int spawnCount;

    [Token(Token = "0x4007999")]
    [FieldOffset(Offset = "0x40")]
    private int _directX;

    [Token(Token = "0x400799A")]
    [FieldOffset(Offset = "0x44")]
    private int _directY;

    [Token(Token = "0x400799B")]
    [FieldOffset(Offset = "0x48")]
    private int _inert;

    [Token(Token = "0x400799C")]
    [FieldOffset(Offset = "0x4C")]
    private int _isJumping;

    [Token(Token = "0x400799D")]
    [FieldOffset(Offset = "0x50")]
    private List<IAnimator> _animators;

    [Token(Token = "0x400799E")]
    [FieldOffset(Offset = "0x58")]
    private List<TestAnimatorSkeleton> _skeletons;

    [Token(Token = "0x400799F")]
    [FieldOffset(Offset = "0x60")]
    private float _prevDirX;

    [Token(Token = "0x40079A0")]
    [FieldOffset(Offset = "0x64")]
    private float _prevDirY;

    [Token(Token = "0x60081F7")]
    [Address(RVA = "0x2340C80", Offset = "0x233F680", VA = "0x182340C80")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081F7 token=0x60081F7 RVA=0x2340C80");
    }

    [Token(Token = "0x60081F8")]
    [Address(RVA = "0x2341840", Offset = "0x2340240", VA = "0x182341840")]
    private void CreateAnimators(int count, TestAnimatorSkeleton skeletonPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081F8 token=0x60081F8 RVA=0x2341840");
    }

    [Token(Token = "0x60081F9")]
    [Address(RVA = "0x2341E80", Offset = "0x2340880", VA = "0x182341E80")]
    public TestAnimatorBenchmarkMover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081F9 token=0x60081F9 RVA=0x2341E80");
    }
}
