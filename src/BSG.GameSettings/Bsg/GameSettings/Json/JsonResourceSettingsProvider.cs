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
using UnityEngine;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x2000028")]
public sealed class JsonResourceSettingsProvider : BaseJsonSettingsProvider
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000029")]
    [CompilerGenerated]
    private struct _003CLoadJson_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4000054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<JObject> _003C_003Et__builder;

        [Token(Token = "0x4000056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public JsonResourceSettingsProvider _003C_003E4__this;

        [Token(Token = "0x4000057")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ResourceRequest _003Coperation_003E5__2;

        [Token(Token = "0x4000058")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60000BD")]
        [Address(RVA = "0x26365C0", Offset = "0x2634FC0", VA = "0x1826365C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BD token=0x60000BD RVA=0x26365C0");
        }

        [Token(Token = "0x60000BE")]
        [Address(RVA = "0x2636A90", Offset = "0x2635490", VA = "0x182636A90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BE token=0x60000BE RVA=0x2636A90");
        }
    }

    [Token(Token = "0x4000052")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly string _textAssetName;

    [Token(Token = "0x4000053")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private TextAsset _textAsset;

    [Token(Token = "0x60000B9")]
    [Address(RVA = "0x2634F00", Offset = "0x2633900", VA = "0x182634F00")]
    public JsonResourceSettingsProvider(
        string textAssetName,
        [NotNull] IJsonSerializer serializer,
        params BaseJsonSettingsProvider[] fallbackProviders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B9 token=0x60000B9 RVA=0x2634F00");
    }

    [Token(Token = "0x60000BA")]
    [Address(RVA = "0x26363A0", Offset = "0x2634DA0", VA = "0x1826363A0", Slot = "6")]
    [AsyncStateMachine(typeof(_003CLoadJson_003Ed__3))]
    protected override Task<JObject> LoadJson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BA token=0x60000BA RVA=0x26363A0");
    }

    [Token(Token = "0x60000BB")]
    [Address(RVA = "0x2636520", Offset = "0x2634F20", VA = "0x182636520", Slot = "7")]
    protected override Task SaveJson(JObject json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BB token=0x60000BB RVA=0x2636520");
    }

    [Token(Token = "0x60000BC")]
    [Address(RVA = "0x2636570", Offset = "0x2634F70", VA = "0x182636570", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BC token=0x60000BC RVA=0x2636570");
    }
}
