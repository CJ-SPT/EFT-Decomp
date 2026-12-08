// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Dissonance.Networking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20018C9")]
internal sealed class TrafficCollectScenario : MonoBehaviour
{
    [Token(Token = "0x20018CA")]
    internal sealed class Logger : AbstractLogger
    {
        [Token(Token = "0x6009DD0")]
        [Address(RVA = "0x257FBC0", Offset = "0x257E5C0", VA = "0x18257FBC0")]
        internal Logger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DD0 token=0x6009DD0 RVA=0x257FBC0");
        }
    }

    [Token(Token = "0x20018CB")]
    private struct Data
    {
        [Token(Token = "0x4009342")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TimeSpan TimeSpan;

        [Token(Token = "0x4009343")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public TrafficState GameSent;

        [Token(Token = "0x4009344")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public TrafficState GameReceived;

        [Token(Token = "0x4009345")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TrafficState VoipSent;

        [Token(Token = "0x4009346")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public TrafficState VoipReceived;
    }

    [Token(Token = "0x400933C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private IGame _game;

    [Token(Token = "0x400933D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private TimeSpan _step;

    [Token(Token = "0x400933E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Logger _logger;

    [Token(Token = "0x400933F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private DateTime _dateTime;

    [Token(Token = "0x4009340")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly List<Data> _states;

    [Token(Token = "0x4009341")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Data _last;

    [Token(Token = "0x17001832")]
    private static TimeSpan DefaultTimeSpan
    {
        [Token(Token = "0x6009DCA")]
        [Address(RVA = "0x257F330", Offset = "0x257DD30", VA = "0x18257F330")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DCA token=0x6009DCA RVA=0x257F330"); }
    }

    [Token(Token = "0x6009DC9")]
    [Address(RVA = "0x257EF70", Offset = "0x257D970", VA = "0x18257EF70")]
    internal static TrafficCollectScenario Create(IGame game, [Optional] TimeSpan? step, [Optional] Logger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC9 token=0x6009DC9 RVA=0x257EF70");
    }

    [Token(Token = "0x6009DCB")]
    [Address(RVA = "0x257F3C0", Offset = "0x257DDC0", VA = "0x18257F3C0")]
    public TrafficData TrafficData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DCB token=0x6009DCB RVA=0x257F3C0");
    }

    [Token(Token = "0x6009DCC")]
    [Address(RVA = "0x257F450", Offset = "0x257DE50", VA = "0x18257F450")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DCC token=0x6009DCC RVA=0x257F450");
    }

    [Token(Token = "0x6009DCD")]
    [Address(RVA = "0x257F8A0", Offset = "0x257E2A0", VA = "0x18257F8A0")]
    private Data Collect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DCD token=0x6009DCD RVA=0x257F8A0");
    }

    [Token(Token = "0x6009DCE")]
    [Address(RVA = "0x257FA90", Offset = "0x257E490", VA = "0x18257FA90")]
    private static TrafficState Collect(TrafficCounter counter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DCE token=0x6009DCE RVA=0x257FA90");
    }

    [Token(Token = "0x6009DCF")]
    [Address(RVA = "0x257FAC0", Offset = "0x257E4C0", VA = "0x18257FAC0")]
    public TrafficCollectScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DCF token=0x6009DCF RVA=0x257FAC0");
    }
}
