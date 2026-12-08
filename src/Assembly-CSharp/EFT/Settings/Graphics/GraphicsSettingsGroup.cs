// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;
using RenderStackStructure.DLSS;
using UnityEngine;

namespace EFT.Settings.Graphics;

[Token(Token = "0x200229F")]
public sealed class GraphicsSettingsGroup : SettingsGroup<GraphicsSettingsGroup>
{
    [Token(Token = "0x20022A0")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C745")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<ESSAOMode, ESSAOMode> _003C0_003E__NormalizeSsaoMode;
    }

    [Serializable]
    [Token(Token = "0x20022A1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C746")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C747")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<int, int> _003C_003E9__61_0;

        [Token(Token = "0x400C748")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<int, int> _003C_003E9__61_1;

        [Token(Token = "0x400C749")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<float, float> _003C_003E9__61_2;

        [Token(Token = "0x400C74A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<int, int> _003C_003E9__61_3;

        [Token(Token = "0x400C74B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<int, int> _003C_003E9__61_4;

        [Token(Token = "0x400C74C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<float, float> _003C_003E9__61_5;

        [Token(Token = "0x400C74D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<float, float> _003C_003E9__61_6;

        [Token(Token = "0x400C74E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<ENvidiaReflexMode, ENvidiaReflexMode> _003C_003E9__61_7;

        [Token(Token = "0x600DE5B")]
        [Address(RVA = "0xC4B400", Offset = "0xC49E00", VA = "0x180C4B400")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE5B token=0x600DE5B RVA=0xC4B400");
        }

        [Token(Token = "0x600DE5C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE5C token=0x600DE5C RVA=0x6C2000");
        }

        [Token(Token = "0x600DE5D")]
        [Address(RVA = "0xC4B4A0", Offset = "0xC49EA0", VA = "0x180C4B4A0")]
        internal int _003C_002Ector_003Eb__61_0(int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE5D token=0x600DE5D RVA=0xC4B4A0");
        }

        [Token(Token = "0x600DE5E")]
        [Address(RVA = "0xC4B4A0", Offset = "0xC49EA0", VA = "0x180C4B4A0")]
        internal int _003C_002Ector_003Eb__61_1(int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE5E token=0x600DE5E RVA=0xC4B4A0");
        }

        [Token(Token = "0x600DE5F")]
        [Address(RVA = "0xC4B4C0", Offset = "0xC49EC0", VA = "0x180C4B4C0")]
        internal float _003C_002Ector_003Eb__61_2(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE5F token=0x600DE5F RVA=0xC4B4C0");
        }

        [Token(Token = "0x600DE60")]
        [Address(RVA = "0xC4B4E0", Offset = "0xC49EE0", VA = "0x180C4B4E0")]
        internal int _003C_002Ector_003Eb__61_3(int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE60 token=0x600DE60 RVA=0xC4B4E0");
        }

        [Token(Token = "0x600DE61")]
        [Address(RVA = "0xC4B500", Offset = "0xC49F00", VA = "0x180C4B500")]
        internal int _003C_002Ector_003Eb__61_4(int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE61 token=0x600DE61 RVA=0xC4B500");
        }

        [Token(Token = "0x600DE62")]
        [Address(RVA = "0xC4B520", Offset = "0xC49F20", VA = "0x180C4B520")]
        internal float _003C_002Ector_003Eb__61_5(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE62 token=0x600DE62 RVA=0xC4B520");
        }

        [Token(Token = "0x600DE63")]
        [Address(RVA = "0xC4B540", Offset = "0xC49F40", VA = "0x180C4B540")]
        internal float _003C_002Ector_003Eb__61_6(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE63 token=0x600DE63 RVA=0xC4B540");
        }

        [Token(Token = "0x600DE64")]
        [Address(RVA = "0xC4B560", Offset = "0xC49F60", VA = "0x180C4B560")]
        internal ENvidiaReflexMode _003C_002Ector_003Eb__61_7(ENvidiaReflexMode value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE64 token=0x600DE64 RVA=0xC4B560");
        }
    }

    [Token(Token = "0x20022A2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass66_0
    {
        [Token(Token = "0x400C74F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public byte displayIndex;

        [Token(Token = "0x600DE65")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass66_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE65 token=0x600DE65 RVA=0x6C2000");
        }

        [Token(Token = "0x600DE66")]
        [Address(RVA = "0xC4B580", Offset = "0xC49F80", VA = "0x180C4B580")]
        internal bool _003CGetStoredDisplaySettings_003Eb__0(StoredDisplaySettings stored)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE66 token=0x600DE66 RVA=0xC4B580");
        }
    }

    [Token(Token = "0x20022A3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass68_0
    {
        [Token(Token = "0x400C750")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EftDisplaySettings displaySettings;

        [Token(Token = "0x600DE67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass68_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE67 token=0x600DE67 RVA=0x6C2000");
        }

        [Token(Token = "0x600DE68")]
        [Address(RVA = "0xC4B580", Offset = "0xC49F80", VA = "0x180C4B580")]
        internal bool _003CStoreDisplaySettings_003Eb__0(StoredDisplaySettings stored)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE68 token=0x600DE68 RVA=0xC4B580");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20022A4")]
    [CompilerGenerated]
    private struct _003CApplyDisplaySettingsAsync_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x400C751")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C752")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftDisplaySettings> _003C_003Et__builder;

        [Token(Token = "0x400C753")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GraphicsSettingsGroup _003C_003E4__this;

        [Token(Token = "0x400C754")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EftDisplaySettings displaySettings;

        [Token(Token = "0x400C755")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<EftDisplaySettings> _003C_003Eu__1;

        [Token(Token = "0x600DE69")]
        [Address(RVA = "0xC4B5A0", Offset = "0xC49FA0", VA = "0x180C4B5A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE69 token=0x600DE69 RVA=0xC4B5A0");
        }

        [Token(Token = "0x600DE6A")]
        [Address(RVA = "0xC4BA30", Offset = "0xC4A430", VA = "0x180C4BA30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE6A token=0x600DE6A RVA=0xC4BA30");
        }
    }

    [Token(Token = "0x400C71C")]
    private const long DLSS_BALANCED_TRIGGER = 3686400L;

    [Token(Token = "0x400C71D")]
    private const long DLSS_PERFORMANCE_TRIGGER = 8294400L;

    [Token(Token = "0x400C71E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static EHBAOShowMode HBAOShowMode;

    [Token(Token = "0x400C71F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly List<StoredDisplaySettings> Stored;

    [Token(Token = "0x400C720")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly GameSetting<EftDisplaySettings> DisplaySettings;

    [Token(Token = "0x400C721")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool InApplyDisplaySettingsProcess__BackingField;

    [Token(Token = "0x400C722")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public readonly GameSetting<int?> GraphicsQuality;

    [Token(Token = "0x400C723")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public readonly GameSetting<int> ShadowsQuality;

    [Token(Token = "0x400C724")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public readonly GameSetting<int> TextureQuality;

    [Token(Token = "0x400C725")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly GameSetting<CloudsMode> CloudsQuality;

    [Token(Token = "0x400C726")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly GameSetting<bool> SDMode;

    [Token(Token = "0x400C727")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly GameSetting<bool> VSync;

    [Token(Token = "0x400C728")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly GameSetting<int> LobbyFramerate;

    [Token(Token = "0x400C729")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly GameSetting<int> GameFramerate;

    [Token(Token = "0x400C72A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public readonly GameSetting<bool> DisableGameFramerateLimit;

    [Token(Token = "0x400C72B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public readonly GameSetting<ESamplingMode> SuperSampling;

    [Token(Token = "0x400C72C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public readonly GameSetting<AnisotropicFiltering> AnisotropicFiltering;

    [Token(Token = "0x400C72D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly GameSetting<float> OverallVisibility;

    [Token(Token = "0x400C72E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public readonly GameSetting<float> LodBias;

    [Token(Token = "0x400C72F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public readonly GameSetting<int> MipStreamingBufferSize;

    [Token(Token = "0x400C730")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public readonly GameSetting<int> MipStreamingIOCount;

    [Token(Token = "0x400C731")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public readonly GameSetting<ESSAOMode> Ssao;

    [Token(Token = "0x400C732")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public readonly GameSetting<float> Sharpen;

    [Token(Token = "0x400C733")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public readonly GameSetting<ESSRMode> SSR;

    [Token(Token = "0x400C734")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public readonly GameSetting<EAntialiasingMode> AntiAliasing;

    [Token(Token = "0x400C735")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public readonly GameSetting<ENvidiaReflexMode> NVidiaReflex;

    [Token(Token = "0x400C736")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public readonly GameSetting<bool> HighQualityFog;

    [Token(Token = "0x400C737")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public readonly GameSetting<bool> GrassShadow;

    [Token(Token = "0x400C738")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public readonly GameSetting<bool> ChromaticAberrations;

    [Token(Token = "0x400C739")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public readonly GameSetting<bool> Noise;

    [Token(Token = "0x400C73A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public readonly GameSetting<bool> ZBlur;

    [Token(Token = "0x400C73B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public readonly GameSetting<bool> AreaLightsInstancing;

    [Token(Token = "0x400C73C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public readonly GameSetting<bool> HighQualityColor;

    [Token(Token = "0x400C73D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public readonly GameSetting<bool> SdTarkovStreets;

    [Token(Token = "0x400C73E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public readonly GameSetting<ESSRMode> VolumetricLight;

    [Token(Token = "0x400C73F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public readonly GameSetting<EDLSSMode> DLSSMode;

    [Token(Token = "0x400C740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public readonly GameSetting<EFSR2Mode> FSR2Mode;

    [Token(Token = "0x400C741")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public readonly GameSetting<EFSR3Mode> FSR3Mode;

    [Token(Token = "0x400C742")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public readonly GameSetting<EDLSSPreset> DLSSPreset;

    [Token(Token = "0x400C743")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CanBeNull]
    private readonly GraphicsSettingsController _controller;

    [Token(Token = "0x400C744")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private string SystemMessageLocale__BackingField;

    [Token(Token = "0x17001FC7")]
    public bool InApplyDisplaySettingsProcess
    {
        [Token(Token = "0x600DE31")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DE31 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InApplyDisplaySettingsProcess__BackingField;
        }
        [Token(Token = "0x600DE32")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600DE32 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InApplyDisplaySettingsProcess__BackingField = value;
        }
    }

    [Token(Token = "0x17001FC8")]
    public bool DLSSEnabled
    {
        [Token(Token = "0x600DE33")]
        [Address(RVA = "0xC47B40", Offset = "0xC46540", VA = "0x180C47B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE33 token=0x600DE33 RVA=0xC47B40"); }
    }

    [Token(Token = "0x17001FC9")]
    public bool FSR2Enabled
    {
        [Token(Token = "0x600DE34")]
        [Address(RVA = "0xC47BE0", Offset = "0xC465E0", VA = "0x180C47BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE34 token=0x600DE34 RVA=0xC47BE0"); }
    }

    [Token(Token = "0x17001FCA")]
    public bool FSR3Enabled
    {
        [Token(Token = "0x600DE35")]
        [Address(RVA = "0xC47C80", Offset = "0xC46680", VA = "0x180C47C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE35 token=0x600DE35 RVA=0xC47C80"); }
    }

    [Token(Token = "0x17001FCB")]
    public float ShadowDistance
    {
        [Token(Token = "0x600DE36")]
        [Address(RVA = "0xC47D20", Offset = "0xC46720", VA = "0x180C47D20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE36 token=0x600DE36 RVA=0xC47D20"); }
    }

    [Token(Token = "0x17001FCC")]
    public float SuperSamplingFactor
    {
        [Token(Token = "0x600DE37")]
        [Address(RVA = "0xC47E00", Offset = "0xC46800", VA = "0x180C47E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE37 token=0x600DE37 RVA=0xC47E00"); }
    }

    [Token(Token = "0x17001FCD")]
    [JsonProperty]
    public string SystemMessage
    {
        [Token(Token = "0x600DE38")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE38 token=0x600DE38 RVA=0x809550"); }
    }

    [Token(Token = "0x17001FCE")]
    [JsonIgnore]
    public string SystemMessageLocale
    {
        [Token(Token = "0x600DE39")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DE39 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SystemMessageLocale__BackingField;
        }
        [Token(Token = "0x600DE3A")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE3A token=0x600DE3A RVA=0x809550"); }
    }

    [Token(Token = "0x600DE2F")]
    [Address(RVA = "0xC479E0", Offset = "0xC463E0", VA = "0x180C479E0")]
    public static void Apply([Optional] [MetadataOffset(Offset = "0x10DBCC")] bool? hbaoShowMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE2F token=0x600DE2F RVA=0xC479E0");
    }

    [Token(Token = "0x600DE30")]
    [Address(RVA = "0xC47A40", Offset = "0xC46440", VA = "0x180C47A40")]
    public bool TryNormalizeStoredSsao()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE30 token=0x600DE30 RVA=0xC47A40");
    }

    [Token(Token = "0x600DE3B")]
    [Address(RVA = "0xC47F00", Offset = "0xC46900", VA = "0x180C47F00")]
    public GraphicsSettingsGroup([CanBeNull] GraphicsSettingsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE3B token=0x600DE3B RVA=0xC47F00");
    }

    [Token(Token = "0x600DE3C")]
    [Address(RVA = "0xC49DB0", Offset = "0xC487B0", VA = "0x180C49DB0")]
    private Task<EftDisplaySettings> ApplyDisplaySettings(EftDisplaySettings displaySettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE3C token=0x600DE3C RVA=0xC49DB0");
    }

    [Token(Token = "0x600DE3D")]
    [Address(RVA = "0xC4A010", Offset = "0xC48A10", VA = "0x180C4A010")]
    [AsyncStateMachine(typeof(_003CApplyDisplaySettingsAsync_003Ed__63))]
    private Task<EftDisplaySettings> ApplyDisplaySettingsAsync(EftDisplaySettings displaySettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE3D token=0x600DE3D RVA=0xC4A010");
    }

    [Token(Token = "0x600DE3E")]
    [Address(RVA = "0xC4A1C0", Offset = "0xC48BC0", VA = "0x180C4A1C0")]
    public EftDisplaySettings GetStoredDisplaySettings(byte displayIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE3E token=0x600DE3E RVA=0xC4A1C0");
    }

    [Token(Token = "0x600DE3F")]
    [Address(RVA = "0xC4A270", Offset = "0xC48C70", VA = "0x180C4A270")]
    public EftDisplaySettings GetStoredDisplaySettings(FullScreenMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE3F token=0x600DE3F RVA=0xC4A270");
    }

    [Token(Token = "0x600DE40")]
    [Address(RVA = "0xC4A320", Offset = "0xC48D20", VA = "0x180C4A320")]
    private void GetStoredDisplaySettings(ref EftDisplaySettings displaySettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE40 token=0x600DE40 RVA=0xC4A320");
    }

    [Token(Token = "0x600DE41")]
    [Address(RVA = "0xC4A580", Offset = "0xC48F80", VA = "0x180C4A580")]
    private static void ValidateStoredDisplayResolution(ref EftDisplaySettings displaySettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE41 token=0x600DE41 RVA=0xC4A580");
    }

    [Token(Token = "0x600DE42")]
    [Address(RVA = "0xC4A6F0", Offset = "0xC490F0", VA = "0x180C4A6F0")]
    private void StoreDisplaySettings(EftDisplaySettings displaySettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE42 token=0x600DE42 RVA=0xC4A6F0");
    }

    [Token(Token = "0x600DE43")]
    [Address(RVA = "0xC4A900", Offset = "0xC49300", VA = "0x180C4A900")]
    public static int TextureQualityToMipBias(int quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE43 token=0x600DE43 RVA=0xC4A900");
    }

    [Token(Token = "0x600DE44")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
    public float GetMipStreamingBias()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE44 token=0x600DE44 RVA=0x7D5FC0");
    }

    [Token(Token = "0x600DE45")]
    [Address(RVA = "0xC4A9B0", Offset = "0xC493B0", VA = "0x180C4A9B0")]
    public bool IsDLSSModeAllowed(EDLSSMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE45 token=0x600DE45 RVA=0xC4A9B0");
    }

    [Token(Token = "0x600DE46")]
    [Address(RVA = "0xC4AA30", Offset = "0xC49430", VA = "0x180C4AA30")]
    private EDLSSMode DLSSModeProcessor(EDLSSMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE46 token=0x600DE46 RVA=0xC4AA30");
    }

    [Token(Token = "0x600DE47")]
    [Address(RVA = "0xC4AAB0", Offset = "0xC494B0", VA = "0x180C4AAB0")]
    private static ESSAOMode NormalizeSsaoMode(ESSAOMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE47 token=0x600DE47 RVA=0xC4AAB0");
    }

    [Token(Token = "0x600DE48")]
    [Address(RVA = "0xC4AB00", Offset = "0xC49500", VA = "0x180C4AB00")]
    private ESSRMode VolumetricModeProcessor(ESSRMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE48 token=0x600DE48 RVA=0xC4AB00");
    }

    [Token(Token = "0x600DE49")]
    [Address(RVA = "0xC4AB50", Offset = "0xC49550", VA = "0x180C4AB50")]
    private static EDLSSMode GetValidatedDLSSMode(EDLSSMode mode, EftResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE49 token=0x600DE49 RVA=0xC4AB50");
    }

    [Token(Token = "0x600DE4A")]
    [Address(RVA = "0xC4ABE0", Offset = "0xC495E0", VA = "0x180C4ABE0")]
    public bool IsVolumetricQualityAllowed(ESSRMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE4A token=0x600DE4A RVA=0xC4ABE0");
    }

    [Token(Token = "0x600DE4B")]
    [Address(RVA = "0xC4AC40", Offset = "0xC49640", VA = "0x180C4AC40")]
    public bool IsFSR2ModeAllowed(EFSR2Mode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE4B token=0x600DE4B RVA=0xC4AC40");
    }

    [Token(Token = "0x600DE4C")]
    [Address(RVA = "0xC4ACA0", Offset = "0xC496A0", VA = "0x180C4ACA0")]
    public bool IsFSR3ModeAllowed(EFSR3Mode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE4C token=0x600DE4C RVA=0xC4ACA0");
    }

    [Token(Token = "0x600DE4D")]
    [Address(RVA = "0xC4AD00", Offset = "0xC49700", VA = "0x180C4AD00")]
    private EFSR2Mode FSR2ModeProcessor(EFSR2Mode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE4D token=0x600DE4D RVA=0xC4AD00");
    }

    [Token(Token = "0x600DE4E")]
    [Address(RVA = "0xC4AD70", Offset = "0xC49770", VA = "0x180C4AD70")]
    private EFSR3Mode FSR3ModeProcessor(EFSR3Mode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE4E token=0x600DE4E RVA=0xC4AD70");
    }

    [Token(Token = "0x600DE4F")]
    [Address(RVA = "0x968790", Offset = "0x967190", VA = "0x180968790")]
    private static EFSR2Mode GetValidatedFSR2Mode(EFSR2Mode mode, EftResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE4F token=0x600DE4F RVA=0x968790");
    }

    [Token(Token = "0x600DE50")]
    [Address(RVA = "0x968790", Offset = "0x967190", VA = "0x180968790")]
    private static EFSR3Mode GetValidatedFSR3Mode(EFSR3Mode mode, EftResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE50 token=0x600DE50 RVA=0x968790");
    }

    [Token(Token = "0x600DE51")]
    [Address(RVA = "0xC4ADE0", Offset = "0xC497E0", VA = "0x180C4ADE0")]
    private static float GetMaxShadowVisibility(int shadowQuality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE51 token=0x600DE51 RVA=0xC4ADE0");
    }

    [Token(Token = "0x600DE52")]
    [Address(RVA = "0xC4AE20", Offset = "0xC49820", VA = "0x180C4AE20")]
    public static float GetSuperSamplingFromQuality(ESamplingMode quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE52 token=0x600DE52 RVA=0xC4AE20");
    }

    [Token(Token = "0x600DE53")]
    [Address(RVA = "0xC4AE80", Offset = "0xC49880", VA = "0x180C4AE80")]
    public static bool Is1XSampling(ESamplingMode samplingQuality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE53 token=0x600DE53 RVA=0xC4AE80");
    }

    [Token(Token = "0x600DE54")]
    [Address(RVA = "0xC4AF90", Offset = "0xC49990", VA = "0x180C4AF90")]
    public static int GetDLSSQuality(EDLSSMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE54 token=0x600DE54 RVA=0xC4AF90");
    }

    [Token(Token = "0x600DE55")]
    [Address(RVA = "0xC4B030", Offset = "0xC49A30", VA = "0x180C4B030")]
    public bool IsTaaEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE55 token=0x600DE55 RVA=0xC4B030");
    }

    [Token(Token = "0x600DE56")]
    [Address(RVA = "0xC4B0F0", Offset = "0xC49AF0", VA = "0x180C4B0F0")]
    public bool IsTaaHigh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE56 token=0x600DE56 RVA=0xC4B0F0");
    }

    [Token(Token = "0x600DE57")]
    [Address(RVA = "0xC4B190", Offset = "0xC49B90", VA = "0x180C4B190")]
    public bool IsDLSSEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE57 token=0x600DE57 RVA=0xC4B190");
    }

    [Token(Token = "0x600DE58")]
    [Address(RVA = "0xC4B230", Offset = "0xC49C30", VA = "0x180C4B230")]
    public bool IsFSR2Enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE58 token=0x600DE58 RVA=0xC4B230");
    }

    [Token(Token = "0x600DE59")]
    [Address(RVA = "0xC4B2D0", Offset = "0xC49CD0", VA = "0x180C4B2D0")]
    public bool IsFSR3Enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE59 token=0x600DE59 RVA=0xC4B2D0");
    }

    [Token(Token = "0x600DE5A")]
    [Address(RVA = "0xC4B370", Offset = "0xC49D70", VA = "0x180C4B370", Slot = "4")]
    public override GraphicsSettingsGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE5A token=0x600DE5A RVA=0xC4B370");
    }
}
