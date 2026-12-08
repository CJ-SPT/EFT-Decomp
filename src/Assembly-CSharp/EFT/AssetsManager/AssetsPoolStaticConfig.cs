// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x2004134")]
public class AssetsPoolStaticConfig
{
    [Token(Token = "0x2004135")]
    public struct ComponentConfig
    {
        [Token(Token = "0x4015360")]
        [FieldOffset(Offset = "0x0")]
        public Type Type;

        [Token(Token = "0x4015361")]
        [FieldOffset(Offset = "0x8")]
        public ResourceType ResourseTypeMask;

        [Token(Token = "0x4015362")]
        [FieldOffset(Offset = "0xC")]
        public bool AddInLocalGame;

        [Token(Token = "0x4015363")]
        [FieldOffset(Offset = "0xD")]
        public bool AddInOnlineGame;

        [Token(Token = "0x6018D95")]
        [Address(RVA = "0x19BBB70", Offset = "0x19BA570", VA = "0x1819BBB70")]
        public bool Suited(ResourceType type, ObjectsFactory.AssemblyType assemblyType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D95 token=0x6018D95 RVA=0x19BBB70");
        }
    }

    [Token(Token = "0x401535E")]
    [FieldOffset(Offset = "0x0")]
    public static ComponentConfig[] ComponentsToAdd;

    [Token(Token = "0x401535F")]
    [FieldOffset(Offset = "0x8")]
    public static Dictionary<ResourceType, Type> AssetPoolObjectTypes;

    [Token(Token = "0x6018D90")]
    [Address(RVA = "0x19BAE10", Offset = "0x19B9810", VA = "0x1819BAE10")]
    public static void AddRequiredComponents(
        GameObject gameObject,
        ResourceType resourceType,
        ObjectsFactory.AssemblyType assemblyType = ObjectsFactory.AssemblyType.Nevermind
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D90 token=0x6018D90 RVA=0x19BAE10");
    }

    [Token(Token = "0x6018D91")]
    [Address(RVA = "0x19BAFF0", Offset = "0x19B99F0", VA = "0x1819BAFF0")]
    public static Type GetAssetPoolObjectType(ResourceType resourceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D91 token=0x6018D91 RVA=0x19BAFF0");
    }

    [Token(Token = "0x6018D92")]
    [Address(RVA = "0x19BB1F0", Offset = "0x19B9BF0", VA = "0x1819BB1F0")]
    public static bool IsGameObjectActiveInPool(Type poolObjectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D92 token=0x6018D92 RVA=0x19BB1F0");
    }

    [Token(Token = "0x6018D93")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AssetsPoolStaticConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D93 token=0x6018D93 RVA=0x6C2000");
    }

    [Token(Token = "0x6018D94")]
    [Address(RVA = "0x19BB3C0", Offset = "0x19B9DC0", VA = "0x1819BB3C0")]
    static AssetsPoolStaticConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D94 token=0x6018D94 RVA=0x19BB3C0");
    }
}
