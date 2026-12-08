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

[Token(Token = "0x200000B")]
public sealed class PlayableLayerProcessor : IPlayableLayerProcessor
{
    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _layerIndex;

    [Token(Token = "0x4000019")]
    [FieldOffset(Offset = "0x18")]
    private readonly IPlayableAnimator _animator;

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0x20")]
    private readonly IAnimator _fastAnimator;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x28")]
    private readonly AnimationMixerPlayable _mixer;

    [Token(Token = "0x400001C")]
    [FieldOffset(Offset = "0x38")]
    private readonly PlayableNodeConnector _nodeConnector;

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x40")]
    private readonly PlayableClipBlender _clipBlender;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<MotionInfo> _activeClips;

    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<MotionInfo> _activeClipsNextState;

    [Token(Token = "0x4000020")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<AnimationClipPlayable> _playables;

    [Token(Token = "0x4000021")]
    [FieldOffset(Offset = "0x60")]
    private readonly IParametersCache _parametersCache;

    [Token(Token = "0x4000022")]
    [FieldOffset(Offset = "0x68")]
    private readonly RootMotionBlendTable _rootTable;

    [Token(Token = "0x4000023")]
    [FieldOffset(Offset = "0x70")]
    private readonly CharacterClipsKeeper _clipsKeeper;

    [Token(Token = "0x4000024")]
    [FieldOffset(Offset = "0x78")]
    private readonly List<int> _paramRelatedCurvesToApply;

    [Token(Token = "0x4000025")]
    [FieldOffset(Offset = "0x80")]
    private readonly List<int> _paramRelatedCurvesPrevFrame;

    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x88")]
    private readonly List<float> _paramRelatedCurvesValsToApply;

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x90")]
    private readonly List<int> _nextStateClips;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x98")]
    private bool _profilingEnabled;

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0xA0")]
    private List<MotionInfo> _lastFrameActiveNodes;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0xA8")]
    private int _prevStateHash;

    [Token(Token = "0x400002B")]
    [FieldOffset(Offset = "0xAC")]
    private int _prevNextStateHash;

    [Token(Token = "0x400002C")]
    [FieldOffset(Offset = "0xB0")]
    private bool _forceTranisitionHappened;

    [Token(Token = "0x1700000E")]
    public int NodesCount
    {
        [Token(Token = "0x6000034")]
        [Address(RVA = "0x2872560", Offset = "0x2870F60", VA = "0x182872560", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x2872560"); }
    }

    [Token(Token = "0x1700000F")]
    public int LayerIndex
    {
        [Token(Token = "0x6000035")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x804E20"); }
    }

    [Token(Token = "0x17000010")]
    public AnimationMixerPlayable Mixer
    {
        [Token(Token = "0x6000036")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0xCE8870"); }
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x28725B0", Offset = "0x2870FB0", VA = "0x1828725B0")]
    public PlayableLayerProcessor(
        int layerIndex,
        IPlayableAnimator animator,
        IParametersCache parametersCache,
        RootMotionBlendTable rootMotionBlendTable,
        CharacterClipsKeeper clipsKeeper,
        List<AnimationClip> allClips
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x28725B0");
    }

    [Token(Token = "0x6000038")]
    [Address(RVA = "0x2873040", Offset = "0x2871A40", VA = "0x182873040")]
    public void Process(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x2873040");
    }

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x28736A0", Offset = "0x28720A0", VA = "0x1828736A0", Slot = "7")]
    public void EnableProfiling(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x28736A0");
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "8")]
    public List<MotionInfo> GetLastProcessedActiveNodes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x702D50");
    }

    [Token(Token = "0x600003B")]
    [Address(RVA = "0x2873770", Offset = "0x2872170", VA = "0x182873770", Slot = "9")]
    public bool IsNextStateClip(int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x2873770");
    }

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x2873800", Offset = "0x2872200", VA = "0x182873800", Slot = "10")]
    public float GetNodeTime(int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x2873800");
    }

    [Token(Token = "0x600003D")]
    [Address(RVA = "0x28738E0", Offset = "0x28722E0", VA = "0x1828738E0", Slot = "11")]
    public float GetNodePreviousTime(int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x28738E0");
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x164EA70", Offset = "0x164D470", VA = "0x18164EA70", Slot = "12")]
    public void RaiseImmediateTransitionHappened()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x164EA70");
    }

    [Token(Token = "0x600003F")]
    [Address(RVA = "0x28739C0", Offset = "0x28723C0", VA = "0x1828739C0")]
    private void SquashEqualActiveClips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x28739C0");
    }

    [Token(Token = "0x6000040")]
    [Address(RVA = "0x2873BC0", Offset = "0x28725C0", VA = "0x182873BC0")]
    private void ProcessParameterRelatedCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x2873BC0");
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x28741D0", Offset = "0x2872BD0", VA = "0x1828741D0")]
    private void AddParameterRelatedCurve(int parameterHash, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x28741D0");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x28743B0", Offset = "0x2872DB0", VA = "0x1828743B0")]
    private AnimationMixerPlayable CreateMixer(List<AnimationClip> clips)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x28743B0");
    }
}
