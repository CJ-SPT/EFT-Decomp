// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x200000B")]
public class ComputedTreeNode : ComputedNode
{
    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x40")]
    private CustomBlendTree _customBlendTree;

    [Token(Token = "0x400001C")]
    [FieldOffset(Offset = "0x48")]
    private float[] _weightsBuffer;

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x50")]
    private float[] _weightsBuffer2;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x58")]
    private ushort[] _computedWeights;

    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x60")]
    private int _totalStepsX;

    [Token(Token = "0x4000020")]
    [FieldOffset(Offset = "0x64")]
    private int _totalStepsY;

    [Token(Token = "0x4000021")]
    [FieldOffset(Offset = "0x68")]
    private int _totalChildrens;

    [Token(Token = "0x4000022")]
    [FieldOffset(Offset = "0x6C")]
    private bool _storeRotations;

    [Token(Token = "0x4000023")]
    [FieldOffset(Offset = "0x70")]
    private RootMotionBlendTable.ParameterSettings _parameterX;

    [Token(Token = "0x4000024")]
    [FieldOffset(Offset = "0x78")]
    private RootMotionBlendTable.ParameterSettings _parameterY;

    [Token(Token = "0x1700000A")]
    public override int ParameterXHash
    {
        [Token(Token = "0x6000029")]
        [Address(RVA = "0x4BA3080", Offset = "0x4BA1A80", VA = "0x184BA3080", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x4BA3080"); }
    }

    [Token(Token = "0x1700000B")]
    public override int ParameterYHash
    {
        [Token(Token = "0x600002A")]
        [Address(RVA = "0x4BA30A0", Offset = "0x4BA1AA0", VA = "0x184BA30A0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x4BA30A0"); }
    }

    [Token(Token = "0x1700000C")]
    public override EComputedNodeType NodeType
    {
        [Token(Token = "0x600002B")]
        [Address(RVA = "0x2257580", Offset = "0x2255F80", VA = "0x182257580", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x2257580"); }
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x4BA30C0", Offset = "0x4BA1AC0", VA = "0x184BA30C0")]
    public ComputedTreeNode(IBlendParametersKeeper blendParamsKeeper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x4BA30C0");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x4BA30D0", Offset = "0x4BA1AD0", VA = "0x184BA30D0", Slot = "18")]
    public override void StoreAllVariants(RootMotionBlendTable rootMotionTable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x4BA30D0");
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x4BA3380", Offset = "0x4BA1D80", VA = "0x184BA3380")]
    private void AllocComputedData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x4BA3380");
    }

    [Token(Token = "0x600002F")]
    [Address(RVA = "0x4BA3470", Offset = "0x4BA1E70", VA = "0x184BA3470")]
    private int GetWeightsOffset(int stepX, int stepY)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x4BA3470");
    }

    [Token(Token = "0x6000030")]
    [Address(RVA = "0x4BA3480", Offset = "0x4BA1E80", VA = "0x184BA3480")]
    public ComputedTreeNode(
        CustomBlendTree customBlendTree,
        ICustomBlendTreeNode originalNode,
        IBlendParametersKeeper blendParamsKeeper,
        bool storeRotations
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x4BA3480");
    }

    [Token(Token = "0x6000031")]
    [Address(RVA = "0x4BA37C0", Offset = "0x4BA21C0", VA = "0x184BA37C0", Slot = "19")]
    public override void ChildrensInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x4BA37C0");
    }

    [Token(Token = "0x6000032")]
    [Address(RVA = "0x4BA3880", Offset = "0x4BA2280", VA = "0x184BA3880", Slot = "22")]
    public override Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, IParametersCache allParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x4BA3880");
    }

    [Token(Token = "0x6000033")]
    [Address(RVA = "0x4BA3980", Offset = "0x4BA2380", VA = "0x184BA3980", Slot = "23")]
    public override Quaternion ComputeDeltaRotation(float deltaTime, IParametersCache allParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x4BA3980");
    }

    [Token(Token = "0x6000034")]
    [Address(RVA = "0x4BA3AA0", Offset = "0x4BA24A0", VA = "0x184BA3AA0", Slot = "24")]
    public override float ComputeClipTime(IParametersCache allParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x4BA3AA0");
    }

    [Token(Token = "0x6000035")]
    [Address(RVA = "0x4BA3B30", Offset = "0x4BA2530", VA = "0x184BA3B30", Slot = "25")]
    public override void ComputeActiveClips(List<MotionInfo> nodes, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x4BA3B30");
    }

    [Token(Token = "0x6000036")]
    [Address(RVA = "0x4BA3BD0", Offset = "0x4BA25D0", VA = "0x184BA3BD0")]
    private void CalculateWeights(IParametersCache allParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x4BA3BD0");
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x4BA3DF0", Offset = "0x4BA27F0", VA = "0x184BA3DF0")]
    private void Blend(int stepX, int stepY1, int stepY2, float t, float[] weightsBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x4BA3DF0");
    }

    [Token(Token = "0x6000038")]
    [Address(RVA = "0x4BA3FF0", Offset = "0x4BA29F0", VA = "0x184BA3FF0", Slot = "20")]
    public override void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x4BA3FF0");
    }

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x4BA41A0", Offset = "0x4BA2BA0", VA = "0x184BA41A0", Slot = "21")]
    internal override void Deserialize(RootMotionBinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x4BA41A0");
    }
}
