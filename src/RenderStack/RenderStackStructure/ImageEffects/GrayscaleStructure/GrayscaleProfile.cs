// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GrayscaleStructure;

[Token(Token = "0x2000079")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Grayscale")]
public class GrayscaleProfile : ImageEffectProfile<Grayscale>
{
    [Token(Token = "0x400038C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _effectAmount;

    [Token(Token = "0x400038D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x17000151")]
    public Material Material
    {
        [Token(Token = "0x600031E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031E token=0x600031E RVA=0x78C440"); }
    }

    [Token(Token = "0x17000152")]
    public float EffectAmount
    {
        [Token(Token = "0x600031F")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031F token=0x600031F RVA=0x8BCB50"); }
    }

    [Token(Token = "0x6000320")]
    [Address(RVA = "0x4A1B340", Offset = "0x4A19D40", VA = "0x184A1B340", Slot = "6")]
    protected override Grayscale CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000320 token=0x6000320 RVA=0x4A1B340");
    }

    [Token(Token = "0x6000321")]
    [Address(RVA = "0x4A1B3E0", Offset = "0x4A19DE0", VA = "0x184A1B3E0")]
    public GrayscaleProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000321 token=0x6000321 RVA=0x4A1B3E0");
    }
}
