// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000734")]
public class SenderHelper
{
    [Token(Token = "0x2000735")]
    public sealed class SenderLogger : AbstractLogger
    {
        [Token(Token = "0x4002B00")]
        [FieldOffset(Offset = "0x0")]
        private static SenderLogger _instance;

        [Token(Token = "0x170008D3")]
        public static SenderLogger Instance
        {
            [Token(Token = "0x60034D5")]
            [Address(RVA = "0x1C26960", Offset = "0x1C25360", VA = "0x181C26960")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D5 token=0x60034D5 RVA=0x1C26960"); }
        }

        [Token(Token = "0x60034D6")]
        [Address(RVA = "0x1C26AA0", Offset = "0x1C254A0", VA = "0x181C26AA0")]
        private SenderLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D6 token=0x60034D6 RVA=0x1C26AA0");
        }
    }

    [Token(Token = "0x2000736")]
    public enum EConnectionType
    {
        [Token(Token = "0x4002B02")]
        Default,

        [Token(Token = "0x4002B03")]
        HttpConnection,
    }

    [Token(Token = "0x4002AF7")]
    public const string SESSION_COOKIE_KEY = "PHPSESSID=";

    [Token(Token = "0x4002AF8")]
    public const string FAILED_TO_RECEIVE_DATA = "Failed to receive data";

    [Token(Token = "0x4002AF9")]
    [FieldOffset(Offset = "0x0")]
    public static long NextRequestIndex;

    [Token(Token = "0x4002AFA")]
    [FieldOffset(Offset = "0x8")]
    private static readonly UnityWebSender _unityWebSender;

    [Token(Token = "0x4002AFB")]
    [FieldOffset(Offset = "0x10")]
    private static readonly HttpWebSender _httpWebSender;

    [Token(Token = "0x4002AFC")]
    [FieldOffset(Offset = "0x18")]
    private static EConnectionType _currentSenderType;

    [Token(Token = "0x4002AFD")]
    [FieldOffset(Offset = "0x20")]
    private static readonly Dictionary<EConnectionType, ISender> _senders;

    [Token(Token = "0x4002AFE")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private static string PhpSessionId__BackingField;

    [Token(Token = "0x4002AFF")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private static string AppVersion__BackingField;

    [Token(Token = "0x170008CD")]
    public static SenderLogger Logger
    {
        [Token(Token = "0x60034CA")]
        [Address(RVA = "0x1C261C0", Offset = "0x1C24BC0", VA = "0x181C261C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034CA token=0x60034CA RVA=0x1C261C0"); }
    }

    [Token(Token = "0x170008CE")]
    public static TimeSpan EmptyResponseRepeatDelay
    {
        [Token(Token = "0x60034CB")]
        [Address(RVA = "0x1C26300", Offset = "0x1C24D00", VA = "0x181C26300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034CB token=0x60034CB RVA=0x1C26300"); }
    }

    [Token(Token = "0x170008CF")]
    public static int EmptyResponseLimit
    {
        [Token(Token = "0x60034CC")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034CC token=0x60034CC RVA=0xB5BC10"); }
    }

    [Token(Token = "0x170008D0")]
    public static string PhpSessionId
    {
        [Token(Token = "0x60034CD")]
        [Address(RVA = "0x1C26390", Offset = "0x1C24D90", VA = "0x181C26390")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034CD token=0x60034CD RVA=0x1C26390"); }
        [Token(Token = "0x60034CE")]
        [Address(RVA = "0x1C263F0", Offset = "0x1C24DF0", VA = "0x181C263F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034CE token=0x60034CE RVA=0x1C263F0"); }
    }

    [Token(Token = "0x170008D1")]
    public static string AppVersion
    {
        [Token(Token = "0x60034CF")]
        [Address(RVA = "0x1C264B0", Offset = "0x1C24EB0", VA = "0x181C264B0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034CF token=0x60034CF RVA=0x1C264B0"); }
        [Token(Token = "0x60034D0")]
        [Address(RVA = "0x1C26510", Offset = "0x1C24F10", VA = "0x181C26510")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D0 token=0x60034D0 RVA=0x1C26510"); }
    }

    [Token(Token = "0x170008D2")]
    internal static ISender WebSender
    {
        [Token(Token = "0x60034D1")]
        [Address(RVA = "0x1C265D0", Offset = "0x1C24FD0", VA = "0x181C265D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D1 token=0x60034D1 RVA=0x1C265D0"); }
    }

    [Token(Token = "0x60034D2")]
    [Address(RVA = "0x1C26650", Offset = "0x1C25050", VA = "0x181C26650")]
    public static void SetSenderType(EConnectionType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D2 token=0x60034D2 RVA=0x1C26650");
    }

    [Token(Token = "0x60034D3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SenderHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D3 token=0x60034D3 RVA=0x6C2000");
    }

    [Token(Token = "0x60034D4")]
    [Address(RVA = "0x1C266B0", Offset = "0x1C250B0", VA = "0x181C266B0")]
    static SenderHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D4 token=0x60034D4 RVA=0x1C266B0");
    }
}
