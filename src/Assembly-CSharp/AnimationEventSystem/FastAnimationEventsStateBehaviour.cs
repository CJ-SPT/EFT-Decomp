// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using FastAnimatorSystem;
using Il2CppDummyDll;

namespace AnimationEventSystem;

[Token(Token = "0x2001493")]
public class FastAnimationEventsStateBehaviour : FastStateBehavior, IEventBehaviour, IStateBehaviour
{
    [Token(Token = "0x4007D15")]
    [FieldOffset(Offset = "0x18")]
    public string FullName;

    [Token(Token = "0x4007D16")]
    [FieldOffset(Offset = "0x20")]
    public int FullNameHash;

    [Token(Token = "0x4007D17")]
    [FieldOffset(Offset = "0x28")]
    public AnimationEventsContainer EventsContainer;

    [Token(Token = "0x4007D18")]
    [FieldOffset(Offset = "0x30")]
    public List<AnimationEvent> AnimationEvents;

    [Token(Token = "0x17001384")]
    private AnimationEventsContainer AnimationEventSystem_002EIEventBehaviour_002EEventsContainer
    {
        [Token(Token = "0x6008463")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06008463 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventsContainer;
        }
        [Token(Token = "0x6008464")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "13")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008464 token=0x6008464 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17001385")]
    private int AnimationEventSystem_002EIEventBehaviour_002EFullNameHash
    {
        [Token(Token = "0x6008465")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06008465 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullNameHash;
        }
    }

    [Token(Token = "0x6008466")]
    [Address(RVA = "0x236C1E0", Offset = "0x236ABE0", VA = "0x18236C1E0")]
    public FastAnimationEventsStateBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008466 token=0x6008466 RVA=0x236C1E0");
    }

    [Token(Token = "0x6008467")]
    [Address(RVA = "0x236C270", Offset = "0x236AC70", VA = "0x18236C270", Slot = "7")]
    public override void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008467 token=0x6008467 RVA=0x236C270");
    }

    [Token(Token = "0x6008468")]
    [Address(RVA = "0x236C2A0", Offset = "0x236ACA0", VA = "0x18236C2A0", Slot = "4")]
    public override FastStateBehavior Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008468 token=0x6008468 RVA=0x236C2A0");
    }

    [Token(Token = "0x6008469")]
    [Address(RVA = "0x236C640", Offset = "0x236B040", VA = "0x18236C640", Slot = "5")]
    public override void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008469 token=0x6008469 RVA=0x236C640");
    }

    [Token(Token = "0x600846A")]
    [Address(RVA = "0x236C780", Offset = "0x236B180", VA = "0x18236C780", Slot = "6")]
    public override void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600846A token=0x600846A RVA=0x236C780");
    }

    [Token(Token = "0x600846B")]
    [Address(RVA = "0x236CA50", Offset = "0x236B450", VA = "0x18236CA50", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600846B token=0x600846B RVA=0x236CA50");
    }

    [Token(Token = "0x600846C")]
    [Address(RVA = "0x236CC00", Offset = "0x236B600", VA = "0x18236CC00", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600846C token=0x600846C RVA=0x236CC00");
    }

    [Token(Token = "0x600846D")]
    [Address(RVA = "0x236CC90", Offset = "0x236B690", VA = "0x18236CC90", Slot = "8")]
    public override void OnStateEnter(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600846D token=0x600846D RVA=0x236CC90");
    }

    [Token(Token = "0x600846E")]
    [Address(RVA = "0x236CCD0", Offset = "0x236B6D0", VA = "0x18236CCD0", Slot = "9")]
    public override void OnStateUpdate(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600846E token=0x600846E RVA=0x236CCD0");
    }

    [Token(Token = "0x600846F")]
    [Address(RVA = "0x236CD10", Offset = "0x236B710", VA = "0x18236CD10", Slot = "10")]
    public override void OnStateExit(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600846F token=0x600846F RVA=0x236CD10");
    }

    [Token(Token = "0x6008470")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public override void OnStateMove(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008470 token=0x6008470 RVA=0x6C2000");
    }

    [Token(Token = "0x6008471")]
    [Address(RVA = "0x236CD50", Offset = "0x236B750", VA = "0x18236CD50")]
    protected bool Equals(FastAnimationEventsStateBehaviour other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008471 token=0x6008471 RVA=0x236CD50");
    }
}
