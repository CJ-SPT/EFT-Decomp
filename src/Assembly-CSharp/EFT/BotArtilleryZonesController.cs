// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001875")]
public class BotArtilleryZonesController
{
    [Token(Token = "0x40091B7")]
    [FieldOffset(Offset = "0x0")]
    public static readonly ShellingZoneBotData DefaultZoneData;

    [Token(Token = "0x40091B8")]
    [FieldOffset(Offset = "0x10")]
    public Dictionary<string, ShellingZoneBotData> ActiveZonesOnMap;

    [Token(Token = "0x40091B9")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotsController _botsController;

    [Token(Token = "0x40091BA")]
    [FieldOffset(Offset = "0x20")]
    private float _settedTime;

    [Token(Token = "0x40091BB")]
    [FieldOffset(Offset = "0x28")]
    private List<string> _zonesToRemove;

    [Token(Token = "0x40091BC")]
    [FieldOffset(Offset = "0x30")]
    private readonly string _logTag;

    [Token(Token = "0x6009C2A")]
    [Address(RVA = "0x2558C70", Offset = "0x2557670", VA = "0x182558C70")]
    public BotArtilleryZonesController(BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C2A token=0x6009C2A RVA=0x2558C70");
    }

    [Token(Token = "0x6009C2B")]
    [Address(RVA = "0x2558EB0", Offset = "0x25578B0", VA = "0x182558EB0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C2B token=0x6009C2B RVA=0x2558EB0");
    }

    [Token(Token = "0x6009C2C")]
    [Address(RVA = "0x2559270", Offset = "0x2557C70", VA = "0x182559270")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C2C token=0x6009C2C RVA=0x2559270");
    }

    [Token(Token = "0x6009C2D")]
    [Address(RVA = "0x25595B0", Offset = "0x2557FB0", VA = "0x1825595B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C2D token=0x6009C2D RVA=0x25595B0");
    }

    [Token(Token = "0x6009C2E")]
    [Address(RVA = "0x2559970", Offset = "0x2558370", VA = "0x182559970")]
    public ShellingZoneBotData GetZoneById(string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C2E token=0x6009C2E RVA=0x2559970");
    }

    [Token(Token = "0x6009C2F")]
    [Address(RVA = "0x2559A30", Offset = "0x2558430", VA = "0x182559A30")]
    public bool TryGetZoneById(string zoneId, out ShellingZoneBotData zoneData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C2F token=0x6009C2F RVA=0x2559A30");
    }

    [Token(Token = "0x6009C30")]
    [Address(RVA = "0x2559AA0", Offset = "0x25584A0", VA = "0x182559AA0")]
    private void RemoveActiveZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C30 token=0x6009C30 RVA=0x2559AA0");
    }

    [Token(Token = "0x6009C31")]
    [Address(RVA = "0x2559BB0", Offset = "0x25585B0", VA = "0x182559BB0")]
    private void ArtilleryStartHandler(string zoneId, Vector3 position, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C31 token=0x6009C31 RVA=0x2559BB0");
    }

    [Token(Token = "0x6009C32")]
    [Address(RVA = "0x2559EE0", Offset = "0x25588E0", VA = "0x182559EE0")]
    private void ArtilleryEndHandler(string zoneId, Vector3 position, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C32 token=0x6009C32 RVA=0x2559EE0");
    }

    [Token(Token = "0x6009C33")]
    [Address(RVA = "0x255A1D0", Offset = "0x2558BD0", VA = "0x18255A1D0")]
    private void StartWithTimerHandler(Vector3 position, float radius, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C33 token=0x6009C33 RVA=0x255A1D0");
    }

    [Token(Token = "0x6009C34")]
    [Address(RVA = "0x255A640", Offset = "0x2559040", VA = "0x18255A640")]
    private void AddOrUpdateDangerZone(string zoneId, Vector3 position, float radius, float startTime = -1f, float duration = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C34 token=0x6009C34 RVA=0x255A640");
    }

    [Token(Token = "0x6009C35")]
    [Address(RVA = "0x255A7E0", Offset = "0x25591E0", VA = "0x18255A7E0")]
    private void AddZoneToRemove(string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C35 token=0x6009C35 RVA=0x255A7E0");
    }

    [Token(Token = "0x6009C36")]
    [Address(RVA = "0x255AB30", Offset = "0x2559530", VA = "0x18255AB30")]
    static BotArtilleryZonesController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C36 token=0x6009C36 RVA=0x255AB30");
    }
}
