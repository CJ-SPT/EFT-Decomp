// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x200000F")]
public interface ICustomBlendTreeNode
{
    [Token(Token = "0x17000016")]
    string Name
    {
        [Token(Token = "0x6000062")]
        get;
    }

    [Token(Token = "0x17000017")]
    int ParameterXHash
    {
        [Token(Token = "0x6000063")]
        get;
    }

    [Token(Token = "0x17000018")]
    int ParameterYHash
    {
        [Token(Token = "0x6000064")]
        get;
    }

    [Token(Token = "0x17000019")]
    float MaxClipTime
    {
        [Token(Token = "0x6000065")]
        get;
    }

    [Token(Token = "0x1700001A")]
    bool IsLooping
    {
        [Token(Token = "0x6000066")]
        get;
    }

    [Token(Token = "0x1700001B")]
    Vector3 PosMotion
    {
        [Token(Token = "0x6000067")]
        get;
    }

    [Token(Token = "0x1700001C")]
    Quaternion PosRotation
    {
        [Token(Token = "0x6000068")]
        get;
    }

    [Token(Token = "0x6000069")]
    Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, IParametersCache parametersCache);

    [Token(Token = "0x600006A")]
    Quaternion ComputeDeltaRotation(float deltaTime, IParametersCache parametersCache);

    [Token(Token = "0x600006B")]
    float ComputeClipTime(IParametersCache parametersCache);

    [Token(Token = "0x600006C")]
    void ComputeActiveClips(List<MotionInfo> nodes, IParametersCache parametersCache);
}
