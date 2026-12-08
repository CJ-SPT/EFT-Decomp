// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200060A")]
public class ShotsGroupSettings
{
    [Token(Token = "0x4002136")]
    [FieldOffset(Offset = "0x10")]
    public int StartShotIndex;

    [Token(Token = "0x4002137")]
    [FieldOffset(Offset = "0x14")]
    public int EndShotIndex;

    [Token(Token = "0x4002138")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Разброс силы вращения, который добавляется к общим расчетам")]
    public Vector2 ShotRecoilRotationStrength;

    [Token(Token = "0x4002139")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Разброс смещения позиции, который добавляется к общим расчетам")]
    public Vector2 ShotRecoilPositionStrength;

    [Token(Token = "0x400213A")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Разброс угла вращения, который добавляется к общим расчетам")]
    public Vector2 ShotRecoilRadianRange;

    [Token(Token = "0x6002E79")]
    [Address(RVA = "0x1B91FA0", Offset = "0x1B909A0", VA = "0x181B91FA0")]
    public bool IsShotIndexInRange(int shotIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E79 token=0x6002E79 RVA=0x1B91FA0");
    }

    [Token(Token = "0x6002E7A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShotsGroupSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E7A token=0x6002E7A RVA=0x6C2000");
    }
}
