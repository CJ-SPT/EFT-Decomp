// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D4D")]
internal static class DriveInfoHelper
{
    [Token(Token = "0x2001D4E")]
    public class DriveInfo
    {
        [Token(Token = "0x400ABC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private string DriveName__BackingField;

        [Token(Token = "0x400ABC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private string RootDirectory__BackingField;

        [Token(Token = "0x400ABCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private DriveType DriveType__BackingField;

        [Token(Token = "0x400ABCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private bool IsReady__BackingField;

        [Token(Token = "0x17001CCB")]
        public string DriveName
        {
            [Token(Token = "0x600C0CC")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C0CC nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DriveName__BackingField;
            }
            [Token(Token = "0x600C0CD")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0CD token=0x600C0CD RVA=0x700780"); }
        }

        [Token(Token = "0x17001CCC")]
        public string RootDirectory
        {
            [Token(Token = "0x600C0CE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C0CE nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.RootDirectory__BackingField;
            }
            [Token(Token = "0x600C0CF")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0CF token=0x600C0CF RVA=0x759C30"); }
        }

        [Token(Token = "0x17001CCD")]
        public DriveType DriveType
        {
            [Token(Token = "0x600C0D0")]
            [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C0D0 nativeRVA=0x8093C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DriveType__BackingField;
            }
            [Token(Token = "0x600C0D1")]
            [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C0D1 nativeRVA=0x8093D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.DriveType__BackingField = value;
            }
        }

        [Token(Token = "0x17001CCE")]
        public bool IsReady
        {
            [Token(Token = "0x600C0D2")]
            [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C0D2 nativeRVA=0x6C3560.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsReady__BackingField;
            }
            [Token(Token = "0x600C0D3")]
            [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C0D3 nativeRVA=0x6C3570.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsReady__BackingField = value;
            }
        }

        [Token(Token = "0x600C0D4")]
        [Address(RVA = "0x967F90", Offset = "0x966990", VA = "0x180967F90")]
        public static DriveInfo GetDriverInfo(string driveName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0D4 token=0x600C0D4 RVA=0x967F90");
        }

        [Token(Token = "0x600C0D5")]
        [Address(RVA = "0x968000", Offset = "0x966A00", VA = "0x180968000")]
        public bool SetUp(string driveName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0D5 token=0x600C0D5 RVA=0x968000");
        }

        [Token(Token = "0x600C0D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DriveInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0D6 token=0x600C0D6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x600C0C6")]
    [Address(RVA = "0x9676D0", Offset = "0x9660D0", VA = "0x1809676D0")]
    internal static List<DriveInfo> GetDrives()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0C6 token=0x600C0C6 RVA=0x9676D0");
    }

    [Token(Token = "0x600C0C7")]
    [Address(RVA = "0x967810", Offset = "0x966210", VA = "0x180967810")]
    private static string[] GetLogicalDrivesList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0C7 token=0x600C0C7 RVA=0x967810");
    }

    [Token(Token = "0x600C0C8")]
    [Address(RVA = "0x9679F0", Offset = "0x9663F0", VA = "0x1809679F0")]
    private static bool IsLocalVolume(string driveName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0C8 token=0x600C0C8 RVA=0x9679F0");
    }

    [PreserveSig]
    [Token(Token = "0x600C0C9")]
    [Address(RVA = "0x967DA0", Offset = "0x9667A0", VA = "0x180967DA0")]
    private static extern uint QueryDosDevice(string lpDeviceName, StringBuilder lpTargetPath, int ucchMax);

    [PreserveSig]
    [Token(Token = "0x600C0CA")]
    [Address(RVA = "0x967E90", Offset = "0x966890", VA = "0x180967E90")]
    private static extern uint GetLogicalDrives();

    [PreserveSig]
    [Token(Token = "0x600C0CB")]
    [Address(RVA = "0x967F00", Offset = "0x966900", VA = "0x180967F00")]
    private static extern uint GetDriveType(string lpRootPathName);
}
