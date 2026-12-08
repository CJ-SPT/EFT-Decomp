// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032DA")]
public class FirefightDirectorGunfireEvent : BaseEvent
{
    [Token(Token = "0x4010624")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private FirefightAreaController Source__BackingField;

    [Token(Token = "0x4010625")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Vector3 Pos__BackingField;

    [Token(Token = "0x4010626")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private int Shots__BackingField;

    [Token(Token = "0x4010627")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private double TimeSec__BackingField;

    [Token(Token = "0x1700319F")]
    public FirefightAreaController Source
    {
        [Token(Token = "0x6013477")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013477 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Source__BackingField;
        }
        [Token(Token = "0x6013478")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013478 token=0x6013478 RVA=0x759C30"); }
    }

    [Token(Token = "0x170031A0")]
    public Vector3 Pos
    {
        [Token(Token = "0x6013479")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013479 token=0x6013479 RVA=0xBC81E0"); }
        [Token(Token = "0x601347A")]
        [Address(RVA = "0xEB8E80", Offset = "0xEB7880", VA = "0x180EB8E80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601347A token=0x601347A RVA=0xEB8E80"); }
    }

    [Token(Token = "0x170031A1")]
    public int Shots
    {
        [Token(Token = "0x601347B")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601347B nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Shots__BackingField;
        }
        [Token(Token = "0x601347C")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601347C nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Shots__BackingField = value;
        }
    }

    [Token(Token = "0x170031A2")]
    public double TimeSec
    {
        [Token(Token = "0x601347D")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601347D nativeRVA=0x829800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimeSec__BackingField;
        }
        [Token(Token = "0x601347E")]
        [Address(RVA = "0x829810", Offset = "0x828210", VA = "0x180829810")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601347E nativeRVA=0x829810.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimeSec__BackingField = value;
        }
    }

    [Token(Token = "0x601347F")]
    [Address(RVA = "0x1226E10", Offset = "0x1225810", VA = "0x181226E10")]
    public void Invoke(FirefightAreaController source, Vector3 pos, int shots, double timeSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601347F token=0x601347F RVA=0x1226E10");
    }

    [Token(Token = "0x6013480")]
    [Address(RVA = "0x1226EA0", Offset = "0x12258A0", VA = "0x181226EA0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013480 token=0x6013480 RVA=0x1226EA0");
    }

    [Token(Token = "0x6013481")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FirefightDirectorGunfireEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013481 token=0x6013481 RVA=0x6C2000");
    }
}
