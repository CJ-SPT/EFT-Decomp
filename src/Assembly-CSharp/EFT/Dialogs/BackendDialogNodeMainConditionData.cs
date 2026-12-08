// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033CE")]
public sealed class BackendDialogNodeMainConditionData
{
    [Token(Token = "0x20033CF")]
    [CompilerGenerated]
    private sealed class _003CGetConditions_003Ed__13<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
        where T : BackendDialogNodeConditionData
    {
        [Token(Token = "0x40109CE")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x40109CF")]
        [FieldOffset(Offset = "0x0")]
        private T _003C_003E2__current;

        [Token(Token = "0x40109D0")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40109D1")]
        [FieldOffset(Offset = "0x0")]
        public BackendDialogNodeMainConditionData _003C_003E4__this;

        [Token(Token = "0x40109D2")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<BackendDialogNodeLogicalGroupConditionData> _003C_003E7__wrap1;

        [Token(Token = "0x40109D3")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<T> _003C_003E7__wrap2;

        [Token(Token = "0x17003315")]
        private T System_002ECollections_002EGeneric_002EIEnumerator_003CT_003E_002ECurrent
        {
            [Token(Token = "0x6013A61")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A61 token=0x6013A61 RVA=unavailable"); }
        }

        [Token(Token = "0x17003316")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013A63")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A63 token=0x6013A63 RVA=unavailable"); }
        }

        [Token(Token = "0x6013A5C")]
        [DebuggerHidden]
        public _003CGetConditions_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A5C token=0x6013A5C RVA=unavailable");
        }

        [Token(Token = "0x6013A5D")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A5D token=0x6013A5D RVA=unavailable");
        }

        [Token(Token = "0x6013A5E")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A5E token=0x6013A5E RVA=unavailable");
        }

        [Token(Token = "0x6013A5F")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A5F token=0x6013A5F RVA=unavailable");
        }

        [Token(Token = "0x6013A60")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A60 token=0x6013A60 RVA=unavailable");
        }

        [Token(Token = "0x6013A62")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A62 token=0x6013A62 RVA=unavailable");
        }

        [Token(Token = "0x6013A64")]
        [DebuggerHidden]
        private IEnumerator<T> System_002ECollections_002EGeneric_002EIEnumerable_003CT_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A64 token=0x6013A64 RVA=unavailable");
        }

        [Token(Token = "0x6013A65")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A65 token=0x6013A65 RVA=unavailable");
        }
    }

    [Token(Token = "0x40109CB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x40109CC")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ELogicalCompareMethod CompareMethod__BackingField;

    [Token(Token = "0x40109CD")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IReadOnlyList<BackendDialogNodeLogicalGroupConditionData> SubGroups__BackingField;

    [Token(Token = "0x17003312")]
    [JsonProperty("id")]
    public MongoID Id
    {
        [Token(Token = "0x6013A55")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A55 token=0x6013A55 RVA=0x7FA000"); }
        [Token(Token = "0x6013A56")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A56 token=0x6013A56 RVA=0x7FA020"); }
    }

    [Token(Token = "0x17003313")]
    [JsonProperty("operator")]
    public ELogicalCompareMethod CompareMethod
    {
        [Token(Token = "0x6013A57")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A57 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompareMethod__BackingField;
        }
        [Token(Token = "0x6013A58")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A58 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CompareMethod__BackingField = value;
        }
    }

    [Token(Token = "0x17003314")]
    [JsonProperty("conditions")]
    public IReadOnlyList<BackendDialogNodeLogicalGroupConditionData> SubGroups
    {
        [Token(Token = "0x6013A59")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A59 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SubGroups__BackingField;
        }
        [Token(Token = "0x6013A5A")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A5A token=0x6013A5A RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6013A54")]
    [Address(RVA = "0x1283AA0", Offset = "0x12824A0", VA = "0x181283AA0")]
    [JsonConstructor]
    public BackendDialogNodeMainConditionData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("operator")] ELogicalCompareMethod compareMethod,
        [JsonProperty("conditions")] IReadOnlyList<BackendDialogNodeLogicalGroupConditionData> subGroups
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A54 token=0x6013A54 RVA=0x1283AA0");
    }

    [Token(Token = "0x6013A5B")]
    [IteratorStateMachine(typeof(_003CGetConditions_003Ed__13<>))]
    public IEnumerable<T> GetConditions<T>()
        where T : BackendDialogNodeConditionData
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A5B token=0x6013A5B RVA=unavailable");
    }
}
