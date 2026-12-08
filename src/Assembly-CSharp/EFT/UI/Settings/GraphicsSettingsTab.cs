// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using EFT.Settings;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D69")]
public class GraphicsSettingsTab : SettingsTab
{
    [Token(Token = "0x2003D6A")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4013D3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<int, int> _003C0_003E__GetQualityFromIndex;

        [Token(Token = "0x4013D3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<int?, int> _003C1_003E__GetIndexFromQuality;
    }

    [Serializable]
    [Token(Token = "0x2003D6B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013D40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013D41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<bool, bool> _003C_003E9__33_0;

        [Token(Token = "0x4013D42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<bool, bool> _003C_003E9__33_1;

        [Token(Token = "0x4013D43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ENvidiaReflexMode, bool> _003C_003E9__33_6;

        [Token(Token = "0x4013D44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ESamplingMode, bool> _003C_003E9__33_7;

        [Token(Token = "0x4013D45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<bool> _003C_003E9__33_9;

        [Token(Token = "0x4013D46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<bool> _003C_003E9__33_10;

        [Token(Token = "0x4013D47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<EftDisplaySettings, EftResolution> _003C_003E9__35_0;

        [Token(Token = "0x4013D48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<EftResolution, string> _003C_003E9__35_5;

        [Token(Token = "0x4013D49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<EftDisplaySettings, AspectRatio> _003C_003E9__36_0;

        [Token(Token = "0x4013D4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<AspectRatio, string> _003C_003E9__36_5;

        [Token(Token = "0x4013D4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<EftDisplaySettings, FullScreenMode> _003C_003E9__37_0;

        [Token(Token = "0x4013D4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<EftDisplaySettings, byte> _003C_003E9__38_0;

        [Token(Token = "0x4013D4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<float, string> _003C_003E9__43_0;

        [Token(Token = "0x4013D4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<float, string> _003C_003E9__44_0;

        [Token(Token = "0x4013D4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Func<ESSAOMode, bool> _003C_003E9__54_0;

        [Token(Token = "0x4013D50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Func<ESSAOMode, string> _003C_003E9__54_1;

        [Token(Token = "0x4013D51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Func<int, string> _003C_003E9__64_0;

        [Token(Token = "0x4013D52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<int, string> _003C_003E9__65_0;

        [Token(Token = "0x6017577")]
        [Address(RVA = "0x17AFD20", Offset = "0x17AE720", VA = "0x1817AFD20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017577 token=0x6017577 RVA=0x17AFD20");
        }

        [Token(Token = "0x6017578")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017578 token=0x6017578 RVA=0x6C2000");
        }

        [Token(Token = "0x6017579")]
        [Address(RVA = "0x7E4820", Offset = "0x7E3220", VA = "0x1807E4820")]
        internal bool _003CCreateBlockers_003Eb__33_0(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017579 token=0x6017579 RVA=0x7E4820");
        }

        [Token(Token = "0x601757A")]
        [Address(RVA = "0x7E4820", Offset = "0x7E3220", VA = "0x1807E4820")]
        internal bool _003CCreateBlockers_003Eb__33_1(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601757A token=0x601757A RVA=0x7E4820");
        }

        [Token(Token = "0x601757B")]
        [Address(RVA = "0xE41B50", Offset = "0xE40550", VA = "0x180E41B50")]
        internal bool _003CCreateBlockers_003Eb__33_6(ENvidiaReflexMode value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601757B token=0x601757B RVA=0xE41B50");
        }

        [Token(Token = "0x601757C")]
        [Address(RVA = "0x17AFDC0", Offset = "0x17AE7C0", VA = "0x1817AFDC0")]
        internal bool _003CCreateBlockers_003Eb__33_7(ESamplingMode value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601757C token=0x601757C RVA=0x17AFDC0");
        }

        [Token(Token = "0x601757D")]
        [Address(RVA = "0x17AFED0", Offset = "0x17AE8D0", VA = "0x1817AFED0")]
        internal bool _003CCreateBlockers_003Eb__33_9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601757D token=0x601757D RVA=0x17AFED0");
        }

        [Token(Token = "0x601757E")]
        [Address(RVA = "0x17AFEF0", Offset = "0x17AE8F0", VA = "0x1817AFEF0")]
        internal bool _003CCreateBlockers_003Eb__33_10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601757E token=0x601757E RVA=0x17AFEF0");
        }

        [Token(Token = "0x601757F")]
        [Address(RVA = "0x17AFF10", Offset = "0x17AE910", VA = "0x1817AFF10")]
        internal EftResolution _003CShowResolution_003Eb__35_0(EftDisplaySettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601757F token=0x601757F RVA=0x17AFF10");
        }

        [Token(Token = "0x6017580")]
        [Address(RVA = "0x17AFF20", Offset = "0x17AE920", VA = "0x1817AFF20")]
        internal string _003CShowResolution_003Eb__35_5(EftResolution x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017580 token=0x6017580 RVA=0x17AFF20");
        }

        [Token(Token = "0x6017581")]
        [Address(RVA = "0x17AFF40", Offset = "0x17AE940", VA = "0x1817AFF40")]
        internal AspectRatio _003CShowAspectRatio_003Eb__36_0(EftDisplaySettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017581 token=0x6017581 RVA=0x17AFF40");
        }

        [Token(Token = "0x6017582")]
        [Address(RVA = "0x17AFF50", Offset = "0x17AE950", VA = "0x1817AFF50")]
        internal string _003CShowAspectRatio_003Eb__36_5(AspectRatio x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017582 token=0x6017582 RVA=0x17AFF50");
        }

        [Token(Token = "0x6017583")]
        [Address(RVA = "0x17AFF70", Offset = "0x17AE970", VA = "0x1817AFF70")]
        internal FullScreenMode _003CShowFullScreen_003Eb__37_0(EftDisplaySettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017583 token=0x6017583 RVA=0x17AFF70");
        }

        [Token(Token = "0x6017584")]
        [Address(RVA = "0x17AFF80", Offset = "0x17AE980", VA = "0x1817AFF80")]
        internal byte _003CShowDisplays_003Eb__38_0(EftDisplaySettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017584 token=0x6017584 RVA=0x17AFF80");
        }

        [Token(Token = "0x6017585")]
        [Address(RVA = "0x17AFF90", Offset = "0x17AE990", VA = "0x1817AFF90")]
        internal string _003CShowObjectQuality_003Eb__43_0(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017585 token=0x6017585 RVA=0x17AFF90");
        }

        [Token(Token = "0x6017586")]
        [Address(RVA = "0x17B0030", Offset = "0x17AEA30", VA = "0x1817B0030")]
        internal string _003CShowOverallVisibility_003Eb__44_0(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017586 token=0x6017586 RVA=0x17B0030");
        }

        [Token(Token = "0x6017587")]
        [Address(RVA = "0xE41B50", Offset = "0xE40550", VA = "0x180E41B50")]
        internal bool _003CBindHbaoWithoutOff_003Eb__54_0(ESSAOMode mode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017587 token=0x6017587 RVA=0xE41B50");
        }

        [Token(Token = "0x6017588")]
        [Address(RVA = "0x17B00D0", Offset = "0x17AEAD0", VA = "0x1817B00D0")]
        internal string _003CBindHbaoWithoutOff_003Eb__54_1(ESSAOMode mode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017588 token=0x6017588 RVA=0x17B00D0");
        }

        [Token(Token = "0x6017589")]
        [Address(RVA = "0x17B0110", Offset = "0x17AEB10", VA = "0x1817B0110")]
        internal string _003CShowMipStreamingBuffer_003Eb__64_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017589 token=0x6017589 RVA=0x17B0110");
        }

        [Token(Token = "0x601758A")]
        [Address(RVA = "0x17B01F0", Offset = "0x17AEBF0", VA = "0x1817B01F0")]
        internal string _003CShowMipStreamingDiskUsage_003Eb__65_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601758A token=0x601758A RVA=0x17B01F0");
        }
    }

    [Token(Token = "0x2003D6C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x4013D53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013D54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SettingDropDown control;

        [Token(Token = "0x4013D55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameSettingProxy<EftDisplaySettings, EftResolution> settingProxy;

        [Token(Token = "0x601758B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601758B token=0x601758B RVA=0x6C2000");
        }

        [Token(Token = "0x601758C")]
        [Address(RVA = "0x17B02D0", Offset = "0x17AECD0", VA = "0x1817B02D0")]
        internal void _003CShowResolution_003Eb__1(EftDisplaySettings _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601758C token=0x601758C RVA=0x17B02D0");
        }

        [Token(Token = "0x601758D")]
        [Address(RVA = "0x17B04C0", Offset = "0x17AEEC0", VA = "0x1817B04C0")]
        internal void _003CShowResolution_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601758D token=0x601758D RVA=0x17B04C0");
        }

        [Token(Token = "0x601758E")]
        [Address(RVA = "0x17B02D0", Offset = "0x17AECD0", VA = "0x1817B02D0")]
        internal void _003CShowResolution_003Eg__UpdateValues_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601758E token=0x601758E RVA=0x17B02D0");
        }

        [Token(Token = "0x601758F")]
        [Address(RVA = "0x17B0610", Offset = "0x17AF010", VA = "0x1817B0610")]
        internal Task _003CShowResolution_003Eg__SetResolution_007C4(EftResolution resolution)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601758F token=0x601758F RVA=0x17B0610");
        }
    }

    [Token(Token = "0x2003D6D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x4013D56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013D57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SettingDropDown control;

        [Token(Token = "0x4013D58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameSettingProxy<EftDisplaySettings, AspectRatio> settingProxy;

        [Token(Token = "0x6017590")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017590 token=0x6017590 RVA=0x6C2000");
        }

        [Token(Token = "0x6017591")]
        [Address(RVA = "0x17B0730", Offset = "0x17AF130", VA = "0x1817B0730")]
        internal void _003CShowAspectRatio_003Eb__1(EftDisplaySettings _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017591 token=0x6017591 RVA=0x17B0730");
        }

        [Token(Token = "0x6017592")]
        [Address(RVA = "0x17B0920", Offset = "0x17AF320", VA = "0x1817B0920")]
        internal void _003CShowAspectRatio_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017592 token=0x6017592 RVA=0x17B0920");
        }

        [Token(Token = "0x6017593")]
        [Address(RVA = "0x17B0730", Offset = "0x17AF130", VA = "0x1817B0730")]
        internal void _003CShowAspectRatio_003Eg__UpdateValues_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017593 token=0x6017593 RVA=0x17B0730");
        }

        [Token(Token = "0x6017594")]
        [Address(RVA = "0x17B0A70", Offset = "0x17AF470", VA = "0x1817B0A70")]
        internal Task _003CShowAspectRatio_003Eg__SetAspectRatio_007C4(AspectRatio ratio)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017594 token=0x6017594 RVA=0x17B0A70");
        }
    }

    [Token(Token = "0x2003D6E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x4013D59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SettingDropDown control;

        [Token(Token = "0x4013D5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GameSettingProxy<EftDisplaySettings, FullScreenMode> settingProxy;

        [Token(Token = "0x4013D5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ReadOnlyCollection<FullScreenMode> variants;

        [Token(Token = "0x4013D5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x6017595")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017595 token=0x6017595 RVA=0x6C2000");
        }

        [Token(Token = "0x6017596")]
        [Address(RVA = "0x17B0B80", Offset = "0x17AF580", VA = "0x1817B0B80")]
        internal void _003CShowFullScreen_003Eb__1(EftDisplaySettings _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017596 token=0x6017596 RVA=0x17B0B80");
        }

        [Token(Token = "0x6017597")]
        [Address(RVA = "0x17B0B80", Offset = "0x17AF580", VA = "0x1817B0B80")]
        internal void _003CShowFullScreen_003Eg__UpdateValues_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017597 token=0x6017597 RVA=0x17B0B80");
        }

        [Token(Token = "0x6017598")]
        [Address(RVA = "0x17B0C60", Offset = "0x17AF660", VA = "0x1817B0C60")]
        internal Task _003CShowFullScreen_003Eg__SetFullScreenMode_007C4(FullScreenMode mode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017598 token=0x6017598 RVA=0x17B0C60");
        }
    }

    [Token(Token = "0x2003D6F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x4013D5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013D5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SettingDropDown control;

        [Token(Token = "0x4013D5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameSettingProxy<EftDisplaySettings, byte> settingProxy;

        [Token(Token = "0x6017599")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017599 token=0x6017599 RVA=0x6C2000");
        }

        [Token(Token = "0x601759A")]
        [Address(RVA = "0x17B0D50", Offset = "0x17AF750", VA = "0x1817B0D50")]
        internal void _003CShowDisplays_003Eb__1(EftDisplaySettings _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601759A token=0x601759A RVA=0x17B0D50");
        }

        [Token(Token = "0x601759B")]
        [Address(RVA = "0x17B0D60", Offset = "0x17AF760", VA = "0x1817B0D60")]
        internal void _003CShowDisplays_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601759B token=0x601759B RVA=0x17B0D60");
        }

        [Token(Token = "0x601759C")]
        [Address(RVA = "0x17B0EB0", Offset = "0x17AF8B0", VA = "0x1817B0EB0")]
        internal void _003CShowDisplays_003Eg__UpdateValues_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601759C token=0x601759C RVA=0x17B0EB0");
        }

        [Token(Token = "0x601759D")]
        [Address(RVA = "0x17B1090", Offset = "0x17AFA90", VA = "0x1817B1090")]
        internal Task _003CShowDisplays_003Eg__SetDisplay_007C5(byte displayIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601759D token=0x601759D RVA=0x17B1090");
        }
    }

    [Token(Token = "0x2003D70")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x4013D60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ReadOnlyCollection<string> variants;

        [Token(Token = "0x4013D61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x601759E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601759E token=0x601759E RVA=0x6C2000");
        }

        [Token(Token = "0x601759F")]
        [Address(RVA = "0x17B1180", Offset = "0x17AFB80", VA = "0x1817B1180")]
        internal string _003CShowTextureQuality_003Eg__StringConverter_007C0(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601759F token=0x601759F RVA=0x17B1180");
        }

        [Token(Token = "0x60175A0")]
        [Address(RVA = "0x17B1280", Offset = "0x17AFC80", VA = "0x1817B1280")]
        internal void _003CShowTextureQuality_003Eb__1(int _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A0 token=0x60175A0 RVA=0x17B1280");
        }
    }

    [Token(Token = "0x2003D71")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x4013D62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ReadOnlyCollection<string> variants;

        [Token(Token = "0x60175A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A1 token=0x60175A1 RVA=0x6C2000");
        }

        [Token(Token = "0x60175A2")]
        [Address(RVA = "0x17B12A0", Offset = "0x17AFCA0", VA = "0x1817B12A0")]
        internal string _003CShowShadowsQuality_003Eg__StringConverter_007C0(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A2 token=0x60175A2 RVA=0x17B12A0");
        }
    }

    [Token(Token = "0x2003D72")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass77_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003D73")]
        private struct _003C_003CChangeDisplaySettings_003Eg__ApplySettings_007C2_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4013D67")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013D68")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4013D69")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass77_0 _003C_003E4__this;

            [Token(Token = "0x4013D6A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x60175A8")]
            [Address(RVA = "0x17B1B80", Offset = "0x17B0580", VA = "0x1817B1B80", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A8 token=0x60175A8 RVA=0x17B1B80");
            }

            [Token(Token = "0x60175A9")]
            [Address(RVA = "0x17B1F30", Offset = "0x17B0930", VA = "0x1817B1F30", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A9 token=0x60175A9 RVA=0x17B1F30");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003D74")]
        private struct _003C_003CChangeDisplaySettings_003Eg__RevertSettings_007C3_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4013D6B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013D6C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4013D6D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass77_0 _003C_003E4__this;

            [Token(Token = "0x4013D6E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x60175AA")]
            [Address(RVA = "0x17B1F90", Offset = "0x17B0990", VA = "0x1817B1F90", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175AA token=0x60175AA RVA=0x17B1F90");
            }

            [Token(Token = "0x60175AB")]
            [Address(RVA = "0x17B23D0", Offset = "0x17B0DD0", VA = "0x1817B23D0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175AB token=0x60175AB RVA=0x17B23D0");
            }
        }

        [Token(Token = "0x4013D63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013D64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GameSetting<EftDisplaySettings> displaySettings;

        [Token(Token = "0x4013D65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftDisplaySettings oldSettings;

        [Token(Token = "0x4013D66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EDLSSMode oldDlssMode;

        [Token(Token = "0x60175A3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass77_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A3 token=0x60175A3 RVA=0x6C2000");
        }

        [Token(Token = "0x60175A4")]
        [Address(RVA = "0x17B13A0", Offset = "0x17AFDA0", VA = "0x1817B13A0")]
        internal void _003CChangeDisplaySettings_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A4 token=0x60175A4 RVA=0x17B13A0");
        }

        [Token(Token = "0x60175A5")]
        [Address(RVA = "0x17B15E0", Offset = "0x17AFFE0", VA = "0x1817B15E0")]
        internal void _003CChangeDisplaySettings_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A5 token=0x60175A5 RVA=0x17B15E0");
        }

        [Token(Token = "0x60175A6")]
        [Address(RVA = "0x17B1820", Offset = "0x17B0220", VA = "0x1817B1820")]
        [AsyncStateMachine(typeof(_003C_003CChangeDisplaySettings_003Eg__ApplySettings_007C2_003Ed))]
        internal Task _003CChangeDisplaySettings_003Eg__ApplySettings_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A6 token=0x60175A6 RVA=0x17B1820");
        }

        [Token(Token = "0x60175A7")]
        [Address(RVA = "0x17B19D0", Offset = "0x17B03D0", VA = "0x1817B19D0")]
        [AsyncStateMachine(typeof(_003C_003CChangeDisplaySettings_003Eg__RevertSettings_007C3_003Ed))]
        internal Task _003CChangeDisplaySettings_003Eg__RevertSettings_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175A7 token=0x60175A7 RVA=0x17B19D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003D75")]
    [CompilerGenerated]
    private struct _003CChangeDisplaySettings_003Ed__77 : IAsyncStateMachine
    {
        [Token(Token = "0x4013D6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013D70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013D71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x4013D72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EftDisplaySettings newSettings;

        [Token(Token = "0x4013D73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass77_0 _003C_003E8__1;

        [Token(Token = "0x4013D74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60175AC")]
        [Address(RVA = "0x17B2430", Offset = "0x17B0E30", VA = "0x1817B2430", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175AC token=0x60175AC RVA=0x17B2430");
        }

        [Token(Token = "0x60175AD")]
        [Address(RVA = "0x17B2DB0", Offset = "0x17B17B0", VA = "0x1817B2DB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175AD token=0x60175AD RVA=0x17B2DB0");
        }
    }

    [Token(Token = "0x2003D76")]
    [CompilerGenerated]
    private sealed class _003CRefreshDropDownsCoroutine_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013D75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013D76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013D77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GraphicsSettingsTab _003C_003E4__this;

        [Token(Token = "0x17003B09")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60175B1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B1 token=0x60175B1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003B0A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60175B3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B3 token=0x60175B3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60175AE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRefreshDropDownsCoroutine_003Ed__74(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175AE token=0x60175AE RVA=0x6C2010");
        }

        [Token(Token = "0x60175AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175AF token=0x60175AF RVA=0x6C2000");
        }

        [Token(Token = "0x60175B0")]
        [Address(RVA = "0x17B2E10", Offset = "0x17B1810", VA = "0x1817B2E10", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B0 token=0x60175B0 RVA=0x17B2E10");
        }

        [Token(Token = "0x60175B2")]
        [Address(RVA = "0x17B2F40", Offset = "0x17B1940", VA = "0x1817B2F40", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B2 token=0x60175B2 RVA=0x17B2F40");
        }
    }

    [Token(Token = "0x4013D1F")]
    private const string ULTRA = "Settings/Graphics/Ultra";

    [Token(Token = "0x4013D20")]
    private const string HIGH = "Settings/Graphics/High";

    [Token(Token = "0x4013D21")]
    private const string MEDIUM = "Settings/Graphics/Medium";

    [Token(Token = "0x4013D22")]
    private const string LOW = "Settings/Graphics/Low";

    [Token(Token = "0x4013D23")]
    private const string VERY_LOW = "Settings/Graphics/VeryLow";

    [Token(Token = "0x4013D24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly string[] GraphicsQualityPresets;

    [Token(Token = "0x4013D25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Transform _settingsContainer;

    [Token(Token = "0x4013D26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ScrollRect _settingsScroll;

    [Token(Token = "0x4013D27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SettingsTooltip _tooltip;

    [Token(Token = "0x4013D28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SettingDropDown _dropDownTemplate;

    [Token(Token = "0x4013D29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SettingToggle _toggleTemplate;

    [Token(Token = "0x4013D2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SettingSelectSlider _selectSliderTemplate;

    [Token(Token = "0x4013D2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SettingFloatSlider _selectFloatSliderTemplate;

    [Token(Token = "0x4013D2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private SettingSelectSlider _selectSliderWideTemplate;

    [Token(Token = "0x4013D2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private GraphicsSettingsGroup _tempSettings;

    [Token(Token = "0x4013D2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private GraphicsSettingsGroup _originalSettings;

    [Token(Token = "0x4013D2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private BlockBySettingController<bool> _vSyncBlockController;

    [Token(Token = "0x4013D30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private BlockBySettingController<bool> _framerateBlockController;

    [Token(Token = "0x4013D31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private BlockBySettingController<EDLSSMode> _dlssOnBlockController;

    [Token(Token = "0x4013D32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private BlockBySettingController<EDLSSMode> _dlssOffBlockController;

    [Token(Token = "0x4013D33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private BlockBySettingController<EFSR2Mode> _fsr2BlockController;

    [Token(Token = "0x4013D34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private BlockBySettingController<EFSR3Mode> _fsr3BlockController;

    [Token(Token = "0x4013D35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private BlockBySettingController<ENvidiaReflexMode> _nvidiaReflexBlockController;

    [Token(Token = "0x4013D36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private BlockBySettingController<ESamplingMode> _samplingBlockController;

    [Token(Token = "0x4013D37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private BlockController _inRaidBlockController;

    [Token(Token = "0x4013D38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private BlockController _nvidiaReflexNotAvailableBlockController;

    [Token(Token = "0x4013D39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private BlockController _dlssNotAvailableBlockController;

    [Token(Token = "0x4013D3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _isInRaidBlockersActive;

    [Token(Token = "0x4013D3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x141")]
    private bool _textureMessageShown;

    [Token(Token = "0x4013D3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    private int _currentControlIndex;

    [Token(Token = "0x4013D3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Action _screenValidation;

    [Token(Token = "0x601752D")]
    [Address(RVA = "0x17A3E00", Offset = "0x17A2800", VA = "0x1817A3E00")]
    public void Show(GraphicsSettingsGroup graphicsSettings, bool isInRaidBlockersActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601752D token=0x601752D RVA=0x17A3E00");
    }

    [Token(Token = "0x601752E")]
    [Address(RVA = "0x17A3F60", Offset = "0x17A2960", VA = "0x1817A3F60", Slot = "25")]
    protected override void OnFirstSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601752E token=0x601752E RVA=0x17A3F60");
    }

    [Token(Token = "0x601752F")]
    [Address(RVA = "0x17A4100", Offset = "0x17A2B00", VA = "0x1817A4100")]
    private void CreateBlockers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601752F token=0x601752F RVA=0x17A4100");
    }

    [Token(Token = "0x6017530")]
    [Address(RVA = "0x17A5230", Offset = "0x17A3C30", VA = "0x1817A5230")]
    private void CreateControls()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017530 token=0x6017530 RVA=0x17A5230");
    }

    [Token(Token = "0x6017531")]
    [Address(RVA = "0x17A5390", Offset = "0x17A3D90", VA = "0x1817A5390")]
    private void ShowResolution()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017531 token=0x6017531 RVA=0x17A5390");
    }

    [Token(Token = "0x6017532")]
    [Address(RVA = "0x17A5AC0", Offset = "0x17A44C0", VA = "0x1817A5AC0")]
    private void ShowAspectRatio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017532 token=0x6017532 RVA=0x17A5AC0");
    }

    [Token(Token = "0x6017533")]
    [Address(RVA = "0x17A61F0", Offset = "0x17A4BF0", VA = "0x1817A61F0")]
    private void ShowFullScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017533 token=0x6017533 RVA=0x17A61F0");
    }

    [Token(Token = "0x6017534")]
    [Address(RVA = "0x17A6A20", Offset = "0x17A5420", VA = "0x1817A6A20")]
    private void ShowDisplays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017534 token=0x6017534 RVA=0x17A6A20");
    }

    [Token(Token = "0x6017535")]
    [Address(RVA = "0x17A7190", Offset = "0x17A5B90", VA = "0x1817A7190")]
    private void ShowVSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017535 token=0x6017535 RVA=0x17A7190");
    }

    [Token(Token = "0x6017536")]
    [Address(RVA = "0x17A7420", Offset = "0x17A5E20", VA = "0x1817A7420")]
    private void ShowOverallQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017536 token=0x6017536 RVA=0x17A7420");
    }

    [Token(Token = "0x6017537")]
    [Address(RVA = "0x17A7A20", Offset = "0x17A6420", VA = "0x1817A7A20")]
    private void ShowTextureQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017537 token=0x6017537 RVA=0x17A7A20");
    }

    [Token(Token = "0x6017538")]
    [Address(RVA = "0x17A7FD0", Offset = "0x17A69D0", VA = "0x1817A7FD0")]
    private void ShowShadowsQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017538 token=0x6017538 RVA=0x17A7FD0");
    }

    [Token(Token = "0x6017539")]
    [Address(RVA = "0x17A8440", Offset = "0x17A6E40", VA = "0x1817A8440")]
    private void ShowObjectQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017539 token=0x6017539 RVA=0x17A8440");
    }

    [Token(Token = "0x601753A")]
    [Address(RVA = "0x17A8860", Offset = "0x17A7260", VA = "0x1817A8860")]
    private void ShowOverallVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601753A token=0x601753A RVA=0x17A8860");
    }

    [Token(Token = "0x601753B")]
    [Address(RVA = "0x17A8C90", Offset = "0x17A7690", VA = "0x1817A8C90")]
    private void ShowCloudQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601753B token=0x601753B RVA=0x17A8C90");
    }

    [Token(Token = "0x601753C")]
    [Address(RVA = "0x17A8F30", Offset = "0x17A7930", VA = "0x1817A8F30")]
    private void ShowAntialiasing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601753C token=0x601753C RVA=0x17A8F30");
    }

    [Token(Token = "0x601753D")]
    [Address(RVA = "0x17A9290", Offset = "0x17A7C90", VA = "0x1817A9290")]
    private void ShowVolumeLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601753D token=0x601753D RVA=0x17A9290");
    }

    [Token(Token = "0x601753E")]
    [Address(RVA = "0x17A9820", Offset = "0x17A8220", VA = "0x1817A9820")]
    private void ShowNvidiaDlss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601753E token=0x601753E RVA=0x17A9820");
    }

    [Token(Token = "0x601753F")]
    [Address(RVA = "0x17A9BB0", Offset = "0x17A85B0", VA = "0x1817A9BB0")]
    private void ShowDlssPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601753F token=0x601753F RVA=0x17A9BB0");
    }

    [Token(Token = "0x6017540")]
    [Address(RVA = "0x17A9E80", Offset = "0x17A8880", VA = "0x1817A9E80")]
    private void ShowAmdFsr22()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017540 token=0x6017540 RVA=0x17A9E80");
    }

    [Token(Token = "0x6017541")]
    [Address(RVA = "0x17AA2D0", Offset = "0x17A8CD0", VA = "0x1817AA2D0")]
    private void ShowAmdFsr3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017541 token=0x6017541 RVA=0x17AA2D0");
    }

    [Token(Token = "0x6017542")]
    [Address(RVA = "0x17AA720", Offset = "0x17A9120", VA = "0x1817AA720")]
    private void ShowResampling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017542 token=0x6017542 RVA=0x17AA720");
    }

    [Token(Token = "0x6017543")]
    [Address(RVA = "0x17AAA80", Offset = "0x17A9480", VA = "0x1817AAA80")]
    private void ShowHbao()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017543 token=0x6017543 RVA=0x17AAA80");
    }

    [Token(Token = "0x6017544")]
    [Address(RVA = "0x17AADB0", Offset = "0x17A97B0", VA = "0x1817AADB0")]
    private void BindHbaoWithoutOff(SettingDropDown control)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017544 token=0x6017544 RVA=0x17AADB0");
    }

    [Token(Token = "0x6017545")]
    [Address(RVA = "0x17AB250", Offset = "0x17A9C50", VA = "0x1817AB250")]
    private void ReplaceStoredHbaoOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017545 token=0x6017545 RVA=0x17AB250");
    }

    [Token(Token = "0x6017546")]
    [Address(RVA = "0x17AB470", Offset = "0x17A9E70", VA = "0x1817AB470")]
    private void ShowSsr()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017546 token=0x6017546 RVA=0x17AB470");
    }

    [Token(Token = "0x6017547")]
    [Address(RVA = "0x17AB770", Offset = "0x17AA170", VA = "0x1817AB770")]
    private void ShowAnisoFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017547 token=0x6017547 RVA=0x17AB770");
    }

    [Token(Token = "0x6017548")]
    [Address(RVA = "0x17ABA70", Offset = "0x17AA470", VA = "0x1817ABA70")]
    private void ShowNvidiaReflex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017548 token=0x6017548 RVA=0x17ABA70");
    }

    [Token(Token = "0x6017549")]
    [Address(RVA = "0x17ABD00", Offset = "0x17AA700", VA = "0x1817ABD00")]
    private void ShowSharpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017549 token=0x6017549 RVA=0x17ABD00");
    }

    [Token(Token = "0x601754A")]
    [Address(RVA = "0x17ABF30", Offset = "0x17AA930", VA = "0x1817ABF30")]
    private void ShowDisableFramerate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601754A token=0x601754A RVA=0x17ABF30");
    }

    [Token(Token = "0x601754B")]
    [Address(RVA = "0x17AC1C0", Offset = "0x17AABC0", VA = "0x1817AC1C0")]
    private void ShowLobbyFramerate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601754B token=0x601754B RVA=0x17AC1C0");
    }

    [Token(Token = "0x601754C")]
    [Address(RVA = "0x17AC410", Offset = "0x17AAE10", VA = "0x1817AC410")]
    private void ShowGameFramerate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601754C token=0x601754C RVA=0x17AC410");
    }

    [Token(Token = "0x601754D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void ShowMipStreaming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601754D token=0x601754D RVA=0x6C2000");
    }

    [Token(Token = "0x601754E")]
    [Address(RVA = "0x17AC6A0", Offset = "0x17AB0A0", VA = "0x1817AC6A0")]
    private void ShowMipStreamingBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601754E token=0x601754E RVA=0x17AC6A0");
    }

    [Token(Token = "0x601754F")]
    [Address(RVA = "0x17ACAD0", Offset = "0x17AB4D0", VA = "0x1817ACAD0")]
    private void ShowMipStreamingDiskUsage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601754F token=0x601754F RVA=0x17ACAD0");
    }

    [Token(Token = "0x6017550")]
    [Address(RVA = "0x17ACF00", Offset = "0x17AB900", VA = "0x1817ACF00")]
    private void ShowHqColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017550 token=0x6017550 RVA=0x17ACF00");
    }

    [Token(Token = "0x6017551")]
    [Address(RVA = "0x17AD2A0", Offset = "0x17ABCA0", VA = "0x1817AD2A0")]
    private void ShowZBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017551 token=0x6017551 RVA=0x17AD2A0");
    }

    [Token(Token = "0x6017552")]
    [Address(RVA = "0x17AD560", Offset = "0x17ABF60", VA = "0x1817AD560")]
    private void ShowInstancingLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017552 token=0x6017552 RVA=0x17AD560");
    }

    [Token(Token = "0x6017553")]
    [Address(RVA = "0x17AD820", Offset = "0x17AC220", VA = "0x1817AD820")]
    private void ShowChromaticAberration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017553 token=0x6017553 RVA=0x17AD820");
    }

    [Token(Token = "0x6017554")]
    [Address(RVA = "0x17ADAE0", Offset = "0x17AC4E0", VA = "0x1817ADAE0")]
    private void ShowNoise()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017554 token=0x6017554 RVA=0x17ADAE0");
    }

    [Token(Token = "0x6017555")]
    [Address(RVA = "0x17ADDA0", Offset = "0x17AC7A0", VA = "0x1817ADDA0")]
    private void ShowGrassShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017555 token=0x6017555 RVA=0x17ADDA0");
    }

    [Token(Token = "0x6017556")]
    [Address(RVA = "0x17AE060", Offset = "0x17ACA60", VA = "0x1817AE060")]
    private void ShowOptimizeTarkovStreets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017556 token=0x6017556 RVA=0x17AE060");
    }

    [Token(Token = "0x6017557")]
    [Address(RVA = "0x17AE340", Offset = "0x17ACD40", VA = "0x1817AE340", Slot = "24")]
    public override Task TakeSettingsFrom(SettingsManager settingsManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017557 token=0x6017557 RVA=0x17AE340");
    }

    [Token(Token = "0x6017558")]
    [Address(RVA = "0x17AE430", Offset = "0x17ACE30", VA = "0x1817AE430")]
    [IteratorStateMachine(typeof(_003CRefreshDropDownsCoroutine_003Ed__74))]
    private IEnumerator RefreshDropDownsCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017558 token=0x6017558 RVA=0x17AE430");
    }

    [Token(Token = "0x6017559")]
    [Address(RVA = "0xB72000", Offset = "0xB70A00", VA = "0x180B72000")]
    private void ValidateScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017559 token=0x6017559 RVA=0xB72000");
    }

    [Token(Token = "0x601755A")]
    [Address(RVA = "0x17AE4D0", Offset = "0x17ACED0", VA = "0x1817AE4D0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601755A token=0x601755A RVA=0x17AE4D0");
    }

    [Token(Token = "0x601755B")]
    [Address(RVA = "0x17AE8A0", Offset = "0x17AD2A0", VA = "0x1817AE8A0")]
    [AsyncStateMachine(typeof(_003CChangeDisplaySettings_003Ed__77))]
    private Task ChangeDisplaySettings(EftDisplaySettings newSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601755B token=0x601755B RVA=0x17AE8A0");
    }

    [Token(Token = "0x601755C")]
    [Address(RVA = "0x17AEA80", Offset = "0x17AD480", VA = "0x1817AEA80")]
    private void SetGraphicQualityLabelToCustom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601755C token=0x601755C RVA=0x17AEA80");
    }

    [Token(Token = "0x601755D")]
    [Address(RVA = "0x17AEAE0", Offset = "0x17AD4E0", VA = "0x1817AEAE0")]
    private void ShowTextureQualityChangedMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601755D token=0x601755D RVA=0x17AEAE0");
    }

    [Token(Token = "0x601755E")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public GraphicsSettingsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601755E token=0x601755E RVA=0xDC8C00");
    }

    [Token(Token = "0x601755F")]
    [Address(RVA = "0x17AECC0", Offset = "0x17AD6C0", VA = "0x1817AECC0")]
    static GraphicsSettingsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601755F token=0x601755F RVA=0x17AECC0");
    }

    [Token(Token = "0x6017560")]
    [Address(RVA = "0x17AEE40", Offset = "0x17AD840", VA = "0x1817AEE40")]
    [CompilerGenerated]
    private bool _003CCreateBlockers_003Eb__33_2(EDLSSMode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017560 token=0x6017560 RVA=0x17AEE40");
    }

    [Token(Token = "0x6017561")]
    [Address(RVA = "0x17AEE70", Offset = "0x17AD870", VA = "0x1817AEE70")]
    [CompilerGenerated]
    private bool _003CCreateBlockers_003Eb__33_3(EDLSSMode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017561 token=0x6017561 RVA=0x17AEE70");
    }

    [Token(Token = "0x6017562")]
    [Address(RVA = "0x17AEEA0", Offset = "0x17AD8A0", VA = "0x1817AEEA0")]
    [CompilerGenerated]
    private bool _003CCreateBlockers_003Eb__33_4(EFSR2Mode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017562 token=0x6017562 RVA=0x17AEEA0");
    }

    [Token(Token = "0x6017563")]
    [Address(RVA = "0x17AEED0", Offset = "0x17AD8D0", VA = "0x1817AEED0")]
    [CompilerGenerated]
    private bool _003CCreateBlockers_003Eb__33_5(EFSR3Mode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017563 token=0x6017563 RVA=0x17AEED0");
    }

    [Token(Token = "0x6017564")]
    [Address(RVA = "0x15EADE0", Offset = "0x15E97E0", VA = "0x1815EADE0")]
    [CompilerGenerated]
    private bool _003CCreateBlockers_003Eb__33_8()
    {
        // Reimplemented token=0x06017564 nativeRVA=0x15EADE0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._isInRaidBlockersActive;
    }

    [Token(Token = "0x6017565")]
    [Address(RVA = "0x17AEF00", Offset = "0x17AD900", VA = "0x1817AEF00")]
    [CompilerGenerated]
    internal static string _003CShowFullScreen_003Eg__StringConverter_007C37_3(FullScreenMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017565 token=0x6017565 RVA=0x17AEF00");
    }

    [Token(Token = "0x6017566")]
    [Address(RVA = "0x17AF020", Offset = "0x17ADA20", VA = "0x1817AF020")]
    [CompilerGenerated]
    internal static string _003CShowDisplays_003Eg__StringConverter_007C38_4(byte value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017566 token=0x6017566 RVA=0x17AF020");
    }

    [Token(Token = "0x6017567")]
    [Address(RVA = "0x17AF0B0", Offset = "0x17ADAB0", VA = "0x1817AF0B0")]
    [CompilerGenerated]
    private void _003CShowOverallQuality_003Eg__ApplyQualitySettings_007C40_0(int? quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017567 token=0x6017567 RVA=0x17AF0B0");
    }

    [Token(Token = "0x6017568")]
    [Address(RVA = "0x17AF180", Offset = "0x17ADB80", VA = "0x1817AF180")]
    [CompilerGenerated]
    internal static string _003CShowOverallQuality_003Eg__StringConverter_007C40_1(string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017568 token=0x6017568 RVA=0x17AF180");
    }

    [Token(Token = "0x6017569")]
    [Address(RVA = "0x17AF260", Offset = "0x17ADC60", VA = "0x1817AF260")]
    [CompilerGenerated]
    private void _003CShowVolumeLight_003Eb__47_0(ESSRMode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017569 token=0x6017569 RVA=0x17AF260");
    }

    [Token(Token = "0x601756A")]
    [Address(RVA = "0x17AF270", Offset = "0x17ADC70", VA = "0x1817AF270")]
    [CompilerGenerated]
    private void _003CShowVolumeLight_003Eb__47_1(EFSR2Mode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601756A token=0x601756A RVA=0x17AF270");
    }

    [Token(Token = "0x601756B")]
    [Address(RVA = "0x17AF270", Offset = "0x17ADC70", VA = "0x1817AF270")]
    [CompilerGenerated]
    private void _003CShowVolumeLight_003Eb__47_2(EFSR3Mode _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601756B token=0x601756B RVA=0x17AF270");
    }

    [Token(Token = "0x601756C")]
    [Address(RVA = "0x17AF280", Offset = "0x17ADC80", VA = "0x1817AF280")]
    [CompilerGenerated]
    private bool _003CShowVolumeLight_003Eg__VolumetricLightQualityValidator_007C47_3(int modeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601756C token=0x601756C RVA=0x17AF280");
    }

    [Token(Token = "0x601756D")]
    [Address(RVA = "0x17AF360", Offset = "0x17ADD60", VA = "0x1817AF360")]
    [CompilerGenerated]
    private void _003CShowVolumeLight_003Eg__ShowVolumetricLightChangedMessage_007C47_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601756D token=0x601756D RVA=0x17AF360");
    }

    [Token(Token = "0x601756E")]
    [Address(RVA = "0x17AF530", Offset = "0x17ADF30", VA = "0x1817AF530")]
    [CompilerGenerated]
    private void _003CShowVolumeLight_003Eg__FixVolumetricQuality_007C47_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601756E token=0x601756E RVA=0x17AF530");
    }

    [Token(Token = "0x601756F")]
    [Address(RVA = "0x17AF660", Offset = "0x17AE060", VA = "0x1817AF660")]
    [CompilerGenerated]
    private bool _003CShowNvidiaDlss_003Eg__DLSSModeValidator_007C48_0(int modeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601756F token=0x601756F RVA=0x17AF660");
    }

    [Token(Token = "0x6017570")]
    [Address(RVA = "0x17AF760", Offset = "0x17AE160", VA = "0x1817AF760")]
    [CompilerGenerated]
    internal static bool _003CShowDlssPreset_003Eg__DLSSPresetValidator_007C49_0(int modeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017570 token=0x6017570 RVA=0x17AF760");
    }

    [Token(Token = "0x6017571")]
    [Address(RVA = "0x17AF950", Offset = "0x17AE350", VA = "0x1817AF950")]
    [CompilerGenerated]
    private void _003CShowAmdFsr22_003Eb__50_0(EftDisplaySettings _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017571 token=0x6017571 RVA=0x17AF950");
    }

    [Token(Token = "0x6017572")]
    [Address(RVA = "0x17AF980", Offset = "0x17AE380", VA = "0x1817AF980")]
    [CompilerGenerated]
    private bool _003CShowAmdFsr22_003Eg__FSR2ModeValidator_007C50_1(int modeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017572 token=0x6017572 RVA=0x17AF980");
    }

    [Token(Token = "0x6017573")]
    [Address(RVA = "0x17AF950", Offset = "0x17AE350", VA = "0x1817AF950")]
    [CompilerGenerated]
    private void _003CShowAmdFsr3_003Eb__51_0(EftDisplaySettings _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017573 token=0x6017573 RVA=0x17AF950");
    }

    [Token(Token = "0x6017574")]
    [Address(RVA = "0x17AFA60", Offset = "0x17AE460", VA = "0x1817AFA60")]
    [CompilerGenerated]
    private bool _003CShowAmdFsr3_003Eg__FSR3ModeValidator_007C51_1(int modeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017574 token=0x6017574 RVA=0x17AFA60");
    }

    [Token(Token = "0x6017575")]
    [Address(RVA = "0x17AFB40", Offset = "0x17AE540", VA = "0x1817AFB40")]
    [CompilerGenerated]
    private void _003CShowHqColor_003Eb__66_0(bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017575 token=0x6017575 RVA=0x17AFB40");
    }

    [Token(Token = "0x6017576")]
    [Address(RVA = "0x17AFB50", Offset = "0x17AE550", VA = "0x1817AFB50")]
    [CompilerGenerated]
    private void _003CShowHqColor_003Eg__ShowValueChangedMessage_007C66_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017576 token=0x6017576 RVA=0x17AFB50");
    }
}
