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
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BB2")]
public sealed class CaptchaHandler : UIElement, ICaptchaHandler
{
    [Serializable]
    [Token(Token = "0x2003BB3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401344D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401344E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, Item> _003C_003E9__16_0;

        [Token(Token = "0x401344F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, string> _003C_003E9__18_0;

        [Token(Token = "0x6016B90")]
        [Address(RVA = "0x16BDEC0", Offset = "0x16BC8C0", VA = "0x1816BDEC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B90 token=0x6016B90 RVA=0x16BDEC0");
        }

        [Token(Token = "0x6016B91")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B91 token=0x6016B91 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B92")]
        [Address(RVA = "0x16BDF60", Offset = "0x16BC960", VA = "0x1816BDF60")]
        internal Item _003CShowCaptcha_003Eb__16_0(string item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B92 token=0x6016B92 RVA=0x16BDF60");
        }

        [Token(Token = "0x6016B93")]
        [Address(RVA = "0x16BDFE0", Offset = "0x16BC9E0", VA = "0x1816BDFE0")]
        internal string _003CSubmittedHandler_003Eb__18_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B93 token=0x6016B93 RVA=0x16BDFE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BB4")]
    [CompilerGenerated]
    private struct _003CRunCaptcha_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4013450")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013451")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ECaptchaResult>> _003C_003Et__builder;

        [Token(Token = "0x4013452")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CaptchaHandler _003C_003E4__this;

        [Token(Token = "0x4013453")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationTokenSource _003CcancellationSource_003E5__2;

        [Token(Token = "0x4013454")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003Ctoken_003E5__3;

        [Token(Token = "0x4013455")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Result<ECaptchaResult> _003Cresult_003E5__4;

        [Token(Token = "0x4013456")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<Result<ECaptchaResult>> _003C_003Eu__1;

        [Token(Token = "0x4013457")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6016B94")]
        [Address(RVA = "0x16BE0B0", Offset = "0x16BCAB0", VA = "0x1816BE0B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B94 token=0x6016B94 RVA=0x16BE0B0");
        }

        [Token(Token = "0x6016B95")]
        [Address(RVA = "0x16BEEF0", Offset = "0x16BD8F0", VA = "0x1816BEEF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B95 token=0x6016B95 RVA=0x16BEEF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BB5")]
    [CompilerGenerated]
    private struct _003CShowMessage_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4013458")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013459")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401345A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CaptchaHandler _003C_003E4__this;

        [Token(Token = "0x401345B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string errorMessage;

        [Token(Token = "0x401345C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken token;

        [Token(Token = "0x401345D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private DialogWindowContext _003CmessageContext_003E5__2;

        [Token(Token = "0x401345E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6016B96")]
        [Address(RVA = "0x16BEF60", Offset = "0x16BD960", VA = "0x1816BEF60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B96 token=0x6016B96 RVA=0x16BEF60");
        }

        [Token(Token = "0x6016B97")]
        [Address(RVA = "0x16BF5E0", Offset = "0x16BDFE0", VA = "0x1816BF5E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B97 token=0x6016B97 RVA=0x16BF5E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BB6")]
    [CompilerGenerated]
    private struct _003CTryPassCaptcha_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x401345F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013460")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ECaptchaResult>> _003C_003Et__builder;

        [Token(Token = "0x4013461")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CaptchaHandler _003C_003E4__this;

        [Token(Token = "0x4013462")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4013463")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Result<CaptchaData> _003CcaptchaResult_003E5__2;

        [Token(Token = "0x4013464")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CaptchaData _003CcaptchaData_003E5__3;

        [Token(Token = "0x4013465")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<Result<CaptchaData>> _003C_003Eu__1;

        [Token(Token = "0x4013466")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x4013467")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IReadOnlyList<string>> _003C_003Eu__3;

        [Token(Token = "0x4013468")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<Result<ECaptchaResult>> _003C_003Eu__4;

        [Token(Token = "0x6016B98")]
        [Address(RVA = "0x16BF640", Offset = "0x16BE040", VA = "0x1816BF640", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B98 token=0x6016B98 RVA=0x16BF640");
        }

        [Token(Token = "0x6016B99")]
        [Address(RVA = "0x16C0400", Offset = "0x16BEE00", VA = "0x1816C0400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B99 token=0x6016B99 RVA=0x16C0400");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BB7")]
    [CompilerGenerated]
    private struct _003CValidateCaptcha_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4013469")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401346A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ECaptchaResult>> _003C_003Et__builder;

        [Token(Token = "0x401346B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CaptchaHandler _003C_003E4__this;

        [Token(Token = "0x401346C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IReadOnlyList<string> selection;

        [Token(Token = "0x401346D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string captchaType;

        [Token(Token = "0x401346E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken token;

        [Token(Token = "0x401346F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003CerrorCode_003E5__2;

        [Token(Token = "0x4013470")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Result<CaptchaValidation>> _003C_003Eu__1;

        [Token(Token = "0x4013471")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x4013472")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private string _003CerrorMessage_003E5__3;

        [Token(Token = "0x6016B9A")]
        [Address(RVA = "0x16C0470", Offset = "0x16BEE70", VA = "0x1816C0470", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B9A token=0x6016B9A RVA=0x16C0470");
        }

        [Token(Token = "0x6016B9B")]
        [Address(RVA = "0x16C0FA0", Offset = "0x16BF9A0", VA = "0x1816C0FA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B9B token=0x6016B9B RVA=0x16C0FA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BB8")]
    [CompilerGenerated]
    private struct _003CWithCancellation_003Ed__22<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4013473")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013474")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4013475")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Task<T> task;

        [Token(Token = "0x4013476")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken token;

        [Token(Token = "0x4013477")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6016B9C")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B9C token=0x6016B9C RVA=unavailable");
        }

        [Token(Token = "0x6016B9D")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B9D token=0x6016B9D RVA=unavailable");
        }
    }

    [Token(Token = "0x4013443")]
    private const string CAPTCHA_BRUTE_FORCE_ERROR = "captcha/too frequent attempts";

    [Token(Token = "0x4013444")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CaptchaWindow _captchaWindow;

    [Token(Token = "0x4013445")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _lockScreen;

    [Token(Token = "0x4013446")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private IEftSession _session;

    [Token(Token = "0x4013447")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private ItemController _itemController;

    [Token(Token = "0x4013448")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private bool _isActive;

    [Token(Token = "0x4013449")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Task<Result<ECaptchaResult>> _captchaTask;

    [Token(Token = "0x401344A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private CancellationTokenSource _cancellationSource;

    [Token(Token = "0x401344B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private DialogWindowContext _captchaWindowContext;

    [Token(Token = "0x401344C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private TaskCompletionSource<IReadOnlyList<string>> _selectionSource;

    [Token(Token = "0x6016B81")]
    [Address(RVA = "0x16BC1A0", Offset = "0x16BABA0", VA = "0x1816BC1A0")]
    public void Init(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B81 token=0x6016B81 RVA=0x16BC1A0");
    }

    [Token(Token = "0x6016B82")]
    [Address(RVA = "0x16BC390", Offset = "0x16BAD90", VA = "0x1816BC390")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B82 token=0x6016B82 RVA=0x16BC390");
    }

    [Token(Token = "0x6016B83")]
    [Address(RVA = "0x16BC3F0", Offset = "0x16BADF0", VA = "0x1816BC3F0")]
    public void Deactivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B83 token=0x6016B83 RVA=0x16BC3F0");
    }

    [Token(Token = "0x6016B84")]
    [Address(RVA = "0x16BC470", Offset = "0x16BAE70", VA = "0x1816BC470", Slot = "19")]
    public Task<Result<ECaptchaResult>> RequestCaptcha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B84 token=0x6016B84 RVA=0x16BC470");
    }

    [Token(Token = "0x6016B85")]
    [Address(RVA = "0x16BC7C0", Offset = "0x16BB1C0", VA = "0x1816BC7C0")]
    [AsyncStateMachine(typeof(_003CRunCaptcha_003Ed__14))]
    private Task<Result<ECaptchaResult>> RunCaptcha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B85 token=0x6016B85 RVA=0x16BC7C0");
    }

    [Token(Token = "0x6016B86")]
    [Address(RVA = "0x16BC960", Offset = "0x16BB360", VA = "0x1816BC960")]
    [AsyncStateMachine(typeof(_003CTryPassCaptcha_003Ed__15))]
    private Task<Result<ECaptchaResult>> TryPassCaptcha(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B86 token=0x6016B86 RVA=0x16BC960");
    }

    [Token(Token = "0x6016B87")]
    [Address(RVA = "0x16BCB60", Offset = "0x16BB560", VA = "0x1816BCB60")]
    private void ShowCaptcha(CaptchaData captchaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B87 token=0x6016B87 RVA=0x16BCB60");
    }

    [Token(Token = "0x6016B88")]
    [Address(RVA = "0x16BD210", Offset = "0x16BBC10", VA = "0x1816BD210")]
    private void CloseWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B88 token=0x6016B88 RVA=0x16BD210");
    }

    [Token(Token = "0x6016B89")]
    [Address(RVA = "0x16BD4D0", Offset = "0x16BBED0", VA = "0x1816BD4D0")]
    private void SubmittedHandler(IReadOnlyList<Item> selectedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B89 token=0x6016B89 RVA=0x16BD4D0");
    }

    [Token(Token = "0x6016B8A")]
    [Address(RVA = "0x16BD730", Offset = "0x16BC130", VA = "0x1816BD730")]
    private void DeclineHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B8A token=0x6016B8A RVA=0x16BD730");
    }

    [Token(Token = "0x6016B8B")]
    [Address(RVA = "0x16BD7A0", Offset = "0x16BC1A0", VA = "0x1816BD7A0")]
    [AsyncStateMachine(typeof(_003CValidateCaptcha_003Ed__20))]
    private Task<Result<ECaptchaResult>> ValidateCaptcha(IReadOnlyList<string> selection, string captchaType, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B8B token=0x6016B8B RVA=0x16BD7A0");
    }

    [Token(Token = "0x6016B8C")]
    [Address(RVA = "0x16BDA60", Offset = "0x16BC460", VA = "0x1816BDA60")]
    [AsyncStateMachine(typeof(_003CShowMessage_003Ed__21))]
    private Task ShowMessage(string errorMessage, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B8C token=0x6016B8C RVA=0x16BDA60");
    }

    [Token(Token = "0x6016B8D")]
    [AsyncStateMachine(typeof(_003CWithCancellation_003Ed__22<>))]
    private static Task<T> WithCancellation<T>(Task<T> task, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B8D token=0x6016B8D RVA=unavailable");
    }

    [Token(Token = "0x6016B8E")]
    [Address(RVA = "0x16BDCE0", Offset = "0x16BC6E0", VA = "0x1816BDCE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B8E token=0x6016B8E RVA=0x16BDCE0");
    }

    [Token(Token = "0x6016B8F")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public CaptchaHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B8F token=0x6016B8F RVA=0xBD6320");
    }
}
