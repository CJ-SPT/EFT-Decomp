// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Animations;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B67")]
public class CustomEffector : IEffector
{
    [Serializable]
    [Token(Token = "0x2000B68")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004457")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004458")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AnimVal, AnimValProcessor> _003C_003E9__12_0;

        [Token(Token = "0x6005111")]
        [Address(RVA = "0x1E8D9F0", Offset = "0x1E8C3F0", VA = "0x181E8D9F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005111 token=0x6005111 RVA=0x1E8D9F0");
        }

        [Token(Token = "0x6005112")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005112 token=0x6005112 RVA=0x6C2000");
        }

        [Token(Token = "0x6005113")]
        [Address(RVA = "0x1E8DA90", Offset = "0x1E8C490", VA = "0x181E8DA90")]
        internal AnimValProcessor _003CInitialize_003Eb__12_0(AnimVal c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005113 token=0x6005113 RVA=0x1E8DA90");
        }
    }

    [Token(Token = "0x400444B")]
    [FieldOffset(Offset = "0x10")]
    private bool _inited;

    [Token(Token = "0x400444C")]
    [FieldOffset(Offset = "0x18")]
    public WalkPreset AimPose;

    [Token(Token = "0x400444D")]
    [FieldOffset(Offset = "0x20")]
    public float RestTransitionSpeed;

    [Token(Token = "0x400444E")]
    [FieldOffset(Offset = "0x24")]
    public float RestDelay;

    [Token(Token = "0x400444F")]
    [FieldOffset(Offset = "0x28")]
    public AnimVal RestValues;

    [Token(Token = "0x4004450")]
    [FieldOffset(Offset = "0x30")]
    public AnimValProcessor[] _aimPose;

    [Token(Token = "0x4004451")]
    [FieldOffset(Offset = "0x38")]
    private AnimValProcessor _restProcessor;

    [Token(Token = "0x4004452")]
    [FieldOffset(Offset = "0x40")]
    private float _lastActivityTime;

    [Token(Token = "0x4004453")]
    [FieldOffset(Offset = "0x44")]
    private float _initAimRotation;

    [Token(Token = "0x4004454")]
    [FieldOffset(Offset = "0x48")]
    public Player.ValueBlender PoseBlender;

    [Token(Token = "0x4004455")]
    [FieldOffset(Offset = "0x50")]
    private float _poseNormalTime;

    [Token(Token = "0x4004456")]
    [FieldOffset(Offset = "0x54")]
    private float _aimTarget;

    [Token(Token = "0x17000C93")]
    public Vector3 Offset
    {
        [Token(Token = "0x6005109")]
        [Address(RVA = "0x1E8D090", Offset = "0x1E8BA90", VA = "0x181E8D090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005109 token=0x6005109 RVA=0x1E8D090"); }
    }

    [Token(Token = "0x17000C94")]
    public bool Aim
    {
        [Token(Token = "0x600510D")]
        [Address(RVA = "0x1E8D790", Offset = "0x1E8C190", VA = "0x181E8D790")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600510D token=0x600510D RVA=0x1E8D790"); }
    }

    [Token(Token = "0x6005108")]
    [Address(RVA = "0x1E8D030", Offset = "0x1E8BA30", VA = "0x181E8D030")]
    public void UpdateActivityTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005108 token=0x6005108 RVA=0x1E8D030");
    }

    [Token(Token = "0x600510A")]
    [Address(RVA = "0x1E8D100", Offset = "0x1E8BB00", VA = "0x181E8D100", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600510A token=0x600510A RVA=0x1E8D100");
    }

    [Token(Token = "0x600510B")]
    [Address(RVA = "0x1E8D5C0", Offset = "0x1E8BFC0", VA = "0x181E8D5C0", Slot = "5")]
    public void Process(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600510B token=0x600510B RVA=0x1E8D5C0");
    }

    [Token(Token = "0x600510C")]
    [Address(RVA = "0x1E8D6F0", Offset = "0x1E8C0F0", VA = "0x181E8D6F0")]
    public void ProcessRestPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600510C token=0x600510C RVA=0x1E8D6F0");
    }

    [Token(Token = "0x600510E")]
    [Address(RVA = "0x1E8D860", Offset = "0x1E8C260", VA = "0x181E8D860", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600510E token=0x600510E RVA=0x1E8D860");
    }

    [Token(Token = "0x600510F")]
    [Address(RVA = "0x1E8D8A0", Offset = "0x1E8C2A0", VA = "0x181E8D8A0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600510F token=0x600510F RVA=0x1E8D8A0");
    }

    [Token(Token = "0x6005110")]
    [Address(RVA = "0x1E8D950", Offset = "0x1E8C350", VA = "0x181E8D950")]
    public CustomEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005110 token=0x6005110 RVA=0x1E8D950");
    }
}
