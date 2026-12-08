// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Audio.RadioSystem;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace CommonAssets.Scripts.Audio;

[Token(Token = "0x2001605")]
public class GlobalAudioSettings
{
    [Token(Token = "0x2001606")]
    public sealed class RadioBroadcastSettings
    {
        [Token(Token = "0x2001607")]
        public class RadioStationSettings
        {
            [Token(Token = "0x4008454")]
            [FieldOffset(Offset = "0x10")]
            public ERadioStation Station;

            [Token(Token = "0x4008455")]
            [FieldOffset(Offset = "0x11")]
            public bool Enabled;

            [Token(Token = "0x6008DCE")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public RadioStationSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DCE token=0x6008DCE RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008451")]
        [FieldOffset(Offset = "0x10")]
        public bool EnabledBroadcast;

        [Token(Token = "0x4008452")]
        [FieldOffset(Offset = "0x18")]
        public List<RadioStationSettings> RadioStations;

        [Token(Token = "0x4008453")]
        [FieldOffset(Offset = "0x20")]
        private Dictionary<ERadioStation, bool> _radioStationEnabledState;

        [Token(Token = "0x6008DCB")]
        [Address(RVA = "0x2477DA0", Offset = "0x24767A0", VA = "0x182477DA0")]
        public bool GetStationEnabledState(ERadioStation station)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DCB token=0x6008DCB RVA=0x2477DA0");
        }

        [Token(Token = "0x6008DCC")]
        [Address(RVA = "0x2477E80", Offset = "0x2476880", VA = "0x182477E80")]
        private void FillStationsState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DCC token=0x6008DCC RVA=0x2477E80");
        }

        [Token(Token = "0x6008DCD")]
        [Address(RVA = "0x2478020", Offset = "0x2476A20", VA = "0x182478020")]
        public RadioBroadcastSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DCD token=0x6008DCD RVA=0x2478020");
        }
    }

    [Token(Token = "0x4008450")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("RadioBroadcastSettings")]
    public RadioBroadcastSettings RadioSettings;

    [Token(Token = "0x6008DCA")]
    [Address(RVA = "0x2477D00", Offset = "0x2476700", VA = "0x182477D00")]
    public GlobalAudioSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DCA token=0x6008DCA RVA=0x2477D00");
    }
}
