// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008BC")]
public sealed class PhysicsCustomOverlapBoxSystem : MonoBehaviour
{
    [Token(Token = "0x20008BD")]
    [DefaultExecutionOrder(5000)]
    private sealed class PhysicsCustomOverlapBoxSystemScheduler : MonoBehaviour
    {
        [Token(Token = "0x40032C6")]
        [FieldOffset(Offset = "0x20")]
        private PhysicsCustomOverlapBoxSystem _owner;

        [Token(Token = "0x6003D82")]
        [Address(RVA = "0x1CFFF10", Offset = "0x1CFE910", VA = "0x181CFFF10")]
        private void Awake()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D82 token=0x6003D82 RVA=0x1CFFF10");
        }

        [Token(Token = "0x6003D83")]
        [Address(RVA = "0x1CFFFA0", Offset = "0x1CFE9A0", VA = "0x181CFFFA0")]
        private void LateUpdate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D83 token=0x6003D83 RVA=0x1CFFFA0");
        }

        [Token(Token = "0x6003D84")]
        [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
        public PhysicsCustomOverlapBoxSystemScheduler()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D84 token=0x6003D84 RVA=0x6C3700");
        }
    }

    [Token(Token = "0x20008BE")]
    [DefaultExecutionOrder(-5000)]
    private sealed class PhysicsCustomOverlapBoxSystemHandleResult : MonoBehaviour
    {
        [Token(Token = "0x40032C7")]
        [FieldOffset(Offset = "0x20")]
        private PhysicsCustomOverlapBoxSystem _owner;

        [Token(Token = "0x6003D85")]
        [Address(RVA = "0x1CFFFC0", Offset = "0x1CFE9C0", VA = "0x181CFFFC0")]
        private void Awake()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D85 token=0x6003D85 RVA=0x1CFFFC0");
        }

        [Token(Token = "0x6003D86")]
        [Address(RVA = "0x1D00050", Offset = "0x1CFEA50", VA = "0x181D00050")]
        private void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D86 token=0x6003D86 RVA=0x1D00050");
        }

        [Token(Token = "0x6003D87")]
        [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
        public PhysicsCustomOverlapBoxSystemHandleResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D87 token=0x6003D87 RVA=0x6C3700");
        }
    }

    [Token(Token = "0x40032BF")]
    private const int SEARCHER_CAPACITY = 16;

    [Token(Token = "0x40032C0")]
    [FieldOffset(Offset = "0x0")]
    private static PhysicsCustomOverlapBoxSystem _instance;

    [Token(Token = "0x40032C1")]
    [FieldOffset(Offset = "0x20")]
    private OverlapBoxSearcher.ScheduledExecute[] _scheduled;

    [Token(Token = "0x40032C2")]
    [FieldOffset(Offset = "0x28")]
    private List<OverlapBoxSearcher> _searchers;

    [Token(Token = "0x40032C3")]
    [FieldOffset(Offset = "0x30")]
    private List<OverlapBoxSearcher> _toCleanSearchers;

    [Token(Token = "0x40032C4")]
    [FieldOffset(Offset = "0x38")]
    [Header("Debug")]
    public int SearcherCount;

    [Token(Token = "0x40032C5")]
    [FieldOffset(Offset = "0x3C")]
    public int TotalTriggersCount;

    [Token(Token = "0x170009E3")]
    public static PhysicsCustomOverlapBoxSystem Instance
    {
        [Token(Token = "0x6003D79")]
        [Address(RVA = "0x1CFEDD0", Offset = "0x1CFD7D0", VA = "0x181CFEDD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D79 token=0x6003D79 RVA=0x1CFEDD0"); }
    }

    [Token(Token = "0x6003D7A")]
    [Address(RVA = "0x1CFF040", Offset = "0x1CFDA40", VA = "0x181CFF040")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D7A token=0x6003D7A RVA=0x1CFF040");
    }

    [Token(Token = "0x6003D7B")]
    [Address(RVA = "0x1CFF2E0", Offset = "0x1CFDCE0", VA = "0x181CFF2E0")]
    public void RegisterSearcher(OverlapBoxSearcher searcher)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D7B token=0x6003D7B RVA=0x1CFF2E0");
    }

    [Token(Token = "0x6003D7C")]
    [Address(RVA = "0x1CFF360", Offset = "0x1CFDD60", VA = "0x181CFF360")]
    public void UnregisterSearcher(OverlapBoxSearcher searcher)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D7C token=0x6003D7C RVA=0x1CFF360");
    }

    [Token(Token = "0x6003D7D")]
    [Address(RVA = "0x1CFF410", Offset = "0x1CFDE10", VA = "0x181CFF410")]
    private void ProcessHandleResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D7D token=0x6003D7D RVA=0x1CFF410");
    }

    [Token(Token = "0x6003D7E")]
    [Address(RVA = "0x1CFF6A0", Offset = "0x1CFE0A0", VA = "0x181CFF6A0")]
    private void ProcessSchedule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D7E token=0x6003D7E RVA=0x1CFF6A0");
    }

    [Token(Token = "0x6003D7F")]
    [Address(RVA = "0x1CFF9F0", Offset = "0x1CFE3F0", VA = "0x181CFF9F0")]
    private void ProcessClean()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D7F token=0x6003D7F RVA=0x1CFF9F0");
    }

    [Token(Token = "0x6003D80")]
    [Address(RVA = "0x1CFFD20", Offset = "0x1CFE720", VA = "0x181CFFD20")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D80 token=0x6003D80 RVA=0x1CFFD20");
    }

    [Token(Token = "0x6003D81")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PhysicsCustomOverlapBoxSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D81 token=0x6003D81 RVA=0x6C3700");
    }
}
