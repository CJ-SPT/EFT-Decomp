// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;
using UnityEngine.Animations;

namespace FastAnimatorSystem;

[Token(Token = "0x200000A")]
public interface IPlayableLayerProcessor
{
    [Token(Token = "0x1700000B")]
    int NodesCount
    {
        [Token(Token = "0x600002B")]
        get;
    }

    [Token(Token = "0x1700000C")]
    int LayerIndex
    {
        [Token(Token = "0x600002C")]
        get;
    }

    [Token(Token = "0x1700000D")]
    AnimationMixerPlayable Mixer
    {
        [Token(Token = "0x600002D")]
        get;
    }

    [Token(Token = "0x600002E")]
    void EnableProfiling(bool val);

    [Token(Token = "0x600002F")]
    List<MotionInfo> GetLastProcessedActiveNodes();

    [Token(Token = "0x6000030")]
    bool IsNextStateClip(int clipIndex);

    [Token(Token = "0x6000031")]
    float GetNodeTime(int clipIndex);

    [Token(Token = "0x6000032")]
    float GetNodePreviousTime(int clipIndex);

    [Token(Token = "0x6000033")]
    void RaiseImmediateTransitionHappened();
}
