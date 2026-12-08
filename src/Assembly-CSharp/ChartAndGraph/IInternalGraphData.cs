// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace ChartAndGraph;

[Token(Token = "0x2001684")]
internal interface IInternalGraphData
{
    [Token(Token = "0x1700157C")]
    int TotalCategories
    {
        [Token(Token = "0x60091FC")]
        get;
    }

    [Token(Token = "0x1700157D")]
    IEnumerable<GraphData.CategoryData> Categories
    {
        [Token(Token = "0x60091FD")]
        get;
    }

    [Token(Token = "0x1400017C")]
    event EventHandler InternalDataChanged;

    [Token(Token = "0x1400017D")]
    event EventHandler InternalRealTimeDataChanged;

    [Token(Token = "0x60091F3")]
    double GetMinValue(int axis, bool dataValue);

    [Token(Token = "0x60091F4")]
    double GetMaxValue(int axis, bool dataValue);

    [Token(Token = "0x60091F5")]
    void OnBeforeSerialize();

    [Token(Token = "0x60091F6")]
    void OnAfterDeserialize();

    [Token(Token = "0x60091F7")]
    void Update();
}
