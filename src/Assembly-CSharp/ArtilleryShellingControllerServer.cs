// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommonAssets.Scripts.ArtilleryShelling;
using EFT;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006F4")]
public class ArtilleryShellingControllerServer : IDisposable
{
    [Serializable]
    [Token(Token = "0x20006F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40029BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40029BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ArtilleryShellingZone, bool> _003C_003E9__58_0;

        [Token(Token = "0x40029BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ArtilleryShellingZone, bool> _003C_003E9__58_1;

        [Token(Token = "0x40029C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ArtilleryShellingZone, bool> _003C_003E9__67_0;

        [Token(Token = "0x40029C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ArtilleryShellingZone, float> _003C_003E9__90_0;

        [Token(Token = "0x60033CE")]
        [Address(RVA = "0x1C15A80", Offset = "0x1C14480", VA = "0x181C15A80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033CE token=0x60033CE RVA=0x1C15A80");
        }

        [Token(Token = "0x60033CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033CF token=0x60033CF RVA=0x6C2000");
        }

        [Token(Token = "0x60033D0")]
        [Address(RVA = "0x1C15B20", Offset = "0x1C14520", VA = "0x181C15B20")]
        internal bool _003CInit_003Eb__58_0(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D0 token=0x60033D0 RVA=0x1C15B20");
        }

        [Token(Token = "0x60033D1")]
        [Address(RVA = "0x1C15B30", Offset = "0x1C14530", VA = "0x181C15B30")]
        internal bool _003CInit_003Eb__58_1(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D1 token=0x60033D1 RVA=0x1C15B30");
        }

        [Token(Token = "0x60033D2")]
        [Address(RVA = "0x1C15B50", Offset = "0x1C14550", VA = "0x181C15B50")]
        internal bool _003CStartShellingPosition_003Eb__67_0(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D2 token=0x60033D2 RVA=0x1C15B50");
        }

        [Token(Token = "0x60033D3")]
        [Address(RVA = "0x1C15B60", Offset = "0x1C14560", VA = "0x181C15B60")]
        internal float _003CGetRandomShellingZones_003Eb__90_0(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D3 token=0x60033D3 RVA=0x1C15B60");
        }
    }

    [Token(Token = "0x20006F6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass68_0
    {
        [Token(Token = "0x40029C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string zoneId;

        [Token(Token = "0x60033D4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass68_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D4 token=0x60033D4 RVA=0x6C2000");
        }

        [Token(Token = "0x60033D5")]
        [Address(RVA = "0x1204790", Offset = "0x1203190", VA = "0x181204790")]
        internal bool _003CStartImmediateShellingZone_003Eb__0(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D5 token=0x60033D5 RVA=0x1204790");
        }
    }

    [Token(Token = "0x20006F7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass86_0
    {
        [Token(Token = "0x40029C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ZoneShellingProcess process;

        [Token(Token = "0x60033D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass86_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D6 token=0x60033D6 RVA=0x6C2000");
        }

        [Token(Token = "0x60033D7")]
        [Address(RVA = "0x1C15BC0", Offset = "0x1C145C0", VA = "0x181C15BC0")]
        internal bool _003CShot_003Eb__0(ArtilleryBrigade x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D7 token=0x60033D7 RVA=0x1C15BC0");
        }
    }

    [Token(Token = "0x20006F8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass99_0
    {
        [Token(Token = "0x40029C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ArtilleryProjectileServer serverProjectile;

        [Token(Token = "0x60033D8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass99_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D8 token=0x60033D8 RVA=0x6C2000");
        }

        [Token(Token = "0x60033D9")]
        [Address(RVA = "0x1C15BE0", Offset = "0x1C145E0", VA = "0x181C15BE0")]
        internal bool _003CPushExplosionEvents_003Eb__0(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033D9 token=0x60033D9 RVA=0x1C15BE0");
        }

        [Token(Token = "0x60033DA")]
        [Address(RVA = "0x1C15C40", Offset = "0x1C14640", VA = "0x181C15C40")]
        internal bool _003CPushExplosionEvents_003Eb__1(KeyValuePair<ArtilleryShellingZone, ZoneShellingProcess> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033DA token=0x60033DA RVA=0x1C15C40");
        }

        [Token(Token = "0x60033DB")]
        [Address(RVA = "0x1C15BE0", Offset = "0x1C145E0", VA = "0x181C15BE0")]
        internal bool _003CPushExplosionEvents_003Eb__2(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033DB token=0x60033DB RVA=0x1C15BE0");
        }

        [Token(Token = "0x60033DC")]
        [Address(RVA = "0x1C15D00", Offset = "0x1C14700", VA = "0x181C15D00")]
        internal bool _003CPushExplosionEvents_003Eb__3(KeyValuePair<ArtilleryShellingZone, ZoneEventShellingProcess> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033DC token=0x60033DC RVA=0x1C15D00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20006F9")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x40029C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40029C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40029C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArtilleryShellingControllerServer _003C_003E4__this;

        [Token(Token = "0x40029C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x40029C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60033DD")]
        [Address(RVA = "0x1C15DC0", Offset = "0x1C147C0", VA = "0x181C15DC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033DD token=0x60033DD RVA=0x1C15DC0");
        }

        [Token(Token = "0x60033DE")]
        [Address(RVA = "0x1C16CC0", Offset = "0x1C156C0", VA = "0x181C16CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033DE token=0x60033DE RVA=0x1C16CC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20006FA")]
    [CompilerGenerated]
    private struct _003CInitAirdrop_003Ed__103 : IAsyncStateMachine
    {
        [Token(Token = "0x40029CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40029CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40029CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int time;

        [Token(Token = "0x40029CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ArtilleryShellingControllerServer _003C_003E4__this;

        [Token(Token = "0x40029CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Vector3 position;

        [Token(Token = "0x40029CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60033DF")]
        [Address(RVA = "0x1C16D20", Offset = "0x1C15720", VA = "0x181C16D20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033DF token=0x60033DF RVA=0x1C16D20");
        }

        [Token(Token = "0x60033E0")]
        [Address(RVA = "0x1C170B0", Offset = "0x1C15AB0", VA = "0x181C170B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E0 token=0x60033E0 RVA=0x1C170B0");
        }
    }

    [Token(Token = "0x20006FB")]
    [CompilerGenerated]
    private sealed class _003CShellingZones_003Ed__91
        : IEnumerable<ArtilleryShellingZone>,
            IEnumerable,
            IEnumerator<ArtilleryShellingZone>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40029D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40029D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private ArtilleryShellingZone _003C_003E2__current;

        [Token(Token = "0x40029D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40029D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public ArtilleryShellingControllerServer _003C_003E4__this;

        [Token(Token = "0x40029D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private List<ArtilleryShellingZone>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x170008A1")]
        private ArtilleryShellingZone System_002ECollections_002EGeneric_002EIEnumerator_003CCommonAssets_002EScripts_002EArtilleryShelling_002EArtilleryShellingZone_003E_002ECurrent
        {
            [Token(Token = "0x60033E5")]
            [Address(RVA = "0x1C17790", Offset = "0x1C16190", VA = "0x181C17790", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E5 token=0x60033E5 RVA=0x1C17790"); }
        }

        [Token(Token = "0x170008A2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60033E7")]
            [Address(RVA = "0x1C17830", Offset = "0x1C16230", VA = "0x181C17830", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E7 token=0x60033E7 RVA=0x1C17830"); }
        }

        [Token(Token = "0x60033E1")]
        [Address(RVA = "0x1C17110", Offset = "0x1C15B10", VA = "0x181C17110")]
        [DebuggerHidden]
        public _003CShellingZones_003Ed__91(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E1 token=0x60033E1 RVA=0x1C17110");
        }

        [Token(Token = "0x60033E2")]
        [Address(RVA = "0x1C17130", Offset = "0x1C15B30", VA = "0x181C17130", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E2 token=0x60033E2 RVA=0x1C17130");
        }

        [Token(Token = "0x60033E3")]
        [Address(RVA = "0x1C17200", Offset = "0x1C15C00", VA = "0x181C17200", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E3 token=0x60033E3 RVA=0x1C17200");
        }

        [Token(Token = "0x60033E4")]
        [Address(RVA = "0x1C17740", Offset = "0x1C16140", VA = "0x181C17740")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E4 token=0x60033E4 RVA=0x1C17740");
        }

        [Token(Token = "0x60033E6")]
        [Address(RVA = "0x1C177F0", Offset = "0x1C161F0", VA = "0x181C177F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E6 token=0x60033E6 RVA=0x1C177F0");
        }

        [Token(Token = "0x60033E8")]
        [Address(RVA = "0x1C178E0", Offset = "0x1C162E0", VA = "0x181C178E0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ArtilleryShellingZone> System_002ECollections_002EGeneric_002EIEnumerable_003CCommonAssets_002EScripts_002EArtilleryShelling_002EArtilleryShellingZone_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E8 token=0x60033E8 RVA=0x1C178E0");
        }

        [Token(Token = "0x60033E9")]
        [Address(RVA = "0x1C178E0", Offset = "0x1C162E0", VA = "0x181C178E0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033E9 token=0x60033E9 RVA=0x1C178E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20006FC")]
    [CompilerGenerated]
    private struct _003CStartEventShelling_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x40029D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40029D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40029D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArtilleryShellingControllerServer _003C_003E4__this;

        [Token(Token = "0x40029D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ArtilleryShellingZone zone;

        [Token(Token = "0x40029D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public float initShellingTime;

        [Token(Token = "0x40029DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private ZoneEventShellingProcess _003CzoneProcess_003E5__2;

        [Token(Token = "0x40029DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60033EA")]
        [Address(RVA = "0x1C179C0", Offset = "0x1C163C0", VA = "0x181C179C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033EA token=0x60033EA RVA=0x1C179C0");
        }

        [Token(Token = "0x60033EB")]
        [Address(RVA = "0x1C18150", Offset = "0x1C16B50", VA = "0x181C18150", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033EB token=0x60033EB RVA=0x1C18150");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20006FD")]
    [CompilerGenerated]
    private struct _003CStartPlanedShelling_003Ed__69 : IAsyncStateMachine
    {
        [Token(Token = "0x40029DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40029DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40029DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArtilleryShellingControllerServer _003C_003E4__this;

        [Token(Token = "0x40029DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float secondsDelay;

        [Token(Token = "0x40029E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60033EC")]
        [Address(RVA = "0x1C181B0", Offset = "0x1C16BB0", VA = "0x181C181B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033EC token=0x60033EC RVA=0x1C181B0");
        }

        [Token(Token = "0x60033ED")]
        [Address(RVA = "0x1C18E50", Offset = "0x1C17850", VA = "0x181C18E50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033ED token=0x60033ED RVA=0x1C18E50");
        }
    }

    [Token(Token = "0x4002990")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private ArtilleryShellingGlobalSettings _artilleryShellingGlobalsSettings;

    [Token(Token = "0x4002991")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private ArtilleryShellingMapConfiguration _currentMapConfiguration;

    [Token(Token = "0x4002992")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private List<ArtilleryBrigade> _allBrigades;

    [Token(Token = "0x4002993")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private ArtilleryBrigade _currentBrigade;

    [Token(Token = "0x4002994")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Dictionary<ArtilleryShellingZone, ZoneShellingProcess> _zonesInCurrentShelling;

    [Token(Token = "0x4002995")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Dictionary<ArtilleryShellingZone, ZoneShellingProcess> _newZonesInCurrentShelling;

    [Token(Token = "0x4002996")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Dictionary<ArtilleryShellingZone, ZoneEventShellingProcess> _zonesInEventShelling;

    [Token(Token = "0x4002997")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private List<ArtilleryShellingZone> _selectedShellingZones;

    [Token(Token = "0x4002998")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private List<(ArtilleryShellingZone, ZoneShellingProcess)> _zonesBuffer;

    [Token(Token = "0x4002999")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private List<string> _shellingZonesToAdd;

    [Token(Token = "0x400299A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private List<string> _shellingZOnesToRemove;

    [Token(Token = "0x400299B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private List<ArtilleryShellingZone> _zonesToPlannedShelling;

    [Token(Token = "0x400299C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private bool ShellingOn__BackingField;

    [Token(Token = "0x400299D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB1")]
    [CompilerGenerated]
    private bool TargetShellingOn__BackingField;

    [Token(Token = "0x400299E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB2")]
    [CompilerGenerated]
    private bool PauseOn__BackingField;

    [Token(Token = "0x400299F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB3")]
    protected bool _offlineMode;

    [Token(Token = "0x40029A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private GameWorld _gameWorld;

    [Token(Token = "0x40029A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private ArtilleryServerProjectilesPool _projectilesPool;

    [Token(Token = "0x40029A2")]
    private const int START_POOL_CAPACITY = 10;

    [Token(Token = "0x40029A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public DictionaryListHydra<int, ArtilleryProjectileServer> ActiveProjectiles;

    [Token(Token = "0x40029A4")]
    private const float TEST_GEOMETRY_HEIGHT = 300f;

    [Token(Token = "0x40029A5")]
    private const float TEST_POINT_DISTANCE = 1000f;

    [Token(Token = "0x40029A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private float _notifyShellingTimerElapsed;

    [Token(Token = "0x40029A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    private int _initAirdropTime;

    [Token(Token = "0x40029A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Vector3 _airDropPosition;

    [Token(Token = "0x40029A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private float _checkPlacementInShellingZoneTime;

    [Token(Token = "0x40029AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private float _checkPlacementInZoneElapsed;

    [Token(Token = "0x40029AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    private bool _needCheckPlayers;

    [Token(Token = "0x40029AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private List<int> _playersIdWitAlarmDevice;

    [Token(Token = "0x40029AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Queue<string> _notifyZoneShellingMessagesQueue;

    [Token(Token = "0x40029AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private int _finishedShellings;

    [Token(Token = "0x40029AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    private float _waitStartShellingTimeElapsed;

    [Token(Token = "0x40029B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private float _waitStartShellingTimeTarget;

    [Token(Token = "0x40029B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
    private float _waitStartEventShellingTimeElapsed;

    [Token(Token = "0x40029B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private float _waitStartEventShellingTimeTarget;

    [Token(Token = "0x40029B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private CancellationTokenSource _initializeCancellationTokenSource;

    [Token(Token = "0x40029B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private CancellationToken _initAirdropCancellationTokenSource;

    [Token(Token = "0x40029B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private List<ArtilleryProjectileSyncPacket> offlineSyncPackets;

    [Token(Token = "0x40029B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private ArtilleryProjectileSyncPacket offlineSyncPacket;

    [Token(Token = "0x40029B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x40029B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private MongoID _detectorId;

    [Token(Token = "0x40029B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private bool _isShellingFinished;

    [Token(Token = "0x40029BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private readonly HashSet<int> _plannedPlayersAlertStateToReset;

    [Token(Token = "0x40029BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private readonly HashSet<int> _eventPlayersAlertStateToReset;

    [Token(Token = "0x40029BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EquipmentSlot> _yourItemTypeSlots;

    [Token(Token = "0x1700089C")]
    public ArtilleryShellingMapConfiguration CurrentMapConfiguration
    {
        [Token(Token = "0x600338F")]
        [Address(RVA = "0x1C07560", Offset = "0x1C05F60", VA = "0x181C07560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600338F token=0x600338F RVA=0x1C07560"); }
    }

    [Token(Token = "0x1700089D")]
    public bool ShellingOn
    {
        [Token(Token = "0x6003390")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003390 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShellingOn__BackingField;
        }
        [Token(Token = "0x6003391")]
        [Address(RVA = "0xBD0080", Offset = "0xBCEA80", VA = "0x180BD0080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003391 nativeRVA=0xBD0080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShellingOn__BackingField = value;
        }
    }

    [Token(Token = "0x1700089E")]
    public bool TargetShellingOn
    {
        [Token(Token = "0x6003392")]
        [Address(RVA = "0xFCDB30", Offset = "0xFCC530", VA = "0x180FCDB30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003392 nativeRVA=0xFCDB30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetShellingOn__BackingField;
        }
        [Token(Token = "0x6003393")]
        [Address(RVA = "0xFD3CD0", Offset = "0xFD26D0", VA = "0x180FD3CD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003393 nativeRVA=0xFD3CD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetShellingOn__BackingField = value;
        }
    }

    [Token(Token = "0x1700089F")]
    public bool PauseOn
    {
        [Token(Token = "0x6003394")]
        [Address(RVA = "0x1C07590", Offset = "0x1C05F90", VA = "0x181C07590")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003394 nativeRVA=0x1C07590.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PauseOn__BackingField;
        }
        [Token(Token = "0x6003395")]
        [Address(RVA = "0x1C075A0", Offset = "0x1C05FA0", VA = "0x181C075A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003395 nativeRVA=0x1C075A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PauseOn__BackingField = value;
        }
    }

    [Token(Token = "0x170008A0")]
    public static ArtilleryShellingControllerServer Instance
    {
        [Token(Token = "0x6003396")]
        [Address(RVA = "0x1C075B0", Offset = "0x1C05FB0", VA = "0x181C075B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003396 token=0x6003396 RVA=0x1C075B0"); }
    }

    [Token(Token = "0x6003397")]
    [Address(RVA = "0x1C07700", Offset = "0x1C06100", VA = "0x181C07700")]
    public ArtilleryShellingControllerServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003397 token=0x6003397 RVA=0x1C07700");
    }

    [Token(Token = "0x6003398")]
    [Address(RVA = "0x1C08240", Offset = "0x1C06C40", VA = "0x181C08240")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__58))]
    private Task Init(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003398 token=0x6003398 RVA=0x1C08240");
    }

    [Token(Token = "0x6003399")]
    [Address(RVA = "0x1C083F0", Offset = "0x1C06DF0", VA = "0x181C083F0")]
    private void SubscribeEarly()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003399 token=0x6003399 RVA=0x1C083F0");
    }

    [Token(Token = "0x600339A")]
    [Address(RVA = "0x1C08580", Offset = "0x1C06F80", VA = "0x181C08580")]
    private void OnCheckUnderArtillery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600339A token=0x600339A RVA=0x1C08580");
    }

    [Token(Token = "0x600339B")]
    [Address(RVA = "0x1C08930", Offset = "0x1C07330", VA = "0x181C08930")]
    private bool TryGetPlayerPosition(IPlayer player, out Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600339B token=0x600339B RVA=0x1C08930");
    }

    [Token(Token = "0x600339C")]
    [Address(RVA = "0x1C08AE0", Offset = "0x1C074E0", VA = "0x181C08AE0")]
    private void OnFlareSuccessEvent(FlareSuccessEvent flareSuccessEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600339C token=0x600339C RVA=0x1C08AE0");
    }

    [Token(Token = "0x600339D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600339D token=0x600339D RVA=0x6C2000");
    }

    [Token(Token = "0x600339E")]
    [Address(RVA = "0x1C08D70", Offset = "0x1C07770", VA = "0x181C08D70")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600339E token=0x600339E RVA=0x1C08D70");
    }

    [Token(Token = "0x600339F")]
    [Address(RVA = "0x1C08E00", Offset = "0x1C07800", VA = "0x181C08E00")]
    public void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600339F token=0x600339F RVA=0x1C08E00");
    }

    [Token(Token = "0x60033A0")]
    [Address(RVA = "0x1C08F80", Offset = "0x1C07980", VA = "0x181C08F80")]
    private void OnAllProjectilesExploded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A0 token=0x60033A0 RVA=0x1C08F80");
    }

    [Token(Token = "0x60033A1")]
    [Address(RVA = "0x1C09000", Offset = "0x1C07A00", VA = "0x181C09000")]
    public void StartShellingPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A1 token=0x60033A1 RVA=0x1C09000");
    }

    [Token(Token = "0x60033A2")]
    [Address(RVA = "0x1C09490", Offset = "0x1C07E90", VA = "0x181C09490")]
    public void StartImmediateShellingZone(string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A2 token=0x60033A2 RVA=0x1C09490");
    }

    [Token(Token = "0x60033A3")]
    [Address(RVA = "0x1C09970", Offset = "0x1C08370", VA = "0x181C09970")]
    [AsyncStateMachine(typeof(_003CStartPlanedShelling_003Ed__69))]
    private Task StartPlanedShelling(float secondsDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A3 token=0x60033A3 RVA=0x1C09970");
    }

    [Token(Token = "0x60033A4")]
    [Address(RVA = "0x1C09B30", Offset = "0x1C08530", VA = "0x181C09B30")]
    [AsyncStateMachine(typeof(_003CStartEventShelling_003Ed__70))]
    public Task StartEventShelling(ArtilleryShellingZone zone, float initShellingTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A4 token=0x60033A4 RVA=0x1C09B30");
    }

    [Token(Token = "0x60033A5")]
    [Address(RVA = "0x1C09DB0", Offset = "0x1C087B0", VA = "0x181C09DB0")]
    public void StopShelling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A5 token=0x60033A5 RVA=0x1C09DB0");
    }

    [Token(Token = "0x60033A6")]
    [Address(RVA = "0x1C075A0", Offset = "0x1C05FA0", VA = "0x181C075A0")]
    public void SetPauseState(bool pauseOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A6 token=0x60033A6 RVA=0x1C075A0");
    }

    [Token(Token = "0x60033A7")]
    [Address(RVA = "0x1C0A180", Offset = "0x1C08B80", VA = "0x181C0A180")]
    public void HandleTrigger(string triggerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A7 token=0x60033A7 RVA=0x1C0A180");
    }

    [Token(Token = "0x60033A8")]
    [Address(RVA = "0x1C0A400", Offset = "0x1C08E00", VA = "0x181C0A400")]
    private void DynamicAddZonesToShelling(List<string> zonesIdList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A8 token=0x60033A8 RVA=0x1C0A400");
    }

    [Token(Token = "0x60033A9")]
    [Address(RVA = "0x1C0B5B0", Offset = "0x1C09FB0", VA = "0x181C0B5B0")]
    private void DynamicRemoveZonesFromShelling(List<string> zonesIdList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033A9 token=0x60033A9 RVA=0x1C0B5B0");
    }

    [Token(Token = "0x60033AA")]
    [Address(RVA = "0x1C0CC50", Offset = "0x1C0B650", VA = "0x181C0CC50")]
    private void OfflineSyncShelling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033AA token=0x60033AA RVA=0x1C0CC50");
    }

    [Token(Token = "0x60033AB")]
    [Address(RVA = "0x1C0CEB0", Offset = "0x1C0B8B0", VA = "0x181C0CEB0")]
    private void PlanedShellingProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033AB token=0x60033AB RVA=0x1C0CEB0");
    }

    [Token(Token = "0x60033AC")]
    [Address(RVA = "0x1C0DD20", Offset = "0x1C0C720", VA = "0x181C0DD20")]
    private void EventShellingProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033AC token=0x60033AC RVA=0x1C0DD20");
    }

    [Token(Token = "0x60033AD")]
    [Address(RVA = "0x1C0F210", Offset = "0x1C0DC10", VA = "0x181C0F210")]
    private bool HasDetector(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033AD token=0x60033AD RVA=0x1C0F210");
    }

    [Token(Token = "0x60033AE")]
    [Address(RVA = "0x1C0F650", Offset = "0x1C0E050", VA = "0x181C0F650")]
    private void CheckPlayersAlertState(List<(ArtilleryShellingZone, ZoneShellingProcess)> zonesAndProcesses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033AE token=0x60033AE RVA=0x1C0F650");
    }

    [Token(Token = "0x60033AF")]
    [Address(RVA = "0x1C102A0", Offset = "0x1C0ECA0", VA = "0x181C102A0")]
    private void ResetPlayerAlertState(List<(ArtilleryShellingZone, ZoneShellingProcess)> zonesAndProcesses, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033AF token=0x60033AF RVA=0x1C102A0");
    }

    [Token(Token = "0x60033B0")]
    [Address(RVA = "0x1C105D0", Offset = "0x1C0EFD0", VA = "0x181C105D0")]
    private void ResetPlannedPlayersAlertStateOnShellingStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B0 token=0x60033B0 RVA=0x1C105D0");
    }

    [Token(Token = "0x60033B1")]
    [Address(RVA = "0x1C10820", Offset = "0x1C0F220", VA = "0x181C10820")]
    private void ResetEventPlayersAlertStateOnShellingStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B1 token=0x60033B1 RVA=0x1C10820");
    }

    [Token(Token = "0x60033B2")]
    [Address(RVA = "0x1C10A80", Offset = "0x1C0F480", VA = "0x181C10A80")]
    private void SendPlayersAlertState(int playerRaidId, string zoneId, Vector3 nearestPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B2 token=0x60033B2 RVA=0x1C10A80");
    }

    [Token(Token = "0x60033B3")]
    [Address(RVA = "0x1C10B60", Offset = "0x1C0F560", VA = "0x181C10B60")]
    private void Shot(ArtilleryShellingZone zone, ZoneShellingProcess process)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B3 token=0x60033B3 RVA=0x1C10B60");
    }

    [Token(Token = "0x60033B4")]
    [Address(RVA = "0x1C112C0", Offset = "0x1C0FCC0", VA = "0x181C112C0")]
    private List<Vector3> GetRandomShellingPoints(ArtilleryShellingZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B4 token=0x60033B4 RVA=0x1C112C0");
    }

    [Token(Token = "0x60033B5")]
    [Address(RVA = "0x1C115A0", Offset = "0x1C0FFA0", VA = "0x181C115A0")]
    private ArtilleryBrigade GetNearestBrigade(ArtilleryShellingZone shellingZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B5 token=0x60033B5 RVA=0x1C115A0");
    }

    [Token(Token = "0x60033B6")]
    [Address(RVA = "0x1C11740", Offset = "0x1C10140", VA = "0x181C11740")]
    private void GetRandomShellingZones(int zonesToGet, ref List<ArtilleryShellingZone> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B6 token=0x60033B6 RVA=0x1C11740");
    }

    [Token(Token = "0x60033B7")]
    [Address(RVA = "0x1C11A40", Offset = "0x1C10440", VA = "0x181C11A40")]
    private List<ArtilleryShellingZone> GetRandomShellingZones(int zonesToGet, List<ArtilleryShellingZone> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B7 token=0x60033B7 RVA=0x1C11A40");
    }

    [Token(Token = "0x60033B8")]
    [Address(RVA = "0x1C11D70", Offset = "0x1C10770", VA = "0x181C11D70")]
    [IteratorStateMachine(typeof(_003CShellingZones_003Ed__91))]
    private IEnumerable<ArtilleryShellingZone> ShellingZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B8 token=0x60033B8 RVA=0x1C11D70");
    }

    [Token(Token = "0x60033B9")]
    [Address(RVA = "0x1C11E20", Offset = "0x1C10820", VA = "0x181C11E20")]
    private void InitProjectilesPool(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033B9 token=0x60033B9 RVA=0x1C11E20");
    }

    [Token(Token = "0x60033BA")]
    [Address(RVA = "0x1C12010", Offset = "0x1C10A10", VA = "0x181C12010")]
    private void FindShellingPointsByMapGeometryForZones(ref List<ArtilleryShellingZone> zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033BA token=0x60033BA RVA=0x1C12010");
    }

    [Token(Token = "0x60033BB")]
    [Address(RVA = "0x1C12280", Offset = "0x1C10C80", VA = "0x181C12280")]
    private void FindShellingPointsByMapGeometryForZone(ref ArtilleryShellingZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033BB token=0x60033BB RVA=0x1C12280");
    }

    [Token(Token = "0x60033BC")]
    [Address(RVA = "0x1C12A60", Offset = "0x1C11460", VA = "0x181C12A60")]
    private bool GetShootFinalPointByGeometry(Vector3 shellingZonePoint, out Vector3 geometryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033BC token=0x60033BC RVA=0x1C12A60");
    }

    [Token(Token = "0x60033BD")]
    [Address(RVA = "0x1C12CB0", Offset = "0x1C116B0", VA = "0x181C12CB0")]
    public void RegisterArtilleryProjectile(ArtilleryProjectileServer serverProjectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033BD token=0x60033BD RVA=0x1C12CB0");
    }

    [Token(Token = "0x60033BE")]
    [Address(RVA = "0x1C12F30", Offset = "0x1C11930", VA = "0x181C12F30")]
    private void UnregisterArtilleryProjectile(ArtilleryProjectileServer serverProjectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033BE token=0x60033BE RVA=0x1C12F30");
    }

    [Token(Token = "0x60033BF")]
    [Address(RVA = "0x1C130A0", Offset = "0x1C11AA0", VA = "0x181C130A0")]
    private void ArtilleryProjectileExplosionEvent(ArtilleryProjectileServer serverProjectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033BF token=0x60033BF RVA=0x1C130A0");
    }

    [Token(Token = "0x60033C0")]
    [Address(RVA = "0x1C13700", Offset = "0x1C12100", VA = "0x181C13700")]
    private void PushExplosionEvents(ArtilleryProjectileServer serverProjectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C0 token=0x60033C0 RVA=0x1C13700");
    }

    [Token(Token = "0x60033C1")]
    [Address(RVA = "0x1C13EA0", Offset = "0x1C128A0", VA = "0x181C13EA0")]
    private void OfflineExplosionEffectHandle(ArtilleryProjectileServer serverProjectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C1 token=0x60033C1 RVA=0x1C13EA0");
    }

    [Token(Token = "0x60033C2")]
    [Address(RVA = "0x1C13FB0", Offset = "0x1C129B0", VA = "0x181C13FB0")]
    private void WriteArtilleryExplosionProjectilePacket(ArtilleryProjectileServer projectileServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C2 token=0x60033C2 RVA=0x1C13FB0");
    }

    [Token(Token = "0x60033C3")]
    [Address(RVA = "0x1C14110", Offset = "0x1C12B10", VA = "0x181C14110")]
    private Vector3 ExtractPosition(Matrix4x4 matrix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C3 token=0x60033C3 RVA=0x1C14110");
    }

    [Token(Token = "0x60033C4")]
    [Address(RVA = "0x1C14140", Offset = "0x1C12B40", VA = "0x181C14140")]
    [AsyncStateMachine(typeof(_003CInitAirdrop_003Ed__103))]
    public Task InitAirdrop(int time, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C4 token=0x60033C4 RVA=0x1C14140");
    }

    [Token(Token = "0x60033C5")]
    [Address(RVA = "0x1C14330", Offset = "0x1C12D30", VA = "0x181C14330")]
    private void AddNotifyShellingZOneToQueue(string zoneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C5 token=0x60033C5 RVA=0x1C14330");
    }

    [Token(Token = "0x60033C6")]
    [Address(RVA = "0x1C14390", Offset = "0x1C12D90", VA = "0x181C14390")]
    private void NotifyShellingZoneProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C6 token=0x60033C6 RVA=0x1C14390");
    }

    [Token(Token = "0x60033C7")]
    [Address(RVA = "0x1C14730", Offset = "0x1C13130", VA = "0x181C14730")]
    private void CheckPlayersInActiveShellingZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C7 token=0x60033C7 RVA=0x1C14730");
    }

    [Token(Token = "0x60033C8")]
    [Address(RVA = "0x1C147C0", Offset = "0x1C131C0", VA = "0x181C147C0")]
    private float GetMaxZoneSide(ArtilleryShellingZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C8 token=0x60033C8 RVA=0x1C147C0");
    }

    [Token(Token = "0x60033C9")]
    [Address(RVA = "0x1C14840", Offset = "0x1C13240", VA = "0x181C14840")]
    private float GetSafeMaxZoneRadius(float maxLenghtZoneSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033C9 token=0x60033C9 RVA=0x1C14840");
    }

    [Token(Token = "0x60033CA")]
    [Address(RVA = "0x1C08D70", Offset = "0x1C07770", VA = "0x181C08D70", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033CA token=0x60033CA RVA=0x1C08D70");
    }

    [Token(Token = "0x60033CB")]
    [Address(RVA = "0x1C14890", Offset = "0x1C13290", VA = "0x181C14890")]
    public void PositionInShellingZoneCheck(Vector3 position, out bool inShellingPos, out string zoneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033CB token=0x60033CB RVA=0x1C14890");
    }

    [Token(Token = "0x60033CC")]
    [Address(RVA = "0x1C14FF0", Offset = "0x1C139F0", VA = "0x181C14FF0")]
    private bool InBounds(Vector3 p, List<Vector2> bounds, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033CC token=0x60033CC RVA=0x1C14FF0");
    }

    [Token(Token = "0x60033CD")]
    [Address(RVA = "0x1C15810", Offset = "0x1C14210", VA = "0x181C15810")]
    static ArtilleryShellingControllerServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033CD token=0x60033CD RVA=0x1C15810");
    }
}
