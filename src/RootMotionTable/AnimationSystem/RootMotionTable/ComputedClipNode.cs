// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x2000007")]
public class ComputedClipNode : ComputedNode
{
    [Token(Token = "0x4000006")]
    private const int POSITION_AND_ROTATION_CURVES_COUNT = 7;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _posMotion;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x4C")]
    private float _timeScale;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x50")]
    private float _maxClipTime;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x54")]
    private int _clipIndex;

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x58")]
    private bool _useCurvesForDeltaPosition;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x5C")]
    private MotionInfo _motionInfo;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x6C")]
    private bool _storesRotation;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x70")]
    private AnimationCurve[] _rootCurves;

    [Token(Token = "0x17000001")]
    public override EComputedNodeType NodeType
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x746A10"); }
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x4BA0000", Offset = "0x4B9EA00", VA = "0x184BA0000")]
    public ComputedClipNode(IBlendParametersKeeper blendParametersKeeper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x4BA0000");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x4BA0070", Offset = "0x4B9EA70", VA = "0x184BA0070")]
    public ComputedClipNode(
        ICustomBlendTreeNode originalNode,
        int clipIndex,
        float timeScale,
        bool useCurvesForDP,
        AnimationCurve[] rootCurves
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x4BA0070");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x4BA06E0", Offset = "0x4B9F0E0", VA = "0x184BA06E0", Slot = "18")]
    public override void StoreAllVariants(RootMotionBlendTable rootMotionTable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x4BA06E0");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x4BA0840", Offset = "0x4B9F240", VA = "0x184BA0840", Slot = "22")]
    public override Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x4BA0840");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x4BA0D30", Offset = "0x4B9F730", VA = "0x184BA0D30", Slot = "23")]
    public override Quaternion ComputeDeltaRotation(float deltaTime, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x4BA0D30");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0", Slot = "24")]
    public override float ComputeClipTime(IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x8613C0");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x4BA1210", Offset = "0x4B9FC10", VA = "0x184BA1210", Slot = "25")]
    public override void ComputeActiveClips(List<MotionInfo> nodes, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x4BA1210");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x4BA12E0", Offset = "0x4B9FCE0", VA = "0x184BA12E0", Slot = "20")]
    public override void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x4BA12E0");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x4BA14D0", Offset = "0x4B9FED0", VA = "0x184BA14D0", Slot = "21")]
    internal override void Deserialize(RootMotionBinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x4BA14D0");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x4BA1780", Offset = "0x4BA0180", VA = "0x184BA1780")]
    private void SerializeCurve(BinaryWriter writer, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x4BA1780");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x4BA1A50", Offset = "0x4BA0450", VA = "0x184BA1A50")]
    private void DeserializeCurve(RootMotionBinaryReader reader, out AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x4BA1A50");
    }
}
