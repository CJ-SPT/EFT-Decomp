// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Effects;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011A5")]
public class FilterCutoffCalculator
{
    [Token(Token = "0x4006C33")]
    private const float MIN_FILTER_FREQUENCY = 20f;

    [Token(Token = "0x4006C34")]
    private const float MAX_FILTER_FREQUENCY = 20000f;

    [Token(Token = "0x4006C35")]
    [FieldOffset(Offset = "0x10")]
    private readonly FloorHeightCalculator _floorHeightCalculator;

    [Token(Token = "0x4006C36")]
    [FieldOffset(Offset = "0x18")]
    private readonly AbstractLogger _logger;

    [Token(Token = "0x6007508")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public FilterCutoffCalculator(FloorHeightCalculator floorHeightCalculator, AbstractLogger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007508 token=0x6007508 RVA=0x6FF8D0");
    }

    [Token(Token = "0x6007509")]
    [Address(RVA = "0x22140D0", Offset = "0x2212AD0", VA = "0x1822140D0")]
    public void Compute(
        AudioOcclusionEQPreset preset,
        float occlusion,
        DirectionalWeights influencedWeights,
        float heightDistance,
        bool isPropagationActive,
        float floorHeightSetting,
        float isolationFactor,
        bool isInDiffEvn,
        out float lowPassFreq,
        out float highPassFreq
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007509 token=0x6007509 RVA=0x22140D0");
    }
}
