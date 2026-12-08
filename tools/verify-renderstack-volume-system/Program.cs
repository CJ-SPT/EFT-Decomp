using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using RenderStackStructure.Core;
using RenderStackStructure.Volumes;
using Unity.Mathematics;
using UnityEngine;

internal static class Program
{
    private static int checks;

    private sealed class Failure : Exception
    {
        public Failure(string message)
            : base(message) { }
    }

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new Exception("Check failed: " + label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Get<T>(object target, string name) =>
        (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);

    private static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    private static void Call(object target, string name)
    {
        try
        {
            target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
        }
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T e)
        {
            Check(true, label);
            return e;
        }
        throw new Exception("Expected " + typeof(T).Name + ": " + label);
    }

    private static bool Has(string call) => Boundary.Calls.Contains(call);

    private static int Count(string call) => Boundary.Calls.Count(x => x == call);

    private static void Sequence(params string[] expected) =>
        Check(Boundary.Calls.SequenceEqual(expected), "sequence " + string.Join(",", expected));

    private static RenderStackVolumeSystem New(Transform source = null)
    {
        var result = new RenderStackVolumeSystem(source);
        Boundary.Reset();
        return result;
    }

    private static RenderStackVolume Local(string name = "local") => new() { name = name };

    private static RenderStackVolume Global(string name = "global") =>
        new()
        {
            name = name,
            Global = true,
            Local = false,
        };

    private static VolumePropertySet Properties(RenderStackVolumeSystem s) => Get<VolumePropertySet>(s, "_properties");

    private static VolumeSpatialData Spatial(RenderStackVolumeSystem s) => Get<VolumeSpatialData>(s, "_spatial");

    private static VolumeBlendQuery Query(RenderStackVolumeSystem s) => Get<VolumeBlendQuery>(s, "_query");

    private static RenderStackVolumeSystem Ready(bool source = true, bool zones = true)
    {
        var s = New(source ? new Transform() : null);
        Spatial(s).ZoneCount = zones ? 1 : 0;
        Spatial(s).Volumes.IsCreated = true;
        s.Update();
        Boundary.Reset();
        return s;
    }

    private static void ConstructorAndSetters()
    {
        var ctor = typeof(RenderStackVolumeSystem).GetConstructor(new[] { typeof(Transform) });
        var parameter = ctor.GetParameters()[0];
        Check(parameter.HasDefaultValue && parameter.DefaultValue == null, "metadata-backed reflected source null default");
        Check((int)parameter.Attributes == 0x1010, "source optional/default flags preserved");
        Check(new RenderStackVolumeSystem().Source == null, "omitted source uses original null default");
        Check(
            ((RenderStackVolumeSystem)ctor.Invoke(new object[] { Type.Missing })).Source == null,
            "reflection binder consumes original null default"
        );
        Boundary.Reset();
        var source = new Transform();
        var s = new RenderStackVolumeSystem(source);
        Check(Boundary.Calls.TakeLast(2).SequenceEqual(new[] { "spatial.ctor", "properties.ctor" }), "constructor dependency order");
        Check(ReferenceEquals(s.Source, source) && s.Stack == null && s.GlobalVolume == null, "constructor references");
        Check(
            s.Volumes.Count == 0 && s.PlayerVolumes.Count == 0 && Get<bool>(s, "_bindingsDirty"),
            "constructor collections and binding flag"
        );
        foreach (
            string field in new[]
            {
                "_globalAssigned",
                "_structureDirty",
                "_propertiesDirty",
                "_geometryDirty",
                "_valuesDirty",
                "_blendsDirty",
                "_resolved",
                "_resolvedWithSource",
                "_disposed",
            }
        )
            Check(!Get<bool>(s, field), "constructor flag " + field);
        Check(ReferenceEquals(s.Volumes, Get<List<RenderStackVolume>>(s, "_volumes")), "volume list aliases");
        Check(ReferenceEquals(s.PlayerVolumes, Get<List<RenderStackPlayerVolume>>(s, "_playerVolumes")), "player list aliases");
        var error = Throws<ArgumentException>(() => s.GlobalVolume = Local(), "global validation");
        Check(
            error.ParamName == "GlobalVolume must be a global volume" && error.Message.StartsWith("value"),
            "odd argument exception order"
        );
        Check(!Get<bool>(s, "_globalAssigned"), "failed global setter assignment flag");
        var g = Global();
        Boundary.Reset();
        s.GlobalVolume = g;
        Sequence("volume.global:global", "config.add:global", "values.add:global");
        Check(Get<bool>(s, "_globalAssigned") && Get<bool>(s, "_propertiesDirty") && ReferenceEquals(s.GlobalVolume, g), "global commit");
        Set(s, "_propertiesDirty", false);
        Boundary.Reset();
        s.GlobalVolume = g;
        Sequence("volume.global:global");
        Check(!Get<bool>(s, "_propertiesDirty"), "same live global no invalidation");
        Boundary.Reset();
        s.GlobalVolume = null;
        Sequence("config.remove:global", "values.remove:global");
        Check(s.GlobalVolume == null && Get<bool>(s, "_globalAssigned"), "explicit clear remains assigned");
        var dead = Local("dead");
        dead.Destroyed = true;
        Boundary.Reset();
        s.GlobalVolume = dead;
        Sequence();
        Check(ReferenceEquals(s.GlobalVolume, dead), "destroyed non-global accepted without subscription");
        Set(s, "_resolved", true);
        s.Source = source;
        Check(Get<bool>(s, "_resolved"), "same source cached");
        s.Source = new Transform();
        Check(!Get<bool>(s, "_resolved"), "source change invalidates");
        var ds = new Transform() { Destroyed = true };
        Set(s, "_source", ds);
        Set(s, "_resolved", true);
        s.Source = null;
        Check(ReferenceEquals(s.Source, ds) && Get<bool>(s, "_resolved"), "Unity destroyed-null source equality");
        s = New();
        Set(s, "_disposed", true);
        Throws<ObjectDisposedException>(() => s.GlobalVolume = g, "disposed live global throws");
        s.GlobalVolume = dead;
        Check(ReferenceEquals(s.GlobalVolume, dead), "disposed destroyed global accepted");
        s.GlobalVolume = null;
        Check(s.GlobalVolume == null, "disposed clear accepted");
        s.Source = source;
        Check(ReferenceEquals(s.Source, source), "source setter has no disposal guard");
        s = New();
        g = Global();
        Boundary.Callback = c =>
        {
            if (c == "values.add:global")
                throw new Failure(c);
        };
        Throws<Failure>(() => s.GlobalVolume = g, "subscription failure propagates");
        Check(
            ReferenceEquals(s.GlobalVolume, g) && !Get<bool>(s, "_globalAssigned") && !Get<bool>(s, "_propertiesDirty"),
            "setter partial state before final flags"
        );
        Boundary.Reset();
        g.ChangeConfiguration();
        Check(Get<bool>(s, "_propertiesDirty"), "first event subscribed before failure");
    }

    private static void AttachAndEvents()
    {
        var s = New();
        var stack = new RenderStack() { Volumes = s };
        Throws<ArgumentNullException>(() => s.Attach(null), "attach null");
        Throws<InvalidOperationException>(() => s.Attach(new RenderStack()), "attach foreign owner");
        int attached = 0;
        Action<RenderStackVolumeSystem> handler = v =>
        {
            Check(ReferenceEquals(v, s), "attached payload");
            attached++;
        };
        RenderStackVolumeSystem.Attached += handler;
        Boundary.Reset();
        s.Attach(stack);
        Check(attached == 1 && ReferenceEquals(s.Stack, stack), "attach commits before event");
        Sequence("cameras.add");
        Set(s, "_bindingsDirty", false);
        stack.ChangeCameras();
        Check(Get<bool>(s, "_bindingsDirty"), "camera callback binding flag");
        Throws<InvalidOperationException>(() => s.Attach(stack), "attach duplicate");
        RenderStackVolumeSystem.Attached -= handler;
        s = New();
        stack = new RenderStack() { Volumes = s };
        Boundary.Callback = c =>
        {
            if (c == "cameras.add")
                throw new Failure(c);
        };
        Throws<Failure>(() => s.Attach(stack), "attach subscription failure");
        Check(ReferenceEquals(s.Stack, stack), "attach store precedes subscription");
        Boundary.Reset();
        s = New();
        Set(s, "_disposed", true);
        Throws<ObjectDisposedException>(() => s.Attach(null), "attach disposed before null");
        const int n = 64;
        s = New();
        var actions = Enumerable.Range(0, n).Select(_ => (Action)(() => { })).ToArray();
        Parallel.For(0, n, i => s.Disposed += actions[i]);
        Check(Get<Action>(s, "m_Disposed").GetInvocationList().Length == n, "concurrent event adds CAS");
        Parallel.For(0, n, i => s.Disposed -= actions[i]);
        Check(Get<Action>(s, "m_Disposed") == null, "concurrent event removes CAS");
        Action a = () => { };
        s.GlobalRemoved += a;
        s.GlobalRemoved += a;
        s.GlobalRemoved -= a;
        Check(Get<Action>(s, "m_GlobalRemoved").GetInvocationList().Length == 1, "global event duplicate removal");
        s.GlobalRemoved -= a;
        Action<IReadOnlyDictionary<Type, Type>> build = _ => { };
        s.BuildComplete += build;
        s.BuildComplete -= build;
        Check(Get<Action<IReadOnlyDictionary<Type, Type>>>(s, "m_BuildComplete") == null, "build event remove");
        Action<RenderStackVolumeSystem> stat = _ => { };
        RenderStackVolumeSystem.Attached += stat;
        RenderStackVolumeSystem.Attached -= stat;
        Check(
            typeof(RenderStackVolumeSystem).GetField("m_Attached", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) == null,
            "static event remove"
        );
    }

    private static void Collections()
    {
        var s = New();
        var local = Local();
        s.Add(local);
        Sequence("volume.global:local", "volume.local:local", "config.add:local", "values.add:local", "spatial.invalidate");
        Check(s.Volumes.Count == 1 && Get<bool>(s, "_structureDirty") && !Spatial(s).Valid, "add local structural invalidation");
        Set(s, "_resolved", true);
        Set(s, "_geometryDirty", true);
        Boundary.Reset();
        Call(s, "Invalidate");
        Sequence();
        Check(Get<bool>(s, "_resolved") && Get<bool>(s, "_geometryDirty"), "already dirty invalidate does nothing");
        s.Add(local);
        Check(s.Volumes.Count == 2, "ordinary add permits duplicates");
        s.Remove(local);
        Check(s.Volumes.Count == 1, "remove one duplicate");
        s.Remove(local);
        Check(s.Volumes.Count == 0, "remove second duplicate");
        Boundary.Reset();
        s.Remove(local);
        Sequence();
        s = New();
        var global = Global("g");
        s.Add(global);
        Check(ReferenceEquals(s.GlobalVolume, global) && !Get<bool>(s, "_globalAssigned"), "automatic global assignment");
        var e = Throws<InvalidOperationException>(() => s.Add(Global("other")), "duplicate automatic global");
        Check(
            e.Message == "Volume system already contains Global Volume 'g'" && s.Volumes.Count == 1,
            "duplicate global message and pre-add failure"
        );
        int removed = 0;
        s.GlobalRemoved += () => removed++;
        Boundary.Reset();
        s.Remove(global);
        Check(removed == 1 && s.GlobalVolume == null && s.Volumes.Count == 0, "automatic global removal event");
        s = New();
        s.GlobalVolume = null;
        global = Global();
        s.Add(global);
        Check(s.GlobalVolume == null && s.Volumes.Count == 1, "explicit clear suppresses automatic globals");
        s = New();
        Throws<NullReferenceException>(() => s.Add(null), "ordinary null invokes virtual getter");
        Set(s, "_disposed", true);
        Throws<ObjectDisposedException>(() => s.Add(null), "disposed add before null");
        s = New();
        var p = new RenderStackPlayerVolume() { name = "p" };
        s.AddPlayerVolume(p);
        s.AddPlayerVolume(p);
        Check(s.PlayerVolumes.Count == 1 && Get<bool>(s, "_propertiesDirty"), "player unique add");
        Set(s, "_propertiesDirty", false);
        s.RemovePlayerVolume(p);
        Check(s.PlayerVolumes.Count == 0 && Get<bool>(s, "_propertiesDirty"), "player remove dirty");
        Throws<ArgumentNullException>(() => s.AddPlayerVolume(null), "player null");
        p.Destroyed = true;
        Throws<ArgumentNullException>(() => s.AddPlayerVolume(p), "player destroyed");
        s = New();
        p = new() { name = "dead" };
        s.AddPlayerVolume(p);
        p.Destroyed = true;
        Set(s, "_propertiesDirty", false);
        Boundary.Reset();
        Call(s, "RemoveDestroyedPlayerVolumes");
        Sequence("config.remove:dead", "values.remove:dead");
        Check(s.PlayerVolumes.Count == 0 && Get<bool>(s, "_propertiesDirty"), "destroyed cleanup");
        Get<List<RenderStackPlayerVolume>>(s, "_playerVolumes").Add(null);
        Set(s, "_propertiesDirty", false);
        Throws<NullReferenceException>(() => Call(s, "RemoveDestroyedPlayerVolumes"), "raw null cleanup fails after removal");
        Check(s.PlayerVolumes.Count == 0 && !Get<bool>(s, "_propertiesDirty"), "raw null cleanup partial state");
        s = New();
        var list = Get<List<RenderStackPlayerVolume>>(s, "_playerVolumes");
        var a = new RenderStackPlayerVolume() { Priority = 2, name = "a" };
        var b = new RenderStackPlayerVolume() { Priority = 5, name = "b" };
        var c = new RenderStackPlayerVolume() { Priority = 2, name = "c" };
        list.AddRange(new[] { a, b, c });
        var enumerator = list.GetEnumerator();
        Call(s, "SortPlayerVolumes");
        Check(list.SequenceEqual(new[] { b, a, c }), "stable descending player insertion sort");
        Throws<InvalidOperationException>(() => enumerator.MoveNext(), "sort setter invalidates existing enumerator");
        list.Clear();
        list.Add(a);
        enumerator = list.GetEnumerator();
        Call(s, "SortPlayerVolumes");
        Check(enumerator.MoveNext(), "single player sort no setter");
        s = New();
        p = new() { name = "broken" };
        Boundary.Callback = x =>
        {
            if (x == "values.add:broken")
                throw new Failure(x);
        };
        Throws<Failure>(() => s.AddPlayerVolume(p), "player subscription failure");
        Check(s.PlayerVolumes.Count == 1 && !Get<bool>(s, "_propertiesDirty"), "player append before dirty");
        Boundary.Reset();
    }

    private static void BuildAndZones()
    {
        var s = New();
        var before = Properties(s);
        bool notified = false;
        s.BuildComplete += errors =>
        {
            notified = true;
            Check(ReferenceEquals(errors, Get<Dictionary<Type, Type>>(s, "_errors")), "build shares errors dictionary");
            Check(
                !Get<bool>(s, "_structureDirty") && !Get<bool>(s, "_propertiesDirty") && Get<bool>(s, "_blendsDirty"),
                "build flags before callback"
            );
        };
        Call(s, "Build");
        Sequence(
            "properties.ctor",
            "properties.build",
            "properties.volumes",
            "spatial.build",
            "properties.dispose:" + before.Id,
            "query.prepare:0:2:4:True"
        );
        Check(notified && !ReferenceEquals(before, Properties(s)) && !Get<bool>(s, "_bindingsDirty"), "full build replacement");
        Boundary.Reset();
        Set(s, "_propertiesDirty", true);
        Call(s, "Build");
        Sequence("properties.volumes", "query.prepare:0:2:4:False");
        Set(s, "_geometryDirty", true);
        Set(s, "_resolved", true);
        Boundary.Reset();
        Call(s, "RebuildData");
        Sequence("begin:[rs] Volumes.Rebuild", "spatial.rebuild", "end:[rs] Volumes.Rebuild");
        Check(!Get<bool>(s, "_geometryDirty") && !Get<bool>(s, "_resolved"), "geometry-only rebuild clears flags");
        s = New();
        before = Properties(s);
        Set(s, "_structureDirty", true);
        Set(s, "_propertiesDirty", true);
        Boundary.Callback = x =>
        {
            if (x == "properties.build")
                throw new Failure(x);
        };
        Throws<Failure>(() => Call(s, "RebuildData"), "full rebuild compilation failure");
        Check(
            !ReferenceEquals(before, Properties(s)) && Has("properties.dispose:" + before.Id) && Has("end:[rs] Volumes.Rebuild"),
            "failed compilation retains replacement and cleanup"
        );
        Check(
            Get<bool>(s, "_structureDirty") && Get<bool>(s, "_propertiesDirty") && Get<bool>(s, "_bindingsDirty"),
            "build failure preserves pending flags"
        );
        Boundary.Reset();
        s = New();
        before = Properties(s);
        Boundary.Callback = x =>
        {
            if (x == "properties.build" || x == "properties.dispose:" + before.Id)
                throw new Failure(x);
        };
        Check(
            Throws<Failure>(() => Call(s, "Build"), "cleanup exception replaces compilation exception").Message
                == "properties.dispose:" + before.Id,
            "finally exception precedence"
        );
        Boundary.Reset();
        s = New();
        Spatial(s).Volumes.IsCreated = true;
        Set(s, "_geometryDirty", true);
        Boundary.Callback = x =>
        {
            if (x == "spatial.rebuild")
                throw new Failure(x);
        };
        Throws<Failure>(() => Call(s, "RebuildData"), "geometry failure cleanup");
        Check(Get<bool>(s, "_geometryDirty") && Has("end:[rs] Volumes.Rebuild"), "geometry failure leaves dirty");
        Boundary.Reset();
        s = New();
        Spatial(s).Volumes.IsCreated = true;
        s.BuildComplete += _ => throw new Failure("event");
        Throws<Failure>(() => Call(s, "Build"), "build callback failure");
        Check(!Get<bool>(s, "_propertiesDirty") && Get<bool>(s, "_blendsDirty"), "callback after build flags");
        s = New();
        var volume = Local();
        var zone = new RenderStackVolumeZone() { Found = volume };
        volume.Zones.Add(zone);
        Get<List<RenderStackVolume>>(s, "_volumes").Add(volume);
        Spatial(s).ZoneCount = 1;
        Set(s, "_resolved", true);
        s.NotifyZonesChanged();
        Check(
            ReferenceEquals(zone.Bound, volume) && Get<bool>(s, "_geometryDirty") && !Get<bool>(s, "_resolved"),
            "zones rebind then geometry invalidation"
        );
        Check(Get<List<RenderStackVolumeZone>>(s, "_zoneBuffer").Count == 0, "zone buffer clear success");
        Boundary.Reset();
        Set(s, "_geometryDirty", false);
        Set(s, "_resolved", true);
        Set(s, "_structureDirty", true);
        s.NotifyZonesChanged();
        Check(!Get<bool>(s, "_geometryDirty") && Get<bool>(s, "_resolved"), "structure pending suppresses geometry dirty");
        s = New();
        volume = Local();
        zone = new() { Found = volume };
        volume.Zones.Add(zone);
        Get<List<RenderStackVolume>>(s, "_volumes").Add(volume);
        Boundary.Callback = x =>
        {
            if (x == "zone.bind:zone")
                Get<List<RenderStackVolumeZone>>(s, "_zoneBuffer").Clear();
        };
        Throws<InvalidOperationException>(() => s.NotifyZonesChanged(), "zone callback mutation invalidates enumerator");
        Check(!Get<bool>(s, "_geometryDirty"), "zone failure skips final invalidation");
        Boundary.Reset();
    }

    private static void Updates()
    {
        var s = Ready();
        Check(Get<bool>(s, "_resolved"), "initial resolve cache");
        s.Update();
        Sequence("begin:[rs] Volumes.Update", "properties.baseline", "source.position", "query.players", "end:[rs] Volumes.Update");
        Properties(s).Changed = true;
        Boundary.Reset();
        s.Update();
        Check(
            Has("properties.evaluate") && Has("properties.apply") && !Has("properties.blend") && !Has("query.resolve"),
            "baseline-only evaluation"
        );
        Properties(s).Changed = false;
        Call(s, "InvalidateValues");
        Boundary.Reset();
        s.Update();
        Check(
            Has("properties.blend") && Has("properties.apply") && !Has("query.resolve") && !Get<bool>(s, "_valuesDirty"),
            "value-only replay"
        );
        Query(s).PlayersChanged = true;
        Boundary.Reset();
        s.Update();
        Check(Has("query.resolve") && !Query(s).LastQueryZones && !Has("spatial.find"), "players change resolves cached zones");
        Query(s).PlayersChanged = false;
        s.Source.Position.x = 0.00001f;
        Boundary.Reset();
        s.Update();
        Check(!Has("query.resolve"), "subepsilon movement cached");
        s.Source.Position.x = 0.001f;
        Boundary.Reset();
        s.Update();
        Check(Has("spatial.find") && Query(s).LastQueryZones && Query(s).LastHitCount == 3, "movement spatial query");
        s.Source.Position.x = float.NaN;
        Boundary.Reset();
        s.Update();
        Check(!Has("query.resolve"), "NaN distance fails strict greater-than");
        s.Source.Position.x = 0.001f;
        Spatial(s).Version++;
        Boundary.Reset();
        s.Update();
        Check(Query(s).LastQueryZones && Has("spatial.find"), "geometry version forces query");
        s.Source = null;
        Boundary.Reset();
        s.Update();
        Check(
            Query(s).LastQueryZones && !Has("spatial.find") && Query(s).LastPosition.x == 0,
            "source removal resolves with zero position"
        );
        s = Ready(true, false);
        s.Source.Position.x = 42;
        Boundary.Reset();
        s.Update();
        Check(!Has("source.position") && !Has("query.resolve"), "no zones never samples position");
        s = Ready(false, true);
        Check(!Get<bool>(s, "_resolvedWithSource"), "no-source cache flag");
        Properties(s).IsEmpty = true;
        Set(s, "_bindingsDirty", true);
        Boundary.Reset();
        s.Update();
        Sequence("begin:[rs] Volumes.Update", "end:[rs] Volumes.Update");
        Check(Get<bool>(s, "_bindingsDirty"), "empty skips bind");
        s = Ready();
        Set(s, "_bindingsDirty", true);
        Boundary.Reset();
        s.Update();
        Check(
            Boundary.Calls.IndexOf("properties.bind") < Boundary.Calls.IndexOf("properties.baseline") && Has("query.resolve"),
            "bind before baseline and invalidates resolution"
        );
        Check(!Get<bool>(s, "_bindingsDirty"), "bind commits flag");
        foreach (
            string failure in new[]
            {
                "properties.bind",
                "properties.baseline",
                "source.position",
                "query.players",
                "spatial.find",
                "query.resolve",
                "properties.blend",
                "properties.apply",
            }
        )
        {
            s = Ready();
            Set(s, "_bindingsDirty", failure == "properties.bind");
            Set(s, "_resolved", false);
            Set(s, "_valuesDirty", true);
            Set(s, "_blendsDirty", true);
            Boundary.Callback = x =>
            {
                if (x == failure)
                    throw new Failure(x);
            };
            Throws<Failure>(() => s.Update(), "update boundary failure " + failure);
            Check(Boundary.Calls.Last() == "end:[rs] Volumes.Update", "profiler finally " + failure);
            if (failure == "properties.apply")
                Check(
                    !Get<bool>(s, "_valuesDirty") && !Get<bool>(s, "_blendsDirty") && Get<bool>(s, "_resolved"),
                    "apply failure after cache and dirty commits"
                );
            else
                Check(Get<bool>(s, "_valuesDirty") && Get<bool>(s, "_blendsDirty"), "preapply failure retains dirty flags " + failure);
            if (failure == "properties.blend")
                Check(!Get<bool>(s, "_resolved"), "blend failure before resolution cache commit");
            Boundary.Reset();
        }
        s = Ready();
        Properties(s).Changed = true;
        Boundary.Callback = x =>
        {
            if (x == "properties.evaluate")
                throw new Failure(x);
        };
        Throws<Failure>(() => s.Update(), "evaluate failure");
        Check(!Has("properties.apply") && Boundary.Calls.Last() == "end:[rs] Volumes.Update", "evaluate exception scope");
        Boundary.Reset();
        s = Ready();
        var dead = Global();
        s.GlobalVolume = dead;
        dead.Destroyed = true;
        Boundary.Reset();
        s.Update();
        Check(ReferenceEquals(s.GlobalVolume, null) && Has("config.remove:global"), "update clears destroyed global before rebuild");
    }

    private static void Disposal()
    {
        var s = New();
        var stack = new RenderStack() { Volumes = s };
        s.Attach(stack);
        var a = Local("a");
        var b = Local("b");
        a.System = s;
        b.System = s;
        s.Add(a);
        s.Add(b);
        var player = new RenderStackPlayerVolume() { name = "p" };
        s.AddPlayerVolume(player);
        var props = Properties(s);
        bool callback = false;
        s.Disposed += () =>
        {
            callback = true;
            Check(
                Get<bool>(s, "_disposed") && s.Stack == null && s.Source == null && s.Volumes.Count == 0 && s.PlayerVolumes.Count == 0,
                "dispose callback sees cleanup"
            );
        };
        Boundary.Reset();
        s.Dispose();
        Check(
            Boundary.Calls.IndexOf("spatial.dispose") < Boundary.Calls.IndexOf("query.dispose")
                && Boundary.Calls.IndexOf("unregister:b") < Boundary.Calls.IndexOf("unregister:a"),
            "dispose engine then reverse unregister"
        );
        Check(callback && a.System == null && b.System == null && Has("properties.dispose:" + props.Id), "dispose child cleanup");
        Check(
            Get<Action>(s, "m_Disposed") == null
                && Get<Action>(s, "m_GlobalRemoved") == null
                && Get<Action<IReadOnlyDictionary<Type, Type>>>(s, "m_BuildComplete") == null,
            "dispose event clears"
        );
        Boundary.Reset();
        s.Dispose();
        Sequence();
        foreach (
            string failure in new[]
            {
                "spatial.dispose",
                "query.dispose",
                "config.remove:v",
                "values.remove:v",
                "unregister:v",
                "properties.dispose",
            }
        )
        {
            s = New();
            var v = Local("v");
            s.Add(v);
            var id = Properties(s).Id;
            Boundary.Reset();
            Boundary.Callback = x =>
            {
                if (x == failure || (failure == "properties.dispose" && x == "properties.dispose:" + id))
                    throw new Failure(x);
            };
            Throws<Failure>(() => s.Dispose(), "dispose partial failure " + failure);
            Check(Get<bool>(s, "_disposed"), "dispose guard before " + failure);
            Boundary.Reset();
            s.Dispose();
            Sequence();
            Check(true, "failed disposal never retries " + failure);
        }
        s = New();
        Action throwing = () => throw new Failure("disposed callback");
        s.Disposed += throwing;
        Throws<Failure>(() => s.Dispose(), "dispose callback failure");
        Check(Get<Action>(s, "m_Disposed") != null, "event failure skips event clear");
        s = New();
        player = new() { name = "mutate" };
        s.AddPlayerVolume(player);
        Boundary.Callback = x =>
        {
            if (x == "config.remove:mutate")
                Get<List<RenderStackPlayerVolume>>(s, "_playerVolumes").Clear();
        };
        Throws<InvalidOperationException>(() => s.Dispose(), "dispose player event mutation invalidates enumerator");
        Check(!Has("properties.dispose:" + Properties(s).Id), "player enumeration failure skips properties cleanup");
        Boundary.Reset();
    }

    private static void Main()
    {
        ConstructorAndSetters();
        AttachAndEvents();
        Collections();
        BuildAndZones();
        Updates();
        Disposal();
        Console.WriteLine("RENDERSTACK_VOLUME_SYSTEM_OK checks=" + checks);
    }
}
