// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.WaterStructure.Logic;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Serializable]
[Token(Token = "0x2000109")]
public class WaterEffectsSettings : IWaterSettings
{
    [Serializable]
    [Token(Token = "0x200010A")]
    public class FoamProperties
    {
        [Token(Token = "0x4000846")]
        [FieldOffset(Offset = "0x10")]
        public bool Enabled;

        [Token(Token = "0x4000847")]
        [FieldOffset(Offset = "0x14")]
        public ERenderResolution RenderResolution;

        [Token(Token = "0x4000848")]
        [FieldOffset(Offset = "0x18")]
        public Texture2D Texture;

        [Token(Token = "0x4000849")]
        [FieldOffset(Offset = "0x20")]
        public Vector2 Direction;

        [Token(Token = "0x400084A")]
        [FieldOffset(Offset = "0x28")]
        public Vector4 Tiling;

        [Token(Token = "0x400084B")]
        [FieldOffset(Offset = "0x38")]
        public Vector4 Speed;

        [Token(Token = "0x400084C")]
        [FieldOffset(Offset = "0x48")]
        public Vector2 Intensity;

        [Token(Token = "0x600073B")]
        [Address(RVA = "0x4AC9360", Offset = "0x4AC7D60", VA = "0x184AC9360")]
        public FoamProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073B token=0x600073B RVA=0x4AC9360");
        }
    }

    [Token(Token = "0x4000845")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private FoamProperties _foamProperties;

    [Token(Token = "0x1700030E")]
    public FoamProperties GetFoamProperties
    {
        [Token(Token = "0x6000739")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000739 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._foamProperties;
        }
    }

    [Token(Token = "0x600073A")]
    [Address(RVA = "0x4AC9230", Offset = "0x4AC7C30", VA = "0x184AC9230")]
    public WaterEffectsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073A token=0x600073A RVA=0x4AC9230");
    }
}
