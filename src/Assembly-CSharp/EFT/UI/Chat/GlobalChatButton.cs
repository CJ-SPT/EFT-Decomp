// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F4B")]
public class GlobalChatButton : UIElement
{
    [Token(Token = "0x2003F4C")]
    [CompilerGenerated]
    private sealed class _003CCo_ButtonPressed_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4014826")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4014827")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4014828")]
        [FieldOffset(Offset = "0x20")]
        public GlobalChatButton _003C_003E4__this;

        [Token(Token = "0x17003C94")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601824B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601824B token=0x601824B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003C95")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601824D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601824D token=0x601824D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018248")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_ButtonPressed_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018248 token=0x6018248 RVA=0x6C2010");
        }

        [Token(Token = "0x6018249")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018249 token=0x6018249 RVA=0x6C2000");
        }

        [Token(Token = "0x601824A")]
        [Address(RVA = "0x18BA900", Offset = "0x18B9300", VA = "0x1818BA900", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601824A token=0x601824A RVA=0x18BA900");
        }

        [Token(Token = "0x601824C")]
        [Address(RVA = "0x18BAA10", Offset = "0x18B9410", VA = "0x1818BAA10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601824C token=0x601824C RVA=0x18BAA10");
        }
    }

    [Token(Token = "0x401481D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Button _runChatClientButton;

    [Token(Token = "0x401481E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _runChatClientLabel;

    [Token(Token = "0x401481F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _runChatClientImage;

    [Token(Token = "0x4014820")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _connectColor;

    [Token(Token = "0x4014821")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _disconnectColor;

    [Token(Token = "0x4014822")]
    private const int UpdateCooldown = 5;

    [Token(Token = "0x4014823")]
    [FieldOffset(Offset = "0xA8")]
    private bool _globalChatConnected;

    [Token(Token = "0x4014824")]
    [FieldOffset(Offset = "0xB0")]
    private SocialNetwork _social;

    [Token(Token = "0x4014825")]
    [FieldOffset(Offset = "0xB8")]
    private Coroutine _buttonPressedCoroutine;

    [Token(Token = "0x6018240")]
    [Address(RVA = "0x18BA200", Offset = "0x18B8C00", VA = "0x1818BA200")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018240 token=0x6018240 RVA=0x18BA200");
    }

    [Token(Token = "0x6018241")]
    [Address(RVA = "0x18BA2B0", Offset = "0x18B8CB0", VA = "0x1818BA2B0")]
    public void Show(SocialNetwork social)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018241 token=0x6018241 RVA=0x18BA2B0");
    }

    [Token(Token = "0x6018242")]
    [Address(RVA = "0x18BA350", Offset = "0x18B8D50", VA = "0x1818BA350")]
    [IteratorStateMachine(typeof(_003CCo_ButtonPressed_003Ed__11))]
    private IEnumerator Co_ButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018242 token=0x6018242 RVA=0x18BA350");
    }

    [Token(Token = "0x6018243")]
    [Address(RVA = "0x18BA3F0", Offset = "0x18B8DF0", VA = "0x1818BA3F0")]
    private void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018243 token=0x6018243 RVA=0x18BA3F0");
    }

    [Token(Token = "0x6018244")]
    [Address(RVA = "0x18BA500", Offset = "0x18B8F00", VA = "0x1818BA500")]
    private void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018244 token=0x6018244 RVA=0x18BA500");
    }

    [Token(Token = "0x6018245")]
    [Address(RVA = "0x18BA610", Offset = "0x18B9010", VA = "0x1818BA610", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018245 token=0x6018245 RVA=0x18BA610");
    }

    [Token(Token = "0x6018246")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public GlobalChatButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018246 token=0x6018246 RVA=0xBD6320");
    }

    [Token(Token = "0x6018247")]
    [Address(RVA = "0x18BA6C0", Offset = "0x18B90C0", VA = "0x1818BA6C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018247 token=0x6018247 RVA=0x18BA6C0");
    }
}
