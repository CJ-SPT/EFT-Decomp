// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

[Token(Token = "0x200073E")]
public sealed class WsRequest : IDisposable
{
    [Token(Token = "0x200073F")]
    public enum WsRequestStatus
    {
        [Token(Token = "0x4002B2D")]
        NonInitialized,

        [Token(Token = "0x4002B2E")]
        InProgress,

        [Token(Token = "0x4002B2F")]
        FinishiedWithResponse,

        [Token(Token = "0x4002B30")]
        FinishedWithException,
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000740")]
    [CompilerGenerated]
    private struct _003CSerializeWireDataAsync_003Ed__49 : IAsyncStateMachine
    {
        [Token(Token = "0x4002B31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002B33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WsRequest _003C_003E4__this;

        [Token(Token = "0x4002B34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<byte[]> _003C_003Eu__1;

        [Token(Token = "0x6003507")]
        [Address(RVA = "0x1C2A0E0", Offset = "0x1C28AE0", VA = "0x181C2A0E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003507 token=0x6003507 RVA=0x1C2A0E0");
        }

        [Token(Token = "0x6003508")]
        [Address(RVA = "0x1C2A4D0", Offset = "0x1C28ED0", VA = "0x181C2A4D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003508 token=0x6003508 RVA=0x1C2A4D0");
        }
    }

    [Token(Token = "0x4002B1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private WsRequestJson _requestJson;

    [Token(Token = "0x4002B20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private string _requestId;

    [Token(Token = "0x4002B21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _isPipelineActive;

    [Token(Token = "0x4002B22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private TaskCompletionSource<bool> _completion;

    [Token(Token = "0x4002B23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public int _timeoutSeconds;

    [Token(Token = "0x4002B24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public DateTime _creationTime;

    [Token(Token = "0x4002B25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private WsRequestStatus Status__BackingField;

    [Token(Token = "0x4002B26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private WsResponseJson ResultResponse__BackingField;

    [Token(Token = "0x4002B27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Exception ResultException__BackingField;

    [Token(Token = "0x4002B28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool ReceivingConfirmed__BackingField;

    [Token(Token = "0x4002B29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
    [CompilerGenerated]
    private bool CompleteOnConfirm__BackingField;

    [Token(Token = "0x4002B2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5A")]
    [CompilerGenerated]
    private bool FinishedOnConfirm__BackingField;

    [Token(Token = "0x4002B2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private byte[] RequestWireData__BackingField;

    [Token(Token = "0x170008D4")]
    public WsRequestStatus Status
    {
        [Token(Token = "0x60034E6")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034E6 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x60034E7")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060034E7 nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x170008D5")]
    public WsResponseJson ResultResponse
    {
        [Token(Token = "0x60034E8")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034E8 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResultResponse__BackingField;
        }
        [Token(Token = "0x60034E9")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034E9 token=0x60034E9 RVA=0x718790"); }
    }

    [Token(Token = "0x170008D6")]
    public Exception ResultException
    {
        [Token(Token = "0x60034EA")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034EA nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResultException__BackingField;
        }
        [Token(Token = "0x60034EB")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034EB token=0x60034EB RVA=0x7226F0"); }
    }

    [Token(Token = "0x170008D7")]
    public bool ReceivingConfirmed
    {
        [Token(Token = "0x60034EC")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034EC nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReceivingConfirmed__BackingField;
        }
        [Token(Token = "0x60034ED")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060034ED nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReceivingConfirmed__BackingField = value;
        }
    }

    [Token(Token = "0x170008D8")]
    public bool CompleteOnConfirm
    {
        [Token(Token = "0x60034EE")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034EE nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompleteOnConfirm__BackingField;
        }
        [Token(Token = "0x60034EF")]
        [Address(RVA = "0xC20930", Offset = "0xC1F330", VA = "0x180C20930")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060034EF nativeRVA=0xC20930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CompleteOnConfirm__BackingField = value;
        }
    }

    [Token(Token = "0x170008D9")]
    public bool FinishedOnConfirm
    {
        [Token(Token = "0x60034F0")]
        [Address(RVA = "0x1B586A0", Offset = "0x1B570A0", VA = "0x181B586A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034F0 nativeRVA=0x1B586A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FinishedOnConfirm__BackingField;
        }
        [Token(Token = "0x60034F1")]
        [Address(RVA = "0x1C29300", Offset = "0x1C27D00", VA = "0x181C29300")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060034F1 nativeRVA=0x1C29300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FinishedOnConfirm__BackingField = value;
        }
    }

    [Token(Token = "0x170008DA")]
    public bool IsFinished
    {
        [Token(Token = "0x60034F2")]
        [Address(RVA = "0x1C29310", Offset = "0x1C27D10", VA = "0x181C29310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034F2 token=0x60034F2 RVA=0x1C29310"); }
    }

    [Token(Token = "0x170008DB")]
    public byte[] RequestWireData
    {
        [Token(Token = "0x60034F3")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060034F3 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RequestWireData__BackingField;
        }
        [Token(Token = "0x60034F4")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034F4 token=0x60034F4 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170008DC")]
    public string RequestId
    {
        [Token(Token = "0x60034F5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060034F5 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._requestId;
        }
    }

    [Token(Token = "0x170008DD")]
    public bool IsPipelineActive
    {
        [Token(Token = "0x60034F6")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x060034F6 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isPipelineActive;
        }
    }

    [Token(Token = "0x170008DE")]
    public Task Completion
    {
        [Token(Token = "0x60034F7")]
        [Address(RVA = "0x1C29330", Offset = "0x1C27D30", VA = "0x181C29330")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034F7 token=0x60034F7 RVA=0x1C29330"); }
    }

    [Token(Token = "0x60034F8")]
    [Address(RVA = "0x1C29380", Offset = "0x1C27D80", VA = "0x181C29380")]
    public void Initialize(WsRequestJson json, int timeoutSec, bool completeOnConfirm = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034F8 token=0x60034F8 RVA=0x1C29380");
    }

    [Token(Token = "0x60034F9")]
    [Address(RVA = "0x1C29580", Offset = "0x1C27F80", VA = "0x181C29580", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034F9 token=0x60034F9 RVA=0x1C29580");
    }

    [Token(Token = "0x60034FA")]
    [Address(RVA = "0x1C29590", Offset = "0x1C27F90", VA = "0x181C29590")]
    private void ResetForReuse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034FA token=0x60034FA RVA=0x1C29590");
    }

    [Token(Token = "0x60034FB")]
    [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80")]
    public void BeginPipeline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034FB token=0x60034FB RVA=0xA1EC80");
    }

    [Token(Token = "0x60034FC")]
    [Address(RVA = "0x1C297A0", Offset = "0x1C281A0", VA = "0x181C297A0")]
    public void EndPipeline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034FC token=0x60034FC RVA=0x1C297A0");
    }

    [Token(Token = "0x60034FD")]
    [Address(RVA = "0x1C29820", Offset = "0x1C28220", VA = "0x181C29820")]
    private void TrySignalCompletion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034FD token=0x60034FD RVA=0x1C29820");
    }

    [Token(Token = "0x60034FE")]
    [Address(RVA = "0x1C298A0", Offset = "0x1C282A0", VA = "0x181C298A0")]
    [AsyncStateMachine(typeof(_003CSerializeWireDataAsync_003Ed__49))]
    public Task SerializeWireDataAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034FE token=0x60034FE RVA=0x1C298A0");
    }

    [Token(Token = "0x60034FF")]
    [Address(RVA = "0x1C29A50", Offset = "0x1C28450", VA = "0x181C29A50")]
    public bool CheckTimedOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034FF token=0x60034FF RVA=0x1C29A50");
    }

    [Token(Token = "0x6003500")]
    [Address(RVA = "0xA55B80", Offset = "0xA54580", VA = "0x180A55B80")]
    public void ConfirmReceiveFromServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003500 token=0x6003500 RVA=0xA55B80");
    }

    [Token(Token = "0x6003501")]
    [Address(RVA = "0x1C29B40", Offset = "0x1C28540", VA = "0x181C29B40")]
    public void FinishWithResponse(WsResponseJson responseJson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003501 token=0x6003501 RVA=0x1C29B40");
    }

    [Token(Token = "0x6003502")]
    [Address(RVA = "0x1C29BB0", Offset = "0x1C285B0", VA = "0x181C29BB0")]
    public void FinishOnConfirm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003502 token=0x6003502 RVA=0x1C29BB0");
    }

    [Token(Token = "0x6003503")]
    [Address(RVA = "0x1C29CC0", Offset = "0x1C286C0", VA = "0x181C29CC0")]
    public void FinishWithException(Exception exc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003503 token=0x6003503 RVA=0x1C29CC0");
    }

    [Token(Token = "0x6003504")]
    [Address(RVA = "0x1C29D30", Offset = "0x1C28730", VA = "0x181C29D30")]
    public void FinishWithTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003504 token=0x6003504 RVA=0x1C29D30");
    }

    [Token(Token = "0x6003505")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003505 token=0x6003505 RVA=0x6C2000");
    }

    [Token(Token = "0x6003506")]
    [Address(RVA = "0x1C29FD0", Offset = "0x1C289D0", VA = "0x181C29FD0")]
    [CompilerGenerated]
    private byte[] _003CSerializeWireDataAsync_003Eb__49_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003506 token=0x6003506 RVA=0x1C29FD0");
    }
}
