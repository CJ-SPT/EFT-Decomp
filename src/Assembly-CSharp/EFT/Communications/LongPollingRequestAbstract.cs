// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x200238F")]
internal abstract class LongPollingRequestAbstract : ILongPollingRequest
{
    [Serializable]
    [Token(Token = "0x2002390")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CBE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CBE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, string>, string> _003C_003E9__8_0;

        [Token(Token = "0x400CBE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<string, string>, string> _003C_003E9__8_1;

        [Token(Token = "0x400CBE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<string, string>, string> _003C_003E9__8_2;

        [Token(Token = "0x400CBE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<string, string>, string> _003C_003E9__8_3;

        [Token(Token = "0x400CBE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<string, KeyValuePair<string, string>, string> _003C_003E9__28_0;

        [Token(Token = "0x400CBE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<string, KeyValuePair<string, string>, string> _003C_003E9__30_0;

        [Token(Token = "0x600E25F")]
        [Address(RVA = "0xC8E410", Offset = "0xC8CE10", VA = "0x180C8E410")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E25F token=0x600E25F RVA=0xC8E410");
        }

        [Token(Token = "0x600E260")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E260 token=0x600E260 RVA=0x6C2000");
        }

        [Token(Token = "0x600E261")]
        [Address(RVA = "0xC8E4B0", Offset = "0xC8CEB0", VA = "0x180C8E4B0")]
        internal string _003C_002Ector_003Eb__8_0(KeyValuePair<string, string> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E261 token=0x600E261 RVA=0xC8E4B0");
        }

        [Token(Token = "0x600E262")]
        [Address(RVA = "0xC8E4F0", Offset = "0xC8CEF0", VA = "0x180C8E4F0")]
        internal string _003C_002Ector_003Eb__8_1(KeyValuePair<string, string> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E262 token=0x600E262 RVA=0xC8E4F0");
        }

        [Token(Token = "0x600E263")]
        [Address(RVA = "0xC8E530", Offset = "0xC8CF30", VA = "0x180C8E530")]
        internal string _003C_002Ector_003Eb__8_2(KeyValuePair<string, string> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E263 token=0x600E263 RVA=0xC8E530");
        }

        [Token(Token = "0x600E264")]
        [Address(RVA = "0xC8E570", Offset = "0xC8CF70", VA = "0x180C8E570")]
        internal string _003C_002Ector_003Eb__8_3(KeyValuePair<string, string> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E264 token=0x600E264 RVA=0xC8E570");
        }

        [Token(Token = "0x600E265")]
        [Address(RVA = "0xC8E5B0", Offset = "0xC8CFB0", VA = "0x180C8E5B0")]
        internal string _003CGetUri_003Eb__28_0(string current, KeyValuePair<string, string> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E265 token=0x600E265 RVA=0xC8E5B0");
        }

        [Token(Token = "0x600E266")]
        [Address(RVA = "0xC8E6C0", Offset = "0xC8D0C0", VA = "0x180C8E6C0")]
        internal string _003CToString_003Eb__30_0(string current, KeyValuePair<string, string> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E266 token=0x600E266 RVA=0xC8E6C0");
        }
    }

    [Token(Token = "0x400CBDA")]
    protected const string STATUS_HEADER = "STATUS";

    [Token(Token = "0x400CBDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private string _uri;

    [Token(Token = "0x400CBDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, string> _uriParams;

    [Token(Token = "0x400CBDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<string, string> _requestHeaders;

    [Token(Token = "0x400CBDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Action<long, byte[]> _onMessage;

    [Token(Token = "0x400CBDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Action<long, string> _onError;

    [Token(Token = "0x17002029")]
    protected abstract string TypeName
    {
        [Token(Token = "0x600E246")]
        get;
    }

    [Token(Token = "0x1700202A")]
    protected Action<long, byte[]> OnReceiveMessage
    {
        [Token(Token = "0x600E248")]
        [Address(RVA = "0xC8D520", Offset = "0xC8BF20", VA = "0x180C8D520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E248 token=0x600E248 RVA=0xC8D520"); }
    }

    [Token(Token = "0x1700202B")]
    protected Action<long, string> OnError
    {
        [Token(Token = "0x600E249")]
        [Address(RVA = "0xC8D5A0", Offset = "0xC8BFA0", VA = "0x180C8D5A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E249 token=0x600E249 RVA=0xC8D5A0"); }
    }

    [Token(Token = "0x1700202C")]
    public abstract ENotificationTransportType TransportType
    {
        [Token(Token = "0x600E24A")]
        get;
    }

    [Token(Token = "0x1700202D")]
    public IReadOnlyDictionary<string, string> UriParams
    {
        [Token(Token = "0x600E24B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E24B token=0x600E24B RVA=0x765DD0"); }
    }

    [Token(Token = "0x1700202E")]
    public IReadOnlyDictionary<string, string> RequestHeaders
    {
        [Token(Token = "0x600E24C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E24C token=0x600E24C RVA=0x710A10"); }
    }

    [Token(Token = "0x1700202F")]
    public bool Closed
    {
        [Token(Token = "0x600E252")]
        [Address(RVA = "0xC8DB60", Offset = "0xC8C560", VA = "0x180C8DB60", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E252 token=0x600E252 RVA=0xC8DB60"); }
    }

    [Token(Token = "0x600E247")]
    [Address(RVA = "0xC8CF30", Offset = "0xC8B930", VA = "0x180C8CF30")]
    protected LongPollingRequestAbstract(
        [Optional] string uri,
        [Optional] IReadOnlyDictionary<string, string> uriParams,
        [Optional] IReadOnlyDictionary<string, string> requestHeaders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E247 token=0x600E247 RVA=0xC8CF30");
    }

    [Token(Token = "0x600E24D")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "7")]
    private void EFT_002ECommunications_002EILongPollingRequest_002ESetUri(string uri)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E24D token=0x600E24D RVA=0x700780");
    }

    [Token(Token = "0x600E24E")]
    [Address(RVA = "0xC8D620", Offset = "0xC8C020", VA = "0x180C8D620", Slot = "8")]
    private void EFT_002ECommunications_002EILongPollingRequest_002ESetUriParam(string key, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E24E token=0x600E24E RVA=0xC8D620");
    }

    [Token(Token = "0x600E24F")]
    [Address(RVA = "0xC8D6B0", Offset = "0xC8C0B0", VA = "0x180C8D6B0", Slot = "9")]
    private void EFT_002ECommunications_002EILongPollingRequest_002ESetRequestHeader(string key, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E24F token=0x600E24F RVA=0xC8D6B0");
    }

    [Token(Token = "0x600E250")]
    [Address(RVA = "0xC8D740", Offset = "0xC8C140", VA = "0x180C8D740", Slot = "10")]
    private void EFT_002ECommunications_002EILongPollingRequest_002EOpen(Action<long, byte[]> onMessage, Action<long, string> onError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E250 token=0x600E250 RVA=0xC8D740");
    }

    [Token(Token = "0x600E251")]
    [Address(RVA = "0xC8D990", Offset = "0xC8C390", VA = "0x180C8D990", Slot = "11")]
    private void EFT_002ECommunications_002EILongPollingRequest_002EClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E251 token=0x600E251 RVA=0xC8D990");
    }

    [Token(Token = "0x600E253")]
    protected abstract void Connect();

    [Token(Token = "0x600E254")]
    protected abstract void Disconnect();

    [Token(Token = "0x600E255")]
    [Address(RVA = "0xC8DB80", Offset = "0xC8C580", VA = "0x180C8DB80")]
    protected Uri GetUri()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E255 token=0x600E255 RVA=0xC8DB80");
    }

    [Token(Token = "0x600E256")]
    [Address(RVA = "0xC8DDB0", Offset = "0xC8C7B0", VA = "0x180C8DDB0")]
    protected static long GetResponseCode(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E256 token=0x600E256 RVA=0xC8DDB0");
    }

    [Token(Token = "0x600E257")]
    [Address(RVA = "0xC8DEE0", Offset = "0xC8C8E0", VA = "0x180C8DEE0")]
    protected static string ToString(IDictionary<string, string> responseHeaders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E257 token=0x600E257 RVA=0xC8DEE0");
    }

    [Token(Token = "0x600E258")]
    [Address(RVA = "0xC8E080", Offset = "0xC8CA80", VA = "0x180C8E080")]
    protected static void LogTrace(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E258 token=0x600E258 RVA=0xC8E080");
    }

    [Token(Token = "0x600E259")]
    [Address(RVA = "0xC8E0E0", Offset = "0xC8CAE0", VA = "0x180C8E0E0")]
    protected static void LogInfo(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E259 token=0x600E259 RVA=0xC8E0E0");
    }

    [Token(Token = "0x600E25A")]
    [Address(RVA = "0xC8E140", Offset = "0xC8CB40", VA = "0x180C8E140")]
    protected static void LogWarn(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E25A token=0x600E25A RVA=0xC8E140");
    }

    [Token(Token = "0x600E25B")]
    [Address(RVA = "0xC8E1A0", Offset = "0xC8CBA0", VA = "0x180C8E1A0")]
    protected static void LogError(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E25B token=0x600E25B RVA=0xC8E1A0");
    }

    [Token(Token = "0x600E25C")]
    [Address(RVA = "0xC8E200", Offset = "0xC8CC00", VA = "0x180C8E200")]
    protected static void LogException(Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E25C token=0x600E25C RVA=0xC8E200");
    }

    [Token(Token = "0x600E25D")]
    [Address(RVA = "0xC8E230", Offset = "0xC8CC30", VA = "0x180C8E230")]
    [CompilerGenerated]
    private void _003Cget_OnReceiveMessage_003Eg__ReceiveMessage_007C10_0(long code, byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E25D token=0x600E25D RVA=0xC8E230");
    }

    [Token(Token = "0x600E25E")]
    [Address(RVA = "0xC8E320", Offset = "0xC8CD20", VA = "0x180C8E320")]
    [CompilerGenerated]
    private void _003Cget_OnError_003Eg__ReceiveError_007C12_0(long code, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E25E token=0x600E25E RVA=0xC8E320");
    }
}
