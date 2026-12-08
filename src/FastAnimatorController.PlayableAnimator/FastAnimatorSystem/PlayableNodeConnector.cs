// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;
using UnityEngine.Animations;

namespace FastAnimatorSystem;

[Token(Token = "0x200000C")]
public class PlayableNodeConnector
{
    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0x10")]
    private IPlayableAnimator _animator;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x18")]
    private IPlayableLayerProcessor _layerProcessor;

    [Token(Token = "0x400002F")]
    [FieldOffset(Offset = "0x20")]
    private List<AnimationClipPlayable> _playables;

    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x28")]
    private List<int> _previousConnected;

    [Token(Token = "0x6000043")]
    [Address(RVA = "0x2874740", Offset = "0x2873140", VA = "0x182874740")]
    public PlayableNodeConnector(IPlayableAnimator animator, IPlayableLayerProcessor layerProcessor, List<AnimationClipPlayable> playables)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x2874740");
    }

    [Token(Token = "0x6000044")]
    [Address(RVA = "0x2874980", Offset = "0x2873380", VA = "0x182874980")]
    public void Process(List<MotionInfo> activeNodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x2874980");
    }
}
