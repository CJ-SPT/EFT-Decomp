// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E89")]
public class FoodDrink : Item
{
    [Token(Token = "0x2002E8A")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__5
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F789")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F78A")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F78B")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F78C")]
        [FieldOffset(Offset = "0x20")]
        public FoodDrink _003C_003E4__this;

        [Token(Token = "0x400F78D")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002CD5")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6011DC0")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DC0 token=0x6011DC0 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002CD6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011DC2")]
            [Address(RVA = "0x10C1610", Offset = "0x10C0010", VA = "0x1810C1610", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DC2 token=0x6011DC2 RVA=0x10C1610"); }
        }

        [Token(Token = "0x6011DBC")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DBC token=0x6011DBC RVA=0x1060EB0");
        }

        [Token(Token = "0x6011DBD")]
        [Address(RVA = "0x10C11D0", Offset = "0x10BFBD0", VA = "0x1810C11D0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DBD token=0x6011DBD RVA=0x10C11D0");
        }

        [Token(Token = "0x6011DBE")]
        [Address(RVA = "0x10C12A0", Offset = "0x10BFCA0", VA = "0x1810C12A0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DBE token=0x6011DBE RVA=0x10C12A0");
        }

        [Token(Token = "0x6011DBF")]
        [Address(RVA = "0x10C1570", Offset = "0x10BFF70", VA = "0x1810C1570")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DBF token=0x6011DBF RVA=0x10C1570");
        }

        [Token(Token = "0x6011DC1")]
        [Address(RVA = "0x10C15D0", Offset = "0x10BFFD0", VA = "0x1810C15D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DC1 token=0x6011DC1 RVA=0x10C15D0");
        }

        [Token(Token = "0x6011DC3")]
        [Address(RVA = "0x10C1660", Offset = "0x10C0060", VA = "0x1810C1660", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DC3 token=0x6011DC3 RVA=0x10C1660");
        }

        [Token(Token = "0x6011DC4")]
        [Address(RVA = "0x10C1660", Offset = "0x10C0060", VA = "0x1810C1660", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DC4 token=0x6011DC4 RVA=0x10C1660");
        }
    }

    [Token(Token = "0x400F787")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("FoodDrink")]
    [Component]
    public readonly FoodDrinkComponent FoodDrinkComponent;

    [Token(Token = "0x400F788")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("HealthController")]
    [Component]
    public readonly HealthEffectsComponent HealthEffectsComponent;

    [Token(Token = "0x17002CD4")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6011DBA")]
        [Address(RVA = "0x10C1120", Offset = "0x10BFB20", VA = "0x1810C1120", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__5))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DBA token=0x6011DBA RVA=0x10C1120"); }
    }

    [Token(Token = "0x6011DB8")]
    [Address(RVA = "0x10C0DB0", Offset = "0x10BF7B0", VA = "0x1810C0DB0")]
    public FoodDrink(string id, FoodDrinkTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB8 token=0x6011DB8 RVA=0x10C0DB0");
    }

    [Token(Token = "0x6011DB9")]
    [Address(RVA = "0x10C1060", Offset = "0x10BFA60", VA = "0x1810C1060", Slot = "26")]
    public override bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB9 token=0x6011DB9 RVA=0x10C1060");
    }

    [Token(Token = "0x6011DBB")]
    [Address(RVA = "0x10C02F0", Offset = "0x10BECF0", VA = "0x1810C02F0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DBB token=0x6011DBB RVA=0x10C02F0");
    }
}
