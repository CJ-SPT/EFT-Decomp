// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;
using Microsoft.Win32.SafeHandles;

namespace EFT.Utilities;

[Token(Token = "0x20027C7")]
public static class GetDriveTypeUtility
{
    [Token(Token = "0x20027C8")]
    private struct STORAGE_PROPERTY_QUERY
    {
        [Token(Token = "0x400DEA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public uint PropertyId;

        [Token(Token = "0x400DEA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public uint QueryType;

        [Token(Token = "0x400DEA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public byte[] AdditionalParameters;
    }

    [Token(Token = "0x20027C9")]
    private struct DEVICE_SEEK_PENALTY_DESCRIPTOR
    {
        [Token(Token = "0x400DEA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public uint Version;

        [Token(Token = "0x400DEA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public uint Size;

        [Token(Token = "0x400DEA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool IncursSeekPenalty;
    }

    [Token(Token = "0x20027CA")]
    private struct ATA_PASS_THROUGH_EX
    {
        [Token(Token = "0x400DEA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ushort Length;

        [Token(Token = "0x400DEA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2")]
        public ushort AtaFlags;

        [Token(Token = "0x400DEA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public byte PathId;

        [Token(Token = "0x400DEA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5")]
        public byte TargetId;

        [Token(Token = "0x400DEAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6")]
        public byte Lun;

        [Token(Token = "0x400DEAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7")]
        public byte ReservedAsUchar;

        [Token(Token = "0x400DEAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public uint DataTransferLength;

        [Token(Token = "0x400DEAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public uint TimeOutValue;

        [Token(Token = "0x400DEAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public uint ReservedAsUlong;

        [Token(Token = "0x400DEAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IntPtr DataBufferOffset;

        [Token(Token = "0x400DEB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public byte[] PreviousTaskFile;

        [Token(Token = "0x400DEB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public byte[] CurrentTaskFile;
    }

    [Token(Token = "0x20027CB")]
    private struct ATAIdentifyDeviceQuery
    {
        [Token(Token = "0x400DEB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ATA_PASS_THROUGH_EX header;

        [Token(Token = "0x400DEB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ushort[] data;
    }

    [Token(Token = "0x20027CC")]
    private struct DISK_EXTENT
    {
        [Token(Token = "0x400DEB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public uint DiskNumber;

        [Token(Token = "0x400DEB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public long StartingOffset;

        [Token(Token = "0x400DEB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long ExtentLength;
    }

    [Token(Token = "0x20027CD")]
    private struct VOLUME_DISK_EXTENTS
    {
        [Token(Token = "0x400DEB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public uint NumberOfDiskExtents;

        [Token(Token = "0x400DEB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public DISK_EXTENT[] Extents;
    }

    [Token(Token = "0x400DE8D")]
    private const uint GENERIC_READ = 2147483648u;

    [Token(Token = "0x400DE8E")]
    private const uint GENERIC_WRITE = 1073741824u;

    [Token(Token = "0x400DE8F")]
    private const uint FILE_SHARE_READ = 1u;

    [Token(Token = "0x400DE90")]
    private const uint FILE_SHARE_WRITE = 2u;

    [Token(Token = "0x400DE91")]
    private const uint OPEN_EXISTING = 3u;

    [Token(Token = "0x400DE92")]
    private const uint FILE_ATTRIBUTE_NORMAL = 128u;

    [Token(Token = "0x400DE93")]
    private const uint FILE_DEVICE_MASS_STORAGE = 45u;

    [Token(Token = "0x400DE94")]
    private const uint IOCTL_STORAGE_BASE = 45u;

    [Token(Token = "0x400DE95")]
    private const uint FILE_DEVICE_CONTROLLER = 4u;

    [Token(Token = "0x400DE96")]
    private const uint IOCTL_SCSI_BASE = 4u;

    [Token(Token = "0x400DE97")]
    private const uint METHOD_BUFFERED = 0u;

    [Token(Token = "0x400DE98")]
    private const uint FILE_ANY_ACCESS = 0u;

    [Token(Token = "0x400DE99")]
    private const uint FILE_READ_ACCESS = 1u;

    [Token(Token = "0x400DE9A")]
    private const uint FILE_WRITE_ACCESS = 2u;

    [Token(Token = "0x400DE9B")]
    private const uint IOCTL_VOLUME_BASE = 86u;

    [Token(Token = "0x400DE9C")]
    private const uint StorageDeviceSeekPenaltyProperty = 7u;

    [Token(Token = "0x400DE9D")]
    private const uint PropertyStandardQuery = 0u;

    [Token(Token = "0x400DE9E")]
    private const uint ATA_FLAGS_DATA_IN = 2u;

    [Token(Token = "0x400DE9F")]
    private const uint FORMAT_MESSAGE_FROM_SYSTEM = 4096u;

    [Token(Token = "0x600F870")]
    [Address(RVA = "0xE4B5C0", Offset = "0xE49FC0", VA = "0x180E4B5C0")]
    public static string GetDriveTypeName(string directoryPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F870 token=0x600F870 RVA=0xE4B5C0");
    }

    [PreserveSig]
    [Token(Token = "0x600F871")]
    [Address(RVA = "0xE4B6D0", Offset = "0xE4A0D0", VA = "0x180E4B6D0")]
    private static extern SafeFileHandle CreateFileW(
        string lpFileName,
        uint dwDesiredAccess,
        uint dwShareMode,
        IntPtr lpSecurityAttributes,
        uint dwCreationDisposition,
        uint dwFlagsAndAttributes,
        IntPtr hTemplateFile
    );

    [Token(Token = "0x600F872")]
    [Address(RVA = "0xE4B7D0", Offset = "0xE4A1D0", VA = "0x180E4B7D0")]
    private static uint CTL_CODE(uint DeviceType, uint Function, uint Method, uint Access)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F872 token=0x600F872 RVA=0xE4B7D0");
    }

    [PreserveSig]
    [Token(Token = "0x600F873")]
    [Address(RVA = "0xE4B7F0", Offset = "0xE4A1F0", VA = "0x180E4B7F0")]
    private static extern bool DeviceIoControl(
        SafeFileHandle hDevice,
        uint dwIoControlCode,
        ref STORAGE_PROPERTY_QUERY lpInBuffer,
        uint nInBufferSize,
        ref DEVICE_SEEK_PENALTY_DESCRIPTOR lpOutBuffer,
        uint nOutBufferSize,
        out uint lpBytesReturned,
        IntPtr lpOverlapped
    );

    [PreserveSig]
    [Token(Token = "0x600F874")]
    [Address(RVA = "0xE4BA70", Offset = "0xE4A470", VA = "0x180E4BA70")]
    private static extern bool DeviceIoControl(
        SafeFileHandle hDevice,
        uint dwIoControlCode,
        ref ATAIdentifyDeviceQuery lpInBuffer,
        uint nInBufferSize,
        ref ATAIdentifyDeviceQuery lpOutBuffer,
        uint nOutBufferSize,
        out uint lpBytesReturned,
        IntPtr lpOverlapped
    );

    [PreserveSig]
    [Token(Token = "0x600F875")]
    [Address(RVA = "0xE4BD50", Offset = "0xE4A750", VA = "0x180E4BD50")]
    private static extern uint FormatMessage(
        uint dwFlags,
        IntPtr lpSource,
        uint dwMessageId,
        uint dwLanguageId,
        StringBuilder lpBuffer,
        uint nSize,
        IntPtr Arguments
    );

    [Token(Token = "0x600F876")]
    [Address(RVA = "0xE4BE60", Offset = "0xE4A860", VA = "0x180E4BE60")]
    private static bool HasSeekPenalty(string sDrive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F876 token=0x600F876 RVA=0xE4BE60");
    }

    [Token(Token = "0x600F877")]
    [Address(RVA = "0xE4C190", Offset = "0xE4AB90", VA = "0x180E4C190")]
    private static bool HasNominalMediaRotationRate(string sDrive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F877 token=0x600F877 RVA=0xE4C190");
    }

    [Token(Token = "0x600F878")]
    [Address(RVA = "0xE4C780", Offset = "0xE4B180", VA = "0x180E4C780")]
    private static string GetErrorMessage(int code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F878 token=0x600F878 RVA=0xE4C780");
    }

    [PreserveSig]
    [Token(Token = "0x600F879")]
    [Address(RVA = "0xE4C940", Offset = "0xE4B340", VA = "0x180E4C940")]
    private static extern bool DeviceIoControl(
        SafeFileHandle hDevice,
        uint dwIoControlCode,
        IntPtr lpInBuffer,
        uint nInBufferSize,
        ref VOLUME_DISK_EXTENTS lpOutBuffer,
        uint nOutBufferSize,
        out uint lpBytesReturned,
        IntPtr lpOverlapped
    );

    [Token(Token = "0x600F87A")]
    [Address(RVA = "0xE4CC00", Offset = "0xE4B600", VA = "0x180E4CC00")]
    private static uint GetDiskExtents(string cDrive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F87A token=0x600F87A RVA=0xE4CC00");
    }
}
