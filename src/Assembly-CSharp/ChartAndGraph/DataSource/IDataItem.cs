// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace ChartAndGraph.DataSource;

[Token(Token = "0x20016A7")]
public interface IDataItem
{
    [Token(Token = "0x170015AA")]
    string Name
    {
        [Token(Token = "0x60092F5")]
        get;
        [Token(Token = "0x60092F6")]
        set;
    }

    [Token(Token = "0x1400018B")]
    event Action<string, IDataItem> NameChanged;

    [Token(Token = "0x60092F7")]
    void CancelNameChange();
}
