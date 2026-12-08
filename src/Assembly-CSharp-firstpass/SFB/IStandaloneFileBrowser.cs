// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace SFB;

[Token(Token = "0x2000067")]
public interface IStandaloneFileBrowser
{
    [Token(Token = "0x6000189")]
    string[] OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, bool multiselect);

    [Token(Token = "0x600018A")]
    string[] OpenFolderPanel(string title, string directory, bool multiselect);

    [Token(Token = "0x600018B")]
    string SaveFilePanel(string title, string directory, string defaultName, ExtensionFilter[] extensions);

    [Token(Token = "0x600018C")]
    void OpenFilePanelAsync(string title, string directory, ExtensionFilter[] extensions, bool multiselect, Action<string[]> cb);

    [Token(Token = "0x600018D")]
    void OpenFolderPanelAsync(string title, string directory, bool multiselect, Action<string[]> cb);

    [Token(Token = "0x600018E")]
    void SaveFilePanelAsync(string title, string directory, string defaultName, ExtensionFilter[] extensions, Action<string> cb);
}
