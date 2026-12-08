// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002608")]
public sealed class ConstructionTimePanel : AbstractPanel<float>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002609")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D5AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConstructionTimePanel _003C_003E4__this;

        [Token(Token = "0x400D5AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EEFC")]
        [Address(RVA = "0xD78610", Offset = "0xD77010", VA = "0x180D78610", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEFC token=0x600EEFC RVA=0xD78610");
        }

        [Token(Token = "0x600EEFD")]
        [Address(RVA = "0xD787F0", Offset = "0xD771F0", VA = "0x180D787F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEFD token=0x600EEFD RVA=0xD787F0");
        }
    }

    [Token(Token = "0x400D5A7")]
    private const string HOURS_LABEL = "HOURS";

    [Token(Token = "0x400D5A8")]
    private const string INSTANT_LABEL = "INSTANT";

    [Token(Token = "0x400D5A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _constructTimeLabel;

    [Token(Token = "0x600EEF9")]
    [Address(RVA = "0xD78280", Offset = "0xD76C80", VA = "0x180D78280", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__3))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF9 token=0x600EEF9 RVA=0xD78280");
    }

    [Token(Token = "0x600EEFA")]
    [Address(RVA = "0xD78430", Offset = "0xD76E30", VA = "0x180D78430", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEFA token=0x600EEFA RVA=0xD78430");
    }

    [Token(Token = "0x600EEFB")]
    [Address(RVA = "0xD785D0", Offset = "0xD76FD0", VA = "0x180D785D0")]
    public ConstructionTimePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEFB token=0x600EEFB RVA=0xD785D0");
    }
}
