// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Airdrop;

[Token(Token = "0x2002802")]
public class ClientAirdropManager : AirdropManager, IDisposable
{
    [Token(Token = "0x400E008")]
    private const string AIRPLANE_DELAY_MESSAGE = "AirplaneDelayMessage";

    [Token(Token = "0x400E009")]
    [FieldOffset(Offset = "0x40")]
    private ProjectilesCollector _projectilesCollector;

    [Token(Token = "0x400E00A")]
    [FieldOffset(Offset = "0x48")]
    private int _nextAirdropTimeRemaining;

    [Token(Token = "0x400E00B")]
    [FieldOffset(Offset = "0x4C")]
    private int _nextAirdropFlareRemaining;

    [Token(Token = "0x600F9EB")]
    [Address(RVA = "0xE74730", Offset = "0xE73130", VA = "0x180E74730", Slot = "6")]
    public override void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9EB token=0x600F9EB RVA=0xE74730");
    }

    [Token(Token = "0x600F9EC")]
    [Address(RVA = "0xE74750", Offset = "0xE73150", VA = "0x180E74750", Slot = "5")]
    public override void Init(bool enableAirdrops)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9EC token=0x600F9EC RVA=0xE74750");
    }

    [Token(Token = "0x600F9ED")]
    [Address(RVA = "0xE74960", Offset = "0xE73360", VA = "0x180E74960", Slot = "9")]
    public override void OnFlareSuccessEvent(bool canSendAirdrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9ED token=0x600F9ED RVA=0xE74960");
    }

    [Token(Token = "0x600F9EE")]
    [Address(RVA = "0xE74A80", Offset = "0xE73480", VA = "0x180E74A80", Slot = "8")]
    public override void AddProjectile(GameObject projectile, float expiredTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9EE token=0x600F9EE RVA=0xE74A80");
    }

    [Token(Token = "0x600F9EF")]
    [Address(RVA = "0xE74BF0", Offset = "0xE735F0", VA = "0x180E74BF0", Slot = "11")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9EF token=0x600F9EF RVA=0xE74BF0");
    }

    [Token(Token = "0x600F9F0")]
    [Address(RVA = "0xE74C80", Offset = "0xE73680", VA = "0x180E74C80")]
    public ClientAirdropManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F0 token=0x600F9F0 RVA=0xE74C80");
    }
}
