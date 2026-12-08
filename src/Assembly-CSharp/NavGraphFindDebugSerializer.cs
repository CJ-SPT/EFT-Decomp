// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

[Token(Token = "0x2000149")]
public class NavGraphFindDebugSerializer : ISerializer<NavGraphFindDebug>
{
    [Token(Token = "0x40007A8")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("centerPosition")]
    public Vector3 _centerPosition;

    [Token(Token = "0x40007A9")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("startPoint")]
    public int _startPoint;

    [Token(Token = "0x40007AA")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("shootType")]
    public CoverShootType _shootType;

    [Token(Token = "0x40007AB")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("botId")]
    public int _botId;

    [Token(Token = "0x40007AC")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("steps")]
    public NavGraphFindDebugStepInfo[] _steps;

    [Token(Token = "0x40007AD")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("endInfo")]
    public string _endInfo;

    [Token(Token = "0x40007AE")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("zoneName")]
    public string _zoneName;

    [Token(Token = "0x40007AF")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("ResultWayIds")]
    public int[] ResultWayIds;

    [Token(Token = "0x600084F")]
    [Address(RVA = "0x1B631D0", Offset = "0x1B61BD0", VA = "0x181B631D0", Slot = "4")]
    public NavGraphFindDebug Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084F token=0x600084F RVA=0x1B631D0");
    }

    [Token(Token = "0x6000850")]
    [Address(RVA = "0x1B63440", Offset = "0x1B61E40", VA = "0x181B63440", Slot = "5")]
    public object Serialize(NavGraphFindDebug t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000850 token=0x6000850 RVA=0x1B63440");
    }

    [Token(Token = "0x6000851")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NavGraphFindDebugSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000851 token=0x6000851 RVA=0x6C2000");
    }
}
