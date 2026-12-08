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
using JetBrains.Annotations;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x200002A")]
public sealed class LocalJsonPresetManager<T> : IPresetManager<T>
    where T : SettingsGroup<T>, new()
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200002B")]
    [CompilerGenerated]
    private struct _003CCreateNewPreset_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400005E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400005F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<SettingsPreset<T>> _003C_003Et__builder;

        [Token(Token = "0x4000060")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public LocalJsonPresetManager<T> _003C_003E4__this;

        [Token(Token = "0x4000061")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string name;

        [Token(Token = "0x4000062")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T settingsGroup;

        [Token(Token = "0x4000063")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private SettingsPreset<T> _003Cpreset_003E5__2;

        [Token(Token = "0x4000064")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60000C8")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C8 token=0x60000C8 RVA=unavailable");
        }

        [Token(Token = "0x60000C9")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C9 token=0x60000C9 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000059")]
    private const string EXTENSION = ".ini";

    [Token(Token = "0x400005A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private List<SettingsPreset<T>> _presets;

    [Token(Token = "0x400005B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _folderPath;

    [Token(Token = "0x400005C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly BaseJsonSettingsProvider[] _fallbackProviders;

    [Token(Token = "0x400005D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly BaseJsonSettingsProvider.IJsonSerializer _serializer;

    [Token(Token = "0x1700000F")]
    public IReadOnlyList<SettingsPreset<T>> Presets
    {
        [Token(Token = "0x60000BF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BF token=0x60000BF RVA=unavailable"); }
    }

    [Token(Token = "0x60000C0")]
    public LocalJsonPresetManager(
        string folderPath,
        [NotNull] BaseJsonSettingsProvider.IJsonSerializer serializer,
        params BaseJsonSettingsProvider[] fallbackProviders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C0 token=0x60000C0 RVA=unavailable");
    }

    [Token(Token = "0x60000C1")]
    public Task RefreshPresetList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C1 token=0x60000C1 RVA=unavailable");
    }

    [Token(Token = "0x60000C2")]
    [AsyncStateMachine(typeof(LocalJsonPresetManager<>._003CCreateNewPreset_003Ed__9))]
    public Task<SettingsPreset<T>> CreateNewPreset(string name, T settingsGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C2 token=0x60000C2 RVA=unavailable");
    }

    [Token(Token = "0x60000C3")]
    public Task RemovePreset(SettingsPreset<T> preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C3 token=0x60000C3 RVA=unavailable");
    }

    [Token(Token = "0x60000C4")]
    private SettingsPreset<T> CreatePreset(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C4 token=0x60000C4 RVA=unavailable");
    }

    [Token(Token = "0x60000C5")]
    private SettingsPreset<T> CreatePreset(string path, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C5 token=0x60000C5 RVA=unavailable");
    }

    [Token(Token = "0x60000C6")]
    private string GetNameFromPath(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C6 token=0x60000C6 RVA=unavailable");
    }

    [Token(Token = "0x60000C7")]
    private string GetPathFromName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C7 token=0x60000C7 RVA=unavailable");
    }
}
