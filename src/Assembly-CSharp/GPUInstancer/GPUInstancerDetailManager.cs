// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200134F")]
public class GPUInstancerDetailManager : GPUInstancerTerrainManager
{
    [Token(Token = "0x2001350")]
    [CompilerGenerated]
    private sealed class _003CFillCellsDetailData_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GPUInstancerDetailManager _003C_003E4__this;

        [Token(Token = "0x40076AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Terrain terrain;

        [Token(Token = "0x40076B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x170012AB")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D5D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D5D token=0x6007D5D RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012AC")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D5F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D5F token=0x6007D5F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D5A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFillCellsDetailData_003Ed__40(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D5A token=0x6007D5A RVA=0x6C2010");
        }

        [Token(Token = "0x6007D5B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D5B token=0x6007D5B RVA=0x6C2000");
        }

        [Token(Token = "0x6007D5C")]
        [Address(RVA = "0x22E7240", Offset = "0x22E5C40", VA = "0x1822E7240", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D5C token=0x6007D5C RVA=0x22E7240");
        }

        [Token(Token = "0x6007D5E")]
        [Address(RVA = "0x22E7C20", Offset = "0x22E6620", VA = "0x1822E7C20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D5E token=0x6007D5E RVA=0x22E7C20");
        }
    }

    [Token(Token = "0x2001351")]
    [CompilerGenerated]
    private sealed class _003CFillCellsDetailDataCoroutine_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Vector4 coord;

        [Token(Token = "0x40076B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public GPUInstancerDetailManager _003C_003E4__this;

        [Token(Token = "0x40076B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003CstartX_003E5__2;

        [Token(Token = "0x40076B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private int _003CendX_003E5__3;

        [Token(Token = "0x40076B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003CendZ_003E5__4;

        [Token(Token = "0x40076B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private int _003CheightMapSize_003E5__5;

        [Token(Token = "0x40076B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003Cz_003E5__6;

        [Token(Token = "0x40076BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private int _003Cx_003E5__7;

        [Token(Token = "0x170012AD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D63")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D63 token=0x6007D63 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012AE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D65")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D65 token=0x6007D65 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D60")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFillCellsDetailDataCoroutine_003Ed__42(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D60 token=0x6007D60 RVA=0x6C2010");
        }

        [Token(Token = "0x6007D61")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D61 token=0x6007D61 RVA=0x6C2000");
        }

        [Token(Token = "0x6007D62")]
        [Address(RVA = "0x22E7C60", Offset = "0x22E6660", VA = "0x1822E7C60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D62 token=0x6007D62 RVA=0x22E7C60");
        }

        [Token(Token = "0x6007D64")]
        [Address(RVA = "0x22E8180", Offset = "0x22E6B80", VA = "0x1822E8180", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D64 token=0x6007D64 RVA=0x22E8180");
        }
    }

    [Token(Token = "0x2001352")]
    [CompilerGenerated]
    private sealed class _003CGenerateVisibilityBufferFromActiveCellsCoroutine_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GPUInstancerDetailManager _003C_003E4__this;

        [Token(Token = "0x40076BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private List<GPUInstancerRuntimeData> _003CruntimeDatas_003E5__2;

        [Token(Token = "0x40076BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CtotalCount_003E5__3;

        [Token(Token = "0x40076C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private int _003Clastbreak_003E5__4;

        [Token(Token = "0x40076C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003Cr_003E5__5;

        [Token(Token = "0x40076C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private GPUInstancerRuntimeData _003Crd_003E5__6;

        [Token(Token = "0x40076C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003CstartIndex_003E5__7;

        [Token(Token = "0x40076C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private int _003Cc_003E5__8;

        [Token(Token = "0x40076C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private GPUInstancerDetailCell _003CdetailCell_003E5__9;

        [Token(Token = "0x40076C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private int _003Ci_003E5__10;

        [Token(Token = "0x170012AF")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D69")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D69 token=0x6007D69 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012B0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D6B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D6B token=0x6007D6B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D66")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CGenerateVisibilityBufferFromActiveCellsCoroutine_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D66 token=0x6007D66 RVA=0x6C2010");
        }

        [Token(Token = "0x6007D67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D67 token=0x6007D67 RVA=0x6C2000");
        }

        [Token(Token = "0x6007D68")]
        [Address(RVA = "0x22E81C0", Offset = "0x22E6BC0", VA = "0x1822E81C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D68 token=0x6007D68 RVA=0x22E81C0");
        }

        [Token(Token = "0x6007D6A")]
        [Address(RVA = "0x22E8D50", Offset = "0x22E7750", VA = "0x1822E8D50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D6A token=0x6007D6A RVA=0x22E8D50");
        }
    }

    [Token(Token = "0x2001353")]
    [CompilerGenerated]
    private sealed class _003CIE_UpdateNormalMap_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GPUInstancerDetailManager _003C_003E4__this;

        [Token(Token = "0x170012B1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D6F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D6F token=0x6007D6F RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012B2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D71")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D71 token=0x6007D71 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D6C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CIE_UpdateNormalMap_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D6C token=0x6007D6C RVA=0x6C2010");
        }

        [Token(Token = "0x6007D6D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D6D token=0x6007D6D RVA=0x6C2000");
        }

        [Token(Token = "0x6007D6E")]
        [Address(RVA = "0x22E8D90", Offset = "0x22E7790", VA = "0x1822E8D90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D6E token=0x6007D6E RVA=0x22E8D90");
        }

        [Token(Token = "0x6007D70")]
        [Address(RVA = "0x22E9010", Offset = "0x22E7A10", VA = "0x1822E9010", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D70 token=0x6007D70 RVA=0x22E9010");
        }
    }

    [Token(Token = "0x2001354")]
    [CompilerGenerated]
    private sealed class _003CMergeVisibilityBufferFromActiveCellsCoroutine_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GPUInstancerDetailManager _003C_003E4__this;

        [Token(Token = "0x170012B3")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D75")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D75 token=0x6007D75 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012B4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D77")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D77 token=0x6007D77 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D72")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMergeVisibilityBufferFromActiveCellsCoroutine_003Ed__29(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D72 token=0x6007D72 RVA=0x6C2010");
        }

        [Token(Token = "0x6007D73")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D73 token=0x6007D73 RVA=0x6C2000");
        }

        [Token(Token = "0x6007D74")]
        [Address(RVA = "0x22E9050", Offset = "0x22E7A50", VA = "0x1822E9050", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D74 token=0x6007D74 RVA=0x22E9050");
        }

        [Token(Token = "0x6007D76")]
        [Address(RVA = "0x22E9CC0", Offset = "0x22E86C0", VA = "0x1822E9CC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D76 token=0x6007D76 RVA=0x22E9CC0");
        }
    }

    [Token(Token = "0x2001355")]
    [CompilerGenerated]
    private sealed class _003CSetInstanceDataForDetailCells_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData;

        [Token(Token = "0x40076D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GPUInstancerDetailManager _003C_003E4__this;

        [Token(Token = "0x40076D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<GPUInstancerPrototype> prototypeList;

        [Token(Token = "0x40076D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int heightMapSize;

        [Token(Token = "0x40076D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public int heightmapResolution;

        [Token(Token = "0x40076D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Vector3 terrainSize;

        [Token(Token = "0x40076D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public GPUInstancerTerrainSettings terrainSettings;

        [Token(Token = "0x40076D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Action callback;

        [Token(Token = "0x40076D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private int _003CtotalCreated_003E5__2;

        [Token(Token = "0x40076D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private List<GPUInstancerCell>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x40076D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private GPUInstancerDetailCell _003Ccell_003E5__4;

        [Token(Token = "0x40076DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private int _003Ci_003E5__5;

        [Token(Token = "0x170012B5")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D7C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D7C token=0x6007D7C RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012B6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D7E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D7E token=0x6007D7E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D78")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetInstanceDataForDetailCells_003Ed__33(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D78 token=0x6007D78 RVA=0x6C2010");
        }

        [Token(Token = "0x6007D79")]
        [Address(RVA = "0x22E9D00", Offset = "0x22E8700", VA = "0x1822E9D00", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D79 token=0x6007D79 RVA=0x22E9D00");
        }

        [Token(Token = "0x6007D7A")]
        [Address(RVA = "0x22E9DD0", Offset = "0x22E87D0", VA = "0x1822E9DD0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D7A token=0x6007D7A RVA=0x22E9DD0");
        }

        [Token(Token = "0x6007D7B")]
        [Address(RVA = "0x22EA730", Offset = "0x22E9130", VA = "0x1822EA730")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D7B token=0x6007D7B RVA=0x22EA730");
        }

        [Token(Token = "0x6007D7D")]
        [Address(RVA = "0x22EA780", Offset = "0x22E9180", VA = "0x1822EA780", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D7D token=0x6007D7D RVA=0x22EA780");
        }
    }

    [Token(Token = "0x40076A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public int detailLayer;

    [Token(Token = "0x40076A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    public bool runInThreads;

    [Token(Token = "0x40076A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE5")]
    public bool doRefresh;

    [Token(Token = "0x40076A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static ComputeShader _grassInstantiationComputeShader;

    [Token(Token = "0x40076A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private ComputeBuffer _generatingVisibilityBuffer;

    [Token(Token = "0x40076A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _triggerEvent;

    [Token(Token = "0x40076A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private ComputeBuffer counterBuffer;

    [Token(Token = "0x40076A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private int[] counterData;

    [Token(Token = "0x40076A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public float[,] threadHeightMapData;

    [Token(Token = "0x40076A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public List<int[,]> threadDetailMapData;

    [Token(Token = "0x40076AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public int threadHeightResolution;

    [Token(Token = "0x40076AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    private float sum;

    [Token(Token = "0x6007D35")]
    [Address(RVA = "0x22DF480", Offset = "0x22DDE80", VA = "0x1822DF480", Slot = "5")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D35 token=0x6007D35 RVA=0x22DF480");
    }

    [Token(Token = "0x6007D36")]
    [Address(RVA = "0x22DF8B0", Offset = "0x22DE2B0", VA = "0x1822DF8B0")]
    private void UpdateTerrainNormal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D36 token=0x6007D36 RVA=0x22DF8B0");
    }

    [Token(Token = "0x6007D37")]
    [Address(RVA = "0x22DF960", Offset = "0x22DE360", VA = "0x1822DF960")]
    [IteratorStateMachine(typeof(_003CIE_UpdateNormalMap_003Ed__10))]
    private IEnumerator IE_UpdateNormalMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D37 token=0x6007D37 RVA=0x22DF960");
    }

    [Token(Token = "0x6007D38")]
    [Address(RVA = "0x22DFA00", Offset = "0x22DE400", VA = "0x1822DFA00", Slot = "10")]
    public override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D38 token=0x6007D38 RVA=0x22DFA00");
    }

    [Token(Token = "0x6007D39")]
    [Address(RVA = "0x22DFB10", Offset = "0x22DE510", VA = "0x1822DFB10", Slot = "8")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D39 token=0x6007D39 RVA=0x22DFB10");
    }

    [Token(Token = "0x6007D3A")]
    [Address(RVA = "0x22DFBF0", Offset = "0x22DE5F0", VA = "0x1822DFBF0", Slot = "11")]
    public override void ClearInstancingData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D3A token=0x6007D3A RVA=0x22DFBF0");
    }

    [Token(Token = "0x6007D3B")]
    [Address(RVA = "0x22DFE00", Offset = "0x22DE800", VA = "0x1822DFE00", Slot = "12")]
    public override void GeneratePrototypes(bool forceNew = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D3B token=0x6007D3B RVA=0x22DFE00");
    }

    [Token(Token = "0x6007D3C")]
    [Address(RVA = "0x22E0080", Offset = "0x22DEA80", VA = "0x1822E0080", Slot = "13")]
    public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D3C token=0x6007D3C RVA=0x22E0080");
    }

    [Token(Token = "0x6007D3D")]
    [Address(RVA = "0x22E0360", Offset = "0x22DED60", VA = "0x1822E0360", Slot = "15")]
    public override void UpdateSpatialPartitioningCells(GPUInstancerCameraData renderingCameraData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D3D token=0x6007D3D RVA=0x22E0360");
    }

    [Token(Token = "0x6007D3E")]
    [Address(RVA = "0x22E0670", Offset = "0x22DF070", VA = "0x1822E0670", Slot = "16")]
    public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D3E token=0x6007D3E RVA=0x22E0670");
    }

    [Token(Token = "0x6007D3F")]
    [Address(RVA = "0x22E1160", Offset = "0x22DFB60", VA = "0x1822E1160", Slot = "17")]
    public override void RemoveInstancesInsideBounds(Bounds bounds, float offset, [Optional] List<GPUInstancerPrototype> prototypeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D3F token=0x6007D3F RVA=0x22E1160");
    }

    [Token(Token = "0x6007D40")]
    [Address(RVA = "0x22E1A60", Offset = "0x22E0460", VA = "0x1822E1A60", Slot = "18")]
    public override void RemoveInstancesInsideCollider(
        Collider collider,
        float offset,
        [Optional] List<GPUInstancerPrototype> prototypeFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D40 token=0x6007D40 RVA=0x22E1A60");
    }

    [Token(Token = "0x6007D41")]
    [Address(RVA = "0x22E29A0", Offset = "0x22E13A0", VA = "0x1822E29A0", Slot = "19")]
    public override void SetGlobalPositionOffset(Vector3 offsetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D41 token=0x6007D41 RVA=0x22E29A0");
    }

    [Token(Token = "0x6007D42")]
    [Address(RVA = "0x22E3250", Offset = "0x22E1C50", VA = "0x1822E3250")]
    private static int FixBounds(int value, int max, int failValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D42 token=0x6007D42 RVA=0x22E3250");
    }

    [Token(Token = "0x6007D43")]
    [Address(RVA = "0x22E3260", Offset = "0x22E1C60", VA = "0x1822E3260")]
    public static Matrix4x4[] GetInstanceDataForDetailPrototype(
        GPUInstancerDetailPrototype detailPrototype,
        int[] detailMap,
        float[] heightMapData,
        int detailMapSize,
        int heightMapSize,
        int detailResolution,
        int heightResolution,
        Vector3 startPosition,
        Vector3 terrainSize,
        int instanceCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D43 token=0x6007D43 RVA=0x22E3260");
    }

    [Token(Token = "0x6007D44")]
    [Address(RVA = "0x22E3C70", Offset = "0x22E2670", VA = "0x1822E3C70")]
    private Matrix4x4[] GetInstanceDataForDetailPrototypeWithComputeShader(
        GPUInstancerDetailPrototype detailPrototype,
        int[] detailMap,
        float[] heightMapData,
        int heightMapSize,
        int heightResolution,
        Vector3 startPosition,
        Vector3 terrainSize,
        int instanceCount,
        ComputeShader grassInstantiationComputeShader,
        GPUInstancerTerrainSettings terrainSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D44 token=0x6007D44 RVA=0x22E3C70");
    }

    [Token(Token = "0x6007D45")]
    [Address(RVA = "0x22E4150", Offset = "0x22E2B50", VA = "0x1822E4150")]
    private ComputeBuffer GetComputeBufferForDetailPrototypeWithComputeShader(
        GPUInstancerDetailPrototype detailPrototype,
        int heightMapSize,
        int heightResolution,
        Vector3 startPosition,
        Vector3 terrainSize,
        int instanceCount,
        ComputeShader grassInstantiationComputeShader,
        GPUInstancerTerrainSettings terrainSettings,
        ComputeBuffer heightMapBuffer,
        ComputeBuffer detailMapBuffer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D45 token=0x6007D45 RVA=0x22E4150");
    }

    [Token(Token = "0x6007D46")]
    [Address(RVA = "0x22E44F0", Offset = "0x22E2EF0", VA = "0x1822E44F0")]
    private void DispatchDetailComputeShader(
        ComputeShader grassComputeShader,
        int grassInstantiationComputeKernelId,
        ComputeBuffer visibilityBuffer,
        ComputeBuffer detailMapBuffer,
        ComputeBuffer heightMapBuffer,
        Vector4 detailAndHeightMapSize,
        Vector3 startPosition,
        Vector3 terrainSize,
        float detailResolution,
        int heightResolution,
        Vector4 detailScale,
        Texture healthyDryNoiseTexture,
        float noiseSpread,
        EntityId entityId,
        float detailDensity,
        float detailTerrainNormal
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D46 token=0x6007D46 RVA=0x22E44F0");
    }

    [Token(Token = "0x6007D47")]
    [Address(RVA = "0x22E4C00", Offset = "0x22E3600", VA = "0x1822E4C00")]
    private void StartCoroutineAlt(IEnumerator routine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D47 token=0x6007D47 RVA=0x22E4C00");
    }

    [Token(Token = "0x6007D48")]
    [Address(RVA = "0x22E4D50", Offset = "0x22E3750", VA = "0x1822E4D50", Slot = "14")]
    public override void InitializeSpatialPartitioning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D48 token=0x6007D48 RVA=0x22E4D50");
    }

    [Token(Token = "0x6007D49")]
    [Address(RVA = "0x22E5060", Offset = "0x22E3A60", VA = "0x1822E5060")]
    [IteratorStateMachine(typeof(_003CGenerateVisibilityBufferFromActiveCellsCoroutine_003Ed__28))]
    private IEnumerator GenerateVisibilityBufferFromActiveCellsCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D49 token=0x6007D49 RVA=0x22E5060");
    }

    [Token(Token = "0x6007D4A")]
    [Address(RVA = "0x22E5100", Offset = "0x22E3B00", VA = "0x1822E5100")]
    [IteratorStateMachine(typeof(_003CMergeVisibilityBufferFromActiveCellsCoroutine_003Ed__29))]
    private IEnumerator MergeVisibilityBufferFromActiveCellsCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D4A token=0x6007D4A RVA=0x22E5100");
    }

    [Token(Token = "0x6007D4B")]
    [Address(RVA = "0x22E51A0", Offset = "0x22E3BA0", VA = "0x1822E51A0")]
    private void GenerateCellsInstanceDataFromTerrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D4B token=0x6007D4B RVA=0x22E51A0");
    }

    [Token(Token = "0x6007D4C")]
    [Address(RVA = "0x22E53C0", Offset = "0x22E3DC0", VA = "0x1822E53C0")]
    public void FillCellsDetailDataCallBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D4C token=0x6007D4C RVA=0x22E53C0");
    }

    [Token(Token = "0x6007D4D")]
    [Address(RVA = "0x22E5700", Offset = "0x22E4100", VA = "0x1822E5700")]
    private void SetInstanceDataForDetailCellsCallback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D4D token=0x6007D4D RVA=0x22E5700");
    }

    [Token(Token = "0x6007D4E")]
    [Address(RVA = "0x22E58E0", Offset = "0x22E42E0", VA = "0x1822E58E0")]
    [IteratorStateMachine(typeof(_003CSetInstanceDataForDetailCells_003Ed__33))]
    private IEnumerator SetInstanceDataForDetailCells(
        GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData,
        List<GPUInstancerPrototype> prototypeList,
        int heightMapSize,
        int heightmapResolution,
        Vector3 terrainSize,
        GPUInstancerTerrainSettings terrainSettings,
        Action callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D4E token=0x6007D4E RVA=0x22E58E0");
    }

    [Token(Token = "0x6007D4F")]
    [Address(RVA = "0x22E5B20", Offset = "0x22E4520", VA = "0x1822E5B20")]
    private int[,] RescaleTerrainDetailMap(int layer, float density, int resizeCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D4F token=0x6007D4F RVA=0x22E5B20");
    }

    [Token(Token = "0x6007D50")]
    [Address(RVA = "0x22E5C20", Offset = "0x22E4620", VA = "0x1822E5C20")]
    private int[,] RescaleDetailMap(int[,] map, float density)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D50 token=0x6007D50 RVA=0x22E5C20");
    }

    [Token(Token = "0x6007D51")]
    [Address(RVA = "0x22E6070", Offset = "0x22E4A70", VA = "0x1822E6070")]
    [IteratorStateMachine(typeof(_003CFillCellsDetailData_003Ed__40))]
    public IEnumerator FillCellsDetailData(Terrain terrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D51 token=0x6007D51 RVA=0x22E6070");
    }

    [Token(Token = "0x6007D52")]
    [Address(RVA = "0x22E6170", Offset = "0x22E4B70", VA = "0x1822E6170")]
    public void FillCellsDetailDataThread(object parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D52 token=0x6007D52 RVA=0x22E6170");
    }

    [Token(Token = "0x6007D53")]
    [Address(RVA = "0x22E67C0", Offset = "0x22E51C0", VA = "0x1822E67C0")]
    [IteratorStateMachine(typeof(_003CFillCellsDetailDataCoroutine_003Ed__42))]
    public IEnumerator FillCellsDetailDataCoroutine(Vector4 coord)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D53 token=0x6007D53 RVA=0x22E67C0");
    }

    [Token(Token = "0x6007D54")]
    [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
    public void SetDetailMapData(List<int[,]> detailMapData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D54 token=0x6007D54 RVA=0x7230F0");
    }

    [Token(Token = "0x6007D55")]
    [Address(RVA = "0x22E6870", Offset = "0x22E5270", VA = "0x1822E6870")]
    public int[,] GetDetailLayer(int layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D55 token=0x6007D55 RVA=0x22E6870");
    }

    [Token(Token = "0x6007D56")]
    [Address(RVA = "0x22E6CC0", Offset = "0x22E56C0", VA = "0x1822E6CC0")]
    public List<int[,]> GetDetailMapData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D56 token=0x6007D56 RVA=0x22E6CC0");
    }

    [Token(Token = "0x6007D57")]
    [Address(RVA = "0x22E6EC0", Offset = "0x22E58C0", VA = "0x1822E6EC0")]
    private int[,] ConvertArray(int[] array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D57 token=0x6007D57 RVA=0x22E6EC0");
    }

    [Token(Token = "0x6007D58")]
    [Address(RVA = "0x22E7030", Offset = "0x22E5A30", VA = "0x1822E7030")]
    private int[] ConvertArray(int[,] array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D58 token=0x6007D58 RVA=0x22E7030");
    }

    [Token(Token = "0x6007D59")]
    [Address(RVA = "0x22E7160", Offset = "0x22E5B60", VA = "0x1822E7160")]
    public GPUInstancerDetailManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D59 token=0x6007D59 RVA=0x22E7160");
    }
}
