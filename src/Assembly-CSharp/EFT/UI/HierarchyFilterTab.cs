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
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AD0")]
public sealed class HierarchyFilterTab : FilterTab
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AD1")]
    [CompilerGenerated]
    private struct _003CDeselect_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4012F9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012F9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4012F9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HierarchyFilterTab _003C_003E4__this;

        [Token(Token = "0x4012FA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60166F4")]
        [Address(RVA = "0x1658550", Offset = "0x1656F50", VA = "0x181658550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F4 token=0x60166F4 RVA=0x1658550");
        }

        [Token(Token = "0x60166F5")]
        [Address(RVA = "0x1658920", Offset = "0x1657320", VA = "0x181658920", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F5 token=0x60166F5 RVA=0x1658920");
        }
    }

    [Token(Token = "0x4012F95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Sprite _subtabNormal;

    [Token(Token = "0x4012F96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Sprite _subtabHover;

    [Token(Token = "0x4012F97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Sprite _subtabSelected;

    [Token(Token = "0x4012F98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _subgroupArrow;

    [Token(Token = "0x4012F99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Color _normalArrowColor;

    [Token(Token = "0x4012F9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _selectedArrowColor;

    [Token(Token = "0x4012F9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private HierarchyFilterTab Parent;

    [Token(Token = "0x4012F9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private IEnumerable<Tab> SubTabs__BackingField;

    [Token(Token = "0x170039A9")]
    public IEnumerable<Tab> SubTabs
    {
        [Token(Token = "0x60166EB")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060166EB nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SubTabs__BackingField;
        }
        [Token(Token = "0x60166EC")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166EC token=0x60166EC RVA=0x722ED0"); }
    }

    [Token(Token = "0x60166ED")]
    [Address(RVA = "0x1657B60", Offset = "0x1656560", VA = "0x181657B60")]
    public void Init(IEnumerable<Tab> subTabs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166ED token=0x60166ED RVA=0x1657B60");
    }

    [Token(Token = "0x60166EE")]
    [Address(RVA = "0x1657C00", Offset = "0x1656600", VA = "0x181657C00")]
    public void Init(HierarchyFilterTab parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166EE token=0x60166EE RVA=0x1657C00");
    }

    [Token(Token = "0x60166EF")]
    [Address(RVA = "0x1658000", Offset = "0x1656A00", VA = "0x181658000", Slot = "11")]
    public override void Select(bool sendCallback = true, bool uiOnly = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166EF token=0x60166EF RVA=0x1658000");
    }

    [Token(Token = "0x60166F0")]
    [Address(RVA = "0x1658170", Offset = "0x1656B70", VA = "0x181658170", Slot = "17")]
    public override void Hover(bool isHovered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F0 token=0x60166F0 RVA=0x1658170");
    }

    [Token(Token = "0x60166F1")]
    [Address(RVA = "0x16582F0", Offset = "0x1656CF0", VA = "0x1816582F0", Slot = "13")]
    protected override void UpdateVisual(bool selected, bool uiOnly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F1 token=0x60166F1 RVA=0x16582F0");
    }

    [Token(Token = "0x60166F2")]
    [Address(RVA = "0x1658360", Offset = "0x1656D60", VA = "0x181658360", Slot = "12")]
    [AsyncStateMachine(typeof(_003CDeselect_003Ed__16))]
    public override Task<bool> Deselect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F2 token=0x60166F2 RVA=0x1658360");
    }

    [Token(Token = "0x60166F3")]
    [Address(RVA = "0x16584E0", Offset = "0x1656EE0", VA = "0x1816584E0")]
    public HierarchyFilterTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F3 token=0x60166F3 RVA=0x16584E0");
    }
}
