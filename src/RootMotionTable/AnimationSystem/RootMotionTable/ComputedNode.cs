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

[Token(Token = "0x2000008")]
public abstract class ComputedNode : ICustomBlendTreeNode
{
    [Token(Token = "0x2000009")]
    public enum EComputedNodeType : byte
    {
        [Token(Token = "0x4000018")]
        None,

        [Token(Token = "0x4000019")]
        Clip,

        [Token(Token = "0x400001A")]
        Tree,
    }

    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x10")]
    public List<ComputedNode> Childs;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly int ParameterXHash__BackingField;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private readonly int ParameterYHash__BackingField;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly float MaxClipTime__BackingField;

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsLooping__BackingField;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x28")]
    internal ICustomBlendTreeNode OriginalNode;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x30")]
    internal IBlendParametersKeeper BlendParamsKeeper;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x38")]
    protected string NodeName;

    [Token(Token = "0x17000002")]
    public string Name
    {
        [Token(Token = "0x6000013")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x72C150"); }
    }

    [Token(Token = "0x17000003")]
    public Vector3 PosMotion
    {
        [Token(Token = "0x6000014")]
        [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x6E30E0"); }
    }

    [Token(Token = "0x17000004")]
    public Quaternion PosRotation
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x6E3CF0", Offset = "0x6E26F0", VA = "0x1806E3CF0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x6E3CF0"); }
    }

    [Token(Token = "0x17000005")]
    public virtual int ParameterXHash
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "15")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x78F5F0"); }
    }

    [Token(Token = "0x17000006")]
    public virtual int ParameterYHash
    {
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20", Slot = "16")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x7DDD20"); }
    }

    [Token(Token = "0x17000007")]
    public float MaxClipTime
    {
        [Token(Token = "0x6000018")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x7D5CA0"); }
    }

    [Token(Token = "0x17000008")]
    public bool IsLooping
    {
        [Token(Token = "0x6000019")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x6C3560"); }
        [Token(Token = "0x600001A")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x6C3570"); }
    }

    [Token(Token = "0x17000009")]
    public virtual EComputedNodeType NodeType
    {
        [Token(Token = "0x600001B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x6C3680"); }
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x4BA1DC0", Offset = "0x4BA07C0", VA = "0x184BA1DC0")]
    public static void ProcessParameterRec(ComputedNode node, Action<int> paramProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x4BA1DC0");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x4BA1F20", Offset = "0x4BA0920", VA = "0x184BA1F20")]
    public static Vector3 ComputeRootMotion(
        Animator animator,
        float deltaTime,
        float stateNormalizedTime,
        IParametersCache allParameters,
        Dictionary<int, ComputedNode> _cachedNodes
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x4BA1F20");
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x4BA2720", Offset = "0x4BA1120", VA = "0x184BA2720")]
    internal ComputedNode(IBlendParametersKeeper blendParamsKeeper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x4BA2720");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x4BA28A0", Offset = "0x4BA12A0", VA = "0x184BA28A0")]
    internal ComputedNode(ICustomBlendTreeNode originalNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x4BA28A0");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public virtual void StoreAllVariants(RootMotionBlendTable rootMotionTable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x6C2000");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public virtual void ChildrensInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x6C2000");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x4BA2A20", Offset = "0x4BA1420", VA = "0x184BA2A20", Slot = "20")]
    public virtual void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x4BA2A20");
    }

    [Token(Token = "0x6000021")]
    [Address(RVA = "0x4BA2A80", Offset = "0x4BA1480", VA = "0x184BA2A80", Slot = "21")]
    internal virtual void Deserialize(RootMotionBinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x4BA2A80");
    }

    [Token(Token = "0x6000022")]
    [Address(RVA = "0x4BA2B20", Offset = "0x4BA1520", VA = "0x184BA2B20", Slot = "22")]
    public virtual Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x4BA2B20");
    }

    [Token(Token = "0x6000023")]
    [Address(RVA = "0x4BA2B60", Offset = "0x4BA1560", VA = "0x184BA2B60", Slot = "23")]
    public virtual Quaternion ComputeDeltaRotation(float deltaTime, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x4BA2B60");
    }

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x4BA2BA0", Offset = "0x4BA15A0", VA = "0x184BA2BA0", Slot = "24")]
    public virtual float ComputeClipTime(IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x4BA2BA0");
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x4BA2BE0", Offset = "0x4BA15E0", VA = "0x184BA2BE0", Slot = "25")]
    public virtual void ComputeActiveClips(List<MotionInfo> nodes, IParametersCache parametersCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x4BA2BE0");
    }
}
