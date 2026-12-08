// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037C9")]
public static class CursorSwitcher
{
    [Token(Token = "0x20037CA")]
    private sealed class CursorData
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20037CB")]
        [CompilerGenerated]
        private struct _003CInit_003Ed__7 : IAsyncStateMachine
        {
            [Token(Token = "0x4011F38")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011F39")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4011F3A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public CursorData _003C_003E4__this;

            [Token(Token = "0x4011F3B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public ResourceRequest resource;

            [Token(Token = "0x4011F3C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x601564E")]
            [Address(RVA = "0x14C7CF0", Offset = "0x14C66F0", VA = "0x1814C7CF0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601564E token=0x601564E RVA=0x14C7CF0");
            }

            [Token(Token = "0x601564F")]
            [Address(RVA = "0x14C8080", Offset = "0x14C6A80", VA = "0x1814C8080", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601564F token=0x601564F RVA=0x14C8080");
            }
        }

        [Token(Token = "0x4011F35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Texture2D Texture__BackingField;

        [Token(Token = "0x4011F36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Vector2 HotSpot;

        [Token(Token = "0x4011F37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly Task LoadingTask;

        [Token(Token = "0x170037D1")]
        public Texture2D Texture
        {
            [Token(Token = "0x601564A")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601564A nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Texture__BackingField;
            }
            [Token(Token = "0x601564B")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601564B token=0x601564B RVA=0x700780"); }
        }

        [Token(Token = "0x601564C")]
        [Address(RVA = "0x14C7990", Offset = "0x14C6390", VA = "0x1814C7990")]
        public CursorData(string path, Vector2 hotSpot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601564C token=0x601564C RVA=0x14C7990");
        }

        [Token(Token = "0x601564D")]
        [Address(RVA = "0x14C7AF0", Offset = "0x14C64F0", VA = "0x1814C7AF0")]
        [AsyncStateMachine(typeof(_003CInit_003Ed__7))]
        private Task Init(ResourceRequest resource)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601564D token=0x601564D RVA=0x14C7AF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037CC")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private Dictionary<ECursorType, CursorData>.ValueCollection.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4011F40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015650")]
        [Address(RVA = "0x14C80E0", Offset = "0x14C6AE0", VA = "0x1814C80E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015650 token=0x6015650 RVA=0x14C80E0");
        }

        [Token(Token = "0x6015651")]
        [Address(RVA = "0x14C8B50", Offset = "0x14C7550", VA = "0x1814C8B50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015651 token=0x6015651 RVA=0x14C8B50");
        }
    }

    [Token(Token = "0x4011F30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_LockModeChanged;

    [Token(Token = "0x4011F31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Dictionary<ECursorType, CursorData> _cursors;

    [Token(Token = "0x4011F32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static ECursorType _defaultCursor;

    [Token(Token = "0x4011F33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private static ECursorType _currentCursor;

    [Token(Token = "0x4011F34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private static ECursorType PreviousType__BackingField;

    [Token(Token = "0x170037D0")]
    public static ECursorType PreviousType
    {
        [Token(Token = "0x6015642")]
        [Address(RVA = "0x14C7420", Offset = "0x14C5E20", VA = "0x1814C7420")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015642 token=0x6015642 RVA=0x14C7420"); }
        [Token(Token = "0x6015643")]
        [Address(RVA = "0x14C7460", Offset = "0x14C5E60", VA = "0x1814C7460")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015643 token=0x6015643 RVA=0x14C7460"); }
    }

    [Token(Token = "0x14000444")]
    public static event Action LockModeChanged
    {
        [Token(Token = "0x6015640")]
        [Address(RVA = "0x14C7200", Offset = "0x14C5C00", VA = "0x1814C7200")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015640 token=0x6015640 RVA=0x14C7200"); }
        [Token(Token = "0x6015641")]
        [Address(RVA = "0x14C7310", Offset = "0x14C5D10", VA = "0x1814C7310")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015641 token=0x6015641 RVA=0x14C7310"); }
    }

    [Token(Token = "0x6015644")]
    [Address(RVA = "0x14C74A0", Offset = "0x14C5EA0", VA = "0x1814C74A0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__11))]
    public static Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015644 token=0x6015644 RVA=0x14C74A0");
    }

    [Token(Token = "0x6015645")]
    [Address(RVA = "0x14C75F0", Offset = "0x14C5FF0", VA = "0x1814C75F0")]
    public static void SetDefaultCursor(ECursorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015645 token=0x6015645 RVA=0x14C75F0");
    }

    [Token(Token = "0x6015646")]
    [Address(RVA = "0x14C7680", Offset = "0x14C6080", VA = "0x1814C7680")]
    public static void SetCursor(ECursorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015646 token=0x6015646 RVA=0x14C7680");
    }

    [Token(Token = "0x6015647")]
    [Address(RVA = "0x14C7800", Offset = "0x14C6200", VA = "0x1814C7800")]
    private static void SetCursor(CursorData cursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015647 token=0x6015647 RVA=0x14C7800");
    }

    [Token(Token = "0x6015648")]
    [Address(RVA = "0x14C78C0", Offset = "0x14C62C0", VA = "0x1814C78C0")]
    public static void SetCursorLockMode(bool cursorVisible, FullScreenMode fullscreenMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015648 token=0x6015648 RVA=0x14C78C0");
    }

    [Token(Token = "0x6015649")]
    [Address(RVA = "0x14C7980", Offset = "0x14C6380", VA = "0x1814C7980")]
    public static bool IsLockedState(CursorLockMode lockMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015649 token=0x6015649 RVA=0x14C7980");
    }
}
