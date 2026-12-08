// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ProfileEditor;

[Token(Token = "0x200248B")]
public sealed class ProfileEditorItemsSearcher
{
    [Token(Token = "0x200248C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400CEE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ProfileEditorItemsSearcher _003C_003E4__this;

        [Token(Token = "0x400CEE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string searchLower;

        [Token(Token = "0x400CEE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x400CEE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<Item, bool> _003C_003E9__1;

        [Token(Token = "0x600E697")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E697 token=0x600E697 RVA=0x6C2000");
        }

        [Token(Token = "0x600E698")]
        [Address(RVA = "0xCD5740", Offset = "0xCD4140", VA = "0x180CD5740")]
        internal void _003CSearch_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E698 token=0x600E698 RVA=0xCD5740");
        }

        [Token(Token = "0x600E699")]
        [Address(RVA = "0xCD5E70", Offset = "0xCD4870", VA = "0x180CD5E70")]
        internal bool _003CSearch_003Eb__1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E699 token=0x600E699 RVA=0xCD5E70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200248D")]
    [CompilerGenerated]
    private struct _003CSearch_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x400CEEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CEEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CEEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProfileEditorItemsSearcher _003C_003E4__this;

        [Token(Token = "0x400CEED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string searchText;

        [Token(Token = "0x400CEEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private bool _003Csuccess_003E5__2;

        [Token(Token = "0x400CEEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E69A")]
        [Address(RVA = "0xCD5ED0", Offset = "0xCD48D0", VA = "0x180CD5ED0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E69A token=0x600E69A RVA=0xCD5ED0");
        }

        [Token(Token = "0x600E69B")]
        [Address(RVA = "0xCD6540", Offset = "0xCD4F40", VA = "0x180CD6540", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E69B token=0x600E69B RVA=0xCD6540");
        }
    }

    [Token(Token = "0x400CEDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_SearchStopped;

    [Token(Token = "0x400CEDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<CompoundItem> m_SearchComplete;

    [Token(Token = "0x400CEE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly GameObject _loader;

    [Token(Token = "0x400CEE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _cancellationSource;

    [Token(Token = "0x400CEE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly List<Item> _allItems;

    [Token(Token = "0x400CEE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Stash _stash;

    [Token(Token = "0x400CEE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _isSearching;

    [Token(Token = "0x400CEE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private bool IsSearchActive__BackingField;

    [Token(Token = "0x17002159")]
    private bool IsSearching
    {
        [Token(Token = "0x600E691")]
        [Address(RVA = "0xCD51C0", Offset = "0xCD3BC0", VA = "0x180CD51C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E691 token=0x600E691 RVA=0xCD51C0"); }
    }

    [Token(Token = "0x1700215A")]
    public bool IsSearchActive
    {
        [Token(Token = "0x600E692")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E692 nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSearchActive__BackingField;
        }
        [Token(Token = "0x600E693")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E693 nativeRVA=0x8AB150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSearchActive__BackingField = value;
        }
    }

    [Token(Token = "0x140002A5")]
    public event Action SearchStopped
    {
        [Token(Token = "0x600E68D")]
        [Address(RVA = "0xCD4DC0", Offset = "0xCD37C0", VA = "0x180CD4DC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E68D token=0x600E68D RVA=0xCD4DC0"); }
        [Token(Token = "0x600E68E")]
        [Address(RVA = "0xCD4EB0", Offset = "0xCD38B0", VA = "0x180CD4EB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E68E token=0x600E68E RVA=0xCD4EB0"); }
    }

    [Token(Token = "0x140002A6")]
    public event Action<CompoundItem> SearchComplete
    {
        [Token(Token = "0x600E68F")]
        [Address(RVA = "0xCD4FA0", Offset = "0xCD39A0", VA = "0x180CD4FA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E68F token=0x600E68F RVA=0xCD4FA0"); }
        [Token(Token = "0x600E690")]
        [Address(RVA = "0xCD50B0", Offset = "0xCD3AB0", VA = "0x180CD50B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E690 token=0x600E690 RVA=0xCD50B0"); }
    }

    [Token(Token = "0x600E694")]
    [Address(RVA = "0xCD51F0", Offset = "0xCD3BF0", VA = "0x180CD51F0")]
    public ProfileEditorItemsSearcher(ItemFactory itemFactory, GameObject loader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E694 token=0x600E694 RVA=0xCD51F0");
    }

    [Token(Token = "0x600E695")]
    [Address(RVA = "0xCD5460", Offset = "0xCD3E60", VA = "0x180CD5460")]
    [AsyncStateMachine(typeof(_003CSearch_003Ed__18))]
    public Task Search(string searchText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E695 token=0x600E695 RVA=0xCD5460");
    }

    [Token(Token = "0x600E696")]
    [Address(RVA = "0xCD5670", Offset = "0xCD4070", VA = "0x180CD5670")]
    public void Stop(bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E696 token=0x600E696 RVA=0xCD5670");
    }
}
