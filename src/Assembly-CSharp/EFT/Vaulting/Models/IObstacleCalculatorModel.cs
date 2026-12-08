// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A8")]
public interface IObstacleCalculatorModel
{
    [Token(Token = "0x1700265A")]
    Collider TargetCollider
    {
        [Token(Token = "0x600FF80")]
        get;
    }

    [Token(Token = "0x1700265B")]
    float MainObstacleLength
    {
        [Token(Token = "0x600FF81")]
        get;
    }

    [Token(Token = "0x1700265C")]
    float MainObstacleHeight
    {
        [Token(Token = "0x600FF82")]
        get;
    }

    [Token(Token = "0x1700265D")]
    float DistanceToMainObstacle
    {
        [Token(Token = "0x600FF83")]
        get;
    }

    [Token(Token = "0x1700265E")]
    float BehindObstacleRatio
    {
        [Token(Token = "0x600FF84")]
        get;
    }

    [Token(Token = "0x1700265F")]
    float? MinRoofHeight
    {
        [Token(Token = "0x600FF85")]
        get;
    }

    [Token(Token = "0x17002660")]
    bool IsTerrain
    {
        [Token(Token = "0x600FF86")]
        get;
    }

    [Token(Token = "0x600FF87")]
    void CalculateSurface(GridSurfaceCalculatorDataTransferModel data);
}
