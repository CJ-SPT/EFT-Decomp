// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000007")]
public class VRamUsageWrapper
{
    [Token(Token = "0x4000013")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private CommandBuffer infoObtainer;

    [Token(Token = "0x4000014")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static ulong maxLocalUsage;

    [Token(Token = "0x4000015")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public bool gotLocalMemoryInfo;

    [Token(Token = "0x4000016")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public ulong localBudget;

    [Token(Token = "0x4000017")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public ulong localCurrentUsage;

    [Token(Token = "0x4000018")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public ulong localAvailableForReservation;

    [Token(Token = "0x4000019")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public ulong localCurrentReservation;

    [Token(Token = "0x400001A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public bool gotNonLocalMemoryInfo;

    [Token(Token = "0x400001B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public ulong nonLocalBudget;

    [Token(Token = "0x400001C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public ulong nonLocalCurrentUsage;

    [Token(Token = "0x400001D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public ulong nonLocalAvailableForReservation;

    [Token(Token = "0x400001E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public ulong nonLocalCurrentReservation;

    [Token(Token = "0x400001F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public ulong totalVRAM;

    [PreserveSig]
    [Token(Token = "0x600000B")]
    [Address(RVA = "0x6C2650", Offset = "0x6C1050", VA = "0x1806C2650")]
    private static extern IntPtr GetFunc_FetchLocalMemoryInfo();

    [PreserveSig]
    [Token(Token = "0x600000C")]
    [Address(RVA = "0x6C26C0", Offset = "0x6C10C0", VA = "0x1806C26C0")]
    private static extern IntPtr GetFunc_FetchNonLocalMemoryInfo();

    [PreserveSig]
    [Token(Token = "0x600000D")]
    [Address(RVA = "0x6C2730", Offset = "0x6C1130", VA = "0x1806C2730")]
    private static extern bool GetMemoryInfo(
        bool isLocal,
        out ulong budget,
        out ulong currentUsage,
        out ulong availableForReservation,
        out ulong currentReservation
    );

    [PreserveSig]
    [Token(Token = "0x600000E")]
    [Address(RVA = "0x6C27F0", Offset = "0x6C11F0", VA = "0x1806C27F0")]
    private static extern bool GetTotalGPUMemory(out ulong memorySize);

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x6C2870", Offset = "0x6C1270", VA = "0x1806C2870")]
    public void Init(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x6C2870");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x6C2AF0", Offset = "0x6C14F0", VA = "0x1806C2AF0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x6C2AF0");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x6C2BA0", Offset = "0x6C15A0", VA = "0x1806C2BA0")]
    public void Release(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x6C2BA0");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VRamUsageWrapper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x6C2000");
    }
}
