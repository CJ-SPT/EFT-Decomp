// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003A6")]
public class FeatureSet : IFeatureSet
{
    [Token(Token = "0x20003A7")]
    [CompilerGenerated]
    private sealed class _003CCreateRenderers_003Ed__12
        : IEnumerable<IFeatureRenderer>,
            IEnumerable,
            IEnumerator<IFeatureRenderer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4001888")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4001889")]
        [FieldOffset(Offset = "0x18")]
        private IFeatureRenderer _003C_003E2__current;

        [Token(Token = "0x400188A")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400188B")]
        [FieldOffset(Offset = "0x28")]
        public FeatureSet _003C_003E4__this;

        [Token(Token = "0x400188C")]
        [FieldOffset(Offset = "0x30")]
        private FeatureContext featureContext;

        [Token(Token = "0x400188D")]
        [FieldOffset(Offset = "0x38")]
        public FeatureContext _003C_003E3__featureContext;

        [Token(Token = "0x400188E")]
        [FieldOffset(Offset = "0x40")]
        private List<IFeature>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x17000916")]
        private IFeatureRenderer System_002ECollections_002EGeneric_002EIEnumerator_003CRenderStackStructure_002ECore_002EIFeatureRenderer_003E_002ECurrent
        {
            [Token(Token = "0x60018A2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A2 token=0x60018A2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000917")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60018A4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A4 token=0x60018A4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600189E")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CCreateRenderers_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189E token=0x600189E RVA=0x76B320");
        }

        [Token(Token = "0x600189F")]
        [Address(RVA = "0x4A77B80", Offset = "0x4A76580", VA = "0x184A77B80", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189F token=0x600189F RVA=0x4A77B80");
        }

        [Token(Token = "0x60018A0")]
        [Address(RVA = "0x4A77C50", Offset = "0x4A76650", VA = "0x184A77C50", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A0 token=0x60018A0 RVA=0x4A77C50");
        }

        [Token(Token = "0x60018A1")]
        [Address(RVA = "0x4A78010", Offset = "0x4A76A10", VA = "0x184A78010")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A1 token=0x60018A1 RVA=0x4A78010");
        }

        [Token(Token = "0x60018A3")]
        [Address(RVA = "0x4A78060", Offset = "0x4A76A60", VA = "0x184A78060", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A3 token=0x60018A3 RVA=0x4A78060");
        }

        [Token(Token = "0x60018A5")]
        [Address(RVA = "0x4A780A0", Offset = "0x4A76AA0", VA = "0x184A780A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IFeatureRenderer> System_002ECollections_002EGeneric_002EIEnumerable_003CRenderStackStructure_002ECore_002EIFeatureRenderer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A5 token=0x60018A5 RVA=0x4A780A0");
        }

        [Token(Token = "0x60018A6")]
        [Address(RVA = "0x4A780A0", Offset = "0x4A76AA0", VA = "0x184A780A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A6 token=0x60018A6 RVA=0x4A780A0");
        }
    }

    [Token(Token = "0x4001885")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<IFeature> _features;

    [Token(Token = "0x4001886")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<Type, IFeature> _cache;

    [Token(Token = "0x4001887")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<IFeature, FeatureProfileBase> _profileMap;

    [Token(Token = "0x17000915")]
    public static string FeaturesName
    {
        [Token(Token = "0x6001895")]
        [Address(RVA = "0x4A76A40", Offset = "0x4A75440", VA = "0x184A76A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001895 token=0x6001895 RVA=0x4A76A40"); }
    }

    [Token(Token = "0x6001896")]
    [Address(RVA = "0x4A76A80", Offset = "0x4A75480", VA = "0x184A76A80")]
    public FeatureSet(IEnumerable<FeatureProfileBase> profiles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001896 token=0x6001896 RVA=0x4A76A80");
    }

    [Token(Token = "0x6001897")]
    public T Get<T>()
        where T : class, IFeature
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001897 token=0x6001897 RVA=unavailable");
    }

    [Token(Token = "0x6001898")]
    [Address(RVA = "0x4A76F10", Offset = "0x4A75910", VA = "0x184A76F10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001898 token=0x6001898 RVA=0x4A76F10");
    }

    [Token(Token = "0x6001899")]
    [Address(RVA = "0x4A771A0", Offset = "0x4A75BA0", VA = "0x184A771A0")]
    public void Initialize(ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001899 token=0x6001899 RVA=0x4A771A0");
    }

    [Token(Token = "0x600189A")]
    [Address(RVA = "0x4A77510", Offset = "0x4A75F10", VA = "0x184A77510")]
    public void FlushObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189A token=0x600189A RVA=0x4A77510");
    }

    [Token(Token = "0x600189B")]
    [Address(RVA = "0x4A77690", Offset = "0x4A76090", VA = "0x184A77690")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189B token=0x600189B RVA=0x4A77690");
    }

    [Token(Token = "0x600189C")]
    [Address(RVA = "0x4A77880", Offset = "0x4A76280", VA = "0x184A77880")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189C token=0x600189C RVA=0x4A77880");
    }

    [Token(Token = "0x600189D")]
    [Address(RVA = "0x4A77A70", Offset = "0x4A76470", VA = "0x184A77A70")]
    [IteratorStateMachine(typeof(_003CCreateRenderers_003Ed__12))]
    public IEnumerable<IFeatureRenderer> CreateRenderers(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189D token=0x600189D RVA=0x4A77A70");
    }
}
