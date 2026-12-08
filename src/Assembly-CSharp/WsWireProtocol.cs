// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x200074F")]
public static class WsWireProtocol
{
    [Token(Token = "0x2000750")]
    public readonly struct Frame
    {
        [Token(Token = "0x4002B72")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly WsWireMessageType MessageType__BackingField;

        [Token(Token = "0x4002B73")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private readonly byte[] TrackingIdBytes__BackingField;

        [Token(Token = "0x4002B74")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly byte[] PayloadTypeBytes__BackingField;

        [Token(Token = "0x4002B75")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly byte[] PayloadBytes__BackingField;

        [Token(Token = "0x170008E2")]
        public WsWireMessageType MessageType
        {
            [Token(Token = "0x600353E")]
            [Address(RVA = "0xC80F80", Offset = "0xC7F980", VA = "0x180C80F80")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600353E token=0x600353E RVA=0xC80F80"); }
        }

        [Token(Token = "0x170008E3")]
        public byte[] TrackingIdBytes
        {
            [Token(Token = "0x600353F")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600353F token=0x600353F RVA=0x911A20"); }
        }

        [Token(Token = "0x170008E4")]
        public byte[] PayloadTypeBytes
        {
            [Token(Token = "0x6003540")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003540 token=0x6003540 RVA=0x747140"); }
        }

        [Token(Token = "0x170008E5")]
        public byte[] PayloadBytes
        {
            [Token(Token = "0x6003541")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003541 token=0x6003541 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170008E6")]
        public string TrackingId
        {
            [Token(Token = "0x6003543")]
            [Address(RVA = "0x1C2EA20", Offset = "0x1C2D420", VA = "0x181C2EA20")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003543 token=0x6003543 RVA=0x1C2EA20"); }
        }

        [Token(Token = "0x170008E7")]
        public string PayloadType
        {
            [Token(Token = "0x6003544")]
            [Address(RVA = "0x1C2EA90", Offset = "0x1C2D490", VA = "0x181C2EA90")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003544 token=0x6003544 RVA=0x1C2EA90"); }
        }

        [Token(Token = "0x170008E8")]
        public string Payload
        {
            [Token(Token = "0x6003545")]
            [Address(RVA = "0x1C2EB00", Offset = "0x1C2D500", VA = "0x181C2EB00")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003545 token=0x6003545 RVA=0x1C2EB00"); }
        }

        [Token(Token = "0x6003542")]
        [Address(RVA = "0x1C2E7E0", Offset = "0x1C2D1E0", VA = "0x181C2E7E0")]
        public Frame(WsWireMessageType messageType, byte[] trackingIdBytes, byte[] payloadTypeBytes, byte[] payloadBytes)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003542 token=0x6003542 RVA=0x1C2E7E0");
        }
    }

    [Token(Token = "0x4002B71")]
    private const int HEADER_SIZE = 17;

    [Token(Token = "0x6003535")]
    [Address(RVA = "0x1C2DBD0", Offset = "0x1C2C5D0", VA = "0x181C2DBD0")]
    public static byte[] Encode(WsWireMessageType messageType, byte[] trackingIdBytes, byte[] payloadTypeBytes, byte[] payloadBytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003535 token=0x6003535 RVA=0x1C2DBD0");
    }

    [Token(Token = "0x6003536")]
    [Address(RVA = "0x1C2DF20", Offset = "0x1C2C920", VA = "0x181C2DF20")]
    public static byte[] Encode(WsWireMessageType messageType, string trackingId, string payloadType, string payload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003536 token=0x6003536 RVA=0x1C2DF20");
    }

    [Token(Token = "0x6003537")]
    [Address(RVA = "0x1C2DFA0", Offset = "0x1C2C9A0", VA = "0x181C2DFA0")]
    public static bool TryDecode(byte[] data, out Frame frame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003537 token=0x6003537 RVA=0x1C2DFA0");
    }

    [Token(Token = "0x6003538")]
    [Address(RVA = "0x1C2E330", Offset = "0x1C2CD30", VA = "0x181C2E330")]
    public static byte[] GetUtf8BytesOrEmpty(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003538 token=0x6003538 RVA=0x1C2E330");
    }

    [Token(Token = "0x6003539")]
    [Address(RVA = "0x1C2E3E0", Offset = "0x1C2CDE0", VA = "0x181C2E3E0")]
    private static byte[] ReadBytes(byte[] data, ref int offset, ulong length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003539 token=0x6003539 RVA=0x1C2E3E0");
    }

    [Token(Token = "0x600353A")]
    [Address(RVA = "0x1C2E4F0", Offset = "0x1C2CEF0", VA = "0x181C2E4F0")]
    private static uint ReadUInt32BE(byte[] buffer, int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600353A token=0x600353A RVA=0x1C2E4F0");
    }

    [Token(Token = "0x600353B")]
    [Address(RVA = "0x1C2E570", Offset = "0x1C2CF70", VA = "0x181C2E570")]
    private static ulong ReadUInt64BE(byte[] buffer, int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600353B token=0x600353B RVA=0x1C2E570");
    }

    [Token(Token = "0x600353C")]
    [Address(RVA = "0x1C2E680", Offset = "0x1C2D080", VA = "0x181C2E680")]
    private static void WriteUInt32BE(byte[] buffer, int offset, uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600353C token=0x600353C RVA=0x1C2E680");
    }

    [Token(Token = "0x600353D")]
    [Address(RVA = "0x1C2E6F0", Offset = "0x1C2D0F0", VA = "0x181C2E6F0")]
    private static void WriteUInt64BE(byte[] buffer, int offset, ulong value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600353D token=0x600353D RVA=0x1C2E6F0");
    }
}
