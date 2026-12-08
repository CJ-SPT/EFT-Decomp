// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Expansions;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CDE")]
public static class BrowserUtils
{
    [Serializable]
    [Token(Token = "0x2003CDF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013A96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013A97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, string>, string> _003C_003E9__17_0;

        [Token(Token = "0x6017271")]
        [Address(RVA = "0x1775510", Offset = "0x1773F10", VA = "0x181775510")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017271 token=0x6017271 RVA=0x1775510");
        }

        [Token(Token = "0x6017272")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017272 token=0x6017272 RVA=0x6C2000");
        }

        [Token(Token = "0x6017273")]
        [Address(RVA = "0x17755B0", Offset = "0x1773FB0", VA = "0x1817755B0")]
        internal string _003CBuildQueryString_003Eb__17_0(KeyValuePair<string, string> parameter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017273 token=0x6017273 RVA=0x17755B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CE0")]
    [CompilerGenerated]
    private struct _003COpenExpansionsPageAsync_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x4013A98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013A99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013A9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string bodyUrl;

        [Token(Token = "0x4013A9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationTokenSource _003CopenCts_003E5__2;

        [Token(Token = "0x4013A9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CopenCancellationToken_003E5__3;

        [Token(Token = "0x4013A9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool _003CbrowserOpened_003E5__4;

        [Token(Token = "0x4013A9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Result<ExpansionsAccessData>> _003C_003Eu__1;

        [Token(Token = "0x6017274")]
        [Address(RVA = "0x1775660", Offset = "0x1774060", VA = "0x181775660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017274 token=0x6017274 RVA=0x1775660");
        }

        [Token(Token = "0x6017275")]
        [Address(RVA = "0x1776360", Offset = "0x1774D60", VA = "0x181776360", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017275 token=0x6017275 RVA=0x1776360");
        }
    }

    [Token(Token = "0x4013A94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static bool _isExpansionsOpeningOrOpen;

    [Token(Token = "0x4013A95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static CancellationTokenSource _openCts;

    [Token(Token = "0x17003AC0")]
    private static ItemUiContext Instance
    {
        [Token(Token = "0x601726A")]
        [Address(RVA = "0x9A1490", Offset = "0x99FE90", VA = "0x1809A1490")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601726A token=0x601726A RVA=0x9A1490"); }
    }

    [Token(Token = "0x6017260")]
    [Address(RVA = "0x1773830", Offset = "0x1772230", VA = "0x181773830")]
    public static string BuildUrl(string baseUrl, [Optional] IReadOnlyDictionary<string, string> query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017260 token=0x6017260 RVA=0x1773830");
    }

    [Token(Token = "0x6017261")]
    [Address(RVA = "0x1773DF0", Offset = "0x17727F0", VA = "0x181773DF0")]
    public static bool OpenUrl(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017261 token=0x6017261 RVA=0x1773DF0");
    }

    [Token(Token = "0x6017262")]
    [Address(RVA = "0x1773F10", Offset = "0x1772910", VA = "0x181773F10")]
    public static void OpenInGameBrowser(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017262 token=0x6017262 RVA=0x1773F10");
    }

    [Token(Token = "0x6017263")]
    [Address(RVA = "0x1774050", Offset = "0x1772A50", VA = "0x181774050")]
    public static string GetGamePurchaseMethod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017263 token=0x6017263 RVA=0x1774050");
    }

    [Token(Token = "0x6017264")]
    [Address(RVA = "0x17740D0", Offset = "0x1772AD0", VA = "0x1817740D0")]
    public static void ResetExpansionsOpenState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017264 token=0x6017264 RVA=0x17740D0");
    }

    [Token(Token = "0x6017265")]
    [Address(RVA = "0x1774110", Offset = "0x1772B10", VA = "0x181774110")]
    public static void TryCloseIfOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017265 token=0x6017265 RVA=0x1774110");
    }

    [Token(Token = "0x6017266")]
    [Address(RVA = "0x1774130", Offset = "0x1772B30", VA = "0x181774130")]
    public static void RequestCloseShop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017266 token=0x6017266 RVA=0x1774130");
    }

    [Token(Token = "0x6017267")]
    [Address(RVA = "0x1774350", Offset = "0x1772D50", VA = "0x181774350")]
    private static void CancelPendingExpansionsOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017267 token=0x6017267 RVA=0x1774350");
    }

    [Token(Token = "0x6017268")]
    [Address(RVA = "0x17743F0", Offset = "0x1772DF0", VA = "0x1817743F0")]
    private static void AbandonPendingOpenCts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017268 token=0x6017268 RVA=0x17743F0");
    }

    [Token(Token = "0x6017269")]
    [Address(RVA = "0x1774530", Offset = "0x1772F30", VA = "0x181774530")]
    private static bool CanContinueOpening(CancellationToken openCancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017269 token=0x6017269 RVA=0x1774530");
    }

    [Token(Token = "0x601726B")]
    [Address(RVA = "0x1774760", Offset = "0x1773160", VA = "0x181774760")]
    public static Task ReloadExpansionsPageAsync(string bodyUrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601726B token=0x601726B RVA=0x1774760");
    }

    [Token(Token = "0x601726C")]
    [Address(RVA = "0x1774870", Offset = "0x1773270", VA = "0x181774870")]
    [AsyncStateMachine(typeof(_003COpenExpansionsPageAsync_003Ed__15))]
    public static Task OpenExpansionsPageAsync(string bodyUrl = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601726C token=0x601726C RVA=0x1774870");
    }

    [Token(Token = "0x601726D")]
    [Address(RVA = "0x1774A30", Offset = "0x1773430", VA = "0x181774A30")]
    private static void CloseExpansionsBrowser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601726D token=0x601726D RVA=0x1774A30");
    }

    [Token(Token = "0x601726E")]
    [Address(RVA = "0x1774C40", Offset = "0x1773640", VA = "0x181774C40")]
    private static string BuildQueryString(IReadOnlyDictionary<string, string> query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601726E token=0x601726E RVA=0x1774C40");
    }

    [Token(Token = "0x601726F")]
    [Address(RVA = "0x1774DD0", Offset = "0x17737D0", VA = "0x181774DD0")]
    private static string CombineUrlWithQuery(Uri baseUri, string queryString)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601726F token=0x601726F RVA=0x1774DD0");
    }

    [Token(Token = "0x6017270")]
    [Address(RVA = "0x1774F90", Offset = "0x1773990", VA = "0x181774F90")]
    public static bool TryNormalizeUrl(string rawUrl, out string url, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017270 token=0x6017270 RVA=0x1774F90");
    }
}
