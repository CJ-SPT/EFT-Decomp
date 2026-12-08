// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020B3")]
public class AnimatorResetter : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20020B4")]
    public class LayerState
    {
        [Token(Token = "0x400BD50")]
        [FieldOffset(Offset = "0x10")]
        public string layerName;

        [Token(Token = "0x400BD51")]
        [FieldOffset(Offset = "0x18")]
        public string stateName;

        [Token(Token = "0x600D333")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LayerState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D333 token=0x600D333 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20020B5")]
    public class ParameterDefault
    {
        [Token(Token = "0x400BD52")]
        [FieldOffset(Offset = "0x10")]
        public string name;

        [Token(Token = "0x400BD53")]
        [FieldOffset(Offset = "0x18")]
        public AnimatorControllerParameterType type;

        [Token(Token = "0x400BD54")]
        [FieldOffset(Offset = "0x1C")]
        public float floatValue;

        [Token(Token = "0x400BD55")]
        [FieldOffset(Offset = "0x20")]
        public int intValue;

        [Token(Token = "0x400BD56")]
        [FieldOffset(Offset = "0x24")]
        public bool boolValue;

        [Token(Token = "0x600D334")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ParameterDefault()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D334 token=0x600D334 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20020B6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x400BD57")]
        [FieldOffset(Offset = "0x10")]
        public string runtimeLayerName;

        [Token(Token = "0x600D335")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D335 token=0x600D335 RVA=0x6C2000");
        }

        [Token(Token = "0x600D336")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CSoftReset_003Eb__0(LayerState e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D336 token=0x600D336 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x400BD4D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x400BD4E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<LayerState> _entryStates;

    [Token(Token = "0x400BD4F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<ParameterDefault> _defaultParameters;

    [Token(Token = "0x600D331")]
    [Address(RVA = "0xB39E80", Offset = "0xB38880", VA = "0x180B39E80")]
    public void SoftReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D331 token=0x600D331 RVA=0xB39E80");
    }

    [Token(Token = "0x600D332")]
    [Address(RVA = "0xB3A430", Offset = "0xB38E30", VA = "0x180B3A430")]
    public AnimatorResetter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D332 token=0x600D332 RVA=0xB3A430");
    }
}
