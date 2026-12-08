// MIXED SOURCE: marked bodies are reimplemented; remaining concrete bodies explicitly throw.
// Original Token/Address/FieldOffset metadata and unrecovered declarations are retained.
// Per-member evidence: .source-status.json and .unrecovered-methods.json.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.Ballistics;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic;

[Serializable]
[Token(Token = "0x2002F6D")]
public class Weapon : CompoundItem, IWeapon
{
    [Token(Token = "0x2002F6E")]
    public enum EMalfunctionState
    {
        [Token(Token = "0x400FA2E")]
        None,

        [Token(Token = "0x400FA2F")]
        Misfire,

        [Token(Token = "0x400FA30")]
        Jam,

        [Token(Token = "0x400FA31")]
        HardSlide,

        [Token(Token = "0x400FA32")]
        SoftSlide,

        [Token(Token = "0x400FA33")]
        Feed,
    }

    [Token(Token = "0x2002F6F")]
    [Flags]
    public enum EMalfunctionSource
    {
        [Token(Token = "0x400FA35")]
        Durability = 0,

        [Token(Token = "0x400FA36")]
        Ammo = 1,

        [Token(Token = "0x400FA37")]
        Magazine = 2,

        [Token(Token = "0x400FA38")]
        Overheat = 4,

        [Token(Token = "0x400FA39")]
        ConsoleCommand = 8,

        [Token(Token = "0x400FA3A")]
        Effect = 0x10,
    }

    [Token(Token = "0x2002F70")]
    public class MalfunctionState
    {
        [Token(Token = "0x400FA3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_OnStateChanged;

        [Token(Token = "0x400FA3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Ammo AmmoToFire;

        [Token(Token = "0x400FA3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Ammo AmmoWillBeLoadedToChamber;

        [Token(Token = "0x400FA3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Ammo MalfunctionedAmmo;

        [Token(Token = "0x400FA3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float LastShotOverheat;

        [Token(Token = "0x400FA40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float LastShotTime;

        [Token(Token = "0x400FA41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float LastMalfunctionTime;

        [Token(Token = "0x400FA42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float OverheatBarrelMoveMult;

        [Token(Token = "0x400FA43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Vector2 OverheatBarrelMoveDir;

        [Token(Token = "0x400FA44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public float OverheatFirerateMult;

        [Token(Token = "0x400FA45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public bool OverheatFirerateMultInited;

        [Token(Token = "0x400FA46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4D")]
        public bool SlideOnOverheatReached;

        [Token(Token = "0x400FA47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4E")]
        public bool AutoshotChanceInited;

        [Token(Token = "0x400FA48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float AutoshotTime;

        [Token(Token = "0x400FA49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        private EMalfunctionState _state;

        [Token(Token = "0x400FA4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private readonly List<int> _playersWhoKnowAboutMalfunction;

        [Token(Token = "0x400FA4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private readonly List<int> _playersWhoKnowMalfType;

        [Token(Token = "0x400FA4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private readonly Dictionary<int, EMalfunctionSource> _playersReducedMalfChances;

        [Token(Token = "0x400FA4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private EMalfunctionSource Source__BackingField;

        [Token(Token = "0x17002E9E")]
        public IEnumerable<int> PlayersWhoKnowAboutMalfunction
        {
            [Token(Token = "0x60122B8")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B8 token=0x60122B8 RVA=0x722750"); }
        }

        [Token(Token = "0x17002E9F")]
        public IEnumerable<int> PlayersWhoKnowMalfType
        {
            [Token(Token = "0x60122B9")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B9 token=0x60122B9 RVA=0x7227C0"); }
        }

        [Token(Token = "0x17002EA0")]
        public IDictionary<int, EMalfunctionSource> PlayersReducedMalfChances
        {
            [Token(Token = "0x60122BA")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122BA token=0x60122BA RVA=0x722830"); }
        }

        [Token(Token = "0x17002EA1")]
        public bool IsAnyMalfExceptMisfire
        {
            [Token(Token = "0x60122BB")]
            [Address(RVA = "0x10FFB70", Offset = "0x10FE570", VA = "0x1810FFB70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122BB token=0x60122BB RVA=0x10FFB70"); }
        }

        [Token(Token = "0x17002EA2")]
        public EMalfunctionState State
        {
            [Token(Token = "0x60122BC")]
            [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122BC token=0x60122BC RVA=0xDBE320"); }
            [Token(Token = "0x60122BD")]
            [Address(RVA = "0x10FFB90", Offset = "0x10FE590", VA = "0x1810FFB90")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122BD token=0x60122BD RVA=0x10FFB90"); }
        }

        [Token(Token = "0x17002EA3")]
        public EMalfunctionSource Source
        {
            [Token(Token = "0x60122BE")]
            [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122BE token=0x60122BE RVA=0xFCDD40"); }
            [Token(Token = "0x60122BF")]
            [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122BF token=0x60122BF RVA=0xFCDD50"); }
        }

        [Token(Token = "0x140003A2")]
        public event Action OnStateChanged
        {
            [Token(Token = "0x60122B6")]
            [Address(RVA = "0x10FF990", Offset = "0x10FE390", VA = "0x1810FF990")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B6 token=0x60122B6 RVA=0x10FF990"); }
            [Token(Token = "0x60122B7")]
            [Address(RVA = "0x10FFA80", Offset = "0x10FE480", VA = "0x1810FFA80")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B7 token=0x60122B7 RVA=0x10FFA80"); }
        }

        [Token(Token = "0x60122C0")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        public void ChangeStateSilent(EMalfunctionState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C0 token=0x60122C0 RVA=0xDBE330");
        }

        [Token(Token = "0x60122C1")]
        [Address(RVA = "0x10FFBC0", Offset = "0x10FE5C0", VA = "0x1810FFBC0")]
        public bool IsKnownMalfunction(int raidId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C1 token=0x60122C1 RVA=0x10FFBC0");
        }

        [Token(Token = "0x60122C2")]
        [Address(RVA = "0x10FFC30", Offset = "0x10FE630", VA = "0x1810FFC30")]
        public bool IsKnownMalfType(int raidId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C2 token=0x60122C2 RVA=0x10FFC30");
        }

        [Token(Token = "0x60122C3")]
        [Address(RVA = "0x10FFCA0", Offset = "0x10FE6A0", VA = "0x1810FFCA0")]
        public void AddPlayerWhoKnowMalfunction(int raidId, bool clearRest = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C3 token=0x60122C3 RVA=0x10FFCA0");
        }

        [Token(Token = "0x60122C4")]
        [Address(RVA = "0x10FFE00", Offset = "0x10FE800", VA = "0x1810FFE00")]
        public bool AddPlayerWhoKnowMalfType(int raidId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C4 token=0x60122C4 RVA=0x10FFE00");
        }

        [Token(Token = "0x60122C5")]
        [Address(RVA = "0x10FFF70", Offset = "0x10FE970", VA = "0x1810FFF70")]
        public void ClearPlayersWhoKnow()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C5 token=0x60122C5 RVA=0x10FFF70");
        }

        [Token(Token = "0x60122C6")]
        [Address(RVA = "0x10FFFF0", Offset = "0x10FE9F0", VA = "0x1810FFFF0")]
        public void Repair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C6 token=0x60122C6 RVA=0x10FFFF0");
        }

        [Token(Token = "0x60122C7")]
        [Address(RVA = "0x1100070", Offset = "0x10FEA70", VA = "0x181100070")]
        public bool HasMalfReduceChance(int raidId, EMalfunctionSource malfSource)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C7 token=0x60122C7 RVA=0x1100070");
        }

        [Token(Token = "0x60122C8")]
        [Address(RVA = "0x1100130", Offset = "0x10FEB30", VA = "0x181100130")]
        public void AddMalfReduceChance(int raidId, EMalfunctionSource malfSource)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C8 token=0x60122C8 RVA=0x1100130");
        }

        [Token(Token = "0x60122C9")]
        [Address(RVA = "0x1100280", Offset = "0x10FEC80", VA = "0x181100280")]
        public void CopyFrom(MalfunctionDescriptor descriptor, ItemFactory itemFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122C9 token=0x60122C9 RVA=0x1100280");
        }

        [Token(Token = "0x60122CA")]
        [Address(RVA = "0x1100C50", Offset = "0x10FF650", VA = "0x181100C50")]
        public void ResetOverheat()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122CA token=0x60122CA RVA=0x1100C50");
        }

        [Token(Token = "0x60122CB")]
        [Address(RVA = "0x1100C60", Offset = "0x10FF660", VA = "0x181100C60")]
        public MalfunctionState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122CB token=0x60122CB RVA=0x1100C60");
        }
    }

    [Token(Token = "0x2002F71")]
    [Flags]
    public enum EFireMode : byte
    {
        [Token(Token = "0x400FA4F")]
        fullauto = 0,

        [Token(Token = "0x400FA50")]
        single = 1,

        [Token(Token = "0x400FA51")]
        doublet = 2,

        [Token(Token = "0x400FA52")]
        burst = single | doublet,

        [Token(Token = "0x400FA53")]
        doubleaction = 4,

        [Token(Token = "0x400FA54")]
        semiauto = single | doubleaction,

        [Token(Token = "0x400FA55")]
        grenadeThrowing = doublet | doubleaction,

        [Token(Token = "0x400FA56")]
        greanadePlanting = burst | doubleaction,
    }

    [Token(Token = "0x2002F72")]
    public enum EReloadMode
    {
        [Token(Token = "0x400FA58")]
        ExternalMagazine,

        [Token(Token = "0x400FA59")]
        InternalMagazine,

        [Token(Token = "0x400FA5A")]
        OnlyBarrel,

        [Token(Token = "0x400FA5B")]
        ExternalMagazineWithInternalReloadSupport,
    }

    [Serializable]
    [Token(Token = "0x2002F73")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FA5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FA5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_4;

        [Token(Token = "0x400FA5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_8;

        [Token(Token = "0x400FA5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_11;

        [Token(Token = "0x400FA60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_15;

        [Token(Token = "0x400FA61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_19;

        [Token(Token = "0x400FA62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_23;

        [Token(Token = "0x400FA63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_26;

        [Token(Token = "0x400FA64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_29;

        [Token(Token = "0x400FA65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_32;

        [Token(Token = "0x400FA66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__105_35;

        [Token(Token = "0x400FA67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<Mod, bool> _003C_003E9__113_0;

        [Token(Token = "0x400FA68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<Mod, float> _003C_003E9__113_1;

        [Token(Token = "0x400FA69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<Mod, float> _003C_003E9__113_2;

        [Token(Token = "0x400FA6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<Mod, bool> _003C_003E9__115_0;

        [Token(Token = "0x400FA6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Func<Mod, float> _003C_003E9__115_1;

        [Token(Token = "0x400FA6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Func<Mod, float> _003C_003E9__121_0;

        [Token(Token = "0x400FA6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Func<Mod, float> _003C_003E9__122_0;

        [Token(Token = "0x400FA6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<Slot, bool> _003C_003E9__124_0;

        [Token(Token = "0x400FA6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public static Func<Slot, bool> _003C_003E9__124_1;

        [Token(Token = "0x400FA70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public static Func<Mod, int> _003C_003E9__136_0;

        [Token(Token = "0x400FA71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public static Func<Mod, bool> _003C_003E9__138_0;

        [Token(Token = "0x400FA72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public static Func<Mod, float> _003C_003E9__149_0;

        [Token(Token = "0x400FA73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public static Func<Slot, bool> _003C_003E9__154_0;

        [Token(Token = "0x60122CC")]
        [Address(RVA = "0x1100FB0", Offset = "0x10FF9B0", VA = "0x181100FB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122CC token=0x60122CC RVA=0x1100FB0");
        }

        [Token(Token = "0x60122CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122CD token=0x60122CD RVA=0x6C2000");
        }

        [Token(Token = "0x60122CE")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122CE token=0x60122CE RVA=0x90B070");
        }

        [Token(Token = "0x60122CF")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122CF token=0x60122CF RVA=0x90B070");
        }

        [Token(Token = "0x60122D0")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D0 token=0x60122D0 RVA=0x90B070");
        }

        [Token(Token = "0x60122D1")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_15()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D1 token=0x60122D1 RVA=0x90B070");
        }

        [Token(Token = "0x60122D2")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_19()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D2 token=0x60122D2 RVA=0x90B070");
        }

        [Token(Token = "0x60122D3")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_23()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D3 token=0x60122D3 RVA=0x90B070");
        }

        [Token(Token = "0x60122D4")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_26()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D4 token=0x60122D4 RVA=0xB5B000");
        }

        [Token(Token = "0x60122D5")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_29()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D5 token=0x60122D5 RVA=0xB5B000");
        }

        [Token(Token = "0x60122D6")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_32()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D6 token=0x60122D6 RVA=0xB5B000");
        }

        [Token(Token = "0x60122D7")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__105_35()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D7 token=0x60122D7 RVA=0xB5B000");
        }

        [Token(Token = "0x60122D8")]
        [Address(RVA = "0x1101050", Offset = "0x10FFA50", VA = "0x181101050")]
        internal bool _003Cget_RecoilDelta_003Eb__113_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D8 token=0x60122D8 RVA=0x1101050");
        }

        [Token(Token = "0x60122D9")]
        [Address(RVA = "0x10DFE40", Offset = "0x10DE840", VA = "0x1810DFE40")]
        internal float _003Cget_RecoilDelta_003Eb__113_1(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122D9 token=0x60122D9 RVA=0x10DFE40");
        }

        [Token(Token = "0x60122DA")]
        [Address(RVA = "0x10DFE40", Offset = "0x10DE840", VA = "0x1810DFE40")]
        internal float _003Cget_RecoilDelta_003Eb__113_2(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122DA token=0x60122DA RVA=0x10DFE40");
        }

        [Token(Token = "0x60122DB")]
        [Address(RVA = "0x11010D0", Offset = "0x10FFAD0", VA = "0x1811010D0")]
        internal bool _003Cget_StockRecoilDelta_003Eb__115_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122DB token=0x60122DB RVA=0x11010D0");
        }

        [Token(Token = "0x60122DC")]
        [Address(RVA = "0x10DFE40", Offset = "0x10DE840", VA = "0x1810DFE40")]
        internal float _003Cget_StockRecoilDelta_003Eb__115_1(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122DC token=0x60122DC RVA=0x10DFE40");
        }

        [Token(Token = "0x60122DD")]
        [Address(RVA = "0x1101150", Offset = "0x10FFB50", VA = "0x181101150")]
        internal float _003Cget_ErgonomicsDelta_003Eb__121_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122DD token=0x60122DD RVA=0x1101150");
        }

        [Token(Token = "0x60122DE")]
        [Address(RVA = "0x11011B0", Offset = "0x10FFBB0", VA = "0x1811011B0")]
        internal float _003CGetSightingRange_003Eb__122_0(Mod x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122DE token=0x60122DE RVA=0x11011B0");
        }

        [Token(Token = "0x60122DF")]
        [Address(RVA = "0x1101210", Offset = "0x10FFC10", VA = "0x181101210")]
        internal bool _003Cget_EmptyTacticalSlotCount_003Eb__124_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122DF token=0x60122DF RVA=0x1101210");
        }

        [Token(Token = "0x60122E0")]
        [Address(RVA = "0x10BF1F0", Offset = "0x10BDBF0", VA = "0x1810BF1F0")]
        internal bool _003Cget_EmptyTacticalSlotCount_003Eb__124_1(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E0 token=0x60122E0 RVA=0x10BF1F0");
        }

        [Token(Token = "0x60122E1")]
        [Address(RVA = "0x10DFDE0", Offset = "0x10DE7E0", VA = "0x1810DFDE0")]
        internal int _003Cget_CenterOfImpactDelta_003Eb__136_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E1 token=0x60122E1 RVA=0x10DFDE0");
        }

        [Token(Token = "0x60122E2")]
        [Address(RVA = "0x1101270", Offset = "0x10FFC70", VA = "0x181101270")]
        internal bool _003Cget_StockDoubleActionAccuracyPenaltyMult_003Eb__138_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E2 token=0x60122E2 RVA=0x1101270");
        }

        [Token(Token = "0x60122E3")]
        [Address(RVA = "0x10DFD80", Offset = "0x10DE780", VA = "0x1810DFD80")]
        internal float _003Cget_VelocityDelta_003Eb__149_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E3 token=0x60122E3 RVA=0x10DFD80");
        }

        [Token(Token = "0x60122E4")]
        [Address(RVA = "0x11012F0", Offset = "0x10FFCF0", VA = "0x1811012F0")]
        internal bool _003CIsModSuitable_003Eb__154_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E4 token=0x60122E4 RVA=0x11012F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002F74")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass253_0
    {
        [Token(Token = "0x400FA74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemController itemController;
    }

    [Token(Token = "0x2002F75")]
    [CompilerGenerated]
    private sealed class _003Cget_Containers_003Ed__156
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FA75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FA76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400FA77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FA78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Weapon _003C_003E4__this;

        [Token(Token = "0x400FA79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FA7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Slot[] _003C_003E7__wrap2;

        [Token(Token = "0x400FA7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x17002EA4")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x60122E9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E9 token=0x60122E9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002EA5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60122EB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122EB token=0x60122EB RVA=0x765DD0"); }
        }

        [Token(Token = "0x60122E5")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Containers_003Ed__156(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E5 token=0x60122E5 RVA=0x76B320");
        }

        [Token(Token = "0x60122E6")]
        [Address(RVA = "0x1101350", Offset = "0x10FFD50", VA = "0x181101350", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E6 token=0x60122E6 RVA=0x1101350");
        }

        [Token(Token = "0x60122E7")]
        [Address(RVA = "0x1101420", Offset = "0x10FFE20", VA = "0x181101420", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E7 token=0x60122E7 RVA=0x1101420");
        }

        [Token(Token = "0x60122E8")]
        [Address(RVA = "0x11018C0", Offset = "0x11002C0", VA = "0x1811018C0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122E8 token=0x60122E8 RVA=0x11018C0");
        }

        [Token(Token = "0x60122EA")]
        [Address(RVA = "0x1101920", Offset = "0x1100320", VA = "0x181101920", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122EA token=0x60122EA RVA=0x1101920");
        }

        [Token(Token = "0x60122EC")]
        [Address(RVA = "0x1101960", Offset = "0x1100360", VA = "0x181101960", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122EC token=0x60122EC RVA=0x1101960");
        }

        [Token(Token = "0x60122ED")]
        [Address(RVA = "0x1101960", Offset = "0x1100360", VA = "0x181101960", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122ED token=0x60122ED RVA=0x1101960");
        }
    }

    [Token(Token = "0x400FA11")]
    public const string WEAPON_CLASS_PISTOL = "pistol";

    [Token(Token = "0x400FA12")]
    public const float MOA_ON_100_METERS = 2.9089f;

    [Token(Token = "0x400FA13")]
    private const float ERGONOMICS_MIN = 0f;

    [Token(Token = "0x400FA14")]
    private const float ERGONOMICS_MAX = 100f;

    [Token(Token = "0x400FA15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [Component]
    public readonly RepairableComponent Repairable;

    [Token(Token = "0x400FA16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [Component]
    public readonly FoldableComponent Foldable;

    [Token(Token = "0x400FA17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [Component]
    public readonly FireModeComponent FireMode;

    [Token(Token = "0x400FA18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [Component]
    public BuffComponent Buff;

    [Token(Token = "0x400FA19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Slot[] Chambers__BackingField;

    [Token(Token = "0x400FA1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _weaponInteractions;

    [Token(Token = "0x400FA1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Vector3[] _opticCalibrationPoints;

    [Token(Token = "0x400FA1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private TrajectoryCalculator _opticTrajectoryInfosForAGS;

    [Token(Token = "0x400FA1D")]
    public const float OVERHEAT_PROBLEMS_START = 100f;

    [Token(Token = "0x400FA1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static List<Mod> _preallocatedMods;

    [Token(Token = "0x400FA1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private readonly MalfunctionState MalfState__BackingField;

    [Token(Token = "0x400FA20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public EMalfunctionState TutorialMalf;

    [Token(Token = "0x400FA21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Slot _magSlotCache;

    [Token(Token = "0x400FA22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private bool _modsCacheValid;

    [Token(Token = "0x400FA23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private readonly List<Mod> _modsList;

    [Token(Token = "0x400FA24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private readonly HashSet<Slot> _modsCacheSlots;

    [Token(Token = "0x400FA25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public BindableState<int> AimIndex;

    [Token(Token = "0x400FA26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public bool CompatibleAmmo;

    [Token(Token = "0x400FA27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x101")]
    public bool Armed;

    [Token(Token = "0x400FA28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x102")]
    public bool IsUnderBarrelDeviceActive;

    [Token(Token = "0x400FA29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Func<EMalfunctionState, bool> m_OnMalfunctionValidate;

    [Token(Token = "0x400FA2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public bool CylinderHammerClosed;

    [Token(Token = "0x400FA2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private AmmoTemplate[] _shellsInChambers;

    [Token(Token = "0x400FA2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly string MagSlotId;

    [Token(Token = "0x17002E46")]
    public EReloadMode ReloadMode
    {
        [Token(Token = "0x6012214")]
        [Address(RVA = "0x10F38C0", Offset = "0x10F22C0", VA = "0x1810F38C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012214 token=0x6012214 RVA=0x10F38C0"); }
    }

    [Token(Token = "0x17002E47")]
    public string WeapClass
    {
        [Token(Token = "0x6012215")]
        [Address(RVA = "0x10F3A40", Offset = "0x10F2440", VA = "0x1810F3A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012215 token=0x6012215 RVA=0x10F3A40"); }
    }

    [Token(Token = "0x17002E48")]
    public EFireMode[] WeapFireType
    {
        [Token(Token = "0x6012216")]
        [Address(RVA = "0x10F3AA0", Offset = "0x10F24A0", VA = "0x1810F3AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012216 token=0x6012216 RVA=0x10F3AA0"); }
    }

    [Token(Token = "0x17002E49")]
    public float RecoilForceBack
    {
        [Token(Token = "0x6012217")]
        [Address(RVA = "0x10F3B00", Offset = "0x10F2500", VA = "0x1810F3B00", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012217 token=0x6012217 RVA=0x10F3B00"); }
    }

    [Token(Token = "0x17002E4A")]
    public bool IsBoltCatch
    {
        [Token(Token = "0x6012218")]
        [Address(RVA = "0x10F3B60", Offset = "0x10F2560", VA = "0x1810F3B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012218 token=0x6012218 RVA=0x10F3B60"); }
    }

    [Token(Token = "0x17002E4B")]
    public bool MustBoltBeOpennedForExternalReload
    {
        [Token(Token = "0x6012219")]
        [Address(RVA = "0x10F3BC0", Offset = "0x10F25C0", VA = "0x1810F3BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012219 token=0x6012219 RVA=0x10F3BC0"); }
    }

    [Token(Token = "0x17002E4C")]
    public bool MustBoltBeOpennedForInternalReload
    {
        [Token(Token = "0x601221A")]
        [Address(RVA = "0x10F3C20", Offset = "0x10F2620", VA = "0x1810F3C20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601221A token=0x601221A RVA=0x10F3C20"); }
    }

    [Token(Token = "0x17002E4D")]
    public bool BoltAction
    {
        [Token(Token = "0x601221B")]
        [Address(RVA = "0x10F3C80", Offset = "0x10F2680", VA = "0x1810F3C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601221B token=0x601221B RVA=0x10F3C80"); }
    }

    [Token(Token = "0x17002E4E")]
    public float DoubleActionAccuracyPenalty
    {
        [Token(Token = "0x601221C")]
        [Address(RVA = "0x10F3CE0", Offset = "0x10F26E0", VA = "0x1810F3CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601221C token=0x601221C RVA=0x10F3CE0"); }
    }

    [Token(Token = "0x17002E4F")]
    public bool CompactHandling
    {
        [Token(Token = "0x601221D")]
        [Address(RVA = "0x10F3D40", Offset = "0x10F2740", VA = "0x1810F3D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601221D token=0x601221D RVA=0x10F3D40"); }
    }

    [Token(Token = "0x17002E50")]
    public bool ManualBoltCatch
    {
        [Token(Token = "0x601221E")]
        [Address(RVA = "0x10F3DA0", Offset = "0x10F27A0", VA = "0x1810F3DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601221E token=0x601221E RVA=0x10F3DA0"); }
    }

    [Token(Token = "0x17002E51")]
    public float SightingRange
    {
        [Token(Token = "0x601221F")]
        [Address(RVA = "0x10F3E00", Offset = "0x10F2800", VA = "0x1810F3E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601221F token=0x601221F RVA=0x10F3E00"); }
    }

    [Token(Token = "0x17002E52")]
    public int FireRate
    {
        [Token(Token = "0x6012220")]
        [Address(RVA = "0x10F3E60", Offset = "0x10F2860", VA = "0x1810F3E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012220 token=0x6012220 RVA=0x10F3E60"); }
    }

    [Token(Token = "0x17002E53")]
    public bool AllowJam
    {
        [Token(Token = "0x6012221")]
        [Address(RVA = "0x10F3EB0", Offset = "0x10F28B0", VA = "0x1810F3EB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012221 token=0x6012221 RVA=0x10F3EB0"); }
    }

    [Token(Token = "0x17002E54")]
    public bool AllowFeed
    {
        [Token(Token = "0x6012222")]
        [Address(RVA = "0x10F3F10", Offset = "0x10F2910", VA = "0x1810F3F10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012222 token=0x6012222 RVA=0x10F3F10"); }
    }

    [Token(Token = "0x17002E55")]
    public bool AllowMisfire
    {
        [Token(Token = "0x6012223")]
        [Address(RVA = "0x10F3F70", Offset = "0x10F2970", VA = "0x1810F3F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012223 token=0x6012223 RVA=0x10F3F70"); }
    }

    [Token(Token = "0x17002E56")]
    public bool AllowSlide
    {
        [Token(Token = "0x6012224")]
        [Address(RVA = "0x10F3FD0", Offset = "0x10F29D0", VA = "0x1810F3FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012224 token=0x6012224 RVA=0x10F3FD0"); }
    }

    [Token(Token = "0x17002E57")]
    public bool AllowOverheat
    {
        [Token(Token = "0x6012225")]
        [Address(RVA = "0x10F4030", Offset = "0x10F2A30", VA = "0x1810F4030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012225 token=0x6012225 RVA=0x10F4030"); }
    }

    [Token(Token = "0x17002E58")]
    public bool AllowMalfunction
    {
        [Token(Token = "0x6012226")]
        [Address(RVA = "0x10F4090", Offset = "0x10F2A90", VA = "0x1810F4090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012226 token=0x6012226 RVA=0x10F4090"); }
    }

    [Token(Token = "0x17002E59")]
    public float BaseMalfunctionChance
    {
        [Token(Token = "0x6012227")]
        [Address(RVA = "0x10F4180", Offset = "0x10F2B80", VA = "0x1810F4180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012227 token=0x6012227 RVA=0x10F4180"); }
    }

    [Token(Token = "0x17002E5A")]
    public float DurabilityBurnRatio
    {
        [Token(Token = "0x6012228")]
        [Address(RVA = "0x10F41E0", Offset = "0x10F2BE0", VA = "0x1810F41E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012228 token=0x6012228 RVA=0x10F41E0"); }
    }

    [Token(Token = "0x17002E5B")]
    public float HeatFactorGun
    {
        [Token(Token = "0x6012229")]
        [Address(RVA = "0x10F4240", Offset = "0x10F2C40", VA = "0x1810F4240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012229 token=0x6012229 RVA=0x10F4240"); }
    }

    [Token(Token = "0x17002E5C")]
    public float CoolFactorGun
    {
        [Token(Token = "0x601222A")]
        [Address(RVA = "0x10F42A0", Offset = "0x10F2CA0", VA = "0x1810F42A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601222A token=0x601222A RVA=0x10F42A0"); }
    }

    [Token(Token = "0x17002E5D")]
    public float HeatFactorByShot
    {
        [Token(Token = "0x601222B")]
        [Address(RVA = "0x10F4300", Offset = "0x10F2D00", VA = "0x1810F4300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601222B token=0x601222B RVA=0x10F4300"); }
    }

    [Token(Token = "0x17002E5E")]
    public bool IsFlareGun
    {
        [Token(Token = "0x601222C")]
        [Address(RVA = "0x10F4360", Offset = "0x10F2D60", VA = "0x1810F4360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601222C token=0x601222C RVA=0x10F4360"); }
    }

    [Token(Token = "0x17002E5F")]
    public bool IsOneOff
    {
        [Token(Token = "0x601222D")]
        [Address(RVA = "0x10F43C0", Offset = "0x10F2DC0", VA = "0x1810F43C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601222D token=0x601222D RVA=0x10F43C0"); }
    }

    [Token(Token = "0x17002E60")]
    public bool IsGrenadeLauncher
    {
        [Token(Token = "0x601222E")]
        [Address(RVA = "0x10F4420", Offset = "0x10F2E20", VA = "0x1810F4420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601222E token=0x601222E RVA=0x10F4420"); }
    }

    [Token(Token = "0x17002E61")]
    public bool NoFiremodeOnBoltcatch
    {
        [Token(Token = "0x601222F")]
        [Address(RVA = "0x10F4480", Offset = "0x10F2E80", VA = "0x1810F4480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601222F token=0x601222F RVA=0x10F4480"); }
    }

    [Token(Token = "0x17002E62")]
    public string AmmoCaliber
    {
        [Token(Token = "0x6012230")]
        [Address(RVA = "0x10F44E0", Offset = "0x10F2EE0", VA = "0x1810F44E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012230 token=0x6012230 RVA=0x10F44E0"); }
    }

    [Token(Token = "0x17002E63")]
    public bool IsStationaryWeapon
    {
        [Token(Token = "0x6012231")]
        [Address(RVA = "0x10F4570", Offset = "0x10F2F70", VA = "0x1810F4570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012231 token=0x6012231 RVA=0x10F4570"); }
    }

    [Token(Token = "0x17002E64")]
    public bool IsBeltMachineGun
    {
        [Token(Token = "0x6012232")]
        [Address(RVA = "0x10F45D0", Offset = "0x10F2FD0", VA = "0x1810F45D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012232 token=0x6012232 RVA=0x10F45D0"); }
    }

    [Token(Token = "0x17002E65")]
    public bool BlockLeftStance
    {
        [Token(Token = "0x6012233")]
        [Address(RVA = "0x10F4630", Offset = "0x10F3030", VA = "0x1810F4630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012233 token=0x6012233 RVA=0x10F4630"); }
    }

    [Token(Token = "0x17002E66")]
    public bool WithAnimatorAiming
    {
        [Token(Token = "0x6012234")]
        [Address(RVA = "0x10F4690", Offset = "0x10F3090", VA = "0x1810F4690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012234 token=0x6012234 RVA=0x10F4690"); }
    }

    [Token(Token = "0x17002E67")]
    public bool IsMountable
    {
        [Token(Token = "0x6012235")]
        [Address(RVA = "0x10F46F0", Offset = "0x10F30F0", VA = "0x1810F46F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012235 token=0x6012235 RVA=0x10F46F0"); }
    }

    [Token(Token = "0x17002E68")]
    public bool UseAltMountBone
    {
        [Token(Token = "0x6012236")]
        [Address(RVA = "0x10F4750", Offset = "0x10F3150", VA = "0x1810F4750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012236 token=0x6012236 RVA=0x10F4750"); }
    }

    [Token(Token = "0x17002E69")]
    public bool CanUnloadAmmoByPlayer
    {
        [Token(Token = "0x6012237")]
        [Address(RVA = "0x10F47B0", Offset = "0x10F31B0", VA = "0x1810F47B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012237 token=0x6012237 RVA=0x10F47B0"); }
    }

    [Token(Token = "0x17002E6A")]
    public int SingleFireRate
    {
        [Token(Token = "0x6012238")]
        [Address(RVA = "0x10F4810", Offset = "0x10F3210", VA = "0x1810F4810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012238 token=0x6012238 RVA=0x10F4810"); }
    }

    [Token(Token = "0x17002E6B")]
    public bool CanQueueSecondShot
    {
        [Token(Token = "0x6012239")]
        [Address(RVA = "0x10F4A50", Offset = "0x10F3450", VA = "0x1810F4A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012239 token=0x6012239 RVA=0x10F4A50"); }
    }

    [Token(Token = "0x17002E6C")]
    public Slot[] Chambers
    {
        [Token(Token = "0x601223A")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0", Slot = "48")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601223A token=0x601223A RVA=0x722BC0"); }
        [Token(Token = "0x601223B")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601223B token=0x601223B RVA=0x722BD0"); }
    }

    [Token(Token = "0x17002E6D")]
    public Slot FirstFreeChamberSlot
    {
        [Token(Token = "0x601223C")]
        [Address(RVA = "0x10F4AB0", Offset = "0x10F34B0", VA = "0x1810F4AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601223C token=0x601223C RVA=0x10F4AB0"); }
    }

    [Token(Token = "0x17002E6E")]
    public Slot FirstLoadedChamberSlot
    {
        [Token(Token = "0x601223D")]
        [Address(RVA = "0x10F4B70", Offset = "0x10F3570", VA = "0x1810F4B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601223D token=0x601223D RVA=0x10F4B70"); }
    }

    [Token(Token = "0x17002E6F")]
    public Slot[] FreeChambersForLoading
    {
        [Token(Token = "0x601223E")]
        [Address(RVA = "0x10F4C30", Offset = "0x10F3630", VA = "0x1810F4C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601223E token=0x601223E RVA=0x10F4C30"); }
    }

    [Token(Token = "0x17002E70")]
    public int FreeChamberSlotsCount
    {
        [Token(Token = "0x601223F")]
        [Address(RVA = "0x10F4E10", Offset = "0x10F3810", VA = "0x1810F4E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601223F token=0x601223F RVA=0x10F4E10"); }
    }

    [Token(Token = "0x17002E71")]
    public bool IsMultiBarrel
    {
        [Token(Token = "0x6012240")]
        [Address(RVA = "0x10F4E30", Offset = "0x10F3830", VA = "0x1810F4E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012240 token=0x6012240 RVA=0x10F4E30"); }
    }

    [Token(Token = "0x17002E72")]
    public bool SupportsInternalReload
    {
        [Token(Token = "0x6012241")]
        [Address(RVA = "0x10F4E60", Offset = "0x10F3860", VA = "0x1810F4E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012241 token=0x6012241 RVA=0x10F4E60"); }
    }

    [Token(Token = "0x17002E73")]
    public bool Folded
    {
        [Token(Token = "0x6012243")]
        [Address(RVA = "0x10F4F00", Offset = "0x10F3900", VA = "0x1810F4F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012243 token=0x6012243 RVA=0x10F4F00"); }
    }

    [Token(Token = "0x17002E74")]
    public WeaponTemplateAudioSettings AudioSettings
    {
        [Token(Token = "0x6012244")]
        [Address(RVA = "0x10F4F70", Offset = "0x10F3970", VA = "0x1810F4F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012244 token=0x6012244 RVA=0x10F4F70"); }
    }

    [Token(Token = "0x17002E75")]
    public float DeviationCurve
    {
        [Token(Token = "0x6012246")]
        [Address(RVA = "0x10F6B00", Offset = "0x10F5500", VA = "0x1810F6B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012246 token=0x6012246 RVA=0x10F6B00"); }
    }

    [Token(Token = "0x17002E76")]
    private float DeviationMax
    {
        [Token(Token = "0x6012247")]
        [Address(RVA = "0x10F6BE0", Offset = "0x10F55E0", VA = "0x1810F6BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012247 token=0x6012247 RVA=0x10F6BE0"); }
    }

    [Token(Token = "0x17002E77")]
    public float RecoilBase
    {
        [Token(Token = "0x6012248")]
        [Address(RVA = "0x10F6CE0", Offset = "0x10F56E0", VA = "0x1810F6CE0", Slot = "40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012248 token=0x6012248 RVA=0x10F6CE0"); }
    }

    [Token(Token = "0x17002E78")]
    public float RecoilDelta
    {
        [Token(Token = "0x6012249")]
        [Address(RVA = "0x10F6D80", Offset = "0x10F5780", VA = "0x1810F6D80", Slot = "43")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012249 token=0x6012249 RVA=0x10F6D80"); }
    }

    [Token(Token = "0x17002E79")]
    public float StockRecoilDelta
    {
        [Token(Token = "0x601224A")]
        [Address(RVA = "0x10F7170", Offset = "0x10F5B70", VA = "0x1810F7170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601224A token=0x601224A RVA=0x10F7170"); }
    }

    [Token(Token = "0x17002E7A")]
    public float RecoilTotal
    {
        [Token(Token = "0x601224B")]
        [Address(RVA = "0x10F7460", Offset = "0x10F5E60", VA = "0x1810F7460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601224B token=0x601224B RVA=0x10F7460"); }
    }

    [Token(Token = "0x17002E7B")]
    public float ErgonomicsTotal
    {
        [Token(Token = "0x601224C")]
        [Address(RVA = "0x10F74B0", Offset = "0x10F5EB0", VA = "0x1810F74B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601224C token=0x601224C RVA=0x10F74B0"); }
    }

    [Token(Token = "0x17002E7C")]
    public float ErgonomicsDelta
    {
        [Token(Token = "0x601224D")]
        [Address(RVA = "0x10F7530", Offset = "0x10F5F30", VA = "0x1810F7530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601224D token=0x601224D RVA=0x10F7530"); }
    }

    [Token(Token = "0x17002E7D")]
    public int EmptyTacticalSlotCount
    {
        [Token(Token = "0x601224F")]
        [Address(RVA = "0x10F7990", Offset = "0x10F6390", VA = "0x1810F7990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601224F token=0x601224F RVA=0x10F7990"); }
    }

    [Token(Token = "0x17002E7E")]
    public bool CanReloadFast
    {
        [Token(Token = "0x6012250")]
        [Address(RVA = "0x10F7C80", Offset = "0x10F6680", VA = "0x1810F7C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012250 token=0x6012250 RVA=0x10F7C80"); }
    }

    [Token(Token = "0x17002E7F")]
    public bool CanLoadAmmoToChamber
    {
        [Token(Token = "0x6012251")]
        [Address(RVA = "0x10F7CE0", Offset = "0x10F66E0", VA = "0x1810F7CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012251 token=0x6012251 RVA=0x10F7CE0"); }
    }

    [Token(Token = "0x17002E80")]
    public float ShotgunDispersionBase
    {
        [Token(Token = "0x6012252")]
        [Address(RVA = "0x10F7D40", Offset = "0x10F6740", VA = "0x1810F7D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012252 token=0x6012252 RVA=0x10F7D40"); }
    }

    [Token(Token = "0x17002E81")]
    public float TotalShotgunDispersion
    {
        [Token(Token = "0x6012253")]
        [Address(RVA = "0x10F7E20", Offset = "0x10F6820", VA = "0x1810F7E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012253 token=0x6012253 RVA=0x10F7E20"); }
    }

    [Token(Token = "0x17002E82")]
    public float CenterOfImpactBase
    {
        [Token(Token = "0x6012254")]
        [Address(RVA = "0x10F7F20", Offset = "0x10F6920", VA = "0x1810F7F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012254 token=0x6012254 RVA=0x10F7F20"); }
    }

    [Token(Token = "0x17002E83")]
    public float CenterOfImpactDelta
    {
        [Token(Token = "0x6012255")]
        [Address(RVA = "0x10F8000", Offset = "0x10F6A00", VA = "0x1810F8000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012255 token=0x6012255 RVA=0x10F8000"); }
    }

    [Token(Token = "0x17002E84")]
    public float StockDoubleActionAccuracyPenaltyMult
    {
        [Token(Token = "0x6012256")]
        [Address(RVA = "0x10F81B0", Offset = "0x10F6BB0", VA = "0x1810F81B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012256 token=0x6012256 RVA=0x10F81B0"); }
    }

    [Token(Token = "0x17002E85")]
    public float TotalAccuracy
    {
        [Token(Token = "0x6012258")]
        [Address(RVA = "0x10F8430", Offset = "0x10F6E30", VA = "0x1810F8430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012258 token=0x6012258 RVA=0x10F8430"); }
    }

    [Token(Token = "0x17002E86")]
    public float VelocityBase
    {
        [Token(Token = "0x601225B")]
        [Address(RVA = "0x10F86D0", Offset = "0x10F70D0", VA = "0x1810F86D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601225B token=0x601225B RVA=0x10F86D0"); }
    }

    [Token(Token = "0x17002E87")]
    [CanBeNull]
    public AmmoTemplate CurrentAmmoTemplate
    {
        [Token(Token = "0x601225C")]
        [Address(RVA = "0x10F8700", Offset = "0x10F7100", VA = "0x1810F8700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601225C token=0x601225C RVA=0x10F8700"); }
    }

    [Token(Token = "0x17002E88")]
    public float VelocityDelta
    {
        [Token(Token = "0x601225D")]
        [Address(RVA = "0x10F88F0", Offset = "0x10F72F0", VA = "0x1810F88F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601225D token=0x601225D RVA=0x10F88F0"); }
    }

    [Token(Token = "0x17002E89")]
    public float SpeedFactor
    {
        [Token(Token = "0x601225E")]
        [Address(RVA = "0x10F8B00", Offset = "0x10F7500", VA = "0x1810F8B00", Slot = "41")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601225E token=0x601225E RVA=0x10F8B00"); }
    }

    [Token(Token = "0x17002E8A")]
    public float TotalVelocity
    {
        [Token(Token = "0x601225F")]
        [Address(RVA = "0x10F8B20", Offset = "0x10F7520", VA = "0x1810F8B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601225F token=0x601225F RVA=0x10F8B20"); }
    }

    [Token(Token = "0x17002E8B")]
    public override IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x6012261")]
        [Address(RVA = "0x10F8E30", Offset = "0x10F7830", VA = "0x1810F8E30", Slot = "29")]
        [IteratorStateMachine(typeof(_003Cget_Containers_003Ed__156))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012261 token=0x6012261 RVA=0x10F8E30"); }
    }

    [Token(Token = "0x17002E8C")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6012264")]
        [Address(RVA = "0x10F8FB0", Offset = "0x10F79B0", VA = "0x1810F8FB0", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012264 token=0x6012264 RVA=0x10F8FB0"); }
    }

    [Token(Token = "0x17002E8D")]
    public Vector3[] OpticCalibrationPointsForAll
    {
        [Token(Token = "0x6012266")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x06012266 nativeRVA=0x722C30.
            // Evidence: evidence/simple-method-candidates.json.
            return _opticCalibrationPoints;
        }
    }

    [Token(Token = "0x17002E8E")]
    public MalfunctionState MalfState
    {
        [Token(Token = "0x601226D")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "44")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601226D token=0x601226D RVA=0x722D10"); }
    }

    [Token(Token = "0x17002E8F")]
    private bool EFT_002EInventoryLogic_002EIWeapon_002EIsUnderbarrelWeapon
    {
        [Token(Token = "0x6012276")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "42")]
        get
        {
            // Reimplemented token=0x06012276 nativeRVA=0x6C3680.
            // Evidence: evidence/simple-method-candidates.json.
            return false;
        }
    }

    [Token(Token = "0x17002E90")]
    private Item EFT_002EInventoryLogic_002EIWeapon_002EItem
    {
        [Token(Token = "0x6012277")]
        [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "46")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012277 token=0x6012277 RVA=0xCE87D0"); }
    }

    [Token(Token = "0x17002E91")]
    private WeaponTemplate EFT_002EInventoryLogic_002EIWeapon_002EWeaponTemplate
    {
        [Token(Token = "0x6012278")]
        [Address(RVA = "0x10FBCF0", Offset = "0x10FA6F0", VA = "0x1810FBCF0", Slot = "47")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012278 token=0x6012278 RVA=0x10FBCF0"); }
    }

    [Token(Token = "0x17002E92")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x6012279")]
        [Address(RVA = "0x10FBD30", Offset = "0x10FA730", VA = "0x1810FBD30", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012279 token=0x6012279 RVA=0x10FBD30"); }
    }

    [Token(Token = "0x17002E93")]
    public new WeaponTemplate Template
    {
        [Token(Token = "0x601227B")]
        [Address(RVA = "0x10FBCF0", Offset = "0x10FA6F0", VA = "0x1810FBCF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601227B token=0x601227B RVA=0x10FBCF0"); }
    }

    [Token(Token = "0x17002E94")]
    public EFireMode SelectedFireMode
    {
        [Token(Token = "0x601227C")]
        [Address(RVA = "0x10FBDD0", Offset = "0x10FA7D0", VA = "0x1810FBDD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601227C token=0x601227C RVA=0x10FBDD0"); }
    }

    [Token(Token = "0x17002E95")]
    public bool HasChambers
    {
        [Token(Token = "0x601227D")]
        [Address(RVA = "0x10FBDF0", Offset = "0x10FA7F0", VA = "0x1810FBDF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601227D token=0x601227D RVA=0x10FBDF0"); }
    }

    [Token(Token = "0x17002E96")]
    public virtual bool CanLoadAmmo
    {
        [Token(Token = "0x601227E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "49")]
        get
        {
            // Reimplemented token=0x0601227E nativeRVA=0x746A10.
            // Evidence: evidence/simple-method-candidates.json.
            return true;
        }
    }

    [Token(Token = "0x17002E97")]
    public int ChamberAmmoCount
    {
        [Token(Token = "0x601227F")]
        [Address(RVA = "0x10FBE20", Offset = "0x10FA820", VA = "0x1810FBE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601227F token=0x601227F RVA=0x10FBE20"); }
    }

    [Token(Token = "0x17002E98")]
    public int ShellsInWeaponCount
    {
        [Token(Token = "0x6012280")]
        [Address(RVA = "0x10FBF40", Offset = "0x10FA940", VA = "0x1810FBF40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012280 token=0x6012280 RVA=0x10FBF40"); }
    }

    [Token(Token = "0x17002E99")]
    public int ShellsInChamberCount
    {
        [Token(Token = "0x6012281")]
        [Address(RVA = "0x10FC110", Offset = "0x10FAB10", VA = "0x1810FC110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012281 token=0x6012281 RVA=0x10FC110"); }
    }

    [Token(Token = "0x17002E9A")]
    public IEnumerable<Mod> Mods
    {
        [Token(Token = "0x6012283")]
        [Address(RVA = "0x10FC360", Offset = "0x10FAD60", VA = "0x1810FC360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012283 token=0x6012283 RVA=0x10FC360"); }
    }

    [Token(Token = "0x17002E9B")]
    public override IEnumerable<Slot> AllSlots
    {
        [Token(Token = "0x6012289")]
        [Address(RVA = "0x10FCF70", Offset = "0x10FB970", VA = "0x1810FCF70", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012289 token=0x6012289 RVA=0x10FCF70"); }
    }

    [Token(Token = "0x17002E9C")]
    public AmmoTemplate[] ShellsInChambers
    {
        [Token(Token = "0x601228C")]
        [Address(RVA = "0x10FD200", Offset = "0x10FBC00", VA = "0x1810FD200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601228C token=0x601228C RVA=0x10FD200"); }
        [Token(Token = "0x601228D")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601228D token=0x601228D RVA=0x723150"); }
    }

    [Token(Token = "0x17002E9D")]
    public bool HasShellsInChamberBarrelOnlyWeapon
    {
        [Token(Token = "0x6012290")]
        [Address(RVA = "0x10FD4B0", Offset = "0x10FBEB0", VA = "0x1810FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012290 token=0x6012290 RVA=0x10FD4B0"); }
    }

    [Token(Token = "0x140003A1")]
    public event Func<EMalfunctionState, bool> OnMalfunctionValidate
    {
        [Token(Token = "0x601228A")]
        [Address(RVA = "0x10FCFC0", Offset = "0x10FB9C0", VA = "0x1810FCFC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601228A token=0x601228A RVA=0x10FCFC0"); }
        [Token(Token = "0x601228B")]
        [Address(RVA = "0x10FD0E0", Offset = "0x10FBAE0", VA = "0x1810FD0E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601228B token=0x601228B RVA=0x10FD0E0"); }
    }

    [Token(Token = "0x6012242")]
    [Address(RVA = "0x10F4EA0", Offset = "0x10F38A0", VA = "0x1810F4EA0")]
    public FoldableComponent GetFoldable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012242 token=0x6012242 RVA=0x10F4EA0");
    }

    [Token(Token = "0x6012245")]
    [Address(RVA = "0x10F4FD0", Offset = "0x10F39D0", VA = "0x1810F4FD0")]
    public Weapon(string id, WeaponTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012245 token=0x6012245 RVA=0x10F4FD0");
    }

    [Token(Token = "0x601224E")]
    [Address(RVA = "0x10F7740", Offset = "0x10F6140", VA = "0x1810F7740")]
    public float GetSightingRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601224E token=0x601224E RVA=0x10F7740");
    }

    [Token(Token = "0x6012257")]
    [Address(RVA = "0x10F8390", Offset = "0x10F6D90", VA = "0x1810F8390")]
    public float GetTotalCenterOfImpact(bool includeAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012257 token=0x6012257 RVA=0x10F8390");
    }

    [Token(Token = "0x6012259")]
    [Address(RVA = "0x10F84B0", Offset = "0x10F6EB0", VA = "0x1810F84B0")]
    public float GetBarrelDeviation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012259 token=0x6012259 RVA=0x10F84B0");
    }

    [Token(Token = "0x601225A")]
    [Address(RVA = "0x10F8500", Offset = "0x10F6F00", VA = "0x1810F8500")]
    private float GetBarrelDeviation(float durability)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601225A token=0x601225A RVA=0x10F8500");
    }

    [Token(Token = "0x6012260")]
    [Address(RVA = "0x10F8B70", Offset = "0x10F7570", VA = "0x1810F8B70")]
    public bool IsModSuitable(Mod mod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012260 token=0x6012260 RVA=0x10F8B70");
    }

    [Token(Token = "0x6012262")]
    [Address(RVA = "0x10F8EE0", Offset = "0x10F78E0", VA = "0x1810F8EE0", Slot = "31")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012262 token=0x6012262 RVA=0x10F8EE0");
    }

    [Token(Token = "0x6012263")]
    [Address(RVA = "0x10DF0B0", Offset = "0x10DDAB0", VA = "0x1810DF0B0", Slot = "30")]
    public override IContainer GetContainer(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012263 token=0x6012263 RVA=0x10DF0B0");
    }

    [Token(Token = "0x6012265")]
    [Address(RVA = "0x10F9040", Offset = "0x10F7A40", VA = "0x1810F9040")]
    [OnDeserializing]
    private void OnDeserializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012265 token=0x6012265 RVA=0x10F9040");
    }

    [Token(Token = "0x6012267")]
    [Address(RVA = "0x10F9090", Offset = "0x10F7A90", VA = "0x1810F9090")]
    public void CreateOpticCalibrationPoints(SightComponent sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012267 token=0x6012267 RVA=0x10F9090");
    }

    [Token(Token = "0x6012268")]
    [Address(RVA = "0x10F9200", Offset = "0x10F7C00", VA = "0x1810F9200")]
    public void RecalculateOpticCalibrationPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012268 token=0x6012268 RVA=0x10F9200");
    }

    [Token(Token = "0x6012269")]
    [Address(RVA = "0x10F93B0", Offset = "0x10F7DB0", VA = "0x1810F93B0")]
    private void RecalculateScopeCalibrationPoints(SightComponent sight, int scopeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012269 token=0x6012269 RVA=0x10F93B0");
    }

    [Token(Token = "0x601226A")]
    [Address(RVA = "0x10F97C0", Offset = "0x10F81C0", VA = "0x1810F97C0")]
    public Vector3[] CreateOpticCalibrationData(
        int[] opticCalibrationDistances,
        AmmoTemplate ammoTemplate,
        float speedFactor,
        float deltaTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601226A token=0x601226A RVA=0x10F97C0");
    }

    [Token(Token = "0x601226B")]
    [Address(RVA = "0x10F9F00", Offset = "0x10F8900", VA = "0x1810F9F00")]
    public Vector3 CalculateShotDirectionForIron(Vector3 localPosition, float CachedSpeedFactor, int calibrationRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601226B token=0x601226B RVA=0x10F9F00");
    }

    [Token(Token = "0x601226C")]
    [Address(RVA = "0x10FA500", Offset = "0x10F8F00", VA = "0x1810FA500")]
    public Vector3 ZeroLevelPosition(Vector3 direction, Vector3 startPosition, float height, out float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601226C token=0x601226C RVA=0x10FA500");
    }

    [Token(Token = "0x601226E")]
    [Address(RVA = "0x10FA710", Offset = "0x10F9110", VA = "0x1810FA710")]
    public void OnShot(
        float ammoBurnRatio,
        float ammoHeatFactor,
        float skillWeaponTreatmentFactor,
        GlobalConfiguration.OverheatSettings overheatSettings,
        float pastTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601226E token=0x601226E RVA=0x10FA710");
    }

    [Token(Token = "0x601226F")]
    [Address(RVA = "0x10FAD70", Offset = "0x10F9770", VA = "0x1810FAD70")]
    public bool CanQuickdrawPistolAfterMalf(float pastTime, GlobalConfiguration.MalfunctionSettings malfSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601226F token=0x601226F RVA=0x10FAD70");
    }

    [Token(Token = "0x6012270")]
    [Address(RVA = "0x10FADB0", Offset = "0x10F97B0", VA = "0x1810FADB0")]
    public float GetCurrentOverheat(float pastTime, GlobalConfiguration.OverheatSettings overheatSettings, out float modsCoolFactor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012270 token=0x6012270 RVA=0x10FADB0");
    }

    [Token(Token = "0x6012271")]
    [Address(RVA = "0x10FB250", Offset = "0x10F9C50", VA = "0x1810FB250")]
    public float GetCurrentOverheat(
        float pastTime,
        GlobalConfiguration.OverheatSettings overheatSettings,
        List<Mod> weaponCurrentMods,
        out float modsCoolFactor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012271 token=0x6012271 RVA=0x10FB250");
    }

    [Token(Token = "0x6012272")]
    [Address(RVA = "0x10FB5D0", Offset = "0x10F9FD0", VA = "0x1810FB5D0")]
    public Vector2 GetCurrentOverheatBarrelMove(float pastTime, float timeToChangeDir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012272 token=0x6012272 RVA=0x10FB5D0");
    }

    [Token(Token = "0x6012273")]
    [Address(RVA = "0x10FB620", Offset = "0x10FA020", VA = "0x1810FB620")]
    public float GetDurabilityLossOnShot(
        float ammoBurnRatio,
        float overheatFactor,
        float skillWeaponTreatmentFactor,
        out float modsBurnRatio
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012273 token=0x6012273 RVA=0x10FB620");
    }

    [Token(Token = "0x6012274")]
    [Address(RVA = "0x10FB9C0", Offset = "0x10FA3C0", VA = "0x1810FB9C0")]
    public float GetShotOverheat(float ammoHeatFactor, float globalModHeatFactor, out float modsHeatFactor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012274 token=0x6012274 RVA=0x10FB9C0");
    }

    [Token(Token = "0x6012275")]
    [Address(RVA = "0x10FBCC0", Offset = "0x10FA6C0", VA = "0x1810FBCC0")]
    public bool ValidateMalfunction(EMalfunctionState malfState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012275 token=0x6012275 RVA=0x10FBCC0");
    }

    [Token(Token = "0x601227A")]
    [Address(RVA = "0x10FBD90", Offset = "0x10FA790", VA = "0x1810FBD90", Slot = "45")]
    private int EFT_002EInventoryLogic_002EIWeapon_002EGetCurrentMagazineCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601227A token=0x601227A RVA=0x10FBD90");
    }

    [Token(Token = "0x6012282")]
    [Address(RVA = "0x10FC230", Offset = "0x10FAC30", VA = "0x1810FC230", Slot = "24")]
    public override int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012282 token=0x6012282 RVA=0x10FC230");
    }

    [Token(Token = "0x6012284")]
    [Address(RVA = "0x10FC660", Offset = "0x10FB060", VA = "0x1810FC660")]
    private void SubscribeToModsSlots(IEnumerable<Slot> slots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012284 token=0x6012284 RVA=0x10FC660");
    }

    [Token(Token = "0x6012285")]
    [Address(RVA = "0x10FC9A0", Offset = "0x10FB3A0", VA = "0x1810FC9A0")]
    private void UnsubscribeFromModsSlots(IEnumerable<Slot> slots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012285 token=0x6012285 RVA=0x10FC9A0");
    }

    [Token(Token = "0x6012286")]
    [Address(RVA = "0x10FCCD0", Offset = "0x10FB6D0", VA = "0x1810FCCD0")]
    private void OnModSlotChanged(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012286 token=0x6012286 RVA=0x10FCCD0");
    }

    [Token(Token = "0x6012287")]
    [Address(RVA = "0x10FCDC0", Offset = "0x10FB7C0", VA = "0x1810FCDC0")]
    public int GetModsHashSumWithoutMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012287 token=0x6012287 RVA=0x10FCDC0");
    }

    [Token(Token = "0x6012288")]
    [CanBeNull]
    public T GetFirstOrDefaultMod<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012288 token=0x6012288 RVA=unavailable");
    }

    [Token(Token = "0x601228E")]
    [Address(RVA = "0x10FD360", Offset = "0x10FBD60", VA = "0x1810FD360")]
    public void GetShellsIndexes(List<int> shellsIndexes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601228E token=0x601228E RVA=0x10FD360");
    }

    [Token(Token = "0x601228F")]
    [Address(RVA = "0x10FD440", Offset = "0x10FBE40", VA = "0x1810FD440")]
    public int GetShellsInWeaponCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601228F token=0x601228F RVA=0x10FD440");
    }

    [Token(Token = "0x6012291")]
    [Address(RVA = "0x10FD510", Offset = "0x10FBF10", VA = "0x1810FD510")]
    [CanBeNull]
    public Slot GetMagazineSlot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012291 token=0x6012291 RVA=0x10FD510");
    }

    [Token(Token = "0x6012292")]
    [Address(RVA = "0x10FD660", Offset = "0x10FC060", VA = "0x1810FD660")]
    public bool HasMagazineWithBelt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012292 token=0x6012292 RVA=0x10FD660");
    }

    [Token(Token = "0x6012293")]
    [Address(RVA = "0x10FD6D0", Offset = "0x10FC0D0", VA = "0x1810FD6D0", Slot = "25")]
    public override Magazine GetCurrentMagazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012293 token=0x6012293 RVA=0x10FD6D0");
    }

    [Token(Token = "0x6012294")]
    [Address(RVA = "0x10FBD90", Offset = "0x10FA790", VA = "0x1810FBD90")]
    public int GetCurrentMagazineCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012294 token=0x6012294 RVA=0x10FBD90");
    }

    [Token(Token = "0x6012295")]
    [Address(RVA = "0x10FD770", Offset = "0x10FC170", VA = "0x1810FD770")]
    public int GetMaxMagazineCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012295 token=0x6012295 RVA=0x10FD770");
    }

    [Token(Token = "0x6012296")]
    [Address(RVA = "0x10FD7B0", Offset = "0x10FC1B0", VA = "0x1810FD7B0")]
    [CanBeNull]
    public Launcher GetUnderbarrelWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012296 token=0x6012296 RVA=0x10FD7B0");
    }

    [Token(Token = "0x6012297")]
    [Address(RVA = "0x10FD860", Offset = "0x10FC260", VA = "0x1810FD860")]
    [CanBeNull]
    public Slot GetLauncherSlot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012297 token=0x6012297 RVA=0x10FD860");
    }

    [Token(Token = "0x6012298")]
    [Address(RVA = "0x10FDA50", Offset = "0x10FC450", VA = "0x1810FDA50", Slot = "37")]
    public override OperationResult Apply([NotNull] ItemController itemController, [NotNull] Item item, int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012298 token=0x6012298 RVA=0x10FDA50");
    }

    [Token(Token = "0x6012299")]
    [Address(RVA = "0x10FE220", Offset = "0x10FCC20", VA = "0x1810FE220")]
    static Weapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012299 token=0x6012299 RVA=0x10FE220");
    }

    [Token(Token = "0x601229A")]
    [Address(RVA = "0x10FE830", Offset = "0x10FD230", VA = "0x1810FE830")]
    [CompilerGenerated]
    private Slot _003C_002Ector_003Eb__105_0(Slot x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601229A token=0x601229A RVA=0x10FE830");
    }

    [Token(Token = "0x601229B")]
    [Address(RVA = "0x10FE910", Offset = "0x10FD310", VA = "0x1810FE910")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601229B token=0x601229B RVA=0x10FE910");
    }

    [Token(Token = "0x601229C")]
    [Address(RVA = "0x10FE970", Offset = "0x10FD370", VA = "0x1810FE970")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601229C token=0x601229C RVA=0x10FE970");
    }

    [Token(Token = "0x601229D")]
    [Address(RVA = "0x10FE980", Offset = "0x10FD380", VA = "0x1810FE980")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601229D token=0x601229D RVA=0x10FE980");
    }

    [Token(Token = "0x601229E")]
    [Address(RVA = "0x10FEA40", Offset = "0x10FD440", VA = "0x1810FEA40")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601229E token=0x601229E RVA=0x10FEA40");
    }

    [Token(Token = "0x601229F")]
    [Address(RVA = "0x10FEA50", Offset = "0x10FD450", VA = "0x1810FEA50")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601229F token=0x601229F RVA=0x10FEA50");
    }

    [Token(Token = "0x60122A0")]
    [Address(RVA = "0x10FEB40", Offset = "0x10FD540", VA = "0x1810FEB40")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A0 token=0x60122A0 RVA=0x10FEB40");
    }

    [Token(Token = "0x60122A1")]
    [Address(RVA = "0x10FED40", Offset = "0x10FD740", VA = "0x1810FED40")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_9()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A1 token=0x60122A1 RVA=0x10FED40");
    }

    [Token(Token = "0x60122A2")]
    [Address(RVA = "0x10FED50", Offset = "0x10FD750", VA = "0x1810FED50")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_10()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A2 token=0x60122A2 RVA=0x10FED50");
    }

    [Token(Token = "0x60122A3")]
    [Address(RVA = "0x10FEE10", Offset = "0x10FD810", VA = "0x1810FEE10")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_12()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A3 token=0x60122A3 RVA=0x10FEE10");
    }

    [Token(Token = "0x60122A4")]
    [Address(RVA = "0x10FEE70", Offset = "0x10FD870", VA = "0x1810FEE70")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_13()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A4 token=0x60122A4 RVA=0x10FEE70");
    }

    [Token(Token = "0x60122A5")]
    [Address(RVA = "0x10FEE80", Offset = "0x10FD880", VA = "0x1810FEE80")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_14()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A5 token=0x60122A5 RVA=0x10FEE80");
    }

    [Token(Token = "0x60122A6")]
    [Address(RVA = "0x10FEFC0", Offset = "0x10FD9C0", VA = "0x1810FEFC0")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_16()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A6 token=0x60122A6 RVA=0x10FEFC0");
    }

    [Token(Token = "0x60122A7")]
    [Address(RVA = "0x10FEE70", Offset = "0x10FD870", VA = "0x1810FEE70")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_17()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A7 token=0x60122A7 RVA=0x10FEE70");
    }

    [Token(Token = "0x60122A8")]
    [Address(RVA = "0x10FF020", Offset = "0x10FDA20", VA = "0x1810FF020")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_18()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A8 token=0x60122A8 RVA=0x10FF020");
    }

    [Token(Token = "0x60122A9")]
    [Address(RVA = "0x10F86D0", Offset = "0x10F70D0", VA = "0x1810F86D0")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_20()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122A9 token=0x60122A9 RVA=0x10F86D0");
    }

    [Token(Token = "0x60122AA")]
    [Address(RVA = "0x10FF160", Offset = "0x10FDB60", VA = "0x1810FF160")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_21()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122AA token=0x60122AA RVA=0x10FF160");
    }

    [Token(Token = "0x60122AB")]
    [Address(RVA = "0x10FF170", Offset = "0x10FDB70", VA = "0x1810FF170")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_22()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122AB token=0x60122AB RVA=0x10FF170");
    }

    [Token(Token = "0x60122AC")]
    [Address(RVA = "0x10FF300", Offset = "0x10FDD00", VA = "0x1810FF300")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_24()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122AC token=0x60122AC RVA=0x10FF300");
    }

    [Token(Token = "0x60122AD")]
    [Address(RVA = "0x10FF360", Offset = "0x10FDD60", VA = "0x1810FF360")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_25()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122AD token=0x60122AD RVA=0x10FF360");
    }

    [Token(Token = "0x60122AE")]
    [Address(RVA = "0x10FF400", Offset = "0x10FDE00", VA = "0x1810FF400")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_27()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122AE token=0x60122AE RVA=0x10FF400");
    }

    [Token(Token = "0x60122AF")]
    [Address(RVA = "0x10FF430", Offset = "0x10FDE30", VA = "0x1810FF430")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_28()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122AF token=0x60122AF RVA=0x10FF430");
    }

    [Token(Token = "0x60122B0")]
    [Address(RVA = "0x10FF4B0", Offset = "0x10FDEB0", VA = "0x1810FF4B0")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_30()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B0 token=0x60122B0 RVA=0x10FF4B0");
    }

    [Token(Token = "0x60122B1")]
    [Address(RVA = "0x10FF510", Offset = "0x10FDF10", VA = "0x1810FF510")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_31()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B1 token=0x60122B1 RVA=0x10FF510");
    }

    [Token(Token = "0x60122B2")]
    [Address(RVA = "0x10FF630", Offset = "0x10FE030", VA = "0x1810FF630")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__105_33()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B2 token=0x60122B2 RVA=0x10FF630");
    }

    [Token(Token = "0x60122B3")]
    [Address(RVA = "0x10FF690", Offset = "0x10FE090", VA = "0x1810FF690")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__105_34()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B3 token=0x60122B3 RVA=0x10FF690");
    }

    [Token(Token = "0x60122B4")]
    [Address(RVA = "0x10DFBF0", Offset = "0x10DE5F0", VA = "0x1810DFBF0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<IContainer> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B4 token=0x60122B4 RVA=0x10DFBF0");
    }

    [Token(Token = "0x60122B5")]
    [Address(RVA = "0x10FF7B0", Offset = "0x10FE1B0", VA = "0x1810FF7B0")]
    [CompilerGenerated]
    private static IResult _003CApply_003Eg__CheckActiveEvents_007C253_0(ItemAddress itemAddress, ref _003C_003Ec__DisplayClass253_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060122B5 token=0x60122B5 RVA=0x10FF7B0");
    }
}
