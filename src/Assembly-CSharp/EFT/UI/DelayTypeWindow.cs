// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037EA")]
public sealed class DelayTypeWindow : BaseMessageWindow
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037EB")]
    [CompilerGenerated]
    private struct _003CSetupImageAsync_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4011FDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011FE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011FE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IImageLoader imageLoader;

        [Token(Token = "0x4011FE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string imageUrl;

        [Token(Token = "0x4011FE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public DelayTypeWindow _003C_003E4__this;

        [Token(Token = "0x4011FE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60156EE")]
        [Address(RVA = "0x14D7680", Offset = "0x14D6080", VA = "0x1814D7680", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156EE token=0x60156EE RVA=0x14D7680");
        }

        [Token(Token = "0x60156EF")]
        [Address(RVA = "0x14D7AC0", Offset = "0x14D64C0", VA = "0x1814D7AC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156EF token=0x60156EF RVA=0x14D7AC0");
        }
    }

    [Token(Token = "0x4011FDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _traderImage;

    [Token(Token = "0x4011FDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Sprite _fallbackSprite;

    [Token(Token = "0x4011FDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TypeWriterComponent _typeWriterComponent;

    [Token(Token = "0x170037DE")]
    protected override bool CloseOnAccept
    {
        [Token(Token = "0x60156E8")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "41")]
        get
        {
            // Reimplemented token=0x060156E8 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60156E9")]
    [Address(RVA = "0x14D70E0", Offset = "0x14D5AE0", VA = "0x1814D70E0")]
    public DialogWindowContext Show(string title, string message, IImageLoader imageLoader, [Optional] string imageUrl, float time = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E9 token=0x60156E9 RVA=0x14D70E0");
    }

    [Token(Token = "0x60156EA")]
    [Address(RVA = "0x14D72B0", Offset = "0x14D5CB0", VA = "0x1814D72B0")]
    [AsyncStateMachine(typeof(_003CSetupImageAsync_003Ed__6))]
    private Task SetupImageAsync(IImageLoader imageLoader, string imageUrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156EA token=0x60156EA RVA=0x14D72B0");
    }

    [Token(Token = "0x60156EB")]
    [Address(RVA = "0x14D7520", Offset = "0x14D5F20", VA = "0x1814D7520", Slot = "45")]
    protected override void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156EB token=0x60156EB RVA=0x14D7520");
    }

    [Token(Token = "0x60156EC")]
    [Address(RVA = "0x14D7590", Offset = "0x14D5F90", VA = "0x1814D7590", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156EC token=0x60156EC RVA=0x14D7590");
    }

    [Token(Token = "0x60156ED")]
    [Address(RVA = "0x14D7640", Offset = "0x14D6040", VA = "0x1814D7640")]
    public DelayTypeWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156ED token=0x60156ED RVA=0x14D7640");
    }
}
