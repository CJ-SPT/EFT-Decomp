// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033F0")]
public class DynamicTraderDialog : BaseTraderDialog
{
    [Serializable]
    [Token(Token = "0x20033F1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010A4C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010A4D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DialogAction, bool> _003C_003E9__8_0;

        [Token(Token = "0x4010A4E")]
        [FieldOffset(Offset = "0x10")]
        public static Func<DialogAction, bool> _003C_003E9__11_0;

        [Token(Token = "0x4010A4F")]
        [FieldOffset(Offset = "0x18")]
        public static Func<DialogAction, bool> _003C_003E9__12_1;

        [Token(Token = "0x4010A50")]
        [FieldOffset(Offset = "0x20")]
        public static Func<Item, int> _003C_003E9__14_1;

        [Token(Token = "0x6013B51")]
        [Address(RVA = "0x128FFB0", Offset = "0x128E9B0", VA = "0x18128FFB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B51 token=0x6013B51 RVA=0x128FFB0");
        }

        [Token(Token = "0x6013B52")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B52 token=0x6013B52 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B53")]
        [Address(RVA = "0x1290050", Offset = "0x128EA50", VA = "0x181290050")]
        internal bool _003CGeneratePlayerSelectSubServiceLine_003Eb__8_0(DialogAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B53 token=0x6013B53 RVA=0x1290050");
        }

        [Token(Token = "0x6013B54")]
        [Address(RVA = "0x1290090", Offset = "0x128EA90", VA = "0x181290090")]
        internal bool _003CGenerateSelectQuestPlayerLine_003Eb__11_0(DialogAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B54 token=0x6013B54 RVA=0x1290090");
        }

        [Token(Token = "0x6013B55")]
        [Address(RVA = "0x1290090", Offset = "0x128EA90", VA = "0x181290090")]
        internal bool _003CGenerateSelectQuestNpcLine_003Eb__12_1(DialogAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B55 token=0x6013B55 RVA=0x1290090");
        }

        [Token(Token = "0x6013B56")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CGenerateHandoverItemLine_003Eb__14_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B56 token=0x6013B56 RVA=0x768970");
        }
    }

    [Token(Token = "0x20033F2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4010A51")]
        [FieldOffset(Offset = "0x10")]
        public string selectedQuestId;

        [Token(Token = "0x6013B57")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B57 token=0x6013B57 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B58")]
        [Address(RVA = "0x12900D0", Offset = "0x128EAD0", VA = "0x1812900D0")]
        internal bool _003CGenerateSelectQuestNpcLine_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B58 token=0x6013B58 RVA=0x12900D0");
        }
    }

    [Token(Token = "0x20033F3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4010A52")]
        [FieldOffset(Offset = "0x10")]
        public DialogHandoverItemAction handoverItemAction;

        [Token(Token = "0x6013B59")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B59 token=0x6013B59 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B5A")]
        [Address(RVA = "0x1290170", Offset = "0x128EB70", VA = "0x181290170")]
        internal bool _003CGenerateHandoverItemLine_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B5A token=0x6013B5A RVA=0x1290170");
        }

        [Token(Token = "0x6013B5B")]
        [Address(RVA = "0x1290210", Offset = "0x128EC10", VA = "0x181290210")]
        internal bool _003CGenerateHandoverItemLine_003Eb__2(KeyValuePair<Condition, ConditionProgressChecker> checker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B5B token=0x6013B5B RVA=0x1290210");
        }
    }

    [Token(Token = "0x20033F4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4010A53")]
        [FieldOffset(Offset = "0x10")]
        public DialogFinishQuestAction finishQuestAction;

        [Token(Token = "0x6013B5C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B5C token=0x6013B5C RVA=0x6C2000");
        }

        [Token(Token = "0x6013B5D")]
        [Address(RVA = "0x1290350", Offset = "0x128ED50", VA = "0x181290350")]
        internal bool _003CGenerateFinishQuestLines_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B5D token=0x6013B5D RVA=0x1290350");
        }
    }

    [Token(Token = "0x20033F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4010A54")]
        [FieldOffset(Offset = "0x10")]
        public DialogAcceptQuestAction dialogAcceptQuestAction;

        [Token(Token = "0x6013B5E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B5E token=0x6013B5E RVA=0x6C2000");
        }

        [Token(Token = "0x6013B5F")]
        [Address(RVA = "0x12903F0", Offset = "0x128EDF0", VA = "0x1812903F0")]
        internal bool _003CGenerateAcceptQuestLine_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B5F token=0x6013B5F RVA=0x12903F0");
        }
    }

    [Token(Token = "0x20033F6")]
    [CompilerGenerated]
    private sealed class _003CGenerateAcceptQuestLine_003Ed__9
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A55")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A56")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A57")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A58")]
        [FieldOffset(Offset = "0x28")]
        private DialogAcceptQuestAction dialogAcceptQuestAction;

        [Token(Token = "0x4010A59")]
        [FieldOffset(Offset = "0x30")]
        public DialogAcceptQuestAction _003C_003E3__dialogAcceptQuestAction;

        [Token(Token = "0x4010A5A")]
        [FieldOffset(Offset = "0x38")]
        private DialogLineTemplate lineTemplate;

        [Token(Token = "0x4010A5B")]
        [FieldOffset(Offset = "0x40")]
        public DialogLineTemplate _003C_003E3__lineTemplate;

        [Token(Token = "0x4010A5C")]
        [FieldOffset(Offset = "0x48")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x17003367")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B63")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B63 token=0x6013B63 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003368")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B65")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B65 token=0x6013B65 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B60")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGenerateAcceptQuestLine_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B60 token=0x6013B60 RVA=0x76B320");
        }

        [Token(Token = "0x6013B61")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B61 token=0x6013B61 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B62")]
        [Address(RVA = "0x1290490", Offset = "0x128EE90", VA = "0x181290490", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B62 token=0x6013B62 RVA=0x1290490");
        }

        [Token(Token = "0x6013B64")]
        [Address(RVA = "0x1290860", Offset = "0x128F260", VA = "0x181290860", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B64 token=0x6013B64 RVA=0x1290860");
        }

        [Token(Token = "0x6013B66")]
        [Address(RVA = "0x12908A0", Offset = "0x128F2A0", VA = "0x1812908A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B66 token=0x6013B66 RVA=0x12908A0");
        }

        [Token(Token = "0x6013B67")]
        [Address(RVA = "0x12908A0", Offset = "0x128F2A0", VA = "0x1812908A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B67 token=0x6013B67 RVA=0x12908A0");
        }
    }

    [Token(Token = "0x20033F7")]
    [CompilerGenerated]
    private sealed class _003CGenerateDynamicLine_003Ed__13
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A5D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A5E")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A5F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A60")]
        [FieldOffset(Offset = "0x28")]
        private DialogLineTemplate lineTemplate;

        [Token(Token = "0x4010A61")]
        [FieldOffset(Offset = "0x30")]
        public DialogLineTemplate _003C_003E3__lineTemplate;

        [Token(Token = "0x4010A62")]
        [FieldOffset(Offset = "0x38")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x17003369")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B6B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B6B token=0x6013B6B RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700336A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B6D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B6D token=0x6013B6D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B68")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGenerateDynamicLine_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B68 token=0x6013B68 RVA=0x76B320");
        }

        [Token(Token = "0x6013B69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B69 token=0x6013B69 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B6A")]
        [Address(RVA = "0x1290A40", Offset = "0x128F440", VA = "0x181290A40", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B6A token=0x6013B6A RVA=0x1290A40");
        }

        [Token(Token = "0x6013B6C")]
        [Address(RVA = "0x1290B60", Offset = "0x128F560", VA = "0x181290B60", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B6C token=0x6013B6C RVA=0x1290B60");
        }

        [Token(Token = "0x6013B6E")]
        [Address(RVA = "0x1290BA0", Offset = "0x128F5A0", VA = "0x181290BA0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B6E token=0x6013B6E RVA=0x1290BA0");
        }

        [Token(Token = "0x6013B6F")]
        [Address(RVA = "0x1290BA0", Offset = "0x128F5A0", VA = "0x181290BA0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B6F token=0x6013B6F RVA=0x1290BA0");
        }
    }

    [Token(Token = "0x20033F8")]
    [CompilerGenerated]
    private sealed class _003CGenerateEmbeddedQuestDialogLines_003Ed__5
        : IEnumerable<BaseTraderDialogLine>,
            IEnumerable,
            IEnumerator<BaseTraderDialogLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A63")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A64")]
        [FieldOffset(Offset = "0x18")]
        private BaseTraderDialogLine _003C_003E2__current;

        [Token(Token = "0x4010A65")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A66")]
        [FieldOffset(Offset = "0x28")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x4010A67")]
        [FieldOffset(Offset = "0x30")]
        private string questId;

        [Token(Token = "0x4010A68")]
        [FieldOffset(Offset = "0x38")]
        public string _003C_003E3__questId;

        [Token(Token = "0x4010A69")]
        [FieldOffset(Offset = "0x40")]
        private IEnumerator<Quest> _003C_003E7__wrap1;

        [Token(Token = "0x4010A6A")]
        [FieldOffset(Offset = "0x48")]
        private MongoID? _003CdialogId_003E5__3;

        [Token(Token = "0x4010A6B")]
        [FieldOffset(Offset = "0x68")]
        private IEnumerator<BaseTraderDialogLine> _003C_003E7__wrap3;

        [Token(Token = "0x1700336B")]
        private BaseTraderDialogLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002EBaseTraderDialogLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B75")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B75 token=0x6013B75 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700336C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B77")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B77 token=0x6013B77 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B70")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGenerateEmbeddedQuestDialogLines_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B70 token=0x6013B70 RVA=0x76B320");
        }

        [Token(Token = "0x6013B71")]
        [Address(RVA = "0x1290CF0", Offset = "0x128F6F0", VA = "0x181290CF0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B71 token=0x6013B71 RVA=0x1290CF0");
        }

        [Token(Token = "0x6013B72")]
        [Address(RVA = "0x1290E80", Offset = "0x128F880", VA = "0x181290E80", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B72 token=0x6013B72 RVA=0x1290E80");
        }

        [Token(Token = "0x6013B73")]
        [Address(RVA = "0x1291C60", Offset = "0x1290660", VA = "0x181291C60")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B73 token=0x6013B73 RVA=0x1291C60");
        }

        [Token(Token = "0x6013B74")]
        [Address(RVA = "0x1291CC0", Offset = "0x12906C0", VA = "0x181291CC0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B74 token=0x6013B74 RVA=0x1291CC0");
        }

        [Token(Token = "0x6013B76")]
        [Address(RVA = "0x1291D20", Offset = "0x1290720", VA = "0x181291D20", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B76 token=0x6013B76 RVA=0x1291D20");
        }

        [Token(Token = "0x6013B78")]
        [Address(RVA = "0x1291D60", Offset = "0x1290760", VA = "0x181291D60", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<BaseTraderDialogLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002EBaseTraderDialogLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B78 token=0x6013B78 RVA=0x1291D60");
        }

        [Token(Token = "0x6013B79")]
        [Address(RVA = "0x1291D60", Offset = "0x1290760", VA = "0x181291D60", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B79 token=0x6013B79 RVA=0x1291D60");
        }
    }

    [Token(Token = "0x20033F9")]
    [CompilerGenerated]
    private sealed class _003CGenerateFinishQuestLines_003Ed__15
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A6C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A6D")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A6E")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A6F")]
        [FieldOffset(Offset = "0x28")]
        private DialogFinishQuestAction finishQuestAction;

        [Token(Token = "0x4010A70")]
        [FieldOffset(Offset = "0x30")]
        public DialogFinishQuestAction _003C_003E3__finishQuestAction;

        [Token(Token = "0x4010A71")]
        [FieldOffset(Offset = "0x38")]
        private DialogLineTemplate template;

        [Token(Token = "0x4010A72")]
        [FieldOffset(Offset = "0x40")]
        public DialogLineTemplate _003C_003E3__template;

        [Token(Token = "0x4010A73")]
        [FieldOffset(Offset = "0x48")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x1700336D")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B7D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B7D token=0x6013B7D RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700336E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B7F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B7F token=0x6013B7F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B7A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGenerateFinishQuestLines_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B7A token=0x6013B7A RVA=0x76B320");
        }

        [Token(Token = "0x6013B7B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B7B token=0x6013B7B RVA=0x6C2000");
        }

        [Token(Token = "0x6013B7C")]
        [Address(RVA = "0x1291EB0", Offset = "0x12908B0", VA = "0x181291EB0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B7C token=0x6013B7C RVA=0x1291EB0");
        }

        [Token(Token = "0x6013B7E")]
        [Address(RVA = "0x12922B0", Offset = "0x1290CB0", VA = "0x1812922B0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B7E token=0x6013B7E RVA=0x12922B0");
        }

        [Token(Token = "0x6013B80")]
        [Address(RVA = "0x12922F0", Offset = "0x1290CF0", VA = "0x1812922F0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B80 token=0x6013B80 RVA=0x12922F0");
        }

        [Token(Token = "0x6013B81")]
        [Address(RVA = "0x12922F0", Offset = "0x1290CF0", VA = "0x1812922F0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B81 token=0x6013B81 RVA=0x12922F0");
        }
    }

    [Token(Token = "0x20033FA")]
    [CompilerGenerated]
    private sealed class _003CGeneratePlayerSelectSubServiceLine_003Ed__8
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A74")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A75")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A76")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A77")]
        [FieldOffset(Offset = "0x28")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x4010A78")]
        [FieldOffset(Offset = "0x30")]
        private DialogLineTemplate lineTemplate;

        [Token(Token = "0x4010A79")]
        [FieldOffset(Offset = "0x38")]
        public DialogLineTemplate _003C_003E3__lineTemplate;

        [Token(Token = "0x4010A7A")]
        [FieldOffset(Offset = "0x40")]
        private ETraderServiceType _003CselectedSubServiceType_003E5__2;

        [Token(Token = "0x4010A7B")]
        [FieldOffset(Offset = "0x48")]
        private GlobalConfiguration.ServiceData _003CserviceData_003E5__3;

        [Token(Token = "0x4010A7C")]
        [FieldOffset(Offset = "0x50")]
        private int _003Ci_003E5__4;

        [Token(Token = "0x1700336F")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B85")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B85 token=0x6013B85 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003370")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B87")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B87 token=0x6013B87 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B82")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGeneratePlayerSelectSubServiceLine_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B82 token=0x6013B82 RVA=0x76B320");
        }

        [Token(Token = "0x6013B83")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B83 token=0x6013B83 RVA=0x6C2000");
        }

        [Token(Token = "0x6013B84")]
        [Address(RVA = "0x1292490", Offset = "0x1290E90", VA = "0x181292490", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B84 token=0x6013B84 RVA=0x1292490");
        }

        [Token(Token = "0x6013B86")]
        [Address(RVA = "0x1292B50", Offset = "0x1291550", VA = "0x181292B50", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B86 token=0x6013B86 RVA=0x1292B50");
        }

        [Token(Token = "0x6013B88")]
        [Address(RVA = "0x1292B90", Offset = "0x1291590", VA = "0x181292B90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B88 token=0x6013B88 RVA=0x1292B90");
        }

        [Token(Token = "0x6013B89")]
        [Address(RVA = "0x1292B90", Offset = "0x1291590", VA = "0x181292B90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B89 token=0x6013B89 RVA=0x1292B90");
        }
    }

    [Token(Token = "0x20033FB")]
    [CompilerGenerated]
    private sealed class _003CGeneratePurchaseServiceLines_003Ed__6
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A7D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A7E")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A7F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A80")]
        [FieldOffset(Offset = "0x28")]
        private DialogLineTemplate lineTemplate;

        [Token(Token = "0x4010A81")]
        [FieldOffset(Offset = "0x30")]
        public DialogLineTemplate _003C_003E3__lineTemplate;

        [Token(Token = "0x4010A82")]
        [FieldOffset(Offset = "0x38")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x17003371")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B8D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B8D token=0x6013B8D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003372")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B8F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B8F token=0x6013B8F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B8A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGeneratePurchaseServiceLines_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B8A token=0x6013B8A RVA=0x76B320");
        }

        [Token(Token = "0x6013B8B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B8B token=0x6013B8B RVA=0x6C2000");
        }

        [Token(Token = "0x6013B8C")]
        [Address(RVA = "0x1292CE0", Offset = "0x12916E0", VA = "0x181292CE0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B8C token=0x6013B8C RVA=0x1292CE0");
        }

        [Token(Token = "0x6013B8E")]
        [Address(RVA = "0x1292E10", Offset = "0x1291810", VA = "0x181292E10", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B8E token=0x6013B8E RVA=0x1292E10");
        }

        [Token(Token = "0x6013B90")]
        [Address(RVA = "0x1292E50", Offset = "0x1291850", VA = "0x181292E50", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B90 token=0x6013B90 RVA=0x1292E50");
        }

        [Token(Token = "0x6013B91")]
        [Address(RVA = "0x1292E50", Offset = "0x1291850", VA = "0x181292E50", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B91 token=0x6013B91 RVA=0x1292E50");
        }
    }

    [Token(Token = "0x20033FC")]
    [CompilerGenerated]
    private sealed class _003CGenerateSelectQuestLines_003Ed__10
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A83")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A84")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A85")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A86")]
        [FieldOffset(Offset = "0x28")]
        private DialogLineTemplate lineTemplate;

        [Token(Token = "0x4010A87")]
        [FieldOffset(Offset = "0x30")]
        public DialogLineTemplate _003C_003E3__lineTemplate;

        [Token(Token = "0x4010A88")]
        [FieldOffset(Offset = "0x38")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x4010A89")]
        [FieldOffset(Offset = "0x40")]
        private IEnumerator<Quest> _003C_003E7__wrap1;

        [Token(Token = "0x17003373")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B96")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B96 token=0x6013B96 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003374")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013B98")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B98 token=0x6013B98 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B92")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGenerateSelectQuestLines_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B92 token=0x6013B92 RVA=0x76B320");
        }

        [Token(Token = "0x6013B93")]
        [Address(RVA = "0x1292FA0", Offset = "0x12919A0", VA = "0x181292FA0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B93 token=0x6013B93 RVA=0x1292FA0");
        }

        [Token(Token = "0x6013B94")]
        [Address(RVA = "0x1293070", Offset = "0x1291A70", VA = "0x181293070", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B94 token=0x6013B94 RVA=0x1293070");
        }

        [Token(Token = "0x6013B95")]
        [Address(RVA = "0x1293450", Offset = "0x1291E50", VA = "0x181293450")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B95 token=0x6013B95 RVA=0x1293450");
        }

        [Token(Token = "0x6013B97")]
        [Address(RVA = "0x12934B0", Offset = "0x1291EB0", VA = "0x1812934B0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B97 token=0x6013B97 RVA=0x12934B0");
        }

        [Token(Token = "0x6013B99")]
        [Address(RVA = "0x12934F0", Offset = "0x1291EF0", VA = "0x1812934F0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B99 token=0x6013B99 RVA=0x12934F0");
        }

        [Token(Token = "0x6013B9A")]
        [Address(RVA = "0x12934F0", Offset = "0x1291EF0", VA = "0x1812934F0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B9A token=0x6013B9A RVA=0x12934F0");
        }
    }

    [Token(Token = "0x20033FD")]
    [CompilerGenerated]
    private sealed class _003CGenerateSelectSubServiceLines_003Ed__7
        : IEnumerable<TraderDialogTextLine>,
            IEnumerable,
            IEnumerator<TraderDialogTextLine>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010A8A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010A8B")]
        [FieldOffset(Offset = "0x18")]
        private TraderDialogTextLine _003C_003E2__current;

        [Token(Token = "0x4010A8C")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010A8D")]
        [FieldOffset(Offset = "0x28")]
        private DialogLineTemplate lineTemplate;

        [Token(Token = "0x4010A8E")]
        [FieldOffset(Offset = "0x30")]
        public DialogLineTemplate _003C_003E3__lineTemplate;

        [Token(Token = "0x4010A8F")]
        [FieldOffset(Offset = "0x38")]
        public DynamicTraderDialog _003C_003E4__this;

        [Token(Token = "0x4010A90")]
        [FieldOffset(Offset = "0x40")]
        private DialogSelectSubServiceAction selectSubServiceAction;

        [Token(Token = "0x4010A91")]
        [FieldOffset(Offset = "0x48")]
        public DialogSelectSubServiceAction _003C_003E3__selectSubServiceAction;

        [Token(Token = "0x4010A92")]
        [FieldOffset(Offset = "0x50")]
        private IEnumerator<TraderDialogTextLine> _003C_003E7__wrap1;

        [Token(Token = "0x17003375")]
        private TraderDialogTextLine System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002ECurrent
        {
            [Token(Token = "0x6013B9F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B9F token=0x6013B9F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003376")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013BA1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA1 token=0x6013BA1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013B9B")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGenerateSelectSubServiceLines_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B9B token=0x6013B9B RVA=0x76B320");
        }

        [Token(Token = "0x6013B9C")]
        [Address(RVA = "0x1293640", Offset = "0x1292040", VA = "0x181293640", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B9C token=0x6013B9C RVA=0x1293640");
        }

        [Token(Token = "0x6013B9D")]
        [Address(RVA = "0x1293710", Offset = "0x1292110", VA = "0x181293710", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B9D token=0x6013B9D RVA=0x1293710");
        }

        [Token(Token = "0x6013B9E")]
        [Address(RVA = "0x1293C70", Offset = "0x1292670", VA = "0x181293C70")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B9E token=0x6013B9E RVA=0x1293C70");
        }

        [Token(Token = "0x6013BA0")]
        [Address(RVA = "0x1293CD0", Offset = "0x12926D0", VA = "0x181293CD0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA0 token=0x6013BA0 RVA=0x1293CD0");
        }

        [Token(Token = "0x6013BA2")]
        [Address(RVA = "0x1293D10", Offset = "0x1292710", VA = "0x181293D10", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderDialogTextLine> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EDialogs_002ETraderDialogTextLine_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA2 token=0x6013BA2 RVA=0x1293D10");
        }

        [Token(Token = "0x6013BA3")]
        [Address(RVA = "0x1293D10", Offset = "0x1292710", VA = "0x181293D10", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA3 token=0x6013BA3 RVA=0x1293D10");
        }
    }

    [Token(Token = "0x17003366")]
    protected virtual bool CanBeEmpty
    {
        [Token(Token = "0x6013B43")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x06013B43 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013B42")]
    [Address(RVA = "0x128D070", Offset = "0x128BA70", VA = "0x18128D070")]
    public DynamicTraderDialog(TraderDialogTemplate template, IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B42 token=0x6013B42 RVA=0x128D070");
    }

    [Token(Token = "0x6013B44")]
    [Address(RVA = "0x128DA50", Offset = "0x128C450", VA = "0x18128DA50")]
    private void CheckEmptyLines(List<BaseTraderDialogLine> lines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B44 token=0x6013B44 RVA=0x128DA50");
    }

    [Token(Token = "0x6013B45")]
    [Address(RVA = "0x128DAE0", Offset = "0x128C4E0", VA = "0x18128DAE0")]
    private TraderDialogTextLine GenerateFallbackLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B45 token=0x6013B45 RVA=0x128DAE0");
    }

    [Token(Token = "0x6013B46")]
    [Address(RVA = "0x128E020", Offset = "0x128CA20", VA = "0x18128E020")]
    [IteratorStateMachine(typeof(_003CGenerateEmbeddedQuestDialogLines_003Ed__5))]
    private IEnumerable<BaseTraderDialogLine> GenerateEmbeddedQuestDialogLines(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B46 token=0x6013B46 RVA=0x128E020");
    }

    [Token(Token = "0x6013B47")]
    [Address(RVA = "0x128E130", Offset = "0x128CB30", VA = "0x18128E130")]
    [IteratorStateMachine(typeof(_003CGeneratePurchaseServiceLines_003Ed__6))]
    private IEnumerable<TraderDialogTextLine> GeneratePurchaseServiceLines(DialogLineTemplate lineTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B47 token=0x6013B47 RVA=0x128E130");
    }

    [Token(Token = "0x6013B48")]
    [Address(RVA = "0x128E240", Offset = "0x128CC40", VA = "0x18128E240")]
    [IteratorStateMachine(typeof(_003CGenerateSelectSubServiceLines_003Ed__7))]
    private IEnumerable<TraderDialogTextLine> GenerateSelectSubServiceLines(
        DialogLineTemplate lineTemplate,
        DialogSelectSubServiceAction selectSubServiceAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B48 token=0x6013B48 RVA=0x128E240");
    }

    [Token(Token = "0x6013B49")]
    [Address(RVA = "0x128E3C0", Offset = "0x128CDC0", VA = "0x18128E3C0")]
    [IteratorStateMachine(typeof(_003CGeneratePlayerSelectSubServiceLine_003Ed__8))]
    private IEnumerable<TraderDialogTextLine> GeneratePlayerSelectSubServiceLine(DialogLineTemplate lineTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B49 token=0x6013B49 RVA=0x128E3C0");
    }

    [Token(Token = "0x6013B4A")]
    [Address(RVA = "0x128E4D0", Offset = "0x128CED0", VA = "0x18128E4D0")]
    [IteratorStateMachine(typeof(_003CGenerateAcceptQuestLine_003Ed__9))]
    private IEnumerable<TraderDialogTextLine> GenerateAcceptQuestLine(
        DialogLineTemplate lineTemplate,
        DialogAcceptQuestAction dialogAcceptQuestAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B4A token=0x6013B4A RVA=0x128E4D0");
    }

    [Token(Token = "0x6013B4B")]
    [Address(RVA = "0x128E650", Offset = "0x128D050", VA = "0x18128E650")]
    [IteratorStateMachine(typeof(_003CGenerateSelectQuestLines_003Ed__10))]
    private IEnumerable<TraderDialogTextLine> GenerateSelectQuestLines(DialogLineTemplate lineTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B4B token=0x6013B4B RVA=0x128E650");
    }

    [Token(Token = "0x6013B4C")]
    [Address(RVA = "0x128E760", Offset = "0x128D160", VA = "0x18128E760")]
    private TraderDialogTextLine GenerateSelectQuestPlayerLine(Quest quest, DialogLineTemplate lineTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B4C token=0x6013B4C RVA=0x128E760");
    }

    [Token(Token = "0x6013B4D")]
    [Address(RVA = "0x128ECB0", Offset = "0x128D6B0", VA = "0x18128ECB0")]
    private TraderDialogTextLine GenerateSelectQuestNpcLine(DialogLineTemplate lineTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B4D token=0x6013B4D RVA=0x128ECB0");
    }

    [Token(Token = "0x6013B4E")]
    [Address(RVA = "0x128F440", Offset = "0x128DE40", VA = "0x18128F440")]
    [IteratorStateMachine(typeof(_003CGenerateDynamicLine_003Ed__13))]
    private IEnumerable<TraderDialogTextLine> GenerateDynamicLine(DialogLineTemplate lineTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B4E token=0x6013B4E RVA=0x128F440");
    }

    [Token(Token = "0x6013B4F")]
    [Address(RVA = "0x128F550", Offset = "0x128DF50", VA = "0x18128F550")]
    private TraderDialogTextLine GenerateHandoverItemLine(DialogLineTemplate lineTemplate, DialogHandoverItemAction handoverItemAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B4F token=0x6013B4F RVA=0x128F550");
    }

    [Token(Token = "0x6013B50")]
    [Address(RVA = "0x128FE30", Offset = "0x128E830", VA = "0x18128FE30")]
    [IteratorStateMachine(typeof(_003CGenerateFinishQuestLines_003Ed__15))]
    private IEnumerable<TraderDialogTextLine> GenerateFinishQuestLines(
        DialogLineTemplate template,
        DialogFinishQuestAction finishQuestAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B50 token=0x6013B50 RVA=0x128FE30");
    }
}
