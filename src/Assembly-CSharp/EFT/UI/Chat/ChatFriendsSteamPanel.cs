// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F44")]
public sealed class ChatFriendsSteamPanel : UIElement
{
    [Token(Token = "0x2003F45")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4014803")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SocialNetwork social;

        [Token(Token = "0x4014804")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ChatFriendsSteamPanel _003C_003E4__this;

        [Token(Token = "0x601822E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601822E token=0x601822E RVA=0x6C2000");
        }

        [Token(Token = "0x601822F")]
        [Address(RVA = "0x18B92F0", Offset = "0x18B7CF0", VA = "0x1818B92F0")]
        internal void _003CShow_003Eb__0(UpdatableChatMember member, ChatMember view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601822F token=0x601822F RVA=0x18B92F0");
        }
    }

    [Token(Token = "0x2003F46")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_1
    {
        [Token(Token = "0x4014805")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x4014806")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6018230")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018230 token=0x6018230 RVA=0x6C2000");
        }

        [Token(Token = "0x6018231")]
        [Address(RVA = "0x18B9490", Offset = "0x18B7E90", VA = "0x1818B9490")]
        internal void _003CShow_003Eb__1(Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018231 token=0x6018231 RVA=0x18B9490");
        }
    }

    [Token(Token = "0x2003F47")]
    [CompilerGenerated]
    private sealed class _003CCooldownLoop_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4014807")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4014808")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4014809")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ChatFriendsSteamPanel _003C_003E4__this;

        [Token(Token = "0x401480A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003ClastSeconds_003E5__2;

        [Token(Token = "0x401480B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private WaitForSeconds _003Cwait_003E5__3;

        [Token(Token = "0x17003C92")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018235")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018235 token=0x6018235 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003C93")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018237")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018237 token=0x6018237 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018232")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCooldownLoop_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018232 token=0x6018232 RVA=0x6C2010");
        }

        [Token(Token = "0x6018233")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018233 token=0x6018233 RVA=0x6C2000");
        }

        [Token(Token = "0x6018234")]
        [Address(RVA = "0x18B9590", Offset = "0x18B7F90", VA = "0x1818B9590", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018234 token=0x6018234 RVA=0x18B9590");
        }

        [Token(Token = "0x6018236")]
        [Address(RVA = "0x18B9810", Offset = "0x18B8210", VA = "0x1818B9810", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018236 token=0x6018236 RVA=0x18B9810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F48")]
    [CompilerGenerated]
    private struct _003CTrySync_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x401480C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401480D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401480E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ChatFriendsSteamPanel _003C_003E4__this;

        [Token(Token = "0x401480F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6018238")]
        [Address(RVA = "0x18B9850", Offset = "0x18B8250", VA = "0x1818B9850", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018238 token=0x6018238 RVA=0x18B9850");
        }

        [Token(Token = "0x6018239")]
        [Address(RVA = "0x18B9F50", Offset = "0x18B8950", VA = "0x1818B9F50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018239 token=0x6018239 RVA=0x18B9F50");
        }
    }

    [Token(Token = "0x40147F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SimpleContextMenu _contextMenu;

    [Token(Token = "0x40147F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ChatMember _chatMember;

    [Token(Token = "0x40147FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _membersContainer;

    [Token(Token = "0x40147FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DefaultUiButtonNewStyle _syncButton;

    [Token(Token = "0x40147FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _syncLoader;

    [Token(Token = "0x40147FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _cooldownLabel;

    [Token(Token = "0x40147FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _friendsLabel;

    [Token(Token = "0x40147FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private SocialNetwork _social;

    [Token(Token = "0x4014800")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private int _steamFriendsListCount;

    [Token(Token = "0x4014801")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Coroutine _cooldownCoroutine;

    [Token(Token = "0x4014802")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _syncInProgress;

    [Token(Token = "0x6018225")]
    [Address(RVA = "0x18B8310", Offset = "0x18B6D10", VA = "0x1818B8310")]
    public void Show(SocialNetwork social)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018225 token=0x6018225 RVA=0x18B8310");
    }

    [Token(Token = "0x6018226")]
    [Address(RVA = "0x18B89B0", Offset = "0x18B73B0", VA = "0x1818B89B0")]
    private void OnSyncClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018226 token=0x6018226 RVA=0x18B89B0");
    }

    [Token(Token = "0x6018227")]
    [Address(RVA = "0x18B8BF0", Offset = "0x18B75F0", VA = "0x1818B8BF0")]
    [AsyncStateMachine(typeof(_003CTrySync_003Ed__13))]
    private Task TrySync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018227 token=0x6018227 RVA=0x18B8BF0");
    }

    [Token(Token = "0x6018228")]
    [Address(RVA = "0x18B8DA0", Offset = "0x18B77A0", VA = "0x1818B8DA0")]
    private void UpdateCooldown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018228 token=0x6018228 RVA=0x18B8DA0");
    }

    [Token(Token = "0x6018229")]
    [Address(RVA = "0x18B8DF0", Offset = "0x18B77F0", VA = "0x1818B8DF0")]
    [IteratorStateMachine(typeof(_003CCooldownLoop_003Ed__15))]
    private IEnumerator CooldownLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018229 token=0x6018229 RVA=0x18B8DF0");
    }

    [Token(Token = "0x601822A")]
    [Address(RVA = "0x18B8E90", Offset = "0x18B7890", VA = "0x1818B8E90")]
    private void ApplyCooldown(int seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601822A token=0x601822A RVA=0x18B8E90");
    }

    [Token(Token = "0x601822B")]
    [Address(RVA = "0x18B9090", Offset = "0x18B7A90", VA = "0x1818B9090")]
    private void SetSteamFriendsLabelText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601822B token=0x601822B RVA=0x18B9090");
    }

    [Token(Token = "0x601822C")]
    [Address(RVA = "0x18B9220", Offset = "0x18B7C20", VA = "0x1818B9220", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601822C token=0x601822C RVA=0x18B9220");
    }

    [Token(Token = "0x601822D")]
    [Address(RVA = "0x18B92D0", Offset = "0x18B7CD0", VA = "0x1818B92D0")]
    public ChatFriendsSteamPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601822D token=0x601822D RVA=0x18B92D0");
    }
}
