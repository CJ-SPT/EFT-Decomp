// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000792")]
[CreateAssetMenu(fileName = "CutsceneTriggerStartInfoSO", menuName = "ScriptableObjects/CutsceneTriggerStartInfoSO")]
public class CutsceneTriggerStartInfoSO : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000793")]
    public class SceneCutscenesInfoRelation
    {
        [Token(Token = "0x4002CD0")]
        [FieldOffset(Offset = "0x10")]
        public string sceneName;

        [Token(Token = "0x4002CD1")]
        [FieldOffset(Offset = "0x18")]
        public List<CutsceneIDWithStartValues> cutsceneTriggersStartInfo;

        [Token(Token = "0x6003662")]
        [Address(RVA = "0x1C49820", Offset = "0x1C48220", VA = "0x181C49820")]
        public SceneCutscenesInfoRelation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003662 token=0x6003662 RVA=0x1C49820");
        }
    }

    [Serializable]
    [Token(Token = "0x2000794")]
    public class CutsceneIDWithStartValues
    {
        [Token(Token = "0x4002CD2")]
        [FieldOffset(Offset = "0x10")]
        public int cutsceneID;

        [Token(Token = "0x4002CD3")]
        [FieldOffset(Offset = "0x18")]
        public StartPlayerValues startValues;

        [Token(Token = "0x6003663")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CutsceneIDWithStartValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003663 token=0x6003663 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000795")]
    public class StartPlayerValues
    {
        [Token(Token = "0x4002CD4")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 startPosition;

        [Token(Token = "0x4002CD5")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 startViewDirection;

        [Token(Token = "0x4002CD6")]
        [FieldOffset(Offset = "0x28")]
        public float startPlayerPosLevel;

        [Token(Token = "0x4002CD7")]
        [FieldOffset(Offset = "0x2C")]
        public bool needToProneAtStart;

        [Token(Token = "0x4002CD8")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 cutsceneEndPlayerPos;

        [Token(Token = "0x6003664")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StartPlayerValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003664 token=0x6003664 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4002CCC")]
    [FieldOffset(Offset = "0x0")]
    private static CutsceneTriggerStartInfoSO _instance;

    [Token(Token = "0x4002CCD")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<SceneCutscenesInfoRelation> infoByScenes;

    [Token(Token = "0x4002CCE")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<string, Dictionary<int, StartPlayerValues>> infoByScenesDictionary;

    [Token(Token = "0x4002CCF")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<int, Dictionary<int, StartPlayerValues>> infoByScenesDictionaryByHash;

    [Token(Token = "0x17000909")]
    public static CutsceneTriggerStartInfoSO Instance
    {
        [Token(Token = "0x600365D")]
        [Address(RVA = "0x1C48AF0", Offset = "0x1C474F0", VA = "0x181C48AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600365D token=0x600365D RVA=0x1C48AF0"); }
    }

    [Token(Token = "0x600365E")]
    [Address(RVA = "0x1C48CA0", Offset = "0x1C476A0", VA = "0x181C48CA0")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600365E token=0x600365E RVA=0x1C48CA0");
    }

    [Token(Token = "0x600365F")]
    [Address(RVA = "0x1C49480", Offset = "0x1C47E80", VA = "0x181C49480")]
    public StartPlayerValues GetPlayerStartInfo(string sceneName, int cutsceneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600365F token=0x600365F RVA=0x1C49480");
    }

    [Token(Token = "0x6003660")]
    [Address(RVA = "0x1C49550", Offset = "0x1C47F50", VA = "0x181C49550")]
    public StartPlayerValues GetPlayerStartInfo(int sceneNameHash, int cutsceneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003660 token=0x6003660 RVA=0x1C49550");
    }

    [Token(Token = "0x6003661")]
    [Address(RVA = "0x1C49620", Offset = "0x1C48020", VA = "0x181C49620")]
    public CutsceneTriggerStartInfoSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003661 token=0x6003661 RVA=0x1C49620");
    }
}
