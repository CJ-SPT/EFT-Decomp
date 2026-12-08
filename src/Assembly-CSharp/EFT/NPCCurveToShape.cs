// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020B9")]
public class NPCCurveToShape : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20020BA")]
    public class NamedBlendshape
    {
        [Token(Token = "0x400BD6D")]
        [FieldOffset(Offset = "0x10")]
        public string name;

        [Token(Token = "0x400BD6E")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 100f)]
        public float targetWeight;

        [Token(Token = "0x400BD6F")]
        [FieldOffset(Offset = "0x1C")]
        [HideInInspector]
        public int index;

        [Token(Token = "0x600D341")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public NamedBlendshape()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D341 token=0x600D341 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400BD68")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x400BD69")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SkinnedMeshRenderer _meshRenderer;

    [Token(Token = "0x400BD6A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private string _curveName;

    [Token(Token = "0x400BD6B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<NamedBlendshape> _blendshapes;

    [Token(Token = "0x400BD6C")]
    [FieldOffset(Offset = "0x40")]
    private int _curveHash;

    [Token(Token = "0x600D33D")]
    [Address(RVA = "0xB3B670", Offset = "0xB3A070", VA = "0x180B3B670")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D33D token=0x600D33D RVA=0xB3B670");
    }

    [Token(Token = "0x600D33E")]
    [Address(RVA = "0xB3B6B0", Offset = "0xB3A0B0", VA = "0x180B3B6B0")]
    private void CacheBlendshapeIndices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D33E token=0x600D33E RVA=0xB3B6B0");
    }

    [Token(Token = "0x600D33F")]
    [Address(RVA = "0xB3BB00", Offset = "0xB3A500", VA = "0x180B3BB00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D33F token=0x600D33F RVA=0xB3BB00");
    }

    [Token(Token = "0x600D340")]
    [Address(RVA = "0xB3BE50", Offset = "0xB3A850", VA = "0x180B3BE50")]
    public NPCCurveToShape()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D340 token=0x600D340 RVA=0xB3BE50");
    }
}
