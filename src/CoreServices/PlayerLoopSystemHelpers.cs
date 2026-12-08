// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Text;
using Il2CppDummyDll;
using UnityEngine.LowLevel;

[Token(Token = "0x2000005")]
public static class PlayerLoopSystemHelpers
{
    [Token(Token = "0x2000006")]
    public enum EOrderType
    {
        [Token(Token = "0x4000004")]
        First,

        [Token(Token = "0x4000005")]
        Last,
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    private static readonly PlayerLoopSystem _currentLoop;

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x27B1790", Offset = "0x27B0190", VA = "0x1827B1790")]
    static PlayerLoopSystemHelpers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x27B1790");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x27B1890", Offset = "0x27B0290", VA = "0x1827B1890")]
    private static bool FindPlayerLoopSystem(PlayerLoopSystem root, Type type, out PlayerLoopSystem playerLoopSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x27B1890");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x27B1A80", Offset = "0x27B0480", VA = "0x1827B1A80")]
    public static bool FindParentPlayerLoopSystem(PlayerLoopSystem root, Type type, out PlayerLoopSystem playerLoopSystem, out int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x27B1A80");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x27B1D80", Offset = "0x27B0780", VA = "0x1827B1D80")]
    private static bool ApplyPlayerLoopSystemChanges(PlayerLoopSystem searchRoot, PlayerLoopSystem playerLoopSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x27B1D80");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x27B2040", Offset = "0x27B0A40", VA = "0x1827B2040")]
    private static bool EditSystem(PlayerLoopSystem playerLoopSystem, PlayerLoopSystem[] subSystemList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x27B2040");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x27B2230", Offset = "0x27B0C30", VA = "0x1827B2230")]
    public static void InsertAsSubSystem(Type rootType, PlayerLoopSystem newSystem, EOrderType orderType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x27B2230");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x27B2570", Offset = "0x27B0F70", VA = "0x1827B2570")]
    public static void InsertAsSiblingSystem(Type siblingType, PlayerLoopSystem newSystem, EOrderType orderType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x27B2570");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x27B2870", Offset = "0x27B1270", VA = "0x1827B2870")]
    private static bool RemoveLoopSystem(PlayerLoopSystem searchRoot, Type removeSystemType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x27B2870");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x27B2C60", Offset = "0x27B1660", VA = "0x1827B2C60")]
    public static void RemoveLoopSystem(Type removeSystemType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x27B2C60");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x27B2DC0", Offset = "0x27B17C0", VA = "0x1827B2DC0")]
    public static bool FindPlayerLoopSystem(Type type, out PlayerLoopSystem playerLoopSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x27B2DC0");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x27B2E60", Offset = "0x27B1860", VA = "0x1827B2E60")]
    public static void PrintAllPlayerLoopSystems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x27B2E60");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x27B2FE0", Offset = "0x27B19E0", VA = "0x1827B2FE0")]
    private static void CollectAllPlayerLoopSystemsTypes(PlayerLoopSystem playerLoopSystem, StringBuilder output, string indent = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x27B2FE0");
    }

    [Token(Token = "0x6000015")]
    [Address(RVA = "0x27B3220", Offset = "0x27B1C20", VA = "0x1827B3220")]
    public static void ResetGameLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x27B3220");
    }
}
