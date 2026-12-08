// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x200000C")]
public class CustomBlendTree : ICustomBlendTreeNode
{
    [Token(Token = "0x200000D")]
    public enum EBlendType : byte
    {
        [Token(Token = "0x400003F")]
        None,

        [Token(Token = "0x4000040")]
        Simple1D,

        [Token(Token = "0x4000041")]
        FreeformDirectional2D,

        [Token(Token = "0x4000042")]
        FreeformCartesian2D,

        [Token(Token = "0x4000043")]
        SimpleDirectional2D,

        [Token(Token = "0x4000044")]
        Direct,
    }

    [Token(Token = "0x4000025")]
    private const float INVERSE_PI = 1f / (float)Math.PI;

    [Token(Token = "0x4000026")]
    private const float SKIP_WEIGHT_EPSILON = 0.01f;

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector3 _cachedZeroVector;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x10")]
    private string _name;

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x18")]
    private List<ICustomBlendTreeNode> _childNodes;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0x20")]
    private List<MotionInfo> _cachedNodesInfo;

    [Token(Token = "0x400002B")]
    [FieldOffset(Offset = "0x28")]
    private EBlendType _blendType;

    [Token(Token = "0x400002C")]
    [FieldOffset(Offset = "0x2C")]
    private int _parameterXHash;

    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0x30")]
    private int _parameterYHash;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x34")]
    private int _childrenCount;

    [Token(Token = "0x400002F")]
    [FieldOffset(Offset = "0x38")]
    private float[] _childrenThresholds;

    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x40")]
    private Vector2[] _childrenPositions;

    [Token(Token = "0x4000031")]
    [FieldOffset(Offset = "0x48")]
    private int[] _directBlendHashes;

    [Token(Token = "0x4000032")]
    [FieldOffset(Offset = "0x50")]
    private float[] _childWeights;

    [Token(Token = "0x4000033")]
    [FieldOffset(Offset = "0x58")]
    private Vector3[] _childRootMotions;

    [Token(Token = "0x4000034")]
    [FieldOffset(Offset = "0x60")]
    private Quaternion[] _childRotations;

    [Token(Token = "0x4000035")]
    [FieldOffset(Offset = "0x68")]
    private float[] _childClipTimes;

    [Token(Token = "0x4000036")]
    [FieldOffset(Offset = "0x70")]
    private Vector2[] _workspaceBlendVectors;

    [Token(Token = "0x4000037")]
    [FieldOffset(Offset = "0x78")]
    private float[] _constantMagnitudes;

    [Token(Token = "0x4000038")]
    [FieldOffset(Offset = "0x80")]
    private Vector2[] _constantChildPairVectors;

    [Token(Token = "0x4000039")]
    [FieldOffset(Offset = "0x88")]
    private float[] _constantChildPairAvgMagInv;

    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x90")]
    private int[] _cropArray;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x98")]
    private bool[] _neighborArray;

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0xA0")]
    private int[][] _constantChildNeighborLists;

    [Token(Token = "0x400003D")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly bool IsLooping__BackingField;

    [Token(Token = "0x1700000D")]
    public string Name
    {
        [Token(Token = "0x600003A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x747140"); }
    }

    [Token(Token = "0x1700000E")]
    public EBlendType Type
    {
        [Token(Token = "0x600003B")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x90B210"); }
    }

    [Token(Token = "0x1700000F")]
    public int ParameterXHash
    {
        [Token(Token = "0x600003C")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x871A50"); }
    }

    [Token(Token = "0x17000010")]
    public int ParameterYHash
    {
        [Token(Token = "0x600003D")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x7C63F0"); }
    }

    [Token(Token = "0x17000011")]
    public float MaxClipTime
    {
        [Token(Token = "0x600003E")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000012")]
    public bool IsLooping
    {
        [Token(Token = "0x600003F")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x8C3F10"); }
    }

    [Token(Token = "0x17000013")]
    public Vector3 PosMotion
    {
        [Token(Token = "0x6000040")]
        [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x6E30E0"); }
    }

    [Token(Token = "0x17000014")]
    public Quaternion PosRotation
    {
        [Token(Token = "0x6000041")]
        [Address(RVA = "0x6E3CF0", Offset = "0x6E26F0", VA = "0x1806E3CF0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x6E3CF0"); }
    }

    [Token(Token = "0x17000015")]
    public int ChildrenCount
    {
        [Token(Token = "0x6000042")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x70EAD0"); }
    }

    [Token(Token = "0x6000043")]
    [Address(RVA = "0x4BA4740", Offset = "0x4BA3140", VA = "0x184BA4740")]
    public CustomBlendTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x4BA4740");
    }

    [Token(Token = "0x6000044")]
    [Address(RVA = "0x4BA4900", Offset = "0x4BA3300", VA = "0x184BA4900")]
    public CustomBlendTree(string name, EBlendType blendType, int childrenLength, int parameterXHash, int parameterYHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x4BA4900");
    }

    [Token(Token = "0x6000045")]
    [Address(RVA = "0x4BA5110", Offset = "0x4BA3B10", VA = "0x184BA5110")]
    public void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x4BA5110");
    }

    [Token(Token = "0x6000046")]
    [Address(RVA = "0x4BA5390", Offset = "0x4BA3D90", VA = "0x184BA5390")]
    internal void Deserialize(RootMotionBinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x4BA5390");
    }

    [Token(Token = "0x6000047")]
    [Address(RVA = "0x4BA5870", Offset = "0x4BA4270", VA = "0x184BA5870")]
    public void InitChilds(IEnumerable<ICustomBlendTreeNode> nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x4BA5870");
    }

    [Token(Token = "0x6000048")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void InitBlend1DParameters(float[] childrenThresholds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x72C160");
    }

    [Token(Token = "0x6000049")]
    [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
    public void InitDirectBlendParameters(int[] directBlendHashes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x718790");
    }

    [Token(Token = "0x600004A")]
    [Address(RVA = "0x4BA5920", Offset = "0x4BA4320", VA = "0x184BA5920")]
    public void InitBlend2DParameters(Vector2[] childrenPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x4BA5920");
    }

    [Token(Token = "0x600004B")]
    [Address(RVA = "0x4BA5980", Offset = "0x4BA4380", VA = "0x184BA5980")]
    private void Precompute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x4BA5980");
    }

    [Token(Token = "0x600004C")]
    [Address(RVA = "0x4BA63B0", Offset = "0x4BA4DB0", VA = "0x184BA63B0", Slot = "11")]
    public Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x4BA63B0");
    }

    [Token(Token = "0x600004D")]
    [Address(RVA = "0x4BA6450", Offset = "0x4BA4E50", VA = "0x184BA6450", Slot = "12")]
    public Quaternion ComputeDeltaRotation(float deltaTime, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x4BA6450");
    }

    [Token(Token = "0x600004E")]
    [Address(RVA = "0x4BA64D0", Offset = "0x4BA4ED0", VA = "0x184BA64D0", Slot = "13")]
    public float ComputeClipTime(IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x4BA64D0");
    }

    [Token(Token = "0x600004F")]
    [Address(RVA = "0x4BA6510", Offset = "0x4BA4F10", VA = "0x184BA6510", Slot = "14")]
    public void ComputeActiveClips(List<MotionInfo> nodes, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x4BA6510");
    }

    [Token(Token = "0x6000050")]
    [Address(RVA = "0x4BA6560", Offset = "0x4BA4F60", VA = "0x184BA6560")]
    public Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, IParametersCache parametersCache, float[] weights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=0x4BA6560");
    }

    [Token(Token = "0x6000051")]
    [Address(RVA = "0x4BA68A0", Offset = "0x4BA52A0", VA = "0x184BA68A0")]
    public Quaternion ComputeDeltaRotation(float deltaTime, IParametersCache parametersCache, float[] weights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=0x4BA68A0");
    }

    [Token(Token = "0x6000052")]
    [Address(RVA = "0x4BA6AE0", Offset = "0x4BA54E0", VA = "0x184BA6AE0")]
    public float ComputeClipTime(IParametersCache parametersCache, float[] weights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=0x4BA6AE0");
    }

    [Token(Token = "0x6000053")]
    [Address(RVA = "0x4BA6D10", Offset = "0x4BA5710", VA = "0x184BA6D10")]
    public void ComputeActiveNodes(List<MotionInfo> nodes, IParametersCache parametersCache, float[] weights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=0x4BA6D10");
    }

    [Token(Token = "0x6000054")]
    [Address(RVA = "0x4BA6FB0", Offset = "0x4BA59B0", VA = "0x184BA6FB0")]
    public void ComputeWeights(float blendValueX, float blendValueY, ref float[] weights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=0x4BA6FB0");
    }

    [Token(Token = "0x6000055")]
    [Address(RVA = "0x4BA70B0", Offset = "0x4BA5AB0", VA = "0x184BA70B0")]
    private void CalculateWeights(IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=0x4BA70B0");
    }

    [Token(Token = "0x6000056")]
    [Address(RVA = "0x4BA7390", Offset = "0x4BA5D90", VA = "0x184BA7390")]
    private float GetWeightFreeformDirectional(int i, int j, Vector2 blendPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=0x4BA7390");
    }

    [Token(Token = "0x6000057")]
    [Address(RVA = "0x4BA7630", Offset = "0x4BA6030", VA = "0x184BA7630")]
    private void GetWeightsFreeformDirectional(float blendValueX, float blendValueY, bool preCompute = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=0x4BA7630");
    }

    [Token(Token = "0x6000058")]
    [Address(RVA = "0x4BA7CF0", Offset = "0x4BA66F0", VA = "0x184BA7CF0")]
    private void GetWeightsFreeformCartesian(float blendValueX, float blendValueY, bool preCompute = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x4BA7CF0");
    }

    [Token(Token = "0x6000059")]
    [Address(RVA = "0x4BA80E0", Offset = "0x4BA6AE0", VA = "0x184BA80E0")]
    private void GetWeights2DSimpleDirectional(float blendValueX, float blendValueY)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x4BA80E0");
    }

    [Token(Token = "0x600005A")]
    [Address(RVA = "0x4BA8610", Offset = "0x4BA7010", VA = "0x184BA8610")]
    private void GetWeights1D(float blendValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x4BA8610");
    }

    [Token(Token = "0x600005B")]
    [Address(RVA = "0x4BA8890", Offset = "0x4BA7290", VA = "0x184BA8890")]
    private float WeightForIndex(int index, float blend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x4BA8890");
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x4BA8AB0", Offset = "0x4BA74B0", VA = "0x184BA8AB0")]
    private void GetWeightsDirectBlend(IParametersCache allParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x4BA8AB0");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x4BA8C00", Offset = "0x4BA7600", VA = "0x184BA8C00")]
    private Vector3 CommonBlendAllChilds(in float[] childBlends, in Vector3[] childRootPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x4BA8C00");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x4BA8D50", Offset = "0x4BA7750", VA = "0x184BA8D50")]
    private Quaternion CommonBlendAllChilds(in float[] childBlends, in Quaternion[] childRotations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x4BA8D50");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x4BA8F90", Offset = "0x4BA7990", VA = "0x184BA8F90")]
    private float CommonBlendAllChilds(in float[] childBlends, in float[] childClipTimes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x4BA8F90");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x4BA9000", Offset = "0x4BA7A00", VA = "0x184BA9000")]
    private float Angle(Vector2 lhs, Vector2 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x4BA9000");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x4BA9180", Offset = "0x4BA7B80", VA = "0x184BA9180")]
    static CustomBlendTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x4BA9180");
    }
}
