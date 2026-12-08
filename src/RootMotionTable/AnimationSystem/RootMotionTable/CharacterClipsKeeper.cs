// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x2000004")]
public sealed class CharacterClipsKeeper : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000005")]
    public struct LayerData
    {
        [Token(Token = "0x4000003")]
        [FieldOffset(Offset = "0x0")]
        public AnimationClipData[] clips;
    }

    [Serializable]
    [Token(Token = "0x2000006")]
    public struct AnimationClipData
    {
        [Token(Token = "0x4000004")]
        [FieldOffset(Offset = "0x0")]
        public AnimationClip clip;

        [Token(Token = "0x4000005")]
        [FieldOffset(Offset = "0x8")]
        public RootMotionBlendTable.ParameterRelatedCurve[] parameterRelatedCurves;
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x18")]
    public LayerData[] Clips;

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x4B9FF60", Offset = "0x4B9E960", VA = "0x184B9FF60")]
    public int GetClipIndex(int layerIndex, AnimationClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x4B9FF60");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CharacterClipsKeeper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x9624C0");
    }
}
