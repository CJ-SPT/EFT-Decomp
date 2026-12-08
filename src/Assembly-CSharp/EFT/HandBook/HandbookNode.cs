// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HandBook;

[Token(Token = "0x20031EF")]
public sealed class HandbookNode : IHandbookNode<HandbookNode>, IEnumerable<HandbookNode>, IEnumerable, ICloneable
{
    [Token(Token = "0x20031F0")]
    [CompilerGenerated]
    private sealed class _003CGetAllParents_003Ed__45
        : IEnumerable<HandbookNode>,
            IEnumerable,
            IEnumerator<HandbookNode>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40102A9")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40102AA")]
        [FieldOffset(Offset = "0x18")]
        private HandbookNode _003C_003E2__current;

        [Token(Token = "0x40102AB")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40102AC")]
        [FieldOffset(Offset = "0x28")]
        public HandbookNode _003C_003E4__this;

        [Token(Token = "0x40102AD")]
        [FieldOffset(Offset = "0x30")]
        private HandbookNode _003CnextParent_003E5__2;

        [Token(Token = "0x170030C2")]
        private HandbookNode System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EHandBook_002EHandbookNode_003E_002ECurrent
        {
            [Token(Token = "0x6012F19")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F19 token=0x6012F19 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170030C3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012F1B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F1B token=0x6012F1B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012F16")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllParents_003Ed__45(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F16 token=0x6012F16 RVA=0x76B320");
        }

        [Token(Token = "0x6012F17")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F17 token=0x6012F17 RVA=0x6C2000");
        }

        [Token(Token = "0x6012F18")]
        [Address(RVA = "0x11CA510", Offset = "0x11C8F10", VA = "0x1811CA510", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F18 token=0x6012F18 RVA=0x11CA510");
        }

        [Token(Token = "0x6012F1A")]
        [Address(RVA = "0x11CA680", Offset = "0x11C9080", VA = "0x1811CA680", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F1A token=0x6012F1A RVA=0x11CA680");
        }

        [Token(Token = "0x6012F1C")]
        [Address(RVA = "0x11CA6C0", Offset = "0x11C90C0", VA = "0x1811CA6C0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<HandbookNode> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EHandBook_002EHandbookNode_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F1C token=0x6012F1C RVA=0x11CA6C0");
        }

        [Token(Token = "0x6012F1D")]
        [Address(RVA = "0x11CA6C0", Offset = "0x11C90C0", VA = "0x1811CA6C0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F1D token=0x6012F1D RVA=0x11CA6C0");
        }
    }

    [Token(Token = "0x401029A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<HandbookNode> m_OnCountUpdated;

    [Token(Token = "0x401029B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<bool> m_OnNewStatusUpdated;

    [Token(Token = "0x401029C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<bool> m_OnHasNewCompletableUpdated;

    [Token(Token = "0x401029D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private HandbookNode Parent__BackingField;

    [Token(Token = "0x401029E")]
    [FieldOffset(Offset = "0x30")]
    public bool IsDummy;

    [Token(Token = "0x401029F")]
    [FieldOffset(Offset = "0x34")]
    public int OriginalDepth;

    [Token(Token = "0x40102A0")]
    [FieldOffset(Offset = "0x38")]
    public Dictionary<string, HandbookNode> OriginalChildrenDict;

    [Token(Token = "0x40102A1")]
    [FieldOffset(Offset = "0x40")]
    public int Depth;

    [Token(Token = "0x40102A2")]
    [FieldOffset(Offset = "0x48")]
    public Dictionary<string, HandbookNode> ChildrenDict;

    [Token(Token = "0x40102A3")]
    [FieldOffset(Offset = "0x50")]
    public int Count;

    [Token(Token = "0x40102A4")]
    [FieldOffset(Offset = "0x58")]
    public HandbookData Data;

    [Token(Token = "0x40102A5")]
    [FieldOffset(Offset = "0x60")]
    public string[] Category;

    [Token(Token = "0x40102A6")]
    [FieldOffset(Offset = "0x68")]
    private Color32 _defaultTextColor;

    [Token(Token = "0x40102A7")]
    [FieldOffset(Offset = "0x6C")]
    private bool _isNew;

    [Token(Token = "0x40102A8")]
    [FieldOffset(Offset = "0x6D")]
    private bool _newCompletable;

    [Token(Token = "0x170030B9")]
    public HandbookNode Parent
    {
        [Token(Token = "0x6012EF1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012EF1 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Parent__BackingField;
        }
        [Token(Token = "0x6012EF2")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF2 token=0x6012EF2 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170030BA")]
    public string Id
    {
        [Token(Token = "0x6012EF3")]
        [Address(RVA = "0x11C7930", Offset = "0x11C6330", VA = "0x1811C7930", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF3 token=0x6012EF3 RVA=0x11C7930"); }
    }

    [Token(Token = "0x170030BB")]
    public Dictionary<string, HandbookNode>.ValueCollection OriginalChildren
    {
        [Token(Token = "0x6012EF4")]
        [Address(RVA = "0x11C7950", Offset = "0x11C6350", VA = "0x1811C7950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF4 token=0x6012EF4 RVA=0x11C7950"); }
    }

    [Token(Token = "0x170030BC")]
    public Dictionary<string, HandbookNode>.ValueCollection Children
    {
        [Token(Token = "0x6012EF5")]
        [Address(RVA = "0x11C79A0", Offset = "0x11C63A0", VA = "0x1811C79A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF5 token=0x6012EF5 RVA=0x11C79A0"); }
    }

    [Token(Token = "0x170030BD")]
    public bool New
    {
        [Token(Token = "0x6012EF6")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
        get
        {
            // Reimplemented token=0x06012EF6 nativeRVA=0x8F0E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isNew;
        }
        [Token(Token = "0x6012EF7")]
        [Address(RVA = "0x11C79F0", Offset = "0x11C63F0", VA = "0x1811C79F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF7 token=0x6012EF7 RVA=0x11C79F0"); }
    }

    [Token(Token = "0x170030BE")]
    public bool NewCompletable
    {
        [Token(Token = "0x6012EF8")]
        [Address(RVA = "0x8F0EA0", Offset = "0x8EF8A0", VA = "0x1808F0EA0")]
        get
        {
            // Reimplemented token=0x06012EF8 nativeRVA=0x8F0EA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._newCompletable;
        }
        [Token(Token = "0x6012EF9")]
        [Address(RVA = "0x11C7A10", Offset = "0x11C6410", VA = "0x1811C7A10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF9 token=0x6012EF9 RVA=0x11C7A10"); }
    }

    [Token(Token = "0x170030BF")]
    public Color BackgroundColor
    {
        [Token(Token = "0x6012EFD")]
        [Address(RVA = "0x11C7EA0", Offset = "0x11C68A0", VA = "0x1811C7EA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EFD token=0x6012EFD RVA=0x11C7EA0"); }
    }

    [Token(Token = "0x170030C0")]
    public HandbookNode TopParent
    {
        [Token(Token = "0x6012EFE")]
        [Address(RVA = "0x11C7EF0", Offset = "0x11C68F0", VA = "0x1811C7EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EFE token=0x6012EFE RVA=0x11C7EF0"); }
    }

    [Token(Token = "0x170030C1")]
    public Color32 TextColor
    {
        [Token(Token = "0x6012EFF")]
        [Address(RVA = "0x11C7F90", Offset = "0x11C6990", VA = "0x1811C7F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EFF token=0x6012EFF RVA=0x11C7F90"); }
    }

    [Token(Token = "0x140003CD")]
    public event Action<HandbookNode> OnCountUpdated
    {
        [Token(Token = "0x6012EEB")]
        [Address(RVA = "0x11C72D0", Offset = "0x11C5CD0", VA = "0x1811C72D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EEB token=0x6012EEB RVA=0x11C72D0"); }
        [Token(Token = "0x6012EEC")]
        [Address(RVA = "0x11C73E0", Offset = "0x11C5DE0", VA = "0x1811C73E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EEC token=0x6012EEC RVA=0x11C73E0"); }
    }

    [Token(Token = "0x140003CE")]
    public event Action<bool> OnNewStatusUpdated
    {
        [Token(Token = "0x6012EED")]
        [Address(RVA = "0x11C74F0", Offset = "0x11C5EF0", VA = "0x1811C74F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EED token=0x6012EED RVA=0x11C74F0"); }
        [Token(Token = "0x6012EEE")]
        [Address(RVA = "0x11C7600", Offset = "0x11C6000", VA = "0x1811C7600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EEE token=0x6012EEE RVA=0x11C7600"); }
    }

    [Token(Token = "0x140003CF")]
    public event Action<bool> OnHasNewCompletableUpdated
    {
        [Token(Token = "0x6012EEF")]
        [Address(RVA = "0x11C7710", Offset = "0x11C6110", VA = "0x1811C7710")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EEF token=0x6012EEF RVA=0x11C7710"); }
        [Token(Token = "0x6012EF0")]
        [Address(RVA = "0x11C7820", Offset = "0x11C6220", VA = "0x1811C7820")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EF0 token=0x6012EF0 RVA=0x11C7820"); }
    }

    [Token(Token = "0x6012EFA")]
    [Address(RVA = "0x11C7A30", Offset = "0x11C6430", VA = "0x1811C7A30", Slot = "8")]
    public IEnumerator<HandbookNode> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EFA token=0x6012EFA RVA=0x11C7A30");
    }

    [Token(Token = "0x6012EFB")]
    [Address(RVA = "0x11C7B60", Offset = "0x11C6560", VA = "0x1811C7B60", Slot = "9")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EFB token=0x6012EFB RVA=0x11C7B60");
    }

    [Token(Token = "0x6012EFC")]
    [Address(RVA = "0x11C7C90", Offset = "0x11C6690", VA = "0x1811C7C90")]
    public HandbookNode CreateDummy(bool keepChildren = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EFC token=0x6012EFC RVA=0x11C7C90");
    }

    [Token(Token = "0x6012F00")]
    [Address(RVA = "0x11C84B0", Offset = "0x11C6EB0", VA = "0x1811C84B0")]
    [IteratorStateMachine(typeof(_003CGetAllParents_003Ed__45))]
    public IEnumerable<HandbookNode> GetAllParents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F00 token=0x6012F00 RVA=0x11C84B0");
    }

    [Token(Token = "0x6012F01")]
    [Address(RVA = "0x11C8560", Offset = "0x11C6F60", VA = "0x1811C8560")]
    public bool EmbeddedNodeContains(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F01 token=0x6012F01 RVA=0x11C8560");
    }

    [Token(Token = "0x6012F02")]
    [Address(RVA = "0x11C85E0", Offset = "0x11C6FE0", VA = "0x1811C85E0")]
    public void ChangeChildrenCount(int count, bool call = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F02 token=0x6012F02 RVA=0x11C85E0");
    }

    [Token(Token = "0x6012F03")]
    [Address(RVA = "0x11C8640", Offset = "0x11C7040", VA = "0x1811C8640")]
    public void SetChildrenCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F03 token=0x6012F03 RVA=0x11C8640");
    }

    [Token(Token = "0x6012F04")]
    [Address(RVA = "0x11C8670", Offset = "0x11C7070", VA = "0x1811C8670")]
    public void CountUpdatedCall()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F04 token=0x6012F04 RVA=0x11C8670");
    }

    [Token(Token = "0x6012F05")]
    [Address(RVA = "0x11C8690", Offset = "0x11C7090", VA = "0x1811C8690")]
    public void SetViewedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F05 token=0x6012F05 RVA=0x11C8690");
    }

    [Token(Token = "0x6012F06")]
    [Address(RVA = "0x11C86E0", Offset = "0x11C70E0", VA = "0x1811C86E0")]
    public void UpdateViewedStatusRecursively()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F06 token=0x6012F06 RVA=0x11C86E0");
    }

    [Token(Token = "0x6012F07")]
    [Address(RVA = "0x11C8980", Offset = "0x11C7380", VA = "0x1811C8980")]
    public void SetNewCompletableStatusRecursively()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F07 token=0x6012F07 RVA=0x11C8980");
    }

    [Token(Token = "0x6012F08")]
    [Address(RVA = "0x11C8C20", Offset = "0x11C7620", VA = "0x1811C8C20")]
    public void AddNodeInitial(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F08 token=0x6012F08 RVA=0x11C8C20");
    }

    [Token(Token = "0x6012F09")]
    [Address(RVA = "0x11C8CB0", Offset = "0x11C76B0", VA = "0x1811C8CB0")]
    public void InsertChildren(HandbookNode node, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F09 token=0x6012F09 RVA=0x11C8CB0");
    }

    [Token(Token = "0x6012F0A")]
    [Address(RVA = "0x11C8E10", Offset = "0x11C7810", VA = "0x1811C8E10")]
    public bool RemoveChildren(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F0A token=0x6012F0A RVA=0x11C8E10");
    }

    [Token(Token = "0x6012F0B")]
    [Address(RVA = "0x11C8EF0", Offset = "0x11C78F0", VA = "0x1811C8EF0")]
    public void ReplaceChildren(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F0B token=0x6012F0B RVA=0x11C8EF0");
    }

    [Token(Token = "0x6012F0C")]
    [Address(RVA = "0x11C8FE0", Offset = "0x11C79E0", VA = "0x1811C8FE0", Slot = "6")]
    public bool TryGetChildById(string id, out HandbookNode child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F0C token=0x6012F0C RVA=0x11C8FE0");
    }

    [Token(Token = "0x6012F0D")]
    [Address(RVA = "0x11C9050", Offset = "0x11C7A50", VA = "0x1811C9050")]
    private string LowerIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F0D token=0x6012F0D RVA=0x11C9050");
    }

    [Token(Token = "0x6012F0E")]
    [Address(RVA = "0x11C9180", Offset = "0x11C7B80", VA = "0x1811C9180")]
    private string GetIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F0E token=0x6012F0E RVA=0x11C9180");
    }

    [Token(Token = "0x6012F0F")]
    [Address(RVA = "0x11C93B0", Offset = "0x11C7DB0", VA = "0x1811C93B0")]
    private string GetOtherIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F0F token=0x6012F0F RVA=0x11C93B0");
    }

    [Token(Token = "0x6012F10")]
    [Address(RVA = "0x11C94F0", Offset = "0x11C7EF0", VA = "0x1811C94F0")]
    public void CacheParentsAndDepth(bool setChildCount = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F10 token=0x6012F10 RVA=0x11C94F0");
    }

    [Token(Token = "0x6012F11")]
    [Address(RVA = "0x11C9AC0", Offset = "0x11C84C0", VA = "0x1811C9AC0")]
    public bool CanShowNodeView(EViewListType viewListType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F11 token=0x6012F11 RVA=0x11C9AC0");
    }

    [Token(Token = "0x6012F12")]
    [Address(RVA = "0x11C9B70", Offset = "0x11C8570", VA = "0x1811C9B70")]
    public bool RecursiveCheck(Func<HandbookNode, bool> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F12 token=0x6012F12 RVA=0x11C9B70");
    }

    [Token(Token = "0x6012F13")]
    [Address(RVA = "0x11C9DF0", Offset = "0x11C87F0", VA = "0x1811C9DF0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F13 token=0x6012F13 RVA=0x11C9DF0");
    }

    [Token(Token = "0x6012F14")]
    [Address(RVA = "0x11C9F90", Offset = "0x11C8990", VA = "0x1811C9F90", Slot = "10")]
    public object Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F14 token=0x6012F14 RVA=0x11C9F90");
    }

    [Token(Token = "0x6012F15")]
    [Address(RVA = "0x11CA320", Offset = "0x11C8D20", VA = "0x1811CA320")]
    public HandbookNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F15 token=0x6012F15 RVA=0x11CA320");
    }
}
