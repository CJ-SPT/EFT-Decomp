// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Animations;

namespace FastAnimatorSystem;

[Token(Token = "0x2000009")]
public class PlayableClipBlender
{
    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x10")]
    private double _currentStateNormalizedTime;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x18")]
    private double _nextStateNormalizedTime;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x20")]
    private IPlayableAnimator _animator;

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x28")]
    private IPlayableLayerProcessor _layerProcessor;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x30")]
    private List<AnimationClip> _allClips;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x38")]
    private List<AnimationClipPlayable> _playables;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x40")]
    private int _swapCounter;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0x44")]
    private bool _prev;

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x2871B50", Offset = "0x2870550", VA = "0x182871B50")]
    public PlayableClipBlender(IPlayableLayerProcessor layerProcessor, List<AnimationClipPlayable> playables, List<AnimationClip> allClips)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x2871B50");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x2871C60", Offset = "0x2870660", VA = "0x182871C60")]
    public void BlendClips(
        bool isInTransition,
        bool isTransitionWasInterrupted,
        float startTranNormalizedOffset,
        List<int> nextStateNodeIndexes,
        List<MotionInfo> nodes,
        float stateSpeed,
        float nextStateSpeed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x2871C60");
    }

    [Token(Token = "0x6000029")]
    [Address(RVA = "0x2872260", Offset = "0x2870C60", VA = "0x182872260")]
    private void ResetTimeDuringTransition(bool isInTransition, bool isTransitionWasInterrupted, float startTranNormalizedOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x2872260");
    }

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x28722C0", Offset = "0x2870CC0", VA = "0x1828722C0")]
    private float GetTotalWeight(
        bool isInTransition,
        List<int> nextStateNodeIndexes,
        List<MotionInfo> nodes,
        bool calcOnlyCurrentStateWeights = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x28722C0");
    }
}
