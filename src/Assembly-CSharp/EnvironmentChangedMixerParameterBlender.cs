// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AFF")]
public class EnvironmentChangedMixerParameterBlender : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000B00")]
    private struct EnvironmentData
    {
        [Token(Token = "0x4004267")]
        [FieldOffset(Offset = "0x0")]
        public float IndoorValue;

        [Token(Token = "0x4004268")]
        [FieldOffset(Offset = "0x4")]
        public float OutdoorValue;

        [Token(Token = "0x4004269")]
        [FieldOffset(Offset = "0x8")]
        public float IsolatedValue;
    }

    [Token(Token = "0x4004262")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _exposedParameterName;

    [Token(Token = "0x4004263")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private EnvironmentData _environmentData;

    [Token(Token = "0x4004264")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _blendDuration;

    [Token(Token = "0x4004265")]
    [FieldOffset(Offset = "0x38")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x4004266")]
    [FieldOffset(Offset = "0x40")]
    private EAudioRoomTypeMask _currentRoomType;

    [Token(Token = "0x6004DDF")]
    [Address(RVA = "0x1E40840", Offset = "0x1E3F240", VA = "0x181E40840")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DDF token=0x6004DDF RVA=0x1E40840");
    }

    [Token(Token = "0x6004DE0")]
    [Address(RVA = "0x14884B0", Offset = "0x1486EB0", VA = "0x1814884B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE0 token=0x6004DE0 RVA=0x14884B0");
    }

    [Token(Token = "0x6004DE1")]
    [Address(RVA = "0x1E40AF0", Offset = "0x1E3F4F0", VA = "0x181E40AF0")]
    private void AmbientSystemInitEventHandler(AmbientAudioSystemInitializedEvent initEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE1 token=0x6004DE1 RVA=0x1E40AF0");
    }

    [Token(Token = "0x6004DE2")]
    [Address(RVA = "0x1E40BC0", Offset = "0x1E3F5C0", VA = "0x181E40BC0")]
    private void MyPlayerRoomChangedEvent(MyPlayerRoomChangedEvent myPlayerRoomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE2 token=0x6004DE2 RVA=0x1E40BC0");
    }

    [Token(Token = "0x6004DE3")]
    [Address(RVA = "0x1E40C00", Offset = "0x1E3F600", VA = "0x181E40C00")]
    private void UpdateParameters(EAudioRoomTypeMask newRoomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE3 token=0x6004DE3 RVA=0x1E40C00");
    }

    [Token(Token = "0x6004DE4")]
    [Address(RVA = "0x1E40CC0", Offset = "0x1E3F6C0", VA = "0x181E40CC0")]
    public EnvironmentChangedMixerParameterBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE4 token=0x6004DE4 RVA=0x1E40CC0");
    }
}
