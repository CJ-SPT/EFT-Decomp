// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007EE")]
public class WedgesController
{
    [Token(Token = "0x4002E96")]
    public const float SDistSafeRewarmMine = 81f;

    [Token(Token = "0x4002E97")]
    public const int MaxPlantAttempts = 3;

    [Token(Token = "0x4002E98")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _maxRewarmMinePlanted;

    [Token(Token = "0x4002E99")]
    [FieldOffset(Offset = "0x14")]
    private int _rewarmMinePlanted;

    [Token(Token = "0x4002E9A")]
    [FieldOffset(Offset = "0x18")]
    private int _plantedTries;

    [Token(Token = "0x17000941")]
    public int MaxRewarmMinePlanted
    {
        [Token(Token = "0x6003836")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06003836 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxRewarmMinePlanted;
        }
    }

    [Token(Token = "0x17000942")]
    public int RewarmMinePlanted
    {
        [Token(Token = "0x6003837")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x06003837 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rewarmMinePlanted;
        }
    }

    [Token(Token = "0x17000943")]
    public int PlantedTries
    {
        [Token(Token = "0x6003838")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06003838 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._plantedTries;
        }
    }

    [Token(Token = "0x6003839")]
    [Address(RVA = "0x1C7E790", Offset = "0x1C7D190", VA = "0x181C7E790")]
    public WedgesController(BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003839 token=0x6003839 RVA=0x1C7E790");
    }

    [Token(Token = "0x600383A")]
    [Address(RVA = "0x1C7E7F0", Offset = "0x1C7D1F0", VA = "0x181C7E7F0")]
    public bool TryBeginPlantAttempt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600383A token=0x600383A RVA=0x1C7E7F0");
    }

    [Token(Token = "0x600383B")]
    [Address(RVA = "0x1C7E810", Offset = "0x1C7D210", VA = "0x181C7E810")]
    public bool CanPlantMoreRewarmMines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600383B token=0x600383B RVA=0x1C7E810");
    }

    [Token(Token = "0x600383C")]
    [Address(RVA = "0x1C7E820", Offset = "0x1C7D220", VA = "0x181C7E820")]
    public void RegisterRewarmMinePlanted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600383C token=0x600383C RVA=0x1C7E820");
    }
}
