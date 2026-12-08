// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace SFB;

[Token(Token = "0x2000069")]
public class StandaloneFileBrowser
{
    [Token(Token = "0x40002EE")]
    [FieldOffset(Offset = "0x0")]
    private static IStandaloneFileBrowser _platformWrapper;

    [Token(Token = "0x6000190")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    static StandaloneFileBrowser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000190 token=0x6000190 RVA=0x6C2000");
    }

    [Token(Token = "0x6000191")]
    [Address(RVA = "0x6F8240", Offset = "0x6F6C40", VA = "0x1806F8240")]
    public static string[] OpenFilePanel(string title, string directory, string extension, bool multiselect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000191 token=0x6000191 RVA=0x6F8240");
    }

    [Token(Token = "0x6000192")]
    [Address(RVA = "0x6F84C0", Offset = "0x6F6EC0", VA = "0x1806F84C0")]
    public static string[] OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, bool multiselect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000192 token=0x6000192 RVA=0x6F84C0");
    }

    [Token(Token = "0x6000193")]
    [Address(RVA = "0x6F85F0", Offset = "0x6F6FF0", VA = "0x1806F85F0")]
    public static void OpenFilePanelAsync(string title, string directory, string extension, bool multiselect, Action<string[]> cb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000193 token=0x6000193 RVA=0x6F85F0");
    }

    [Token(Token = "0x6000194")]
    [Address(RVA = "0x6F8890", Offset = "0x6F7290", VA = "0x1806F8890")]
    public static void OpenFilePanelAsync(
        string title,
        string directory,
        ExtensionFilter[] extensions,
        bool multiselect,
        Action<string[]> cb
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000194 token=0x6000194 RVA=0x6F8890");
    }

    [Token(Token = "0x6000195")]
    [Address(RVA = "0x6F89D0", Offset = "0x6F73D0", VA = "0x1806F89D0")]
    public static string[] OpenFolderPanel(string title, string directory, bool multiselect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000195 token=0x6000195 RVA=0x6F89D0");
    }

    [Token(Token = "0x6000196")]
    [Address(RVA = "0x6F8AF0", Offset = "0x6F74F0", VA = "0x1806F8AF0")]
    public static void OpenFolderPanelAsync(string title, string directory, bool multiselect, Action<string[]> cb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000196 token=0x6000196 RVA=0x6F8AF0");
    }

    [Token(Token = "0x6000197")]
    [Address(RVA = "0x6F8C30", Offset = "0x6F7630", VA = "0x1806F8C30")]
    public static string SaveFilePanel(string title, string directory, string defaultName, string extension)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000197 token=0x6000197 RVA=0x6F8C30");
    }

    [Token(Token = "0x6000198")]
    [Address(RVA = "0x6F8EC0", Offset = "0x6F78C0", VA = "0x1806F8EC0")]
    public static string SaveFilePanel(string title, string directory, string defaultName, ExtensionFilter[] extensions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000198 token=0x6000198 RVA=0x6F8EC0");
    }

    [Token(Token = "0x6000199")]
    [Address(RVA = "0x6F9000", Offset = "0x6F7A00", VA = "0x1806F9000")]
    public static void SaveFilePanelAsync(string title, string directory, string defaultName, string extension, Action<string> cb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000199 token=0x6000199 RVA=0x6F9000");
    }

    [Token(Token = "0x600019A")]
    [Address(RVA = "0x6F92A0", Offset = "0x6F7CA0", VA = "0x1806F92A0")]
    public static void SaveFilePanelAsync(
        string title,
        string directory,
        string defaultName,
        ExtensionFilter[] extensions,
        Action<string> cb
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600019A token=0x600019A RVA=0x6F92A0");
    }

    [Token(Token = "0x600019B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StandaloneFileBrowser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600019B token=0x600019B RVA=0x6C2000");
    }
}
