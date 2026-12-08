// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Cutscenes;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game.Terminal;

[Token(Token = "0x2001575")]
public sealed class ElectricalCabinetSelector : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001576")]
    public class GroupSizeConfiguration
    {
        [Token(Token = "0x4008222")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        public int MaxGroupSize;

        [Token(Token = "0x4008223")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        public List<ElectricalCabinetController> AvailableCabinets;

        [Token(Token = "0x4008224")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        public int CabinetsToBreak;

        [Token(Token = "0x6008B0C")]
        [Address(RVA = "0x2422290", Offset = "0x2420C90", VA = "0x182422290")]
        public GroupSizeConfiguration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B0C token=0x6008B0C RVA=0x2422290");
        }
    }

    [Token(Token = "0x400821E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<GroupSizeConfiguration> _groupConfigurations;

    [Token(Token = "0x400821F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private HandlerAndExpandable _handlerAndExpandable;

    [Token(Token = "0x4008220")]
    private const string CUTSCENE_ID = "Final_trkv_2";

    [Token(Token = "0x4008221")]
    [FieldOffset(Offset = "0x30")]
    private Action _unsubscribeAction;

    [Token(Token = "0x6008B05")]
    [Address(RVA = "0x2421700", Offset = "0x2420100", VA = "0x182421700")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B05 token=0x6008B05 RVA=0x2421700");
    }

    [Token(Token = "0x6008B06")]
    [Address(RVA = "0x24217A0", Offset = "0x24201A0", VA = "0x1824217A0")]
    private void WaitForGameStart(CutSceneEndEvent endEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B06 token=0x6008B06 RVA=0x24217A0");
    }

    [Token(Token = "0x6008B07")]
    [Address(RVA = "0x2421850", Offset = "0x2420250", VA = "0x182421850")]
    private void SetupCabinets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B07 token=0x6008B07 RVA=0x2421850");
    }

    [Token(Token = "0x6008B08")]
    [Address(RVA = "0x2421D40", Offset = "0x2420740", VA = "0x182421D40")]
    private int GetMaxGroupSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B08 token=0x6008B08 RVA=0x2421D40");
    }

    [Token(Token = "0x6008B09")]
    [Address(RVA = "0x2421DB0", Offset = "0x24207B0", VA = "0x182421DB0")]
    private GroupSizeConfiguration GetConfigurationForGroupSize(int maxGroupSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B09 token=0x6008B09 RVA=0x2421DB0");
    }

    [Token(Token = "0x6008B0A")]
    [Address(RVA = "0x2421F50", Offset = "0x2420950", VA = "0x182421F50")]
    private List<ElectricalCabinetController> SelectCabinetsToBreak(GroupSizeConfiguration configuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B0A token=0x6008B0A RVA=0x2421F50");
    }

    [Token(Token = "0x6008B0B")]
    [Address(RVA = "0x2422190", Offset = "0x2420B90", VA = "0x182422190")]
    public ElectricalCabinetSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B0B token=0x6008B0B RVA=0x2422190");
    }
}
