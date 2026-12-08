// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002621")]
public sealed class HideoutAreasInfo : ScriptableObject, ISerializationCallbackReceiver
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002622")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400D60E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D60F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D610")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<HideoutAreasInfo> _003C_003Eu__1;

        [Token(Token = "0x600EF5C")]
        [Address(RVA = "0xD84230", Offset = "0xD82C30", VA = "0x180D84230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF5C token=0x600EF5C RVA=0xD84230");
        }

        [Token(Token = "0x600EF5D")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF5D token=0x600EF5D RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002623")]
    [CompilerGenerated]
    private struct _003CLoadAsync_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400D611")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D612")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<HideoutAreasInfo> _003C_003Et__builder;

        [Token(Token = "0x400D613")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private ResourceRequest _003CloadOperation_003E5__2;

        [Token(Token = "0x400D614")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EF5E")]
        [Address(RVA = "0xD84440", Offset = "0xD82E40", VA = "0x180D84440", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF5E token=0x600EF5E RVA=0xD84440");
        }

        [Token(Token = "0x600EF5F")]
        [Address(RVA = "0xD84830", Offset = "0xD83230", VA = "0x180D84830", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF5F token=0x600EF5F RVA=0xD84830");
        }
    }

    [Token(Token = "0x400D60B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private List<EAreaType> _areasKeys;

    [Token(Token = "0x400D60C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private List<AreaTemplate> _areasValues;

    [Token(Token = "0x400D60D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Dictionary<EAreaType, AreaTemplate> _areas;

    [Token(Token = "0x17002299")]
    public IEnumerable<AreaTemplate> Templates
    {
        [Token(Token = "0x600EF56")]
        [Address(RVA = "0xD83860", Offset = "0xD82260", VA = "0x180D83860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF56 token=0x600EF56 RVA=0xD83860"); }
    }

    [Token(Token = "0x600EF57")]
    [Address(RVA = "0xD838B0", Offset = "0xD822B0", VA = "0x180D838B0")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__5))]
    public static void Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF57 token=0x600EF57 RVA=0xD838B0");
    }

    [Token(Token = "0x600EF58")]
    [Address(RVA = "0xD83A00", Offset = "0xD82400", VA = "0x180D83A00")]
    [AsyncStateMachine(typeof(_003CLoadAsync_003Ed__6))]
    public static Task<HideoutAreasInfo> LoadAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF58 token=0x600EF58 RVA=0xD83A00");
    }

    [Token(Token = "0x600EF59")]
    [Address(RVA = "0xD83B20", Offset = "0xD82520", VA = "0x180D83B20", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF59 token=0x600EF59 RVA=0xD83B20");
    }

    [Token(Token = "0x600EF5A")]
    [Address(RVA = "0xD83D70", Offset = "0xD82770", VA = "0x180D83D70", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF5A token=0x600EF5A RVA=0xD83D70");
    }

    [Token(Token = "0x600EF5B")]
    [Address(RVA = "0xD84030", Offset = "0xD82A30", VA = "0x180D84030")]
    public HideoutAreasInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF5B token=0x600EF5B RVA=0xD84030");
    }
}
