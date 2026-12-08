// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.GlobalEventsSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000798")]
public class CustomShakeFromTimelineProvider : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000799")]
    public struct CustomShakeSettingsFromSignal
    {
        [Token(Token = "0x4002CE3")]
        [FieldOffset(Offset = "0x0")]
        public string SignalID;

        [Token(Token = "0x4002CE4")]
        [FieldOffset(Offset = "0x8")]
        public CustomExplosionShakeSettings Settings;
    }

    [Token(Token = "0x4002CE0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<CustomShakeSettingsFromSignal> _settingsFromSignal;

    [Token(Token = "0x4002CE1")]
    [FieldOffset(Offset = "0x28")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x4002CE2")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<string, CustomExplosionShakeSettings> _settingsDictionary;

    [Token(Token = "0x600366D")]
    [Address(RVA = "0x1C4A330", Offset = "0x1C48D30", VA = "0x181C4A330")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600366D token=0x600366D RVA=0x1C4A330");
    }

    [Token(Token = "0x600366E")]
    [Address(RVA = "0x1C4A690", Offset = "0x1C49090", VA = "0x181C4A690")]
    private void TimelineSignalEmitEventHandler(TimelineSignalEmitEvent emitEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600366E token=0x600366E RVA=0x1C4A690");
    }

    [Token(Token = "0x600366F")]
    [Address(RVA = "0x1C49BA0", Offset = "0x1C485A0", VA = "0x181C49BA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600366F token=0x600366F RVA=0x1C49BA0");
    }

    [Token(Token = "0x6003670")]
    [Address(RVA = "0x1C4A790", Offset = "0x1C49190", VA = "0x181C4A790")]
    public CustomShakeFromTimelineProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003670 token=0x6003670 RVA=0x1C4A790");
    }
}
