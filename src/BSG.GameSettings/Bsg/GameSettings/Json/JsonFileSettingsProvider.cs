// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x2000025")]
public sealed class JsonFileSettingsProvider : BaseJsonSettingsProvider
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000026")]
    [CompilerGenerated]
    private struct _003CLoadJson_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x4000047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000048")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<JObject> _003C_003Et__builder;

        [Token(Token = "0x4000049")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public JsonFileSettingsProvider _003C_003E4__this;

        [Token(Token = "0x400004A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private StreamReader _003Creader_003E5__2;

        [Token(Token = "0x400004B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x60000B5")]
        [Address(RVA = "0x2635710", Offset = "0x2634110", VA = "0x182635710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B5 token=0x60000B5 RVA=0x2635710");
        }

        [Token(Token = "0x60000B6")]
        [Address(RVA = "0x2635CF0", Offset = "0x26346F0", VA = "0x182635CF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B6 token=0x60000B6 RVA=0x2635CF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000027")]
    [CompilerGenerated]
    private struct _003CSaveJson_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400004C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400004D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400004E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public JsonFileSettingsProvider _003C_003E4__this;

        [Token(Token = "0x400004F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public JObject json;

        [Token(Token = "0x4000050")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private StreamWriter _003Cwriter_003E5__2;

        [Token(Token = "0x4000051")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60000B7")]
        [Address(RVA = "0x2635D60", Offset = "0x2634760", VA = "0x182635D60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B7 token=0x60000B7 RVA=0x2635D60");
        }

        [Token(Token = "0x60000B8")]
        [Address(RVA = "0x2636340", Offset = "0x2634D40", VA = "0x182636340", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B8 token=0x60000B8 RVA=0x2636340");
        }
    }

    [Token(Token = "0x4000046")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly string _path;

    [Token(Token = "0x60000B0")]
    [Address(RVA = "0x2634F00", Offset = "0x2633900", VA = "0x182634F00")]
    public JsonFileSettingsProvider(string path, [NotNull] IJsonSerializer serializer, params BaseJsonSettingsProvider[] fallbackProviders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B0 token=0x60000B0 RVA=0x2634F00");
    }

    [Token(Token = "0x60000B1")]
    [Address(RVA = "0x2635250", Offset = "0x2633C50", VA = "0x182635250", Slot = "6")]
    [AsyncStateMachine(typeof(_003CLoadJson_003Ed__2))]
    protected override Task<JObject> LoadJson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B1 token=0x60000B1 RVA=0x2635250");
    }

    [Token(Token = "0x60000B2")]
    [Address(RVA = "0x26353D0", Offset = "0x2633DD0", VA = "0x1826353D0", Slot = "7")]
    [AsyncStateMachine(typeof(_003CSaveJson_003Ed__3))]
    protected override Task SaveJson(JObject json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B2 token=0x60000B2 RVA=0x26353D0");
    }

    [Token(Token = "0x60000B3")]
    [Address(RVA = "0x26355E0", Offset = "0x2633FE0", VA = "0x1826355E0")]
    public void MakeCopy(string postfix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B3 token=0x60000B3 RVA=0x26355E0");
    }

    [Token(Token = "0x60000B4")]
    [Address(RVA = "0x26356C0", Offset = "0x26340C0", VA = "0x1826356C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B4 token=0x60000B4 RVA=0x26356C0");
    }
}
