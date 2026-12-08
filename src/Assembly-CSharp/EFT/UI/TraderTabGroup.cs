// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B5D")]
public class TraderTabGroup : TabGroup
{
    [Token(Token = "0x2003B5E")]
    public static class LoyaltyLevelTabsConverter
    {
        [Token(Token = "0x2003B5F")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass0_0
        {
            [Token(Token = "0x2003B60")]
            private sealed class _003C_003CSelectTabs_003Eg__FirstTabs_007C0_003Ed
                : IEnumerable<Tab>,
                    IEnumerable,
                    IEnumerator<Tab>,
                    IEnumerator,
                    IDisposable
            {
                [Token(Token = "0x4013279")]
                [FieldOffset(Offset = "0x10")]
                private int _003C_003E1__state;

                [Token(Token = "0x401327A")]
                [FieldOffset(Offset = "0x18")]
                private Tab _003C_003E2__current;

                [Token(Token = "0x401327B")]
                [FieldOffset(Offset = "0x20")]
                private int _003C_003El__initialThreadId;

                [Token(Token = "0x401327C")]
                [FieldOffset(Offset = "0x28")]
                public _003C_003Ec__DisplayClass0_0 _003C_003E4__this;

                [Token(Token = "0x401327D")]
                [FieldOffset(Offset = "0x30")]
                private int _003Ci_003E5__2;

                [Token(Token = "0x170039BF")]
                private Tab System_002ECollections_002EGeneric_002EIEnumerator_003CTab_003E_002ECurrent
                {
                    [Token(Token = "0x6016941")]
                    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
                    [DebuggerHidden]
                    get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016941 token=0x6016941 RVA=0x765DD0"); }
                }

                [Token(Token = "0x170039C0")]
                private object System_002ECollections_002EIEnumerator_002ECurrent
                {
                    [Token(Token = "0x6016943")]
                    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
                    [DebuggerHidden]
                    get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016943 token=0x6016943 RVA=0x765DD0"); }
                }

                [Token(Token = "0x601693E")]
                [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
                [DebuggerHidden]
                public _003C_003CSelectTabs_003Eg__FirstTabs_007C0_003Ed(int _003C_003E1__state)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601693E token=0x601693E RVA=0x76B320");
                }

                [Token(Token = "0x601693F")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
                [DebuggerHidden]
                private void System_002EIDisposable_002EDispose()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601693F token=0x601693F RVA=0x6C2000");
                }

                [Token(Token = "0x6016940")]
                [Address(RVA = "0x168E750", Offset = "0x168D150", VA = "0x18168E750", Slot = "8")]
                private bool MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016940 token=0x6016940 RVA=0x168E750");
                }

                [Token(Token = "0x6016942")]
                [Address(RVA = "0x168E840", Offset = "0x168D240", VA = "0x18168E840", Slot = "10")]
                [DebuggerHidden]
                private void System_002ECollections_002EIEnumerator_002EReset()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016942 token=0x6016942 RVA=0x168E840");
                }

                [Token(Token = "0x6016944")]
                [Address(RVA = "0x168E880", Offset = "0x168D280", VA = "0x18168E880", Slot = "4")]
                [DebuggerHidden]
                private IEnumerator<Tab> System_002ECollections_002EGeneric_002EIEnumerable_003CTab_003E_002EGetEnumerator()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016944 token=0x6016944 RVA=0x168E880");
                }

                [Token(Token = "0x6016945")]
                [Address(RVA = "0x168E880", Offset = "0x168D280", VA = "0x18168E880", Slot = "5")]
                [DebuggerHidden]
                private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016945 token=0x6016945 RVA=0x168E880");
                }
            }

            [Token(Token = "0x4013277")]
            [FieldOffset(Offset = "0x10")]
            public Tab[] levelTabs;

            [Token(Token = "0x4013278")]
            [FieldOffset(Offset = "0x18")]
            public int eliteLevelIndex;

            [Token(Token = "0x601693C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass0_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601693C token=0x601693C RVA=0x6C2000");
            }

            [Token(Token = "0x601693D")]
            [Address(RVA = "0x168E6A0", Offset = "0x168D0A0", VA = "0x18168E6A0")]
            [IteratorStateMachine(typeof(_003C_003CSelectTabs_003Eg__FirstTabs_007C0_003Ed))]
            internal IEnumerable<Tab> _003CSelectTabs_003Eg__FirstTabs_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601693D token=0x601693D RVA=0x168E6A0");
            }
        }

        [Token(Token = "0x601693B")]
        [Address(RVA = "0x168E3B0", Offset = "0x168CDB0", VA = "0x18168E3B0")]
        public static Tab[] SelectTabs(Tab[] levelTabs, Tab allItemsTab, Tab eliteLevelTab, int eliteLevelIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601693B token=0x601693B RVA=0x168E3B0");
        }
    }

    [Token(Token = "0x4013276")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int SelectedLevel__BackingField;

    [Token(Token = "0x170039BE")]
    public int SelectedLevel
    {
        [Token(Token = "0x6016935")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016935 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedLevel__BackingField;
        }
        [Token(Token = "0x6016936")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016936 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SelectedLevel__BackingField = value;
        }
    }

    [Token(Token = "0x6016937")]
    [Address(RVA = "0x168E080", Offset = "0x168CA80", VA = "0x18168E080")]
    public TraderTabGroup(Tab[] tabs, Tab initialTab, bool setAsLastSibling = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016937 token=0x6016937 RVA=0x168E080");
    }

    [Token(Token = "0x6016938")]
    [Address(RVA = "0x168E170", Offset = "0x168CB70", VA = "0x18168E170")]
    public void UpdateInteractableTabs(int activeLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016938 token=0x6016938 RVA=0x168E170");
    }

    [Token(Token = "0x6016939")]
    [Address(RVA = "0x168E210", Offset = "0x168CC10", VA = "0x18168E210")]
    public void Show(int level, bool sendCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016939 token=0x6016939 RVA=0x168E210");
    }

    [Token(Token = "0x601693A")]
    [Address(RVA = "0x168E2C0", Offset = "0x168CCC0", VA = "0x18168E2C0", Slot = "4")]
    protected override void SelectTabInternal(Tab tab, bool sendCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601693A token=0x601693A RVA=0x168E2C0");
    }
}
