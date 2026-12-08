// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001130")]
public class AudioBakeDataReader
{
    [Token(Token = "0x2001131")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400694D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AudioBakeDataReader _003C_003E4__this;

        [Token(Token = "0x400694E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string pathToLoad;

        [Token(Token = "0x400694F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<Exception> onError;

        [Token(Token = "0x6007140")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007140 token=0x6007140 RVA=0x6C2000");
        }

        [Token(Token = "0x6007141")]
        [Address(RVA = "0x21CF3E0", Offset = "0x21CDDE0", VA = "0x1821CF3E0")]
        internal void _003CReadAndWriteToDataContainerCoroutine_003Eg__HandleError_007C0(Exception ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007141 token=0x6007141 RVA=0x21CF3E0");
        }
    }

    [Token(Token = "0x2001132")]
    [CompilerGenerated]
    private sealed class _003CReadAndWriteToDataContainerCoroutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006950")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006951")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006952")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioBakeDataReader _003C_003E4__this;

        [Token(Token = "0x4006953")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string pathToLoad;

        [Token(Token = "0x4006954")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<Exception> onError;

        [Token(Token = "0x4006955")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public SpatialAudioDataContainer container;

        [Token(Token = "0x4006956")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4006957")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Action onDone;

        [Token(Token = "0x4006958")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private HashSet<uint> _003CmissingRoomPairIds_003E5__2;

        [Token(Token = "0x17001129")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007145")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007145 token=0x6007145 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700112A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007147")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007147 token=0x6007147 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007142")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReadAndWriteToDataContainerCoroutine_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007142 token=0x6007142 RVA=0x6C2010");
        }

        [Token(Token = "0x6007143")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007143 token=0x6007143 RVA=0x6C2000");
        }

        [Token(Token = "0x6007144")]
        [Address(RVA = "0x21CF560", Offset = "0x21CDF60", VA = "0x1821CF560", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007144 token=0x6007144 RVA=0x21CF560");
        }

        [Token(Token = "0x6007146")]
        [Address(RVA = "0x21CFC80", Offset = "0x21CE680", VA = "0x1821CFC80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007146 token=0x6007146 RVA=0x21CFC80");
        }
    }

    [Token(Token = "0x2001133")]
    [CompilerGenerated]
    private sealed class _003CReadBakeDataInternal_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006959")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400695A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400695B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string pathToLoad;

        [Token(Token = "0x400695C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400695D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AudioBakeDataReader _003C_003E4__this;

        [Token(Token = "0x400695E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public SpatialAudioDataContainer container;

        [Token(Token = "0x400695F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<Exception> onError;

        [Token(Token = "0x4006960")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public HashSet<uint> missingRoomPairIds;

        [Token(Token = "0x4006961")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private FileStream _003Cstream_003E5__2;

        [Token(Token = "0x4006962")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private BinaryReader _003Creader_003E5__3;

        [Token(Token = "0x1700112B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600714D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600714D token=0x600714D RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700112C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600714F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600714F token=0x600714F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007148")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReadBakeDataInternal_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007148 token=0x6007148 RVA=0x6C2010");
        }

        [Token(Token = "0x6007149")]
        [Address(RVA = "0x21CFCC0", Offset = "0x21CE6C0", VA = "0x1821CFCC0", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007149 token=0x6007149 RVA=0x21CFCC0");
        }

        [Token(Token = "0x600714A")]
        [Address(RVA = "0x21CFE50", Offset = "0x21CE850", VA = "0x1821CFE50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600714A token=0x600714A RVA=0x21CFE50");
        }

        [Token(Token = "0x600714B")]
        [Address(RVA = "0x21D07B0", Offset = "0x21CF1B0", VA = "0x1821D07B0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600714B token=0x600714B RVA=0x21D07B0");
        }

        [Token(Token = "0x600714C")]
        [Address(RVA = "0x21D0810", Offset = "0x21CF210", VA = "0x1821D0810")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600714C token=0x600714C RVA=0x21D0810");
        }

        [Token(Token = "0x600714E")]
        [Address(RVA = "0x21D0870", Offset = "0x21CF270", VA = "0x1821D0870", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600714E token=0x600714E RVA=0x21D0870");
        }
    }

    [Token(Token = "0x2001134")]
    [CompilerGenerated]
    private sealed class _003CReadRoomPairs_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006963")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006964")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006965")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioBakeDataReader _003C_003E4__this;

        [Token(Token = "0x4006966")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SpatialAudioDataContainer container;

        [Token(Token = "0x4006967")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4006968")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BinaryReader reader;

        [Token(Token = "0x4006969")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<Exception> onError;

        [Token(Token = "0x400696A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003CroomPairsItemsCount_003E5__2;

        [Token(Token = "0x400696B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x1700112D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007153")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007153 token=0x6007153 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700112E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007155")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007155 token=0x6007155 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007150")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReadRoomPairs_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007150 token=0x6007150 RVA=0x6C2010");
        }

        [Token(Token = "0x6007151")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007151 token=0x6007151 RVA=0x6C2000");
        }

        [Token(Token = "0x6007152")]
        [Address(RVA = "0x21D08B0", Offset = "0x21CF2B0", VA = "0x1821D08B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007152 token=0x6007152 RVA=0x21D08B0");
        }

        [Token(Token = "0x6007154")]
        [Address(RVA = "0x21D0BC0", Offset = "0x21CF5C0", VA = "0x1821D0BC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007154 token=0x6007154 RVA=0x21D0BC0");
        }
    }

    [Token(Token = "0x2001135")]
    [CompilerGenerated]
    private sealed class _003CReadRoutesAwareRoomItems_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400696C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400696D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400696E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioBakeDataReader _003C_003E4__this;

        [Token(Token = "0x400696F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SpatialAudioDataContainer container;

        [Token(Token = "0x4006970")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4006971")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BinaryReader reader;

        [Token(Token = "0x4006972")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<Exception> onError;

        [Token(Token = "0x4006973")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public HashSet<uint> missingRoomPairIds;

        [Token(Token = "0x4006974")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003CroutesAwareRoomItemsCount_003E5__2;

        [Token(Token = "0x4006975")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x4006976")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private short _003CroomID_003E5__4;

        [Token(Token = "0x4006977")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        private int _003Clength_003E5__5;

        [Token(Token = "0x4006978")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private int _003Ck_003E5__6;

        [Token(Token = "0x1700112F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007159")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007159 token=0x6007159 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001130")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600715B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600715B token=0x600715B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007156")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReadRoutesAwareRoomItems_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007156 token=0x6007156 RVA=0x6C2010");
        }

        [Token(Token = "0x6007157")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007157 token=0x6007157 RVA=0x6C2000");
        }

        [Token(Token = "0x6007158")]
        [Address(RVA = "0x21D0C00", Offset = "0x21CF600", VA = "0x1821D0C00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007158 token=0x6007158 RVA=0x21D0C00");
        }

        [Token(Token = "0x600715A")]
        [Address(RVA = "0x21D1200", Offset = "0x21CFC00", VA = "0x1821D1200", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600715A token=0x600715A RVA=0x21D1200");
        }
    }

    [Token(Token = "0x2001136")]
    [CompilerGenerated]
    private sealed class _003CReadRoutesByRoomPairIDItems_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006979")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400697A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400697B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioBakeDataReader _003C_003E4__this;

        [Token(Token = "0x400697C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SpatialAudioDataContainer container;

        [Token(Token = "0x400697D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400697E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BinaryReader reader;

        [Token(Token = "0x400697F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<Exception> onError;

        [Token(Token = "0x4006980")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003CroutesByRoomPairIDItemsCount_003E5__2;

        [Token(Token = "0x4006981")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x17001131")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600715F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600715F token=0x600715F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001132")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007161")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007161 token=0x6007161 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600715C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReadRoutesByRoomPairIDItems_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600715C token=0x600715C RVA=0x6C2010");
        }

        [Token(Token = "0x600715D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600715D token=0x600715D RVA=0x6C2000");
        }

        [Token(Token = "0x600715E")]
        [Address(RVA = "0x21D1240", Offset = "0x21CFC40", VA = "0x1821D1240", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600715E token=0x600715E RVA=0x21D1240");
        }

        [Token(Token = "0x6007160")]
        [Address(RVA = "0x21D14D0", Offset = "0x21CFED0", VA = "0x1821D14D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007160 token=0x6007160 RVA=0x21D14D0");
        }
    }

    [Token(Token = "0x4006949")]
    private const float FrameBudgetSeconds = 0.015f;

    [Token(Token = "0x400694A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private int _iterationCount;

    [Token(Token = "0x400694B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private bool _readFailed;

    [Token(Token = "0x400694C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _sliceDeadline;

    [Token(Token = "0x6007137")]
    [Address(RVA = "0x21CE660", Offset = "0x21CD060", VA = "0x1821CE660")]
    private void OpenFrameSlice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007137 token=0x6007137 RVA=0x21CE660");
    }

    [Token(Token = "0x6007138")]
    [Address(RVA = "0x21CE6C0", Offset = "0x21CD0C0", VA = "0x1821CE6C0")]
    private bool ShouldYieldSlice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007138 token=0x6007138 RVA=0x21CE6C0");
    }

    [Token(Token = "0x6007139")]
    [Address(RVA = "0x21CE730", Offset = "0x21CD130", VA = "0x1821CE730")]
    [IteratorStateMachine(typeof(_003CReadAndWriteToDataContainerCoroutine_003Ed__6))]
    public IEnumerator ReadAndWriteToDataContainerCoroutine(
        string pathToLoad,
        SpatialAudioDataContainer container,
        CancellationToken cancellationToken,
        [Optional] Action onDone,
        [Optional] Action<Exception> onError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007139 token=0x6007139 RVA=0x21CE730");
    }

    [Token(Token = "0x600713A")]
    [Address(RVA = "0x21CE990", Offset = "0x21CD390", VA = "0x1821CE990")]
    [IteratorStateMachine(typeof(_003CReadBakeDataInternal_003Ed__7))]
    private IEnumerator ReadBakeDataInternal(
        string pathToLoad,
        SpatialAudioDataContainer container,
        CancellationToken cancellationToken,
        HashSet<uint> missingRoomPairIds,
        Action<Exception> onError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600713A token=0x600713A RVA=0x21CE990");
    }

    [Token(Token = "0x600713B")]
    [Address(RVA = "0x21CEBF0", Offset = "0x21CD5F0", VA = "0x1821CEBF0")]
    [IteratorStateMachine(typeof(_003CReadRoomPairs_003Ed__8))]
    private IEnumerator ReadRoomPairs(
        BinaryReader reader,
        SpatialAudioDataContainer container,
        CancellationToken cancellationToken,
        Action<Exception> onError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600713B token=0x600713B RVA=0x21CEBF0");
    }

    [Token(Token = "0x600713C")]
    [Address(RVA = "0x21CEE00", Offset = "0x21CD800", VA = "0x1821CEE00")]
    [IteratorStateMachine(typeof(_003CReadRoutesAwareRoomItems_003Ed__9))]
    private IEnumerator ReadRoutesAwareRoomItems(
        BinaryReader reader,
        SpatialAudioDataContainer container,
        CancellationToken cancellationToken,
        HashSet<uint> missingRoomPairIds,
        Action<Exception> onError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600713C token=0x600713C RVA=0x21CEE00");
    }

    [Token(Token = "0x600713D")]
    [Address(RVA = "0x21CF060", Offset = "0x21CDA60", VA = "0x1821CF060")]
    [IteratorStateMachine(typeof(_003CReadRoutesByRoomPairIDItems_003Ed__10))]
    private IEnumerator ReadRoutesByRoomPairIDItems(
        BinaryReader reader,
        SpatialAudioDataContainer container,
        CancellationToken cancellationToken,
        Action<Exception> onError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600713D token=0x600713D RVA=0x21CF060");
    }

    [Token(Token = "0x600713E")]
    [Address(RVA = "0x21CF270", Offset = "0x21CDC70", VA = "0x1821CF270")]
    private AudioRouteData[] ReadAudioRouteDataArray(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600713E token=0x600713E RVA=0x21CF270");
    }

    [Token(Token = "0x600713F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AudioBakeDataReader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600713F token=0x600713F RVA=0x6C2000");
    }
}
