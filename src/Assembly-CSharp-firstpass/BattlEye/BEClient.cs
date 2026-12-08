// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using AOT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using LibraryLoader;
using Microsoft.Extensions.Logging;
using UnityEngine;

namespace BattlEye;

[Token(Token = "0x200006C")]
public sealed class BEClient : IDisposable
{
    [Token(Token = "0x200006D")]
    private sealed class BEClientWrapper
    {
        [StructLayout(LayoutKind.Sequential)]
        [Token(Token = "0x200006E")]
        public class BECL_GAME_DATA
        {
            [Token(Token = "0x200006F")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void PrintMessageFn(string pstrMessage);

            [Token(Token = "0x2000070")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void RequestRestartFn(int iReason);

            [Token(Token = "0x2000071")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void SendPacketFn(IntPtr pvPacket, int nLength);

            [Token(Token = "0x2000072")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void DisconnectPeerFn(IntPtr pvPeerGUID, int nGUIDLength, string pstrReason);

            [Token(Token = "0x4000308")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IntPtr pstrGameVersion;

            [Token(Token = "0x4000309")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public uint uiAddress;

            [Token(Token = "0x400030A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public ushort usPort;

            [Token(Token = "0x400030B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public PrintMessageFn pfnPrintMessage;

            [Token(Token = "0x400030C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public RequestRestartFn pfnRequestRestart;

            [Token(Token = "0x400030D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public SendPacketFn pfnSendPacket;

            [Token(Token = "0x400030E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public DisconnectPeerFn pfnDisconnectPeer;

            [Token(Token = "0x60001D6")]
            [Address(RVA = "0x6FEAA0", Offset = "0x6FD4A0", VA = "0x1806FEAA0", Slot = "3")]
            public override string ToString()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D6 token=0x60001D6 RVA=0x6FEAA0");
            }

            [Token(Token = "0x60001D7")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public BECL_GAME_DATA()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D7 token=0x60001D7 RVA=0x6C2000");
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        [Token(Token = "0x2000073")]
        public class BECL_BE_DATA
        {
            [Token(Token = "0x2000074")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate bool ExitFn();

            [Token(Token = "0x2000075")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void RunFn();

            [Token(Token = "0x2000076")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void CommandFn(string pstrCommand);

            [Token(Token = "0x2000077")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void ReceivedPacketFn(IntPtr pvPacket, int nLength);

            [Token(Token = "0x2000078")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void OnReceiveAuthTicketFn(IntPtr pvTicket, int nTicketLength);

            [Token(Token = "0x2000079")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void AddPeerFn(IntPtr pvPeerGUID, int nGUIDLength);

            [Token(Token = "0x200007A")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void RemovePeerFn(IntPtr pvPeerGUID, int nGUIDLength);

            [Token(Token = "0x200007B")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void EncryptClientPacketFn(IntPtr pvPacket, int nLength, IntPtr pvEncryptedPacket, ref int pnEncryptedLength);

            [Token(Token = "0x200007C")]
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void DecryptServerPacketFn(IntPtr pvPacket, int nLength, IntPtr pvDecryptedPacket, ref int pnDecryptedLength);

            [Token(Token = "0x400030F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public ExitFn pfnExit;

            [Token(Token = "0x4000310")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public RunFn pfnRun;

            [Token(Token = "0x4000311")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public CommandFn pfnCommand;

            [Token(Token = "0x4000312")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public ReceivedPacketFn pfnReceivedPacket;

            [Token(Token = "0x4000313")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public OnReceiveAuthTicketFn pfnOnReceiveAuthTicket;

            [Token(Token = "0x4000314")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public AddPeerFn pfnAddPeer;

            [Token(Token = "0x4000315")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public RemovePeerFn pfnRemovePeer;

            [Token(Token = "0x4000316")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public IntPtr pvEncryptionKey;

            [Token(Token = "0x4000317")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public int nEncryptionKeyLength;

            [Token(Token = "0x4000318")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            public EncryptClientPacketFn pfnEncryptClientPacket;

            [Token(Token = "0x4000319")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            public DecryptServerPacketFn pfnDecryptServerPacket;

            [Token(Token = "0x60001E8")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public BECL_BE_DATA()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E8 token=0x60001E8 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x200007D")]
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int BEClientGetVerFn();

        [Token(Token = "0x200007E")]
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate bool BEClientInitFn(int iIntegrationVersion, [In] BECL_GAME_DATA pGameData, [In] [Out] BECL_BE_DATA pBEData);

        [Token(Token = "0x4000307")]
        public const int BECLIENT_INTEGRATION_VERSION = 4;

        [Token(Token = "0x60001D3")]
        [Address(RVA = "0x6FE920", Offset = "0x6FD320", VA = "0x1806FE920")]
        public static GetFuncResult<BEClientInitFn> GetInitFunction(IntPtr loadDll)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D3 token=0x60001D3 RVA=0x6FE920");
        }

        [Token(Token = "0x60001D4")]
        [Address(RVA = "0x6FE9E0", Offset = "0x6FD3E0", VA = "0x1806FE9E0")]
        public static GetFuncResult<BEClientGetVerFn> GetVerFunction(IntPtr dllPtr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D4 token=0x60001D4 RVA=0x6FE9E0");
        }

        [Token(Token = "0x60001D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BEClientWrapper()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D5 token=0x60001D5 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200007F")]
    public enum ERestartReason
    {
        [Token(Token = "0x400031B")]
        BATTLEYE_UnknownRestartReason = -1,

        [Token(Token = "0x400031C")]
        BATTLEYE_ServiceNotRunningProperly,

        [Token(Token = "0x400031D")]
        BATTLEYE_ServiceNeedsToBeUpdated,
    }

    [Token(Token = "0x2000080")]
    private class Logger : ILogHandler
    {
        [Token(Token = "0x400031E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly LogDelegate _logDelegate;

        [Token(Token = "0x400031F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly IsLogLevelEnabledDelegate _isLogLevelEnabledDelegate;

        [Token(Token = "0x4000320")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static MD5 md5;

        [Token(Token = "0x4000321")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private static StringBuilder sBuilder;

        [Token(Token = "0x6000215")]
        [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
        public Logger(LogDelegate logDelegate, IsLogLevelEnabledDelegate isLogLevelEnabledDelegate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000215 token=0x6000215 RVA=0x6FF8D0");
        }

        [Token(Token = "0x6000216")]
        [Address(RVA = "0x6FF980", Offset = "0x6FE380", VA = "0x1806FF980")]
        public void Log(LogLevel logLevel, string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000216 token=0x6000216 RVA=0x6FF980");
        }

        [Token(Token = "0x6000217")]
        [Address(RVA = "0x6FFA50", Offset = "0x6FE450", VA = "0x1806FFA50")]
        public bool IsEnabled(LogLevel logLevel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000217 token=0x6000217 RVA=0x6FFA50");
        }

        [Token(Token = "0x6000218")]
        [Address(RVA = "0x6FFA70", Offset = "0x6FE470", VA = "0x1806FFA70")]
        private static string hashToString(byte[] data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000218 token=0x6000218 RVA=0x6FFA70");
        }

        [Token(Token = "0x6000219")]
        [Address(RVA = "0x6FFCB0", Offset = "0x6FE6B0", VA = "0x1806FFCB0", Slot = "4")]
        public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000219 token=0x6000219 RVA=0x6FFCB0");
        }

        [Token(Token = "0x600021A")]
        [Address(RVA = "0x6FFE00", Offset = "0x6FE800", VA = "0x1806FFE00", Slot = "5")]
        public void LogException(Exception exception, UnityEngine.Object context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021A token=0x600021A RVA=0x6FFE00");
        }

        [Token(Token = "0x600021B")]
        [Address(RVA = "0x6FFEE0", Offset = "0x6FE8E0", VA = "0x1806FFEE0")]
        static Logger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021B token=0x600021B RVA=0x6FFEE0");
        }
    }

    [Token(Token = "0x2000081")]
    public delegate void LogDelegate(LogLevel logLevel, string format, params object[] args);

    [Token(Token = "0x2000082")]
    public delegate bool IsLogLevelEnabledDelegate(LogLevel logLevel);

    [Token(Token = "0x2000083")]
    private enum EInstanceStatus
    {
        [Token(Token = "0x4000323")]
        None,

        [Token(Token = "0x4000324")]
        NotInitialized,

        [Token(Token = "0x4000325")]
        SuccessfullyInitialized,

        [Token(Token = "0x4000326")]
        Destroying,

        [Token(Token = "0x4000327")]
        Destroyed,
    }

    [Token(Token = "0x2000084")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000328")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static BEClientWrapper.BECL_GAME_DATA.PrintMessageFn _003C0_003E__PfnPrintMessageStatic;

        [Token(Token = "0x4000329")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static BEClientWrapper.BECL_GAME_DATA.SendPacketFn _003C1_003E__PfnSendPacketStatic;

        [Token(Token = "0x400032A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static BEClientWrapper.BECL_GAME_DATA.RequestRestartFn _003C2_003E__PfnRequestRestartStatic;
    }

    [Token(Token = "0x40002EF")]
    public const string BECLIENT_DLL_NAME = "BEClient_x64.dll";

    [Token(Token = "0x40002F0")]
    public const string BECLIENT_WINDOWS_FOLDER_EDITOR = "/../../tools/windows/Battleye/Windows/";

    [Token(Token = "0x40002F1")]
    public const string BECLIENT_BATTLEYE_FOLDER_NAME = "BattlEye/";

    [Token(Token = "0x40002F2")]
    public const string BECLIENT_DLL_FOLDER_EDITOR = "/../../tools/windows/Battleye/Windows/BattlEye/";

    [Token(Token = "0x40002F3")]
    public const string BELIENT_DLL_FOLDER = "/../BattlEye/";

    [Token(Token = "0x40002F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static string _applicationDataPath;

    [Token(Token = "0x40002F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Logger _logger;

    [Token(Token = "0x40002F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static LibraryLoaderUtility _loaderUtility;

    [Token(Token = "0x40002F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly ReaderWriterLockSlim LifecycleLock;

    [Token(Token = "0x40002F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static BEClient Instance;

    [Token(Token = "0x40002F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static GCHandle _instanceGcHandle;

    [Token(Token = "0x40002FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private IntPtr _beDllPtr;

    [Token(Token = "0x40002FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private IBattlEyeClientRequestHandler _requestHandler;

    [Token(Token = "0x40002FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<GCHandle> _pinnedObjects;

    [Token(Token = "0x40002FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private BEClientWrapper.BEClientInitFn _initFunction;

    [Token(Token = "0x40002FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private BEClientWrapper.BEClientGetVerFn _getVersionFunction;

    [Token(Token = "0x40002FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private BEClientWrapper.BECL_BE_DATA _beClientData;

    [Token(Token = "0x4000300")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private BEClientWrapper.BECL_GAME_DATA _beClientGameData;

    [Token(Token = "0x4000301")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private byte[] _openEncryptionKey;

    [Token(Token = "0x4000302")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _openEncryptionKeyLength;

    [Token(Token = "0x4000303")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private EInstanceStatus _initializationStatus;

    [Token(Token = "0x4000304")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _beClientDataExists;

    [Token(Token = "0x4000305")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
    private bool _requestHandlerExists;

    [Token(Token = "0x4000306")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private IntPtr _gameVersionAnsiPtr;

    [Token(Token = "0x17000020")]
    private static string ApplicationDataPath
    {
        [Token(Token = "0x60001A4")]
        [Address(RVA = "0x6F9600", Offset = "0x6F8000", VA = "0x1806F9600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A4 token=0x60001A4 RVA=0x6F9600"); }
    }

    [Token(Token = "0x17000021")]
    public static byte[] OpenEncryptionKey
    {
        [Token(Token = "0x60001B3")]
        [Address(RVA = "0x6FAB00", Offset = "0x6F9500", VA = "0x1806FAB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B3 token=0x60001B3 RVA=0x6FAB00"); }
    }

    [Token(Token = "0x17000022")]
    public static int OpenEncryptionKeyLength
    {
        [Token(Token = "0x60001B4")]
        [Address(RVA = "0x6FAC90", Offset = "0x6F9690", VA = "0x1806FAC90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B4 token=0x60001B4 RVA=0x6FAC90"); }
    }

    [Token(Token = "0x60001A3")]
    [Address(RVA = "0x6F9590", Offset = "0x6F7F90", VA = "0x1806F9590")]
    public static string GetEditorDLLFolderPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A3 token=0x60001A3 RVA=0x6F9590");
    }

    [Token(Token = "0x60001A5")]
    [Address(RVA = "0x6F9750", Offset = "0x6F8150", VA = "0x1806F9750")]
    public static string GetBuildDLLFolderPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A5 token=0x60001A5 RVA=0x6F9750");
    }

    [Token(Token = "0x60001A6")]
    [Address(RVA = "0x6F97C0", Offset = "0x6F81C0", VA = "0x1806F97C0")]
    public static string GetEditorBEWindowsPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A6 token=0x60001A6 RVA=0x6F97C0");
    }

    [Token(Token = "0x60001A7")]
    [Address(RVA = "0x6F9830", Offset = "0x6F8230", VA = "0x1806F9830")]
    public static string GetEditorDllPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A7 token=0x60001A7 RVA=0x6F9830");
    }

    [Token(Token = "0x60001A8")]
    [Address(RVA = "0x6F9900", Offset = "0x6F8300", VA = "0x1806F9900")]
    public static string GetReleaseDllPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A8 token=0x60001A8 RVA=0x6F9900");
    }

    [Token(Token = "0x60001A9")]
    [Address(RVA = "0x6F99D0", Offset = "0x6F83D0", VA = "0x1806F99D0")]
    public static string GetBEClientDllPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001A9 token=0x60001A9 RVA=0x6F99D0");
    }

    [Token(Token = "0x60001AA")]
    [Address(RVA = "0x6F9AD0", Offset = "0x6F84D0", VA = "0x1806F9AD0")]
    public static void CacheStaticData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AA token=0x60001AA RVA=0x6F9AD0");
    }

    [Token(Token = "0x60001AB")]
    [Address(RVA = "0x6F9B20", Offset = "0x6F8520", VA = "0x1806F9B20")]
    public static CreateInstanceResult Start(
        [NotNull] string gameNameWithVersion,
        uint serverAddress,
        ushort serverPort,
        [NotNull] IBattlEyeClientRequestHandler requestHandler,
        LogDelegate logDelegate,
        IsLogLevelEnabledDelegate isLogLevelEnabledDelegate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AB token=0x60001AB RVA=0x6F9B20");
    }

    [Token(Token = "0x60001AC")]
    [Address(RVA = "0x6F9ED0", Offset = "0x6F88D0", VA = "0x1806F9ED0")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    public static void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AC token=0x60001AC RVA=0x6F9ED0");
    }

    [Token(Token = "0x60001AD")]
    [Address(RVA = "0x6FA150", Offset = "0x6F8B50", VA = "0x1806FA150")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    public static void AcceptServerPacket(byte[] packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AD token=0x60001AD RVA=0x6FA150");
    }

    [Token(Token = "0x60001AE")]
    [Address(RVA = "0x6FA1D0", Offset = "0x6F8BD0", VA = "0x1806FA1D0")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    public static void AcceptServerPacket(byte[] packet, int packetOffset, int packetLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AE token=0x60001AE RVA=0x6FA1D0");
    }

    [Token(Token = "0x60001AF")]
    [Address(RVA = "0x6FA410", Offset = "0x6F8E10", VA = "0x1806FA410")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    public static void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AF token=0x60001AF RVA=0x6FA410");
    }

    [Token(Token = "0x60001B0")]
    [Address(RVA = "0x6FA690", Offset = "0x6F9090", VA = "0x1806FA690")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    public static void EncryptPacket(
        byte[] sourcePacket,
        int sourcePacketOffset,
        int sourcePacketLength,
        byte[] encryptedPacket,
        int encryptedPacketOffset,
        ref int encryptedPacketLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B0 token=0x60001B0 RVA=0x6FA690");
    }

    [Token(Token = "0x60001B1")]
    [Address(RVA = "0x6FA880", Offset = "0x6F9280", VA = "0x1806FA880")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    public static void DecryptPacket(
        byte[] encryptedPacket,
        int encryptedPacketOffset,
        int encryptedPacketLength,
        byte[] decryptedPacket,
        int decryptedPacketOffset,
        ref int decryptedPacketLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B1 token=0x60001B1 RVA=0x6FA880");
    }

    [Token(Token = "0x60001B2")]
    [Address(RVA = "0x6FAA70", Offset = "0x6F9470", VA = "0x1806FAA70")]
    private static bool IsInstanceSuccessfully()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B2 token=0x60001B2 RVA=0x6FAA70");
    }

    [Token(Token = "0x60001B5")]
    [Address(RVA = "0x6FAE10", Offset = "0x6F9810", VA = "0x1806FAE10")]
    private static CreateInstanceResult CreateInstance(
        string path,
        LogDelegate logDelegate,
        IsLogLevelEnabledDelegate isLogLevelEnabledDelegate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B5 token=0x60001B5 RVA=0x6FAE10");
    }

    [Token(Token = "0x60001B6")]
    [Address(RVA = "0x6FB3B0", Offset = "0x6F9DB0", VA = "0x1806FB3B0")]
    private static void DestroyInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B6 token=0x60001B6 RVA=0x6FB3B0");
    }

    [Token(Token = "0x60001B7")]
    [Address(RVA = "0x6FB4A0", Offset = "0x6F9EA0", VA = "0x1806FB4A0")]
    private BEClient(IntPtr beDllPtr, BEClientWrapper.BEClientInitFn initFn, BEClientWrapper.BEClientGetVerFn getVerFn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B7 token=0x60001B7 RVA=0x6FB4A0");
    }

    [Token(Token = "0x60001B8")]
    [Address(RVA = "0x6FB6A0", Offset = "0x6FA0A0", VA = "0x1806FB6A0")]
    private void PinObject(object o)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B8 token=0x60001B8 RVA=0x6FB6A0");
    }

    [Token(Token = "0x60001B9")]
    [Address(RVA = "0x6FB760", Offset = "0x6FA160", VA = "0x1806FB760")]
    private void PinObjectIfNotNull(object o)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B9 token=0x60001B9 RVA=0x6FB760");
    }

    [Token(Token = "0x60001BA")]
    [Address(RVA = "0x6FB770", Offset = "0x6FA170", VA = "0x1806FB770")]
    private void ReleaseUnmanagedResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BA token=0x60001BA RVA=0x6FB770");
    }

    [Token(Token = "0x60001BB")]
    [Address(RVA = "0x6FBAD0", Offset = "0x6FA4D0", VA = "0x1806FBAD0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BB token=0x60001BB RVA=0x6FBAD0");
    }

    [Token(Token = "0x60001BC")]
    [Address(RVA = "0x6FBFD0", Offset = "0x6FA9D0", VA = "0x1806FBFD0", Slot = "1")]
    ~BEClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BC token=0x60001BC RVA=0x6FBFD0");
    }

    [Token(Token = "0x60001BD")]
    [Address(RVA = "0x6FC030", Offset = "0x6FAA30", VA = "0x1806FC030")]
    [MonoPInvokeCallback(typeof(BEClientWrapper.BECL_GAME_DATA.PrintMessageFn))]
    private static void PfnPrintMessageStatic(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BD token=0x60001BD RVA=0x6FC030");
    }

    [Token(Token = "0x60001BE")]
    [Address(RVA = "0x6FC1D0", Offset = "0x6FABD0", VA = "0x1806FC1D0")]
    [MonoPInvokeCallback(typeof(BEClientWrapper.BECL_GAME_DATA.RequestRestartFn))]
    private static void PfnRequestRestartStatic(int reasonCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BE token=0x60001BE RVA=0x6FC1D0");
    }

    [Token(Token = "0x60001BF")]
    [Address(RVA = "0x6FC240", Offset = "0x6FAC40", VA = "0x1806FC240")]
    [MonoPInvokeCallback(typeof(BEClientWrapper.BECL_GAME_DATA.SendPacketFn))]
    private static void PfnSendPacketStatic(IntPtr packetPointer, int packetByteLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BF token=0x60001BF RVA=0x6FC240");
    }

    [Token(Token = "0x60001C0")]
    [Address(RVA = "0x6FC2C0", Offset = "0x6FACC0", VA = "0x1806FC2C0")]
    private void PfnRequestRestart(int reasonCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C0 token=0x60001C0 RVA=0x6FC2C0");
    }

    [Token(Token = "0x60001C1")]
    [Address(RVA = "0x6FC5C0", Offset = "0x6FAFC0", VA = "0x1806FC5C0")]
    private void PfnSendPacket(IntPtr packetPointer, int packetByteLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C1 token=0x60001C1 RVA=0x6FC5C0");
    }

    [Token(Token = "0x60001C2")]
    [Address(RVA = "0x6FC8E0", Offset = "0x6FB2E0", VA = "0x1806FC8E0")]
    private void PfnPrintMessage(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C2 token=0x60001C2 RVA=0x6FC8E0");
    }

    [Token(Token = "0x60001C3")]
    [Address(RVA = "0x6FCA30", Offset = "0x6FB430", VA = "0x1806FCA30")]
    private EInstanceStatus Init(
        [NotNull] string gameNameWithVersion,
        uint serverAddress,
        ushort serverPort,
        [NotNull] IBattlEyeClientRequestHandler requestHandler
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C3 token=0x60001C3 RVA=0x6FCA30");
    }

    [Token(Token = "0x60001C4")]
    [Address(RVA = "0x6FD6F0", Offset = "0x6FC0F0", VA = "0x1806FD6F0")]
    private int GetVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C4 token=0x60001C4 RVA=0x6FD6F0");
    }

    [Token(Token = "0x60001C5")]
    [Address(RVA = "0x6FD720", Offset = "0x6FC120", VA = "0x1806FD720")]
    private bool Exit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C5 token=0x60001C5 RVA=0x6FD720");
    }

    [Token(Token = "0x60001C6")]
    [Address(RVA = "0x6FD920", Offset = "0x6FC320", VA = "0x1806FD920")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    private void Command(string pstrCommand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C6 token=0x60001C6 RVA=0x6FD920");
    }

    [Token(Token = "0x60001C7")]
    [Address(RVA = "0x6FDA20", Offset = "0x6FC420", VA = "0x1806FDA20")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    private void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C7 token=0x60001C7 RVA=0x6FDA20");
    }

    [Token(Token = "0x60001C8")]
    [Address(RVA = "0x6FDB10", Offset = "0x6FC510", VA = "0x1806FDB10")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    private void ReceivedPacket(byte[] packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C8 token=0x60001C8 RVA=0x6FDB10");
    }

    [Token(Token = "0x60001C9")]
    [Address(RVA = "0x6FDB50", Offset = "0x6FC550", VA = "0x1806FDB50")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    private void ReceivedPacket(byte[] packet, int packetOffset, int packetLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C9 token=0x60001C9 RVA=0x6FDB50");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60001CA")]
    [Address(RVA = "0x6FDF20", Offset = "0x6FC920", VA = "0x1806FDF20")]
    private void RunHotPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CA token=0x60001CA RVA=0x6FDF20");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60001CB")]
    [Address(RVA = "0x6FDF50", Offset = "0x6FC950", VA = "0x1806FDF50")]
    private void ReceivedPacketHotPath(byte[] packet, int packetOffset, int packetLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CB token=0x60001CB RVA=0x6FDF50");
    }

    [Token(Token = "0x60001CC")]
    [Address(RVA = "0x6FDFA0", Offset = "0x6FC9A0", VA = "0x1806FDFA0")]
    private void OnRequestRestart(ERestartReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CC token=0x60001CC RVA=0x6FDFA0");
    }

    [Token(Token = "0x60001CD")]
    [Address(RVA = "0x6FE120", Offset = "0x6FCB20", VA = "0x1806FE120")]
    private void OnSendPacket(byte[] bePacket, int packetOffset, int packetLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CD token=0x60001CD RVA=0x6FE120");
    }

    [Token(Token = "0x60001CE")]
    [Address(RVA = "0x6FE2B0", Offset = "0x6FCCB0", VA = "0x1806FE2B0")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    private void EncryptClientPacket(
        byte[] sourcePacket,
        int sourcePacketOffset,
        int sourcePacketLength,
        byte[] encryptedPacket,
        int encryptedPacketOffset,
        ref int encryptedPacketLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CE token=0x60001CE RVA=0x6FE2B0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60001CF")]
    [Address(RVA = "0x6FE4E0", Offset = "0x6FCEE0", VA = "0x1806FE4E0")]
    private void EncryptClientPacketHotPath(
        byte[] sourcePacket,
        int sourcePacketOffset,
        int sourcePacketLength,
        byte[] encryptedPacket,
        int encryptedPacketOffset,
        ref int encryptedPacketLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CF token=0x60001CF RVA=0x6FE4E0");
    }

    [Token(Token = "0x60001D0")]
    [Address(RVA = "0x6FE560", Offset = "0x6FCF60", VA = "0x1806FE560")]
    [Conditional("BATTLEYE_ANTICHEAT")]
    private void DecryptServerPacket(
        byte[] encryptedPacket,
        int encryptedPacketOffset,
        int encryptedPacketLength,
        byte[] decryptedPacket,
        int decryptedPacketOffset,
        ref int decryptedPacketLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D0 token=0x60001D0 RVA=0x6FE560");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60001D1")]
    [Address(RVA = "0x6FE790", Offset = "0x6FD190", VA = "0x1806FE790")]
    private void DecryptServerPacketHotPath(
        byte[] encryptedPacket,
        int encryptedPacketOffset,
        int encryptedPacketLength,
        byte[] decryptedPacket,
        int decryptedPacketOffset,
        ref int decryptedPacketLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D1 token=0x60001D1 RVA=0x6FE790");
    }

    [Token(Token = "0x60001D2")]
    [Address(RVA = "0x6FE810", Offset = "0x6FD210", VA = "0x1806FE810")]
    static BEClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D2 token=0x60001D2 RVA=0x6FE810");
    }
}
