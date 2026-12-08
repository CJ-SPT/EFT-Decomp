// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200032E")]
public class BotFlashGrenade : BotData
{
    [Token(Token = "0x4001083")]
    [FieldOffset(Offset = "0x18")]
    private float _flashEndTimne;

    [Token(Token = "0x4001084")]
    [FieldOffset(Offset = "0x1C")]
    private float _shootInFlashEndTime;

    [Token(Token = "0x4001085")]
    [FieldOffset(Offset = "0x20")]
    private bool _isFlashed;

    [Token(Token = "0x4001086")]
    [FieldOffset(Offset = "0x21")]
    private bool _shallRun;

    [Token(Token = "0x4001087")]
    [FieldOffset(Offset = "0x24")]
    private Vector3? _lastTargetToShoot;

    [Token(Token = "0x4001088")]
    [FieldOffset(Offset = "0x38")]
    private BotSettingsInGameModif _lastBlindEffectModif;

    [Token(Token = "0x4001089")]
    [FieldOffset(Offset = "0x40")]
    private BotSettingsInGameModif _lastBlindEffectModif2;

    [Token(Token = "0x400108A")]
    [FieldOffset(Offset = "0x48")]
    private BotSettingsInGameModif _lastSoundEffectModif;

    [Token(Token = "0x170004B3")]
    public bool IsFlashed
    {
        [Token(Token = "0x6001468")]
        [Address(RVA = "0x8CD530", Offset = "0x8CBF30", VA = "0x1808CD530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001468 token=0x6001468 RVA=0x8CD530"); }
    }

    [Token(Token = "0x170004B4")]
    public Vector3? PlaceToShoot
    {
        [Token(Token = "0x6001469")]
        [Address(RVA = "0x8CD5C0", Offset = "0x8CBFC0", VA = "0x1808CD5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001469 token=0x6001469 RVA=0x8CD5C0"); }
    }

    [Token(Token = "0x600146A")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotFlashGrenade(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146A token=0x600146A RVA=0x700780");
    }

    [Token(Token = "0x600146B")]
    [Address(RVA = "0x8CD780", Offset = "0x8CC180", VA = "0x1808CD780")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146B token=0x600146B RVA=0x8CD780");
    }

    [Token(Token = "0x600146C")]
    [Address(RVA = "0x8CD860", Offset = "0x8CC260", VA = "0x1808CD860")]
    public bool ShallShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146C token=0x600146C RVA=0x8CD860");
    }

    [Token(Token = "0x600146D")]
    [Address(RVA = "0x8CDBB0", Offset = "0x8CC5B0", VA = "0x1808CDBB0")]
    public void AddSoundEffect(float time, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146D token=0x600146D RVA=0x8CDBB0");
    }

    [Token(Token = "0x600146E")]
    [Address(RVA = "0x8CDDA0", Offset = "0x8CC7A0", VA = "0x1808CDDA0")]
    public void AddBlindEffect(float time, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146E token=0x600146E RVA=0x8CDDA0");
    }

    [Token(Token = "0x600146F")]
    [Address(RVA = "0x8CE160", Offset = "0x8CCB60", VA = "0x1808CE160")]
    private void DismissSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146F token=0x600146F RVA=0x8CE160");
    }

    [Token(Token = "0x6001470")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnHealthEffectDestroyed(IHealthEffect obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001470 token=0x6001470 RVA=0x6C2000");
    }

    [Token(Token = "0x6001471")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnHealthEffectCreated(IHealthEffect obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001471 token=0x6001471 RVA=0x6C2000");
    }

    [Token(Token = "0x6001472")]
    [Address(RVA = "0x8CE2A0", Offset = "0x8CCCA0", VA = "0x1808CE2A0")]
    private BotSettingsInGameModif NSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001472 token=0x6001472 RVA=0x8CE2A0");
    }

    [Token(Token = "0x6001473")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001473 token=0x6001473 RVA=0x6C2000");
    }
}
