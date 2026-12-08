// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001F82")]
public static class ClientRequestErrorHandler
{
    [Token(Token = "0x2001F83")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400B853")]
        [FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__QuitGame;
    }

    [Serializable]
    [Token(Token = "0x2001F84")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B854")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B855")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__17_0;

        [Token(Token = "0x600CBFE")]
        [Address(RVA = "0xAC4710", Offset = "0xAC3110", VA = "0x180AC4710")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBFE token=0x600CBFE RVA=0xAC4710");
        }

        [Token(Token = "0x600CBFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBFF token=0x600CBFF RVA=0x6C2000");
        }

        [Token(Token = "0x600CC00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CHandleMessage_003Eb__17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC00 token=0x600CC00 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F85")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x400B856")]
        [FieldOffset(Offset = "0x10")]
        public ErrorWindowContext context;

        [Token(Token = "0x600CC01")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC01 token=0x600CC01 RVA=0x6C2000");
        }

        [Token(Token = "0x600CC02")]
        [Address(RVA = "0xAC47B0", Offset = "0xAC31B0", VA = "0x180AC47B0")]
        internal void _003CHandleGlobalErrors_003Eg__CloseHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC02 token=0x600CC02 RVA=0xAC47B0");
        }
    }

    [Token(Token = "0x2001F86")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400B857")]
        [FieldOffset(Offset = "0x10")]
        public ErrorWindowContext context;

        [Token(Token = "0x600CC03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC03 token=0x600CC03 RVA=0x6C2000");
        }

        [Token(Token = "0x600CC04")]
        [Address(RVA = "0xAC4890", Offset = "0xAC3290", VA = "0x180AC4890")]
        internal void _003CHandleWrongMajorVersion_003Eg__CloseHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC04 token=0x600CC04 RVA=0xAC4890");
        }
    }

    [Token(Token = "0x400B84B")]
    public const string VERSION_OUTDATED_HEADER = "NetworkError/version_outdated_header";

    [Token(Token = "0x400B84C")]
    public const string VERSION_OUTDATED_MESSAGE = "NetworkError/version_outdated_message";

    [Token(Token = "0x400B84D")]
    public const string TRADER_DISABLED_MESSAGE = "TraderError/TraderDisabled";

    [Token(Token = "0x400B84E")]
    private const string AUTH_ERROR_HEADER = "AuthorizationErrorHeader";

    [Token(Token = "0x400B84F")]
    private const string AUTH_ERROR_MESSAGE = "AuthorizationErrorMessage";

    [Token(Token = "0x400B850")]
    private const string SESSION_LOST_MESSAGE = "NetworkError/SessionLostErrorMessage";

    [Token(Token = "0x400B851")]
    private const string SYSTEM_MESSAGE_HEADER = "Authorization/SystemMessageHeader";

    [Token(Token = "0x400B852")]
    private const string FORCE_LOGOUT_MESSAGE = "Authorization/ForceLogoutMessage";

    [Token(Token = "0x600CBF1")]
    [Address(RVA = "0xAC33C0", Offset = "0xAC1DC0", VA = "0x180AC33C0")]
    public static ERequestErrorHandlingResult HandleError(int errorCode, string errorMessage, bool abortOnFail)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF1 token=0x600CBF1 RVA=0xAC33C0");
    }

    [Token(Token = "0x600CBF2")]
    [Address(RVA = "0xAC3950", Offset = "0xAC2350", VA = "0x180AC3950")]
    private static void HandleNoArenaSyncError(EBackendErrorCode errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF2 token=0x600CBF2 RVA=0xAC3950");
    }

    [Token(Token = "0x600CBF3")]
    [Address(RVA = "0xAC39A0", Offset = "0xAC23A0", VA = "0x180AC39A0")]
    private static void HandleBackendErrors(EBackendErrorCode errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF3 token=0x600CBF3 RVA=0xAC39A0");
    }

    [Token(Token = "0x600CBF4")]
    [Address(RVA = "0xAC39F0", Offset = "0xAC23F0", VA = "0x180AC39F0")]
    public static void ForceLogout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF4 token=0x600CBF4 RVA=0xAC39F0");
    }

    [Token(Token = "0x600CBF5")]
    [Address(RVA = "0xAC3A40", Offset = "0xAC2440", VA = "0x180AC3A40")]
    public static void HandleSessionLost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF5 token=0x600CBF5 RVA=0xAC3A40");
    }

    [Token(Token = "0x600CBF6")]
    [Address(RVA = "0xAC3A90", Offset = "0xAC2490", VA = "0x180AC3A90")]
    public static void Quit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF6 token=0x600CBF6 RVA=0xAC3A90");
    }

    [Token(Token = "0x600CBF7")]
    [Address(RVA = "0xAC3AE0", Offset = "0xAC24E0", VA = "0x180AC3AE0")]
    public static void HandleProfileReloadFailure(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF7 token=0x600CBF7 RVA=0xAC3AE0");
    }

    [Token(Token = "0x600CBF8")]
    [Address(RVA = "0xAC3C40", Offset = "0xAC2640", VA = "0x180AC3C40")]
    internal static bool IsTerminalError(int code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF8 token=0x600CBF8 RVA=0xAC3C40");
    }

    [Token(Token = "0x600CBF9")]
    [Address(RVA = "0xAC3E20", Offset = "0xAC2820", VA = "0x180AC3E20")]
    private static void HandleGlobalErrors(string headerId, string messageId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF9 token=0x600CBF9 RVA=0xAC3E20");
    }

    [Token(Token = "0x600CBFA")]
    [Address(RVA = "0xAC40B0", Offset = "0xAC2AB0", VA = "0x180AC40B0")]
    public static void HandleMessage(string messageId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBFA token=0x600CBFA RVA=0xAC40B0");
    }

    [Token(Token = "0x600CBFB")]
    [Address(RVA = "0xAC42E0", Offset = "0xAC2CE0", VA = "0x180AC42E0")]
    private static void HandleUnknownError(string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBFB token=0x600CBFB RVA=0xAC42E0");
    }

    [Token(Token = "0x600CBFC")]
    [Address(RVA = "0xAC4510", Offset = "0xAC2F10", VA = "0x180AC4510")]
    public static void HandleWrongMajorVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBFC token=0x600CBFC RVA=0xAC4510");
    }

    [Token(Token = "0x600CBFD")]
    [Address(RVA = "0xAC3A90", Offset = "0xAC2490", VA = "0x180AC3A90")]
    private static void QuitGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBFD token=0x600CBFD RVA=0xAC3A90");
    }
}
