// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Builds;
using EFT.HandBook;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Builds;

[Token(Token = "0x20040C3")]
[UsedImplicitly]
public sealed class MagPresetsWindow : Window<DialogWindowContext>, SelectableItemContext.ISelectionContext
{
    [Serializable]
    [Token(Token = "0x20040C4")]
    public struct CompositionGroup
    {
        [Token(Token = "0x4015133")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [SerializeField]
        [UsedImplicitly]
        public GameObject View;

        [Token(Token = "0x4015134")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [SerializeField]
        [UsedImplicitly]
        public RectTransform Container;

        [Token(Token = "0x4015135")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [SerializeField]
        [UsedImplicitly]
        public GameObject Blocker;
    }

    [Serializable]
    [Token(Token = "0x20040C5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015136")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015137")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__46_0;

        [Token(Token = "0x4015138")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__46_1;

        [Token(Token = "0x4015139")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<MagPreset.MagPresetItem, bool> _003C_003E9__47_0;

        [Token(Token = "0x401513A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<MongoID, int>, string> _003C_003E9__58_0;

        [Token(Token = "0x401513B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__58_1;

        [Token(Token = "0x401513C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Action _003C_003E9__59_0;

        [Token(Token = "0x401513D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Action _003C_003E9__59_1;

        [Token(Token = "0x401513E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Action _003C_003E9__61_1;

        [Token(Token = "0x6018B86")]
        [Address(RVA = "0x1991C20", Offset = "0x1990620", VA = "0x181991C20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B86 token=0x6018B86 RVA=0x1991C20");
        }

        [Token(Token = "0x6018B87")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B87 token=0x6018B87 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B88")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShowDiscardChangesWarning_003Eb__46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B88 token=0x6018B88 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B89")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShowDiscardChangesWarning_003Eb__46_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B89 token=0x6018B89 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B8A")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CCaliberSelectHandler_003Eb__47_0(MagPreset.MagPresetItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B8A token=0x6018B8A RVA=0x76A2A0");
        }

        [Token(Token = "0x6018B8B")]
        [Address(RVA = "0x1991CC0", Offset = "0x19906C0", VA = "0x181991CC0")]
        internal string _003CBuyPresetParts_003Eb__58_0(KeyValuePair<MongoID, int> itemData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B8B token=0x6018B8B RVA=0x1991CC0");
        }

        [Token(Token = "0x6018B8C")]
        [Address(RVA = "0x1991D40", Offset = "0x1990740", VA = "0x181991D40")]
        internal int _003CBuyPresetParts_003Eb__58_1(KeyValuePair<MongoID, int> itemData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B8C token=0x6018B8C RVA=0x1991D40");
        }

        [Token(Token = "0x6018B8D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRemovePresetHandler_003Eb__59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B8D token=0x6018B8D RVA=0x6C2000");
        }

        [Token(Token = "0x6018B8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRemovePresetHandler_003Eb__59_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B8E token=0x6018B8E RVA=0x6C2000");
        }

        [Token(Token = "0x6018B8F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CTrySavePreset_003Eb__61_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B8F token=0x6018B8F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20040C6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x401513F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015140")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InventoryController controller;

        [Token(Token = "0x6018B90")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B90 token=0x6018B90 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B91")]
        [Address(RVA = "0x1991D80", Offset = "0x1990780", VA = "0x181991D80")]
        internal void _003CShow_003Eb__0(MagPreset preset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B91 token=0x6018B91 RVA=0x1991D80");
        }

        [Token(Token = "0x6018B92")]
        [Address(RVA = "0x1991E50", Offset = "0x1990850", VA = "0x181991E50")]
        internal void _003CShow_003Eb__1(MagPreset preset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B92 token=0x6018B92 RVA=0x1991E50");
        }

        [Token(Token = "0x6018B93")]
        [Address(RVA = "0x1991F20", Offset = "0x1990920", VA = "0x181991F20")]
        internal void _003CShow_003Eb__2(MagPreset preset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B93 token=0x6018B93 RVA=0x1991F20");
        }

        [Token(Token = "0x6018B94")]
        [Address(RVA = "0x1991FF0", Offset = "0x19909F0", VA = "0x181991FF0")]
        internal void _003CShow_003Eb__3(string caliber)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B94 token=0x6018B94 RVA=0x1991FF0");
        }

        [Token(Token = "0x6018B95")]
        [Address(RVA = "0x19920C0", Offset = "0x1990AC0", VA = "0x1819920C0")]
        internal void _003CShow_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B95 token=0x6018B95 RVA=0x19920C0");
        }

        [Token(Token = "0x6018B96")]
        [Address(RVA = "0x1992320", Offset = "0x1990D20", VA = "0x181992320")]
        internal void _003CShow_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B96 token=0x6018B96 RVA=0x1992320");
        }

        [Token(Token = "0x6018B97")]
        [Address(RVA = "0x1992350", Offset = "0x1990D50", VA = "0x181992350")]
        internal void _003CShow_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B97 token=0x6018B97 RVA=0x1992350");
        }

        [Token(Token = "0x6018B98")]
        [Address(RVA = "0x1992380", Offset = "0x1990D80", VA = "0x181992380")]
        internal void _003CShow_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B98 token=0x6018B98 RVA=0x1992380");
        }
    }

    [Token(Token = "0x20040C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x4015141")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MagPreset preset;

        [Token(Token = "0x4015142")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MagPreset conflictingPreset;

        [Token(Token = "0x6018B99")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B99 token=0x6018B99 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B9A")]
        [Address(RVA = "0x19925C0", Offset = "0x1990FC0", VA = "0x1819925C0")]
        internal bool _003CUpdateButtonsState_003Eb__0(MagPreset foundPreset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B9A token=0x6018B9A RVA=0x19925C0");
        }
    }

    [Token(Token = "0x20040C8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x4015143")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x6018B9B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B9B token=0x6018B9B RVA=0x6C2000");
        }

        [Token(Token = "0x6018B9C")]
        [Address(RVA = "0x1992640", Offset = "0x1991040", VA = "0x181992640")]
        internal void _003CLoadMagClickHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B9C token=0x6018B9C RVA=0x1992640");
        }

        [Token(Token = "0x6018B9D")]
        [Address(RVA = "0x19926B0", Offset = "0x19910B0", VA = "0x1819926B0")]
        internal void _003CLoadMagClickHandler_003Eb__1(bool contained)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B9D token=0x6018B9D RVA=0x19926B0");
        }
    }

    [Token(Token = "0x20040C9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0
    {
        [Token(Token = "0x4015144")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MagPreset preset;

        [Token(Token = "0x6018B9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B9E token=0x6018B9E RVA=0x6C2000");
        }

        [Token(Token = "0x6018B9F")]
        [Address(RVA = "0x1992720", Offset = "0x1991120", VA = "0x181992720")]
        internal bool _003CTrySavePreset_003Eb__0(MagPreset oldPreset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B9F token=0x6018B9F RVA=0x1992720");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040CA")]
    [CompilerGenerated]
    private struct _003CCaliberSelectHandler_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x4015145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4015147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string caliber;

        [Token(Token = "0x4015149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018BA0")]
        [Address(RVA = "0x1992860", Offset = "0x1991260", VA = "0x181992860", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA0 token=0x6018BA0 RVA=0x1992860");
        }

        [Token(Token = "0x6018BA1")]
        [Address(RVA = "0x1992D40", Offset = "0x1991740", VA = "0x181992D40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA1 token=0x6018BA1 RVA=0x1992D40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040CB")]
    [CompilerGenerated]
    private struct _003CItemSelectionHandler_003Ed__50 : IAsyncStateMachine
    {
        [Token(Token = "0x401514A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401514B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401514C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x401514D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x401514E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018BA2")]
        [Address(RVA = "0x1992DB0", Offset = "0x19917B0", VA = "0x181992DB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA2 token=0x6018BA2 RVA=0x1992DB0");
        }

        [Token(Token = "0x6018BA3")]
        [Address(RVA = "0x19931B0", Offset = "0x1991BB0", VA = "0x1819931B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA3 token=0x6018BA3 RVA=0x19931B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040CC")]
    [CompilerGenerated]
    private struct _003CLoadMagClickHandler_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x401514F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private MagPreset _003Cpreset_003E5__2;

        [Token(Token = "0x4015153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IReadOnlyDictionary<MongoID, int> _003CmissingItems_003E5__3;

        [Token(Token = "0x4015154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4015155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IDisposable _003C_003E7__wrap3;

        [Token(Token = "0x6018BA4")]
        [Address(RVA = "0x1993210", Offset = "0x1991C10", VA = "0x181993210", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA4 token=0x6018BA4 RVA=0x1993210");
        }

        [Token(Token = "0x6018BA5")]
        [Address(RVA = "0x1994160", Offset = "0x1992B60", VA = "0x181994160", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA5 token=0x6018BA5 RVA=0x1994160");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040CD")]
    [CompilerGenerated]
    private struct _003CRemovePresetHandler_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x4015156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPreset preset;

        [Token(Token = "0x4015159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x401515A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x401515B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6018BA6")]
        [Address(RVA = "0x19941C0", Offset = "0x1992BC0", VA = "0x1819941C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA6 token=0x6018BA6 RVA=0x19941C0");
        }

        [Token(Token = "0x6018BA7")]
        [Address(RVA = "0x1994AA0", Offset = "0x19934A0", VA = "0x181994AA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA7 token=0x6018BA7 RVA=0x1994AA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040CE")]
    [CompilerGenerated]
    private struct _003CRenamePresetHandler_003Ed__62 : IAsyncStateMachine
    {
        [Token(Token = "0x401515C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401515D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401515E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPreset preset;

        [Token(Token = "0x401515F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015160")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EditBuildNameWindowContext _003CrenameContext_003E5__2;

        [Token(Token = "0x4015161")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task<string> _003CacceptResult_003E5__3;

        [Token(Token = "0x4015162")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private string _003CnewName_003E5__4;

        [Token(Token = "0x4015163")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x4015164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6018BA8")]
        [Address(RVA = "0x1994B00", Offset = "0x1993500", VA = "0x181994B00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA8 token=0x6018BA8 RVA=0x1994B00");
        }

        [Token(Token = "0x6018BA9")]
        [Address(RVA = "0x1995930", Offset = "0x1994330", VA = "0x181995930", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BA9 token=0x6018BA9 RVA=0x1995930");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040CF")]
    [CompilerGenerated]
    private struct _003CSavePresetHandler_003Ed__49 : IAsyncStateMachine
    {
        [Token(Token = "0x4015165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPreset preset;

        [Token(Token = "0x4015169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x401516A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private MagPreset _003CpreviousBackup_003E5__3;

        [Token(Token = "0x401516B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task<bool> _003CsaveTask_003E5__4;

        [Token(Token = "0x401516C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018BAA")]
        [Address(RVA = "0x1995990", Offset = "0x1994390", VA = "0x181995990", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BAA token=0x6018BAA RVA=0x1995990");
        }

        [Token(Token = "0x6018BAB")]
        [Address(RVA = "0x19962B0", Offset = "0x1994CB0", VA = "0x1819962B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BAB token=0x6018BAB RVA=0x19962B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040D0")]
    [CompilerGenerated]
    private struct _003CSelectAmmo_003Ed__53 : IAsyncStateMachine
    {
        [Token(Token = "0x401516D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401516E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401516F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015170")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Ammo selectedAmmo;

        [Token(Token = "0x4015171")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018BAC")]
        [Address(RVA = "0x1996310", Offset = "0x1994D10", VA = "0x181996310", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BAC token=0x6018BAC RVA=0x1996310");
        }

        [Token(Token = "0x6018BAD")]
        [Address(RVA = "0x19968F0", Offset = "0x19952F0", VA = "0x1819968F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BAD token=0x6018BAD RVA=0x19968F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040D1")]
    [CompilerGenerated]
    private struct _003CSelectPresetHandler_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x4015172")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015173")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4015174")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x4015175")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool forced;

        [Token(Token = "0x4015176")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MagPreset preset;

        [Token(Token = "0x4015177")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private MagPreset _003CcurrentPreset_003E5__2;

        [Token(Token = "0x4015178")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task<bool> _003CdialogTask_003E5__3;

        [Token(Token = "0x4015179")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018BAE")]
        [Address(RVA = "0x1996950", Offset = "0x1995350", VA = "0x181996950", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BAE token=0x6018BAE RVA=0x1996950");
        }

        [Token(Token = "0x6018BAF")]
        [Address(RVA = "0x1996F70", Offset = "0x1995970", VA = "0x181996F70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BAF token=0x6018BAF RVA=0x1996F70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040D2")]
    [CompilerGenerated]
    private struct _003CTrySavePreset_003Ed__61 : IAsyncStateMachine
    {
        [Token(Token = "0x401517A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401517B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x401517C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPreset preset;

        [Token(Token = "0x401517D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPresetsWindow _003C_003E4__this;

        [Token(Token = "0x401517E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool rename;

        [Token(Token = "0x401517F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass61_0 _003C_003E8__1;

        [Token(Token = "0x4015180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private MagPreset _003CconflictingPreset_003E5__2;

        [Token(Token = "0x4015181")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4015182")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6018BB0")]
        [Address(RVA = "0x1996FE0", Offset = "0x19959E0", VA = "0x181996FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB0 token=0x6018BB0 RVA=0x1996FE0");
        }

        [Token(Token = "0x6018BB1")]
        [Address(RVA = "0x1997CC0", Offset = "0x19966C0", VA = "0x181997CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB1 token=0x6018BB1 RVA=0x1997CC0");
        }
    }

    [Token(Token = "0x401510E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x401510F")]
    private const string MAG_PRESET_DISCARD_CHANGES_WARNING_DESCRIPTION = "MagPreset/DiscardCahangesDescription";

    [Token(Token = "0x4015110")]
    private const string MAG_PRESET_HAS_MISSING_ITEMS = "MagPreset/HasMissingItems";

    [Token(Token = "0x4015111")]
    private const string MAG_PRESET_REPLACE_WARNING = "MagPreset/ReplaceMessage";

    [Token(Token = "0x4015112")]
    private const string MAG_PRESET_NAME_WINDOW_CAPTION = "MagPreset/SetNameWindowCaption";

    [Token(Token = "0x4015113")]
    private const string MAG_PRESET_NAME_WINDOW_PLACEHOLDER = "MagPreset/SetNameWindowPlaceholder";

    [Token(Token = "0x4015114")]
    private const string MAG_PRESET_DELETE_CAPTION = "MagPreset/RemoveCaption";

    [Token(Token = "0x4015115")]
    private const string MAG_PRESET_DELETE_WARNING = "MagPreset/RemoveMessage{0}";

    [Token(Token = "0x4015116")]
    private const string MAG_PRESET_SAVED_NOTIFICATION = "MagPreset/PresetSaved{0}";

    [Token(Token = "0x4015117")]
    private const string MAG_PRESET_DELETED_NOTIFICATION = "MagPreset/PresetRemoved{0}";

    [Token(Token = "0x4015118")]
    private const string MAG_PRESET_RENAMED_NOTIFICATION = "MagPreset/PresetRenamed{0}";

    [Token(Token = "0x4015119")]
    private const string MAG_PRESET_INCOMPATIBLE_AMMO_TOOLTIP = "MagPreset/Tooltip/IncompatibleAmmo";

    [Token(Token = "0x401511A")]
    private const string MAG_PRESET_EMPTY_LOOP_TOOLTIP = "MagPreset/Tooltip/LoopAmmoRequired";

    [Token(Token = "0x401511B")]
    private const string MAG_PRESET_TOTAL_LIMIT_REACHED_TOOLTIP = "MagPreset/Tooltip/TotalLimitReached";

    [Token(Token = "0x401511C")]
    private const string MAG_PRESET_CALIBER_LIMIT_REACHED_TOOLTIP = "MagPreset/Tooltip/CaliberLimitReached";

    [Token(Token = "0x401511D")]
    private const string MAG_PRESET_NO_CHANGES_TOOLTIP = "MagPreset/Tooltip/HasNoChanges";

    [Token(Token = "0x401511E")]
    private const string MAG_PRESET_NO_MAGS_SELECTED_TOOLTIP = "MagPreset/Tooltip/NoMagsSelected";

    [Token(Token = "0x401511F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private MagPresetsListView _presetsList;

    [Token(Token = "0x4015120")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _presetsContainer;

    [Token(Token = "0x4015121")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private MagPresetEditor _presetEditor;

    [Token(Token = "0x4015122")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private EntityIcon _magPreview;

    [Token(Token = "0x4015123")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _emptyIcon;

    [Token(Token = "0x4015124")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private DefaultUiButtonNewStyle _saveButton;

    [Token(Token = "0x4015125")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private DefaultUiButtonNewStyle _loadMagButton;

    [Token(Token = "0x4015126")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private DefaultUiButtonNewStyle _showListButton;

    [Token(Token = "0x4015127")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private DefaultUiButtonNewStyle _hideListButton;

    [Token(Token = "0x4015128")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4015129")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private List<Magazine> _selectedMags;

    [Token(Token = "0x401512A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private List<Magazine> _removedMags;

    [Token(Token = "0x401512B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Ammo _selectedAmmo;

    [Token(Token = "0x401512C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private MagPreset _defaultPreset;

    [Token(Token = "0x401512D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private InventoryController _controller;

    [Token(Token = "0x401512E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private MagBuildsStorage _storage;

    [Token(Token = "0x401512F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private MagPreset _presetBackup;

    [Token(Token = "0x4015130")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private bool _presetListVisibility;

    [Token(Token = "0x4015131")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Task<bool> _discardChangesTask;

    [Token(Token = "0x4015132")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private bool _loadingInProgress;

    [Token(Token = "0x14000500")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x6018B68")]
        [Address(RVA = "0x198D2F0", Offset = "0x198BCF0", VA = "0x18198D2F0", Slot = "41")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B68 token=0x6018B68 RVA=0x198D2F0"); }
        [Token(Token = "0x6018B69")]
        [Address(RVA = "0x198D410", Offset = "0x198BE10", VA = "0x18198D410", Slot = "42")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B69 token=0x6018B69 RVA=0x198D410"); }
    }

    [Token(Token = "0x6018B6A")]
    [Address(RVA = "0x198D530", Offset = "0x198BF30", VA = "0x18198D530")]
    public DialogWindowContext Show(
        InventorySelectableItemContext itemContext,
        MongoID? presetId,
        MagBuildsStorage storage,
        InventoryController controller
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B6A token=0x6018B6A RVA=0x198D530");
    }

    [Token(Token = "0x6018B6B")]
    [Address(RVA = "0x198E240", Offset = "0x198CC40", VA = "0x18198E240")]
    private void ItemAddHandler(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B6B token=0x6018B6B RVA=0x198E240");
    }

    [Token(Token = "0x6018B6C")]
    [Address(RVA = "0x198E460", Offset = "0x198CE60", VA = "0x18198E460")]
    private void ItemRemoveHandler(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B6C token=0x6018B6C RVA=0x198E460");
    }

    [Token(Token = "0x6018B6D")]
    [Address(RVA = "0x198E700", Offset = "0x198D100", VA = "0x18198E700")]
    private void SetItemSelectedStatus(Item item, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B6D token=0x6018B6D RVA=0x198E700");
    }

    [Token(Token = "0x6018B6E")]
    [Address(RVA = "0x198E760", Offset = "0x198D160", VA = "0x18198E760")]
    private void SetPresetListVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B6E token=0x6018B6E RVA=0x198E760");
    }

    [Token(Token = "0x6018B6F")]
    [Address(RVA = "0x198E870", Offset = "0x198D270", VA = "0x18198E870")]
    [AsyncStateMachine(typeof(_003CSelectPresetHandler_003Ed__45))]
    private Task<bool> SelectPresetHandler(MagPreset preset, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B6F token=0x6018B6F RVA=0x198E870");
    }

    [Token(Token = "0x6018B70")]
    [Address(RVA = "0x198EA80", Offset = "0x198D480", VA = "0x18198EA80")]
    private Task<bool> ShowDiscardChangesWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B70 token=0x6018B70 RVA=0x198EA80");
    }

    [Token(Token = "0x6018B71")]
    [Address(RVA = "0x198EE20", Offset = "0x198D820", VA = "0x18198EE20")]
    [AsyncStateMachine(typeof(_003CCaliberSelectHandler_003Ed__47))]
    private Task<bool> CaliberSelectHandler(string caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B71 token=0x6018B71 RVA=0x198EE20");
    }

    [Token(Token = "0x6018B72")]
    [Address(RVA = "0x198F000", Offset = "0x198DA00", VA = "0x18198F000")]
    private void SaveClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B72 token=0x6018B72 RVA=0x198F000");
    }

    [Token(Token = "0x6018B73")]
    [Address(RVA = "0x198F210", Offset = "0x198DC10", VA = "0x18198F210")]
    [AsyncStateMachine(typeof(_003CSavePresetHandler_003Ed__49))]
    private Task SavePresetHandler(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B73 token=0x6018B73 RVA=0x198F210");
    }

    [Token(Token = "0x6018B74")]
    [Address(RVA = "0x198F420", Offset = "0x198DE20", VA = "0x18198F420")]
    [AsyncStateMachine(typeof(_003CItemSelectionHandler_003Ed__50))]
    private Task ItemSelectionHandler(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B74 token=0x6018B74 RVA=0x198F420");
    }

    [Token(Token = "0x6018B75")]
    [Address(RVA = "0x198F620", Offset = "0x198E020", VA = "0x18198F620")]
    private void AddMagazine(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B75 token=0x6018B75 RVA=0x198F620");
    }

    [Token(Token = "0x6018B76")]
    [Address(RVA = "0x198F9D0", Offset = "0x198E3D0", VA = "0x18198F9D0")]
    private void RemoveMagazine(Magazine magazine, bool updateHighlight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B76 token=0x6018B76 RVA=0x198F9D0");
    }

    [Token(Token = "0x6018B77")]
    [Address(RVA = "0x198FA90", Offset = "0x198E490", VA = "0x18198FA90")]
    [AsyncStateMachine(typeof(_003CSelectAmmo_003Ed__53))]
    private Task SelectAmmo(Ammo selectedAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B77 token=0x6018B77 RVA=0x198FA90");
    }

    [Token(Token = "0x6018B78")]
    [Address(RVA = "0x198FC90", Offset = "0x198E690", VA = "0x18198FC90")]
    private void UpdateLoadButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B78 token=0x6018B78 RVA=0x198FC90");
    }

    [Token(Token = "0x6018B79")]
    [Address(RVA = "0x198FDD0", Offset = "0x198E7D0", VA = "0x18198FDD0", Slot = "37")]
    protected override Task<bool> CloseInterruption()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B79 token=0x6018B79 RVA=0x198FDD0");
    }

    [Token(Token = "0x6018B7A")]
    [Address(RVA = "0x198FDE0", Offset = "0x198E7E0", VA = "0x18198FDE0")]
    private void UpdateButtonsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B7A token=0x6018B7A RVA=0x198FDE0");
    }

    [Token(Token = "0x6018B7B")]
    [Address(RVA = "0x1990800", Offset = "0x198F200", VA = "0x181990800")]
    [AsyncStateMachine(typeof(_003CLoadMagClickHandler_003Ed__57))]
    private Task LoadMagClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B7B token=0x6018B7B RVA=0x1990800");
    }

    [Token(Token = "0x6018B7C")]
    [Address(RVA = "0x19909C0", Offset = "0x198F3C0", VA = "0x1819909C0")]
    private void BuyPresetParts(string presetName, IReadOnlyDictionary<MongoID, int> itemsToBuy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B7C token=0x6018B7C RVA=0x19909C0");
    }

    [Token(Token = "0x6018B7D")]
    [Address(RVA = "0x1990EA0", Offset = "0x198F8A0", VA = "0x181990EA0")]
    [AsyncStateMachine(typeof(_003CRemovePresetHandler_003Ed__59))]
    private Task RemovePresetHandler(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B7D token=0x6018B7D RVA=0x1990EA0");
    }

    [Token(Token = "0x6018B7E")]
    [Address(RVA = "0x19910B0", Offset = "0x198FAB0", VA = "0x1819910B0")]
    private void UpdateDefaultPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B7E token=0x6018B7E RVA=0x19910B0");
    }

    [Token(Token = "0x6018B7F")]
    [Address(RVA = "0x1991100", Offset = "0x198FB00", VA = "0x181991100")]
    [AsyncStateMachine(typeof(_003CTrySavePreset_003Ed__61))]
    private Task<bool> TrySavePreset(MagPreset preset, bool rename)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B7F token=0x6018B7F RVA=0x1991100");
    }

    [Token(Token = "0x6018B80")]
    [Address(RVA = "0x1991310", Offset = "0x198FD10", VA = "0x181991310")]
    [AsyncStateMachine(typeof(_003CRenamePresetHandler_003Ed__62))]
    private Task RenamePresetHandler(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B80 token=0x6018B80 RVA=0x1991310");
    }

    [Token(Token = "0x6018B81")]
    [Address(RVA = "0x1991530", Offset = "0x198FF30", VA = "0x181991530")]
    private void ClearMags()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B81 token=0x6018B81 RVA=0x1991530");
    }

    [Token(Token = "0x6018B82")]
    [Address(RVA = "0x1991790", Offset = "0x1990190", VA = "0x181991790", Slot = "43")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B82 token=0x6018B82 RVA=0x1991790");
    }

    [Token(Token = "0x6018B83")]
    [Address(RVA = "0x1991870", Offset = "0x1990270", VA = "0x181991870", Slot = "44")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B83 token=0x6018B83 RVA=0x1991870");
    }

    [Token(Token = "0x6018B84")]
    [Address(RVA = "0x19919F0", Offset = "0x19903F0", VA = "0x1819919F0", Slot = "45")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B84 token=0x6018B84 RVA=0x19919F0");
    }

    [Token(Token = "0x6018B85")]
    [Address(RVA = "0x1991AC0", Offset = "0x19904C0", VA = "0x181991AC0")]
    public MagPresetsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B85 token=0x6018B85 RVA=0x1991AC0");
    }
}
