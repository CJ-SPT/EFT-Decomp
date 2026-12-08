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

[Token(Token = "0x200260B")]
public sealed class DescriptionPanel : AbstractPanel<string>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200260C")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D5B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DescriptionPanel _003C_003E4__this;

        [Token(Token = "0x400D5B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EF05")]
        [Address(RVA = "0xD790C0", Offset = "0xD77AC0", VA = "0x180D790C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF05 token=0x600EF05 RVA=0xD790C0");
        }

        [Token(Token = "0x600EF06")]
        [Address(RVA = "0xD792A0", Offset = "0xD77CA0", VA = "0x180D792A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF06 token=0x600EF06 RVA=0xD792A0");
        }
    }

    [Token(Token = "0x400D5AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _descriptionLabel;

    [Token(Token = "0x600EF02")]
    [Address(RVA = "0xD78D20", Offset = "0xD77720", VA = "0x180D78D20", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__1))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF02 token=0x600EF02 RVA=0xD78D20");
    }

    [Token(Token = "0x600EF03")]
    [Address(RVA = "0xD78ED0", Offset = "0xD778D0", VA = "0x180D78ED0", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF03 token=0x600EF03 RVA=0xD78ED0");
    }

    [Token(Token = "0x600EF04")]
    [Address(RVA = "0xD79080", Offset = "0xD77A80", VA = "0x180D79080")]
    public DescriptionPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF04 token=0x600EF04 RVA=0xD79080");
    }
}
