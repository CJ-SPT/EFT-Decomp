// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001683")]
public interface IInternalUse
{
    [Token(Token = "0x1700156D")]
    CategoryLabels CategoryLabels
    {
        [Token(Token = "0x60091D6")]
        get;
        [Token(Token = "0x60091D7")]
        set;
    }

    [Token(Token = "0x1700156E")]
    ItemLabels ItemLabels
    {
        [Token(Token = "0x60091D8")]
        get;
        [Token(Token = "0x60091D9")]
        set;
    }

    [Token(Token = "0x1700156F")]
    GroupLabels GroupLabels
    {
        [Token(Token = "0x60091DA")]
        get;
        [Token(Token = "0x60091DB")]
        set;
    }

    [Token(Token = "0x17001570")]
    HorizontalAxis HorizontalAxis
    {
        [Token(Token = "0x60091DC")]
        get;
        [Token(Token = "0x60091DD")]
        set;
    }

    [Token(Token = "0x17001571")]
    VerticalAxis VerticalAxis
    {
        [Token(Token = "0x60091DE")]
        get;
        [Token(Token = "0x60091DF")]
        set;
    }

    [Token(Token = "0x17001572")]
    Camera InternalTextCamera
    {
        [Token(Token = "0x60091E0")]
        get;
    }

    [Token(Token = "0x17001573")]
    float InternalTextIdleDistance
    {
        [Token(Token = "0x60091E1")]
        get;
    }

    [Token(Token = "0x17001574")]
    TextController InternalTextController
    {
        [Token(Token = "0x60091E2")]
        get;
    }

    [Token(Token = "0x17001575")]
    float InternalTotalWidth
    {
        [Token(Token = "0x60091EA")]
        get;
    }

    [Token(Token = "0x17001576")]
    float InternalTotalDepth
    {
        [Token(Token = "0x60091EB")]
        get;
    }

    [Token(Token = "0x17001577")]
    float InternalTotalHeight
    {
        [Token(Token = "0x60091EC")]
        get;
    }

    [Token(Token = "0x17001578")]
    bool InternalSupportsItemLabels
    {
        [Token(Token = "0x60091ED")]
        get;
    }

    [Token(Token = "0x17001579")]
    bool InternalSupportsCategoryLables
    {
        [Token(Token = "0x60091EE")]
        get;
    }

    [Token(Token = "0x1700157A")]
    bool InternalSupportsGroupLabels
    {
        [Token(Token = "0x60091EF")]
        get;
    }

    [Token(Token = "0x1700157B")]
    bool HideHierarchy
    {
        [Token(Token = "0x60091F2")]
        get;
    }

    [Token(Token = "0x1400017B")]
    event Action Generated;

    [Token(Token = "0x60091E3")]
    bool InternalHasValues(AxisBase axis);

    [Token(Token = "0x60091E4")]
    double InternalMaxValue(AxisBase axis);

    [Token(Token = "0x60091E5")]
    double InternalMinValue(AxisBase axis);

    [Token(Token = "0x60091E6")]
    void InternalItemSelected(object userData);

    [Token(Token = "0x60091E7")]
    void InternalItemLeave(object userData);

    [Token(Token = "0x60091E8")]
    void InternalItemHovered(object userData);

    [Token(Token = "0x60091E9")]
    void CallOnValidate();
}
