// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000011")]
internal class FileManager
{
    [Token(Token = "0x2000012")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400003C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FileStream fs;

        [Token(Token = "0x400003D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FileMode fileMode;

        [Token(Token = "0x400003E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public FileAccess fileAccess;

        [Token(Token = "0x400003F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FileShare fileShare;

        [Token(Token = "0x600003D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x6C2000");
        }

        [Token(Token = "0x600003E")]
        [Address(RVA = "0x287A440", Offset = "0x2878E40", VA = "0x18287A440")]
        internal void _003CCaptureFile_003Eb__0(string p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x287A440");
        }
    }

    [Token(Token = "0x4000037")]
    private const string LongPathPrefix = "\\\\?\\";

    [Token(Token = "0x4000038")]
    private const int MaxNumberOfRetries = 3;

    [Token(Token = "0x4000039")]
    private const int DelayOnRetry = 1000;

    [Token(Token = "0x400003A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly FilesCheckerLogger _logger;

    [Token(Token = "0x400003B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<string, HandledEventArgs> m_OnFileOperationError;

    [Token(Token = "0x14000001")]
    public event Action<string, HandledEventArgs> OnFileOperationError
    {
        [Token(Token = "0x6000035")]
        [Address(RVA = "0x2879C60", Offset = "0x2878660", VA = "0x182879C60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x2879C60"); }
        [Token(Token = "0x6000036")]
        [Address(RVA = "0x2879D70", Offset = "0x2878770", VA = "0x182879D70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x2879D70"); }
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public FileManager(FilesCheckerLogger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x700780");
    }

    [Token(Token = "0x6000038")]
    [Address(RVA = "0x2879E80", Offset = "0x2878880", VA = "0x182879E80")]
    public bool IsFileExist(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x2879E80");
    }

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x2879EA0", Offset = "0x28788A0", VA = "0x182879EA0")]
    public long GetFileSize(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x2879EA0");
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x2879F30", Offset = "0x2878930", VA = "0x182879F30")]
    public FileStream CaptureFile(
        string path,
        [Optional] [MetadataOffset(Offset = "0x2A0ADF")] FileMode fileMode,
        [Optional] [MetadataOffset(Offset = "0x2A0AE0")] FileAccess fileAccess,
        [Optional] [MetadataOffset(Offset = "0x2A0AE1")] FileShare fileShare
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x2879F30");
    }

    [Token(Token = "0x600003B")]
    [Address(RVA = "0x287A070", Offset = "0x2878A70", VA = "0x18287A070")]
    private void HandleFileExceptions(Action<string> fileAction, string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x287A070");
    }

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x287A360", Offset = "0x2878D60", VA = "0x18287A360")]
    private static string GetFullLongPath(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x287A360");
    }
}
