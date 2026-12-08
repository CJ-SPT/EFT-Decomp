// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x200001A")]
public abstract class BaseJsonSettingsProvider : ISettingsProvider
{
    [Token(Token = "0x200001B")]
    public interface IJsonSerializer
    {
        [Token(Token = "0x6000092")]
        [NotNull]
        T Populate<T>([CanBeNull] JObject json, [NotNull] T item, out bool needReSave);

        [Token(Token = "0x6000093")]
        [NotNull]
        JObject PrepareToSave<T>([NotNull] T item);
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200001C")]
    [CompilerGenerated]
    private struct _003CGetFromFallback_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400002C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400002D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<JObject> _003C_003Et__builder;

        [Token(Token = "0x400002E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseJsonSettingsProvider _003C_003E4__this;

        [Token(Token = "0x400002F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private BaseJsonSettingsProvider[] _003C_003E7__wrap1;

        [Token(Token = "0x4000030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4000031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<JObject> _003C_003Eu__1;

        [Token(Token = "0x6000094")]
        [Address(RVA = "0x2634060", Offset = "0x2632A60", VA = "0x182634060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=0x2634060");
        }

        [Token(Token = "0x6000095")]
        [Address(RVA = "0x26344A0", Offset = "0x2632EA0", VA = "0x1826344A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=0x26344A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200001D")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__3<T> : IAsyncStateMachine
        where T : SettingsGroup<T>
    {
        [Token(Token = "0x4000032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4000034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseJsonSettingsProvider _003C_003E4__this;

        [Token(Token = "0x4000035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T settingsGroup;

        [Token(Token = "0x4000036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003Csuccess_003E5__2;

        [Token(Token = "0x4000037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _003Citem_003E5__3;

        [Token(Token = "0x4000038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<JObject> _003C_003Eu__1;

        [Token(Token = "0x4000039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6000096")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=unavailable");
        }

        [Token(Token = "0x6000097")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200001E")]
    [CompilerGenerated]
    private struct _003CSave_003Ed__4<T> : IAsyncStateMachine
        where T : SettingsGroup<T>
    {
        [Token(Token = "0x400003A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400003B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400003C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseJsonSettingsProvider _003C_003E4__this;

        [Token(Token = "0x400003D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T settingsGroup;

        [Token(Token = "0x400003E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000098")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=unavailable");
        }

        [Token(Token = "0x6000099")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000099 token=0x6000099 RVA=unavailable");
        }
    }

    [Token(Token = "0x400002A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IJsonSerializer _serializer;

    [Token(Token = "0x400002B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly BaseJsonSettingsProvider[] _fallbackProviders;

    [Token(Token = "0x600008C")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    protected BaseJsonSettingsProvider([NotNull] IJsonSerializer serializer, params BaseJsonSettingsProvider[] fallbackProviders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008C token=0x600008C RVA=0x6FF8D0");
    }

    [Token(Token = "0x600008D")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__3<>))]
    public Task<T> Load<T>(T settingsGroup)
        where T : SettingsGroup<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=unavailable");
    }

    [Token(Token = "0x600008E")]
    [AsyncStateMachine(typeof(_003CSave_003Ed__4<>))]
    public Task Save<T>(T settingsGroup)
        where T : SettingsGroup<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008E token=0x600008E RVA=unavailable");
    }

    [Token(Token = "0x600008F")]
    protected abstract Task<JObject> LoadJson();

    [Token(Token = "0x6000090")]
    protected abstract Task SaveJson([NotNull] JObject json);

    [Token(Token = "0x6000091")]
    [Address(RVA = "0x2633ED0", Offset = "0x26328D0", VA = "0x182633ED0")]
    [AsyncStateMachine(typeof(_003CGetFromFallback_003Ed__7))]
    private Task<JObject> GetFromFallback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=0x2633ED0");
    }
}
