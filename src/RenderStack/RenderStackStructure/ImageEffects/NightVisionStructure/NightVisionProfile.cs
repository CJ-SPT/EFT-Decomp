// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.NightVisionStructure;

[Token(Token = "0x2000066")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Night Vision")]
public class NightVisionProfile : ImageEffectProfile<NightVision>
{
    [Token(Token = "0x4000322")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000323")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture _noiseTex;

    [Token(Token = "0x1700011C")]
    public Shader Shader
    {
        [Token(Token = "0x60002A1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060002A1 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700011D")]
    public Texture NoiseTex
    {
        [Token(Token = "0x60002A2")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060002A2 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseTex;
        }
    }

    [Token(Token = "0x60002A3")]
    [Address(RVA = "0x4A16A10", Offset = "0x4A15410", VA = "0x184A16A10", Slot = "6")]
    protected override NightVision CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A3 token=0x60002A3 RVA=0x4A16A10");
    }

    [Token(Token = "0x60002A4")]
    [Address(RVA = "0x4A16A80", Offset = "0x4A15480", VA = "0x184A16A80")]
    public NightVisionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A4 token=0x60002A4 RVA=0x4A16A80");
    }
}
