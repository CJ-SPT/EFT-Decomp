// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.StencilShadowsStructure.SceneObjects;
using UnityEngine;

namespace RenderStackStructure.StencilShadowsStructure;

[Token(Token = "0x200014A")]
public class StencilShadows
    : IStencilShadows,
        IRenderStackObjectHost<StencilShadow>,
        IRenderStackObjectHost,
        IFeature,
        IRenderStackObjectHost<AnalyticSource>
{
    [Serializable]
    [Token(Token = "0x200014B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000A21")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000A22")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<StencilShadow> _003C_003E9__23_0;

        [Token(Token = "0x4000A23")]
        [FieldOffset(Offset = "0x10")]
        public static Predicate<AnalyticSource> _003C_003E9__23_1;

        [Token(Token = "0x4000A24")]
        [FieldOffset(Offset = "0x18")]
        public static Predicate<DynamicAnalyticSource> _003C_003E9__23_2;

        [Token(Token = "0x60008E9")]
        [Address(RVA = "0x4AE7750", Offset = "0x4AE6150", VA = "0x184AE7750")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E9 token=0x60008E9 RVA=0x4AE7750");
        }

        [Token(Token = "0x60008EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008EA token=0x60008EA RVA=0x6C2000");
        }

        [Token(Token = "0x60008EB")]
        [Address(RVA = "0x4AE77F0", Offset = "0x4AE61F0", VA = "0x184AE77F0")]
        internal bool _003CFlush_003Eb__23_0(StencilShadow shadow)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008EB token=0x60008EB RVA=0x4AE77F0");
        }

        [Token(Token = "0x60008EC")]
        [Address(RVA = "0x4AE78C0", Offset = "0x4AE62C0", VA = "0x184AE78C0")]
        internal bool _003CFlush_003Eb__23_1(AnalyticSource source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008EC token=0x60008EC RVA=0x4AE78C0");
        }

        [Token(Token = "0x60008ED")]
        [Address(RVA = "0x4AE7990", Offset = "0x4AE6390", VA = "0x184AE7990")]
        internal bool _003CFlush_003Eb__23_2(DynamicAnalyticSource source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008ED token=0x60008ED RVA=0x4AE7990");
        }
    }

    [Token(Token = "0x4000A17")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IComparer<StencilShadow> DrawOrder;

    [Token(Token = "0x4000A18")]
    [FieldOffset(Offset = "0x10")]
    private readonly StencilShadowsProfile _profile;

    [Token(Token = "0x4000A19")]
    [FieldOffset(Offset = "0x18")]
    private readonly Storage<StencilShadow> _shadows;

    [Token(Token = "0x4000A1A")]
    [FieldOffset(Offset = "0x20")]
    private readonly Storage<AnalyticSource> _sources;

    [Token(Token = "0x4000A1B")]
    [FieldOffset(Offset = "0x28")]
    private readonly Storage<DynamicAnalyticSource> _dynamicSources;

    [Token(Token = "0x4000A1C")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<StencilShadow> _sortedShadows;

    [Token(Token = "0x4000A1D")]
    [FieldOffset(Offset = "0x38")]
    private FastFrustumSearch _shadowSearch;

    [Token(Token = "0x4000A1E")]
    [FieldOffset(Offset = "0x40")]
    private FastFrustumSearch _analyticSearch;

    [Token(Token = "0x4000A1F")]
    [FieldOffset(Offset = "0x48")]
    private bool _areShadowsDirty;

    [Token(Token = "0x4000A20")]
    [FieldOffset(Offset = "0x49")]
    private bool _areSourcesDirty;

    [Token(Token = "0x60008D2")]
    [Address(RVA = "0x4AE4C70", Offset = "0x4AE3670", VA = "0x184AE4C70")]
    public StencilShadows(StencilShadowsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D2 token=0x60008D2 RVA=0x4AE4C70");
    }

    [Token(Token = "0x60008D3")]
    [Address(RVA = "0x4AE5080", Offset = "0x4AE3A80", VA = "0x184AE5080", Slot = "14")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D3 token=0x60008D3 RVA=0x4AE5080");
    }

    [Token(Token = "0x60008D4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D4 token=0x60008D4 RVA=0x6C2000");
    }

    [Token(Token = "0x60008D5")]
    [Address(RVA = "0x4AE50E0", Offset = "0x4AE3AE0", VA = "0x184AE50E0", Slot = "13")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D5 token=0x60008D5 RVA=0x4AE50E0");
    }

    [Token(Token = "0x60008D6")]
    [Address(RVA = "0x4AE5360", Offset = "0x4AE3D60", VA = "0x184AE5360", Slot = "4")]
    public void Register(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D6 token=0x60008D6 RVA=0x4AE5360");
    }

    [Token(Token = "0x60008D7")]
    [Address(RVA = "0x4AE5440", Offset = "0x4AE3E40", VA = "0x184AE5440", Slot = "5")]
    public void Unregister(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D7 token=0x60008D7 RVA=0x4AE5440");
    }

    [Token(Token = "0x60008D8")]
    [Address(RVA = "0x4AE54C0", Offset = "0x4AE3EC0", VA = "0x184AE54C0", Slot = "6")]
    public void Changed(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D8 token=0x60008D8 RVA=0x4AE54C0");
    }

    [Token(Token = "0x60008D9")]
    [Address(RVA = "0x4AE55D0", Offset = "0x4AE3FD0", VA = "0x184AE55D0")]
    private bool Contains(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D9 token=0x60008D9 RVA=0x4AE55D0");
    }

    [Token(Token = "0x60008DA")]
    [Address(RVA = "0x4AE5650", Offset = "0x4AE4050", VA = "0x184AE5650", Slot = "15")]
    public void Register(AnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008DA token=0x60008DA RVA=0x4AE5650");
    }

    [Token(Token = "0x60008DB")]
    [Address(RVA = "0x4AE5760", Offset = "0x4AE4160", VA = "0x184AE5760", Slot = "16")]
    public void Unregister(AnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008DB token=0x60008DB RVA=0x4AE5760");
    }

    [Token(Token = "0x60008DC")]
    [Address(RVA = "0x4AE5850", Offset = "0x4AE4250", VA = "0x184AE5850", Slot = "17")]
    public void Changed(AnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008DC token=0x60008DC RVA=0x4AE5850");
    }

    [Token(Token = "0x60008DD")]
    [Address(RVA = "0x4AE5A10", Offset = "0x4AE4410", VA = "0x184AE5A10")]
    private bool Contains(AnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008DD token=0x60008DD RVA=0x4AE5A10");
    }

    [Token(Token = "0x60008DE")]
    [Address(RVA = "0x4AE5B00", Offset = "0x4AE4500", VA = "0x184AE5B00", Slot = "8")]
    public void Collect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008DE token=0x60008DE RVA=0x4AE5B00");
    }

    [Token(Token = "0x60008DF")]
    [Address(RVA = "0x4AE5C40", Offset = "0x4AE4640", VA = "0x184AE5C40", Slot = "9")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008DF token=0x60008DF RVA=0x4AE5C40");
    }

    [Token(Token = "0x60008E0")]
    [Address(RVA = "0x4AE60F0", Offset = "0x4AE4AF0", VA = "0x184AE60F0")]
    private void ChangedShadow(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E0 token=0x60008E0 RVA=0x4AE60F0");
    }

    [Token(Token = "0x60008E1")]
    [Address(RVA = "0x4AE6170", Offset = "0x4AE4B70", VA = "0x184AE6170", Slot = "10")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E1 token=0x60008E1 RVA=0x4AE6170");
    }

    [Token(Token = "0x60008E2")]
    [Address(RVA = "0x4AE61F0", Offset = "0x4AE4BF0", VA = "0x184AE61F0")]
    internal void FindShadows(Plane[] planes, Vector3 position, List<StencilShadow> visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E2 token=0x60008E2 RVA=0x4AE61F0");
    }

    [Token(Token = "0x60008E3")]
    [Address(RVA = "0x4AE66F0", Offset = "0x4AE50F0", VA = "0x184AE66F0")]
    internal void FindSources(Plane[] planes, Vector3 position, List<AnalyticSource> visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E3 token=0x60008E3 RVA=0x4AE66F0");
    }

    [Token(Token = "0x60008E4")]
    [Address(RVA = "0x4AE6E40", Offset = "0x4AE5840", VA = "0x184AE6E40")]
    private static FastFrustumSearch Fill(FastFrustumSearch search, IReadOnlyList<StencilShadow> shadows)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E4 token=0x60008E4 RVA=0x4AE6E40");
    }

    [Token(Token = "0x60008E5")]
    [Address(RVA = "0x4AE7210", Offset = "0x4AE5C10", VA = "0x184AE7210")]
    private static FastFrustumSearch Fill(FastFrustumSearch search, IReadOnlyList<AnalyticSource> sources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E5 token=0x60008E5 RVA=0x4AE7210");
    }

    [Token(Token = "0x60008E6")]
    [Address(RVA = "0x4AE7570", Offset = "0x4AE5F70", VA = "0x184AE7570")]
    private static FastFrustumSearch Reset(FastFrustumSearch search, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E6 token=0x60008E6 RVA=0x4AE7570");
    }

    [Token(Token = "0x60008E7")]
    [Address(RVA = "0x4AE75D0", Offset = "0x4AE5FD0", VA = "0x184AE75D0")]
    private static int CompareDrawOrder(StencilShadow x, StencilShadow y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E7 token=0x60008E7 RVA=0x4AE75D0");
    }

    [Token(Token = "0x60008E8")]
    [Address(RVA = "0x4AE7650", Offset = "0x4AE6050", VA = "0x184AE7650")]
    static StencilShadows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E8 token=0x60008E8 RVA=0x4AE7650");
    }
}
