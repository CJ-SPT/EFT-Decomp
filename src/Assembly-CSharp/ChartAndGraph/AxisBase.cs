// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace ChartAndGraph;

[Token(Token = "0x2001645")]
public abstract class AxisBase : ChartSettingItemBase, ISerializationCallbackReceiver
{
    [Token(Token = "0x2001646")]
    internal class TextData
    {
        [Token(Token = "0x400859F")]
        [FieldOffset(Offset = "0x10")]
        public ChartDivisionInfo info;

        [Token(Token = "0x40085A0")]
        [FieldOffset(Offset = "0x18")]
        public float interp;

        [Token(Token = "0x40085A1")]
        [FieldOffset(Offset = "0x1C")]
        public int fractionDigits;

        [Token(Token = "0x6008F49")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TextData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F49 token=0x6008F49 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001647")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x40085A2")]
        [FieldOffset(Offset = "0x10")]
        public double startValue;

        [Token(Token = "0x40085A3")]
        [FieldOffset(Offset = "0x18")]
        public double range;

        [Token(Token = "0x40085A4")]
        [FieldOffset(Offset = "0x20")]
        public double parentSize;

        [Token(Token = "0x6008F4A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F4A token=0x6008F4A RVA=0x6C2000");
        }

        [Token(Token = "0x6008F4B")]
        [Address(RVA = "0x24904B0", Offset = "0x248EEB0", VA = "0x1824904B0")]
        internal double _003CDrawDivisions_003Eb__0(double x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F4B token=0x6008F4B RVA=0x24904B0");
        }
    }

    [Token(Token = "0x4008598")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool SimpleView;

    [Token(Token = "0x4008599")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Tooltip(
        "the format of the axis labels. This can be either a number, time or date time. If the selected value is either DateTime or Time , user ChartDateUtillity to convert dates to double values that can be set to the graph"
    )]
    private AxisFormat format;

    [Token(Token = "0x400859A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Tooltip("the depth of the axis reltive to the chart position")]
    private AutoFloat depth;

    [Token(Token = "0x400859B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Tooltip("The main divisions of the chart axis")]
    [FormerlySerializedAs("MainDivisions")]
    private ChartMainDivisionInfo mainDivisions;

    [Token(Token = "0x400859C")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Tooltip("The sub divisions of each main division")]
    [FormerlySerializedAs("SubDivisions")]
    private ChartSubDivisionInfo subDivisions;

    [Token(Token = "0x400859D")]
    [FieldOffset(Offset = "0x58")]
    private Dictionary<double, string> mFormats;

    [Token(Token = "0x400859E")]
    [FieldOffset(Offset = "0x60")]
    private List<double> mTmpToRemove;

    [Token(Token = "0x170014EE")]
    public AxisFormat Format
    {
        [Token(Token = "0x6008F37")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x06008F37 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.format;
        }
        [Token(Token = "0x6008F38")]
        [Address(RVA = "0x248E040", Offset = "0x248CA40", VA = "0x18248E040")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F38 token=0x6008F38 RVA=0x248E040"); }
    }

    [Token(Token = "0x170014EF")]
    public AutoFloat Depth
    {
        [Token(Token = "0x6008F39")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F39 token=0x6008F39 RVA=0x7397A0"); }
        [Token(Token = "0x6008F3A")]
        [Address(RVA = "0x248E060", Offset = "0x248CA60", VA = "0x18248E060")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F3A token=0x6008F3A RVA=0x248E060"); }
    }

    [Token(Token = "0x170014F0")]
    public ChartDivisionInfo MainDivisions
    {
        [Token(Token = "0x6008F3B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F3B token=0x6008F3B RVA=0x718780"); }
    }

    [Token(Token = "0x170014F1")]
    public ChartDivisionInfo SubDivisions
    {
        [Token(Token = "0x6008F3C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F3C token=0x6008F3C RVA=0x7226E0"); }
    }

    [Token(Token = "0x6008F3D")]
    [Address(RVA = "0x248E080", Offset = "0x248CA80", VA = "0x18248E080")]
    public AxisBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F3D token=0x6008F3D RVA=0x248E080");
    }

    [Token(Token = "0x6008F3E")]
    [Address(RVA = "0x248E4C0", Offset = "0x248CEC0", VA = "0x18248E4C0")]
    private void AddInnerItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F3E token=0x6008F3E RVA=0x248E4C0");
    }

    [Token(Token = "0x6008F3F")]
    [Address(RVA = "0x248E4F0", Offset = "0x248CEF0", VA = "0x18248E4F0")]
    public void ValidateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F3F token=0x6008F3F RVA=0x248E4F0");
    }

    [Token(Token = "0x6008F40")]
    [Address(RVA = "0x248E530", Offset = "0x248CF30", VA = "0x18248E530")]
    private void GetStartEnd(AnyChart parent, ChartOrientation orientation, float total, out float start, out float end)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F40 token=0x6008F40 RVA=0x248E530");
    }

    [Token(Token = "0x6008F41")]
    [Address(RVA = "0x248E550", Offset = "0x248CF50", VA = "0x18248E550")]
    private void SetMeshUv(IChartMesh mesh, float length, float offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F41 token=0x6008F41 RVA=0x248E550");
    }

    [Token(Token = "0x6008F42")]
    [Address(RVA = "0x248E5E0", Offset = "0x248CFE0", VA = "0x18248E5E0")]
    private void DrawDivisions(
        double scrollOffset,
        AnyChart parent,
        Transform parentTransform,
        ChartDivisionInfo info,
        IChartMesh mesh,
        int group,
        ChartOrientation orientation,
        double gap,
        bool oppositeSide,
        double mainGap
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F42 token=0x6008F42 RVA=0x248E5E0");
    }

    [Token(Token = "0x6008F43")]
    [Address(RVA = "0x248FD10", Offset = "0x248E710", VA = "0x18248FD10")]
    private void GetDirectionVectors(
        AnyChart parent,
        ChartDivisionInfo info,
        ChartOrientation orientation,
        float scrollOffset,
        bool oppositeSide,
        out DoubleVector3 startPosition,
        out DoubleVector3 lengthDirection,
        out DoubleVector3 advanceDirection
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F43 token=0x6008F43 RVA=0x248FD10");
    }

    [Token(Token = "0x6008F44")]
    [Address(RVA = "0x248FED0", Offset = "0x248E8D0", VA = "0x18248FED0")]
    internal void AddSubdivisionToChartMesh(
        double scrollOffset,
        AnyChart parent,
        Transform parentTransform,
        IChartMesh mesh,
        ChartOrientation orientation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F44 token=0x6008F44 RVA=0x248FED0");
    }

    [Token(Token = "0x6008F45")]
    [Address(RVA = "0x2490150", Offset = "0x248EB50", VA = "0x182490150")]
    private double? GetMainGap(AnyChart parent, double range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F45 token=0x6008F45 RVA=0x2490150");
    }

    [Token(Token = "0x6008F46")]
    [Address(RVA = "0x2490240", Offset = "0x248EC40", VA = "0x182490240")]
    internal void AddMainDivisionToChartMesh(
        double scrollOffset,
        AnyChart parent,
        Transform parentTransform,
        IChartMesh mesh,
        ChartOrientation orientation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F46 token=0x6008F46 RVA=0x2490240");
    }

    [Token(Token = "0x6008F47")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F47 token=0x6008F47 RVA=0x6C2000");
    }

    [Token(Token = "0x6008F48")]
    [Address(RVA = "0x248E4C0", Offset = "0x248CEC0", VA = "0x18248E4C0", Slot = "17")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F48 token=0x6008F48 RVA=0x248E4C0");
    }
}
