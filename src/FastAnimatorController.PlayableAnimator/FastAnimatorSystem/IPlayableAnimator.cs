// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;

namespace FastAnimatorSystem;

[Token(Token = "0x2000005")]
public interface IPlayableAnimator
{
    [Token(Token = "0x17000001")]
    IAnimator FastAnimator
    {
        [Token(Token = "0x6000004")]
        get;
    }

    [Token(Token = "0x17000002")]
    PlayableGraph Graph
    {
        [Token(Token = "0x6000005")]
        get;
    }

    [Token(Token = "0x17000003")]
    int LayersCount
    {
        [Token(Token = "0x6000006")]
        get;
    }

    [Token(Token = "0x17000004")]
    bool ManualUpdateMode
    {
        [Token(Token = "0x6000007")]
        get;
    }

    [Token(Token = "0x6000008")]
    void Play();

    [Token(Token = "0x6000009")]
    void Stop();

    [Token(Token = "0x600000A")]
    void Process(bool isVisible, float dt);

    [Token(Token = "0x600000B")]
    void SetLayerWeight(int layerIndex, float weight);

    [Token(Token = "0x600000C")]
    float GetLayerWeight(int layerIndex);

    [Token(Token = "0x600000D")]
    void RaiseImmediateTransitionHappened(int layerIndex);

    [Token(Token = "0x600000E")]
    void SetCuller(IPlayableAnimatorCuller culler);

    [Token(Token = "0x600000F")]
    IPlayableLayerProcessor GetLayerProcessor(int layerIndex);

    [Token(Token = "0x6000010")]
    AnimationClip GetClipByIndex(int layerIndex, int clipIndex);
}
