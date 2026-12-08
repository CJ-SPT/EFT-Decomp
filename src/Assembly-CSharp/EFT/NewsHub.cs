// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001EC8")]
public sealed class NewsHub
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC9")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400B437")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B438")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B439")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NewsHub _003C_003E4__this;

        [Token(Token = "0x400B43A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B43B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<SurveyData> _003C_003Eu__1;

        [Token(Token = "0x600C716")]
        [Address(RVA = "0xA476A0", Offset = "0xA460A0", VA = "0x180A476A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C716 token=0x600C716 RVA=0xA476A0");
        }

        [Token(Token = "0x600C717")]
        [Address(RVA = "0xA47B20", Offset = "0xA46520", VA = "0x180A47B20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C717 token=0x600C717 RVA=0xA47B20");
        }
    }

    [Token(Token = "0x400B434")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IEftSession _session;

    [Token(Token = "0x400B435")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private SurveyData _survey;

    [Token(Token = "0x400B436")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_surveyViewed;

    [Token(Token = "0x1400024B")]
    public event Action surveyViewed
    {
        [Token(Token = "0x600C70D")]
        [Address(RVA = "0xA463C0", Offset = "0xA44DC0", VA = "0x180A463C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C70D token=0x600C70D RVA=0xA463C0"); }
        [Token(Token = "0x600C70E")]
        [Address(RVA = "0xA464B0", Offset = "0xA44EB0", VA = "0x180A464B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C70E token=0x600C70E RVA=0xA464B0"); }
    }

    [Token(Token = "0x600C70F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public NewsHub(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C70F token=0x600C70F RVA=0x700780");
    }

    [Token(Token = "0x600C710")]
    [Address(RVA = "0xA465A0", Offset = "0xA44FA0", VA = "0x180A465A0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__6))]
    public Task Init([Optional] CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C710 token=0x600C710 RVA=0xA465A0");
    }

    [Token(Token = "0x600C711")]
    [Address(RVA = "0xA467A0", Offset = "0xA451A0", VA = "0x180A467A0")]
    public void OnSurveyViewed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C711 token=0x600C711 RVA=0xA467A0");
    }

    [Token(Token = "0x600C712")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840")]
    public void OnSurveyCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C712 token=0x600C712 RVA=0xA46840");
    }

    [Token(Token = "0x600C713")]
    [Address(RVA = "0xA468A0", Offset = "0xA452A0", VA = "0x180A468A0")]
    public SurveyTemplate GetSurveyTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C713 token=0x600C713 RVA=0xA468A0");
    }

    [Token(Token = "0x600C714")]
    [Address(RVA = "0xA468B0", Offset = "0xA452B0", VA = "0x180A468B0")]
    public void UpdateCurrentLocale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C714 token=0x600C714 RVA=0xA468B0");
    }

    [Token(Token = "0x600C715")]
    [Address(RVA = "0xA46AC0", Offset = "0xA454C0", VA = "0x180A46AC0")]
    private void CreateTestSurvey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C715 token=0x600C715 RVA=0xA46AC0");
    }
}
