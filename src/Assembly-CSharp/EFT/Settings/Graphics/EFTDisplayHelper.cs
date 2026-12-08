// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Settings.Graphics;

[Token(Token = "0x2002278")]
internal static class EFTDisplayHelper
{
    [Token(Token = "0x2002279")]
    private static class Api
    {
        [Token(Token = "0x200227A")]
        public struct RECT
        {
            [Token(Token = "0x400C653")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int left;

            [Token(Token = "0x400C654")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
            public int top;

            [Token(Token = "0x400C655")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public int right;

            [Token(Token = "0x400C656")]
            [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
            public int bottom;
        }

        [Token(Token = "0x600DDAB")]
        [Address(RVA = "0xC38560", Offset = "0xC36F60", VA = "0x180C38560")]
        internal static Vector2Int GetBorderSize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDAB token=0x600DDAB RVA=0xC38560");
        }

        [PreserveSig]
        [Token(Token = "0x600DDAC")]
        [Address(RVA = "0xC387A0", Offset = "0xC371A0", VA = "0x180C387A0")]
        private static extern IntPtr GetActiveWindow();

        [PreserveSig]
        [Token(Token = "0x600DDAD")]
        [Address(RVA = "0xC38810", Offset = "0xC37210", VA = "0x180C38810")]
        private static extern bool GetWindowRect(IntPtr hWnd, ref RECT rect);

        [PreserveSig]
        [Token(Token = "0x600DDAE")]
        [Address(RVA = "0xC388B0", Offset = "0xC372B0", VA = "0x180C388B0")]
        private static extern bool GetClientRect(IntPtr hWnd, ref RECT rect);
    }

    [Serializable]
    [Token(Token = "0x200227B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C657")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C658")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<EftResolution, EftResolution> _003C_003E9__24_0;

        [Token(Token = "0x400C659")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<EftResolution, EftResolution> _003C_003E9__26_0;

        [Token(Token = "0x600DDAF")]
        [Address(RVA = "0xC38950", Offset = "0xC37350", VA = "0x180C38950")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDAF token=0x600DDAF RVA=0xC38950");
        }

        [Token(Token = "0x600DDB0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB0 token=0x600DDB0 RVA=0x6C2000");
        }

        [Token(Token = "0x600DDB1")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal EftResolution _003CSuitableResolution_003Eb__24_0(EftResolution resolution)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB1 token=0x600DDB1 RVA=0x7BF0C0");
        }

        [Token(Token = "0x600DDB2")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal EftResolution _003CGetSortedResolutions_003Eb__26_0(EftResolution r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB2 token=0x600DDB2 RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x200227C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x400C65A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int systemWidth;

        [Token(Token = "0x400C65B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public int systemHeight;

        [Token(Token = "0x600DDB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB3 token=0x600DDB3 RVA=0x6C2000");
        }

        [Token(Token = "0x600DDB4")]
        [Address(RVA = "0xC389F0", Offset = "0xC373F0", VA = "0x180C389F0")]
        internal bool _003CSuitableResolution_003Eb__1(EftResolution resolution)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB4 token=0x600DDB4 RVA=0xC389F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200227D")]
    [CompilerGenerated]
    private struct _003CAwaitScreenReady_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400C65C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C65D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C65E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string message;

        [Token(Token = "0x400C65F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool logErrors;

        [Token(Token = "0x400C660")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private float _003Ctime_003E5__2;

        [Token(Token = "0x400C661")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DDB5")]
        [Address(RVA = "0xC38A10", Offset = "0xC37410", VA = "0x180C38A10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB5 token=0x600DDB5 RVA=0xC38A10");
        }

        [Token(Token = "0x600DDB6")]
        [Address(RVA = "0xC38E80", Offset = "0xC37880", VA = "0x180C38E80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB6 token=0x600DDB6 RVA=0xC38E80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200227E")]
    [CompilerGenerated]
    private struct _003CSetResolution_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x400C662")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C663")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int width;

        [Token(Token = "0x400C665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int height;

        [Token(Token = "0x400C666")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FullScreenMode mode;

        [Token(Token = "0x400C667")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DDB7")]
        [Address(RVA = "0xC38EE0", Offset = "0xC378E0", VA = "0x180C38EE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB7 token=0x600DDB7 RVA=0xC38EE0");
        }

        [Token(Token = "0x600DDB8")]
        [Address(RVA = "0xC39490", Offset = "0xC37E90", VA = "0x180C39490", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB8 token=0x600DDB8 RVA=0xC39490");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200227F")]
    [CompilerGenerated]
    private struct _003CValidateWindowPosition_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400C668")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C66A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600DDB9")]
        [Address(RVA = "0xC394F0", Offset = "0xC37EF0", VA = "0x180C394F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDB9 token=0x600DDB9 RVA=0xC394F0");
        }

        [Token(Token = "0x600DDBA")]
        [Address(RVA = "0xC399A0", Offset = "0xC383A0", VA = "0x180C399A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDBA token=0x600DDBA RVA=0xC399A0");
        }
    }

    [Token(Token = "0x400C650")]
    private const int SCREEN_MIN_WIDTH = 800;

    [Token(Token = "0x400C651")]
    private const int SCREEN_MIN_HEIGHT = 600;

    [Token(Token = "0x400C652")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly List<DisplayInfo> _displaysLayout;

    [Token(Token = "0x17001FC2")]
    private static TimeSpan ApplyDelay
    {
        [Token(Token = "0x600DD8E")]
        [Address(RVA = "0xC35B50", Offset = "0xC34550", VA = "0x180C35B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD8E token=0x600DD8E RVA=0xC35B50"); }
    }

    [Token(Token = "0x600DD8D")]
    [Address(RVA = "0xC35B30", Offset = "0xC34530", VA = "0x180C35B30")]
    private static Vector2Int GetWindowBorderSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD8D token=0x600DD8D RVA=0xC35B30");
    }

    [Token(Token = "0x600DD8F")]
    [Address(RVA = "0xC35BE0", Offset = "0xC345E0", VA = "0x180C35BE0")]
    internal static bool ValidateDisplaysLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD8F token=0x600DD8F RVA=0xC35BE0");
    }

    [Token(Token = "0x600DD90")]
    [Address(RVA = "0xC35D40", Offset = "0xC34740", VA = "0x180C35D40")]
    private static IReadOnlyList<DisplayInfo> GetDisplaysLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD90 token=0x600DD90 RVA=0xC35D40");
    }

    [Token(Token = "0x600DD91")]
    [Address(RVA = "0xC35EB0", Offset = "0xC348B0", VA = "0x180C35EB0")]
    private static bool ValidateDisplaysLayout(IReadOnlyList<DisplayInfo> layout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD91 token=0x600DD91 RVA=0xC35EB0");
    }

    [Token(Token = "0x600DD92")]
    [Address(RVA = "0xC35F80", Offset = "0xC34980", VA = "0x180C35F80")]
    internal static int GetDisplaysCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD92 token=0x600DD92 RVA=0xC35F80");
    }

    [Token(Token = "0x600DD93")]
    [Address(RVA = "0xC36000", Offset = "0xC34A00", VA = "0x180C36000")]
    [AsyncStateMachine(typeof(_003CAwaitScreenReady_003Ed__11))]
    internal static Task AwaitScreenReady(string message, bool logErrors = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD93 token=0x600DD93 RVA=0xC36000");
    }

    [Token(Token = "0x600DD94")]
    [Address(RVA = "0xC361C0", Offset = "0xC34BC0", VA = "0x180C361C0")]
    internal static bool IsScreenReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD94 token=0x600DD94 RVA=0xC361C0");
    }

    [Token(Token = "0x600DD95")]
    [Address(RVA = "0xC362B0", Offset = "0xC34CB0", VA = "0x180C362B0")]
    internal static byte MainWindowDisplayInfoIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD95 token=0x600DD95 RVA=0xC362B0");
    }

    [Token(Token = "0x600DD96")]
    [Address(RVA = "0xC36390", Offset = "0xC34D90", VA = "0x180C36390")]
    internal static byte TryGetIndex(this in DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD96 token=0x600DD96 RVA=0xC36390");
    }

    [Token(Token = "0x600DD97")]
    [Address(RVA = "0xC363F0", Offset = "0xC34DF0", VA = "0x180C363F0")]
    internal static byte GetIndex(this in DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD97 token=0x600DD97 RVA=0xC363F0");
    }

    [Token(Token = "0x600DD98")]
    [Address(RVA = "0xC36630", Offset = "0xC35030", VA = "0x180C36630")]
    private static Display GetDisplay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD98 token=0x600DD98 RVA=0xC36630");
    }

    [Token(Token = "0x600DD99")]
    [Address(RVA = "0xC36680", Offset = "0xC35080", VA = "0x180C36680")]
    internal static Display GetDisplay(byte displayIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD99 token=0x600DD99 RVA=0xC36680");
    }

    [Token(Token = "0x600DD9A")]
    [Address(RVA = "0xC367B0", Offset = "0xC351B0", VA = "0x180C367B0")]
    internal static Task SetResolution(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD9A token=0x600DD9A RVA=0xC367B0");
    }

    [Token(Token = "0x600DD9B")]
    [Address(RVA = "0xC36860", Offset = "0xC35260", VA = "0x180C36860")]
    [AsyncStateMachine(typeof(_003CSetResolution_003Ed__19))]
    internal static Task SetResolution(int width, int height, FullScreenMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD9B token=0x600DD9B RVA=0xC36860");
    }

    [Token(Token = "0x600DD9C")]
    [Address(RVA = "0xC369D0", Offset = "0xC353D0", VA = "0x180C369D0")]
    [AsyncStateMachine(typeof(_003CValidateWindowPosition_003Ed__20))]
    internal static Task ValidateWindowPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD9C token=0x600DD9C RVA=0xC369D0");
    }

    [Token(Token = "0x600DD9D")]
    [Address(RVA = "0xC36B10", Offset = "0xC35510", VA = "0x180C36B10")]
    private static Display SelectFirstWorkedDisplay(Display[] displays)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD9D token=0x600DD9D RVA=0xC36B10");
    }

    [Token(Token = "0x600DD9E")]
    [Address(RVA = "0xC36BF0", Offset = "0xC355F0", VA = "0x180C36BF0")]
    internal static bool GetDisplayInfo(byte displayIndex, out DisplayInfo displayInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD9E token=0x600DD9E RVA=0xC36BF0");
    }

    [Token(Token = "0x600DD9F")]
    [Address(RVA = "0xC36D40", Offset = "0xC35740", VA = "0x180C36D40")]
    internal static EftDisplaySettings CurrentDisplaySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD9F token=0x600DD9F RVA=0xC36D40");
    }

    [Token(Token = "0x600DDA0")]
    [Address(RVA = "0xC36EC0", Offset = "0xC358C0", VA = "0x180C36EC0")]
    internal static EftResolution SuitableResolution()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA0 token=0x600DDA0 RVA=0xC36EC0");
    }

    [Token(Token = "0x600DDA1")]
    [Address(RVA = "0xC372A0", Offset = "0xC35CA0", VA = "0x180C372A0")]
    internal static EftResolution[] GetAvailableResolutions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA1 token=0x600DDA1 RVA=0xC372A0");
    }

    [Token(Token = "0x600DDA2")]
    [Address(RVA = "0xC37380", Offset = "0xC35D80", VA = "0x180C37380")]
    internal static ReadOnlyCollection<EftResolution> GetSortedResolutions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA2 token=0x600DDA2 RVA=0xC37380");
    }

    [Token(Token = "0x600DDA3")]
    [Address(RVA = "0xC37660", Offset = "0xC36060", VA = "0x180C37660")]
    private static HashSet<EftResolution> GetResolutions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA3 token=0x600DDA3 RVA=0xC37660");
    }

    [Token(Token = "0x600DDA4")]
    [Address(RVA = "0xC37C00", Offset = "0xC36600", VA = "0x180C37C00")]
    private static bool IsValid(this Resolution resolution, bool landscape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA4 token=0x600DDA4 RVA=0xC37C00");
    }

    [Token(Token = "0x600DDA5")]
    [Address(RVA = "0xC37CB0", Offset = "0xC366B0", VA = "0x180C37CB0")]
    private static bool IsValid(int width, int height, bool landscape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA5 token=0x600DDA5 RVA=0xC37CB0");
    }

    [Token(Token = "0x600DDA6")]
    [Address(RVA = "0xC37CE0", Offset = "0xC366E0", VA = "0x180C37CE0")]
    private static void SelectExclusiveFullscreenModeResolutions(this HashSet<EftResolution> resolutions, bool landscape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA6 token=0x600DDA6 RVA=0xC37CE0");
    }

    [Token(Token = "0x600DDA7")]
    [Address(RVA = "0xC37E60", Offset = "0xC36860", VA = "0x180C37E60")]
    private static void SelectFullscreenModeResolutions(this HashSet<EftResolution> resolutions, bool landscape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA7 token=0x600DDA7 RVA=0xC37E60");
    }

    [Token(Token = "0x600DDA8")]
    [Address(RVA = "0xC38020", Offset = "0xC36A20", VA = "0x180C38020")]
    private static void SelectWindowModeResolutions(this HashSet<EftResolution> resolutions, bool landscape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA8 token=0x600DDA8 RVA=0xC38020");
    }

    [Token(Token = "0x600DDA9")]
    [Address(RVA = "0xC38380", Offset = "0xC36D80", VA = "0x180C38380")]
    private static void AddWindowModeWorkAreaResolution(this HashSet<EftResolution> resolutions, in RectInt workArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDA9 token=0x600DDA9 RVA=0xC38380");
    }

    [Token(Token = "0x600DDAA")]
    [Address(RVA = "0xC38480", Offset = "0xC36E80", VA = "0x180C38480")]
    static EFTDisplayHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDAA token=0x600DDAA RVA=0xC38480");
    }
}
