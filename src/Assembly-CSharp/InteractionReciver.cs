// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ECA")]
public class InteractionReciver : MonoBehaviour
{
    [Token(Token = "0x2000ECB")]
    private class MicroLocation
    {
        [Token(Token = "0x4005BCF")]
        [FieldOffset(Offset = "0x10")]
        private int _hash;

        [Token(Token = "0x4005BD0")]
        [FieldOffset(Offset = "0x18")]
        private HashSet<InteractionReciver> _recivers;

        [Token(Token = "0x17000F7B")]
        public bool IsEmpty
        {
            [Token(Token = "0x600646B")]
            [Address(RVA = "0x2082CB0", Offset = "0x20816B0", VA = "0x182082CB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600646B token=0x600646B RVA=0x2082CB0"); }
        }

        [Token(Token = "0x600646C")]
        [Address(RVA = "0x2082D00", Offset = "0x2081700", VA = "0x182082D00")]
        public MicroLocation(int coordinate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600646C token=0x600646C RVA=0x2082D00");
        }

        [Token(Token = "0x600646D")]
        [Address(RVA = "0x2082DD0", Offset = "0x20817D0", VA = "0x182082DD0")]
        public void Add(InteractionReciver reciver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600646D token=0x600646D RVA=0x2082DD0");
        }

        [Token(Token = "0x600646E")]
        [Address(RVA = "0x2082E40", Offset = "0x2081840", VA = "0x182082E40")]
        public void Remove(InteractionReciver reciver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600646E token=0x600646E RVA=0x2082E40");
        }

        [Token(Token = "0x600646F")]
        [Address(RVA = "0x2082F20", Offset = "0x2081920", VA = "0x182082F20")]
        public void FillRecivers(LinkedList<InteractionReciver> recivers)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600646F token=0x600646F RVA=0x2082F20");
        }
    }

    [Token(Token = "0x4005BCA")]
    public const float Size = 4f;

    [Token(Token = "0x4005BCB")]
    private const float InvSize = 0.25f;

    [Token(Token = "0x4005BCC")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<int, MicroLocation> _locations;

    [Token(Token = "0x4005BCD")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int Hash__BackingField;

    [Token(Token = "0x4005BCE")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x17000F79")]
    public int Hash
    {
        [Token(Token = "0x6006463")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006463 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Hash__BackingField;
        }
        [Token(Token = "0x6006464")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006464 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Hash__BackingField = value;
        }
    }

    [Token(Token = "0x17000F7A")]
    public Vector3 Position
    {
        [Token(Token = "0x6006465")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006465 token=0x6006465 RVA=0x75CC30"); }
        [Token(Token = "0x6006466")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006466 token=0x6006466 RVA=0x75CC50"); }
    }

    [Token(Token = "0x600645D")]
    [Address(RVA = "0x20824A0", Offset = "0x2080EA0", VA = "0x1820824A0")]
    public static int GetHash(Vector3 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600645D token=0x600645D RVA=0x20824A0");
    }

    [Token(Token = "0x600645E")]
    [Address(RVA = "0x20824D0", Offset = "0x2080ED0", VA = "0x1820824D0")]
    public static int GetHash(IntVec2 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600645E token=0x600645E RVA=0x20824D0");
    }

    [Token(Token = "0x600645F")]
    [Address(RVA = "0x20824E0", Offset = "0x2080EE0", VA = "0x1820824E0")]
    public static IntVec2 GetCoordinates(Vector3 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600645F token=0x600645F RVA=0x20824E0");
    }

    [Token(Token = "0x6006460")]
    [Address(RVA = "0x2082510", Offset = "0x2080F10", VA = "0x182082510")]
    public static bool IsEmpty(IntVec2 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006460 token=0x6006460 RVA=0x2082510");
    }

    [Token(Token = "0x6006461")]
    [Address(RVA = "0x2082600", Offset = "0x2081000", VA = "0x182082600")]
    public static void FillRecivers(IntVec2 worldPosition, LinkedList<InteractionReciver> recivers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006461 token=0x6006461 RVA=0x2082600");
    }

    [Token(Token = "0x6006462")]
    [Address(RVA = "0x2082710", Offset = "0x2081110", VA = "0x182082710")]
    private static MicroLocation Getlocation(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006462 token=0x6006462 RVA=0x2082710");
    }

    [Token(Token = "0x6006467")]
    [Address(RVA = "0x2082900", Offset = "0x2081300", VA = "0x182082900")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006467 token=0x6006467 RVA=0x2082900");
    }

    [Token(Token = "0x6006468")]
    [Address(RVA = "0x2082AA0", Offset = "0x20814A0", VA = "0x182082AA0")]
    private void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006468 token=0x6006468 RVA=0x2082AA0");
    }

    [Token(Token = "0x6006469")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public InteractionReciver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006469 token=0x6006469 RVA=0x6C3700");
    }

    [Token(Token = "0x600646A")]
    [Address(RVA = "0x2082BD0", Offset = "0x20815D0", VA = "0x182082BD0")]
    static InteractionReciver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600646A token=0x600646A RVA=0x2082BD0");
    }
}
