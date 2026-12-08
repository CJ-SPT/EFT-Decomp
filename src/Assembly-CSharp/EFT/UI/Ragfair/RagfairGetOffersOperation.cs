// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2003FF3")]
public sealed class RagfairGetOffersOperation : RagfairAbstractOperation<OffersData>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FF4")]
    [CompilerGenerated]
    private struct _003CExecuteOnce_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4014BFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014BFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<OffersData>> _003C_003Et__builder;

        [Token(Token = "0x4014BFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagfairGetOffersOperation _003C_003E4__this;

        [Token(Token = "0x4014BFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<OffersData>> _003C_003Eu__1;

        [Token(Token = "0x60185F0")]
        [Address(RVA = "0x190D050", Offset = "0x190BA50", VA = "0x18190D050", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185F0 token=0x60185F0 RVA=0x190D050");
        }

        [Token(Token = "0x60185F1")]
        [Address(RVA = "0x190D3D0", Offset = "0x190BDD0", VA = "0x18190D3D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185F1 token=0x60185F1 RVA=0x190D3D0");
        }
    }

    [Token(Token = "0x4014BFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly bool _updateCategories;

    [Token(Token = "0x4014BFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly FilterRule _filterRule;

    [Token(Token = "0x17003CE4")]
    public string HandbookId
    {
        [Token(Token = "0x60185ED")]
        [Address(RVA = "0x190CC80", Offset = "0x190B680", VA = "0x18190CC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185ED token=0x60185ED RVA=0x190CC80"); }
    }

    [Token(Token = "0x60185EE")]
    [Address(RVA = "0x190CCF0", Offset = "0x190B6F0", VA = "0x18190CCF0")]
    public RagfairGetOffersOperation(RagFair ragfair, bool updateCategories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185EE token=0x60185EE RVA=0x190CCF0");
    }

    [Token(Token = "0x60185EF")]
    [Address(RVA = "0x190CED0", Offset = "0x190B8D0", VA = "0x18190CED0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CExecuteOnce_003Ed__5))]
    protected override Task<Result<OffersData>> ExecuteOnce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185EF token=0x60185EF RVA=0x190CED0");
    }
}
