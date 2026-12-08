// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200254E")]
public class ImprovementController : IUpdate
{
    [Token(Token = "0x400D20F")]
    [FieldOffset(Offset = "0x10")]
    private List<AreaData> _areas;

    [Token(Token = "0x400D210")]
    [FieldOffset(Offset = "0x18")]
    private List<Improvement> _improvements;

    [Token(Token = "0x400D211")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<string, ImprovementData> _improvementDataBy;

    [Token(Token = "0x400D212")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<string, ImprovementData> _completedScratch;

    [Token(Token = "0x600EA1D")]
    [Address(RVA = "0xD20560", Offset = "0xD1EF60", VA = "0x180D20560")]
    public void SetImprovements(AreaData area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA1D token=0x600EA1D RVA=0xD20560");
    }

    [Token(Token = "0x600EA1E")]
    [Address(RVA = "0xD20970", Offset = "0xD1F370", VA = "0x180D20970")]
    public void SetImprovementDataset(Dictionary<string, ImprovementData> improvements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA1E token=0x600EA1E RVA=0xD20970");
    }

    [Token(Token = "0x600EA1F")]
    [Address(RVA = "0xD20C80", Offset = "0xD1F680", VA = "0x180D20C80")]
    public void UpdateImprovementDataset(Dictionary<string, ImprovementData> improvements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA1F token=0x600EA1F RVA=0xD20C80");
    }

    [Token(Token = "0x600EA20")]
    [Address(RVA = "0xD21480", Offset = "0xD1FE80", VA = "0x180D21480")]
    public void UpdateImprovementData(string id, ImprovementData improvement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA20 token=0x600EA20 RVA=0xD21480");
    }

    [Token(Token = "0x600EA21")]
    [Address(RVA = "0xD21570", Offset = "0xD1FF70", VA = "0x180D21570")]
    public void UpdateImprovements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA21 token=0x600EA21 RVA=0xD21570");
    }

    [Token(Token = "0x600EA22")]
    [Address(RVA = "0xD21900", Offset = "0xD20300", VA = "0x180D21900")]
    public void UpdateImprovement(Improvement improvement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA22 token=0x600EA22 RVA=0xD21900");
    }

    [Token(Token = "0x600EA23")]
    [Address(RVA = "0xD219A0", Offset = "0xD203A0", VA = "0x180D219A0", Slot = "4")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA23 token=0x600EA23 RVA=0xD219A0");
    }

    [Token(Token = "0x600EA24")]
    [Address(RVA = "0xD21DE0", Offset = "0xD207E0", VA = "0x180D21DE0")]
    public ImprovementController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA24 token=0x600EA24 RVA=0xD21DE0");
    }
}
