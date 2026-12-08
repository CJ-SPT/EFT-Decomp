// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Microsoft.Win32.SafeHandles;

namespace DriveAnalyzing;

[Token(Token = "0x20013A4")]
public static class DriveAnalyzer
{
    [Token(Token = "0x20013A5")]
    private enum StoragePropertyId
    {
        [Token(Token = "0x4007876")]
        StorageDeviceProperty,

        [Token(Token = "0x4007877")]
        StorageAdapterProperty,

        [Token(Token = "0x4007878")]
        StorageDeviceIdProperty,

        [Token(Token = "0x4007879")]
        StorageDeviceUniqueIdProperty,

        [Token(Token = "0x400787A")]
        StorageDeviceWriteCacheProperty,

        [Token(Token = "0x400787B")]
        StorageMiniportProperty,

        [Token(Token = "0x400787C")]
        StorageAccessAlignmentProperty,

        [Token(Token = "0x400787D")]
        StorageDeviceSeekPenaltyProperty,

        [Token(Token = "0x400787E")]
        StorageDeviceTrimProperty,

        [Token(Token = "0x400787F")]
        StorageDeviceWriteAggregationProperty,

        [Token(Token = "0x4007880")]
        StorageDeviceDeviceTelemetryProperty,

        [Token(Token = "0x4007881")]
        StorageDeviceLBProvisioningProperty,

        [Token(Token = "0x4007882")]
        StorageDevicePowerProperty,

        [Token(Token = "0x4007883")]
        StorageDeviceCopyOffloadProperty,

        [Token(Token = "0x4007884")]
        StorageDeviceResiliencyProperty,

        [Token(Token = "0x4007885")]
        StorageDeviceMediumProductType,

        [Token(Token = "0x4007886")]
        StorageAdapterRpmbProperty,

        [Token(Token = "0x4007887")]
        StorageAdapterCryptoProperty,

        [Token(Token = "0x4007888")]
        StorageDeviceIoCapabilityProperty,

        [Token(Token = "0x4007889")]
        StorageAdapterProtocolSpecificProperty,

        [Token(Token = "0x400788A")]
        StorageDeviceProtocolSpecificProperty,

        [Token(Token = "0x400788B")]
        StorageAdapterTemperatureProperty,

        [Token(Token = "0x400788C")]
        StorageDeviceTemperatureProperty,

        [Token(Token = "0x400788D")]
        StorageAdapterPhysicalTopologyProperty,

        [Token(Token = "0x400788E")]
        StorageDevicePhysicalTopologyProperty,

        [Token(Token = "0x400788F")]
        StorageDeviceAttributesProperty,

        [Token(Token = "0x4007890")]
        StorageDeviceManagementStatus,

        [Token(Token = "0x4007891")]
        StorageAdapterSerialNumberProperty,

        [Token(Token = "0x4007892")]
        StorageDeviceLocationProperty,

        [Token(Token = "0x4007893")]
        StorageDeviceNumaProperty,

        [Token(Token = "0x4007894")]
        StorageDeviceZonedDeviceProperty,

        [Token(Token = "0x4007895")]
        StorageDeviceUnsafeShutdownCount,
    }

    [Token(Token = "0x20013A6")]
    private enum StorageQueryType
    {
        [Token(Token = "0x4007897")]
        PropertyStandardQuery,

        [Token(Token = "0x4007898")]
        PropertyExistsQuery,

        [Token(Token = "0x4007899")]
        PropertyMaskQuery,

        [Token(Token = "0x400789A")]
        PropertyQueryMaxDefined,
    }

    [Token(Token = "0x20013A7")]
    private struct DeviceSeekPenaltyDescriptor
    {
        [Token(Token = "0x400789B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int Version;

        [Token(Token = "0x400789C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int Size;

        [Token(Token = "0x400789D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool IncursSeekPenalty;
    }

    [Token(Token = "0x20013A8")]
    private struct StoragePropertyQuery
    {
        [Token(Token = "0x400789E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public StoragePropertyId PropertyId;

        [Token(Token = "0x400789F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public StorageQueryType QueryType;

        [Token(Token = "0x40078A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public byte AdditionalParameters;
    }

    [Token(Token = "0x4007870")]
    private const int IOCtlStorageQueryProperty = 2954240;

    [Token(Token = "0x4007871")]
    private const uint FileShareRead = 1u;

    [Token(Token = "0x4007872")]
    private const uint FileShareWrite = 2u;

    [Token(Token = "0x4007873")]
    private const uint OpenExisting = 3u;

    [Token(Token = "0x4007874")]
    private const uint FileAttributeNormal = 128u;

    [PreserveSig]
    [Token(Token = "0x6007F35")]
    [Address(RVA = "0x2321690", Offset = "0x2320090", VA = "0x182321690")]
    private static extern unsafe bool DeviceIoControl(
        [In] SafeFileHandle hDevice,
        [In] int dwIoControlCode,
        [In] void* lpInBuffer,
        [In] int nInBufferSize,
        [Out] void* lpOutBuffer,
        [In] int nOutBufferSize,
        out int lpBytesReturned,
        [In] IntPtr lpOverlapped
    );

    [PreserveSig]
    [Token(Token = "0x6007F36")]
    [Address(RVA = "0x23217D0", Offset = "0x23201D0", VA = "0x1823217D0")]
    private static extern SafeFileHandle CreateFileW(
        string lpFileName,
        uint dwDesiredAccess,
        uint dwShareMode,
        IntPtr lpSecurityAttributes,
        uint dwCreationDisposition,
        uint dwFlagsAndAttributes,
        IntPtr hTemplateFile
    );

    [Token(Token = "0x6007F37")]
    [Address(RVA = "0x23218D0", Offset = "0x23202D0", VA = "0x1823218D0")]
    public static bool IsSsd(string driveLetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F37 token=0x6007F37 RVA=0x23218D0");
    }
}
