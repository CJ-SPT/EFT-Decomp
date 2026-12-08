// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FastAnimatorSystem;

[Token(Token = "0x2000008")]
public sealed class PlayableAnimator : MonoBehaviour, IPlayableAnimator
{
    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x20")]
    public Animator outputAnimator;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x28")]
    public InitialLayerInfo[] initialLayerInfo;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x30")]
    private bool _initialized;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x38")]
    private PlayableGraph _playableGraph;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x48")]
    private List<PlayableLayerProcessor> _layerProcessors;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x50")]
    private List<AnimationClip>[] _allClips;

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x58")]
    private AnimationPlayableOutput _output;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x68")]
    private AnimationLayerMixerPlayable _layerMixer;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x78")]
    private IAnimator _animator;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x80")]
    private IPlayableAnimatorCuller _culler;

    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x88")]
    private bool _manualUpdate;

    [Token(Token = "0x17000006")]
    public bool Initialized
    {
        [Token(Token = "0x6000014")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x70EAC0"); }
    }

    [Token(Token = "0x17000007")]
    public bool ManualUpdateMode
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x742320"); }
    }

    [Token(Token = "0x17000008")]
    public IAnimator FastAnimator
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x722900"); }
    }

    [Token(Token = "0x17000009")]
    public PlayableGraph Graph
    {
        [Token(Token = "0x6000017")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0xF21D40"); }
    }

    [Token(Token = "0x1700000A")]
    public int LayersCount
    {
        [Token(Token = "0x6000018")]
        [Address(RVA = "0x28707C0", Offset = "0x286F1C0", VA = "0x1828707C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x28707C0"); }
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x2870810", Offset = "0x286F210", VA = "0x182870810")]
    public void Init(
        IAnimator animator,
        IParametersCache parametersCache,
        RootMotionBlendTable rootMotionBlendTable,
        CharacterClipsKeeper clipsKeeper,
        bool manualUpdate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x2870810");
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x2870EA0", Offset = "0x286F8A0", VA = "0x182870EA0", Slot = "8")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x2870EA0");
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x2870F00", Offset = "0x286F900", VA = "0x182870F00", Slot = "9")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x2870F00");
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x2870F60", Offset = "0x286F960", VA = "0x182870F60", Slot = "10")]
    public void Process(bool isVisible, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x2870F60");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x2871240", Offset = "0x286FC40", VA = "0x182871240", Slot = "11")]
    public void SetLayerWeight(int layerIndex, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x2871240");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x28712A0", Offset = "0x286FCA0", VA = "0x1828712A0", Slot = "12")]
    public float GetLayerWeight(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x28712A0");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x2871330", Offset = "0x286FD30", VA = "0x182871330", Slot = "13")]
    public void RaiseImmediateTransitionHappened(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x2871330");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970", Slot = "14")]
    public void SetCuller(IPlayableAnimatorCuller culler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x722970");
    }

    [Token(Token = "0x6000021")]
    [Address(RVA = "0x28713B0", Offset = "0x286FDB0", VA = "0x1828713B0", Slot = "15")]
    public IPlayableLayerProcessor GetLayerProcessor(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x28713B0");
    }

    [Token(Token = "0x6000022")]
    [Address(RVA = "0x2871450", Offset = "0x286FE50", VA = "0x182871450", Slot = "16")]
    public AnimationClip GetClipByIndex(int layerIndex, int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x2871450");
    }

    [Token(Token = "0x6000023")]
    [Address(RVA = "0x2871500", Offset = "0x286FF00", VA = "0x182871500")]
    private void CreateLayerMixer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x2871500");
    }

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnAnimatorMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x6C2000");
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x2871A80", Offset = "0x2870480", VA = "0x182871A80")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x2871A80");
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlayableAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x6C3700");
    }
}
