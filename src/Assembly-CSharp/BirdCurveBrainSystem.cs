// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Animals;
using Il2CppDummyDll;

[Token(Token = "0x20006DE")]
public class BirdCurveBrainSystem : ComponentSystem<BirdCurveBrain, BirdCurveBrainSystem>
{
    [Token(Token = "0x17000885")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x6003328")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06003328 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000886")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x6003329")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06003329 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600332A")]
    [Address(RVA = "0x1C02710", Offset = "0x1C01110", VA = "0x181C02710", Slot = "12")]
    protected override void UpdateComponent(BirdCurveBrain component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600332A token=0x600332A RVA=0x1C02710");
    }

    [Token(Token = "0x600332B")]
    [Address(RVA = "0x1C02780", Offset = "0x1C01180", VA = "0x181C02780", Slot = "13")]
    protected override void LateUpdateComponent(BirdCurveBrain component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600332B token=0x600332B RVA=0x1C02780");
    }

    [Token(Token = "0x600332C")]
    [Address(RVA = "0x1C027C0", Offset = "0x1C011C0", VA = "0x181C027C0")]
    public BirdCurveBrainSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600332C token=0x600332C RVA=0x1C027C0");
    }
}
