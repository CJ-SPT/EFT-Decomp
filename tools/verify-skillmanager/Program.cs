// Behavioral verification for the recovered SkillManager slice. Compiles the
// actual selected source (src/Assembly-CSharp/EFT/SkillManager.cs) against
// clearly identified test fixtures. Bodies that remain unrecovered in the
// source (Settings getter chain, SkillAction.Factor, SkillDependency public
// ctor/display handler, CreatePhysical castclass lambdas, and all slice-2
// SkillManager methods) are not exercised; Settings-dependent lambdas are
// compile-checked only because the Settings getter body is still deferred.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

internal static class Program
{
    private static int _checks;
    private static int _failures;

    private static int Main()
    {
        TestInfoConstructors();
        TestFloatBuff();
        TestGainLossBuffs();
        TestProbabilityBuff();
        TestBooleanBuff();
        TestGenericBuff();
        TestSkillAction();
        TestSkillActionGeneric();
        TestSkillDependencyGeneric();
        TestCachedLambdas();
        TestDisplayClassLambdas();
        TestManagerAccessorsAndEvents();

        Console.WriteLine($"checks={_checks} failures={_failures}");
        return _failures == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string name)
    {
        _checks++;
        if (!condition)
        {
            _failures++;
            Console.WriteLine($"FAIL: {name}");
        }
    }

    private static void Eq(float expected, float actual, string name) =>
        Check(expected == actual, $"{name} (expected {expected}, actual {actual})");

    private static void Near(float expected, float actual, string name) =>
        Check(Math.Abs(expected - actual) < 1e-6f, $"{name} (expected {expected}, actual {actual})");

    // ---- nested info/params constructors ----------------------------------

    private static void TestInfoConstructors()
    {
        var grenade = new SkillManager.GrenadeBuffsInfo();
        Eq(1f, grenade.GrenadeAnimatorSpeed, "GrenadeBuffsInfo..ctor sets GrenadeAnimatorSpeed=1");

        var weapon = new SkillManager.WeaponBuffsInfo();
        Eq(0f, weapon.DeltaErgonomics, "WeaponBuffsInfo DeltaErgonomics stays 0");
        Eq(1f, weapon.ReloadSpeed, "WeaponBuffsInfo ReloadSpeed=1");
        Eq(0f, weapon.RecoilSupression.x, "WeaponBuffsInfo RecoilSupression.x stays 0");
        Eq(1f, weapon.FixSpeed, "WeaponBuffsInfo FixSpeed=1");
        Eq(1f, weapon.SwapSpeed, "WeaponBuffsInfo SwapSpeed=1");
        Eq(0f, weapon.AimSpeed, "WeaponBuffsInfo AimSpeed stays 0");
        Check(!weapon.StiffDraw && !weapon.Maxed, "WeaponBuffsInfo bool flags stay false");

        var shot = new SkillManager.ShotParams();
        Eq(0f, shot.Distance, "ShotParams..ctor is empty");
        Check(!shot.HoldBreath, "ShotParams HoldBreath default false");
    }

    // ---- FloatBuff ---------------------------------------------------------

    private static void TestFloatBuff()
    {
        var buff = new SkillManager.FloatBuff();
        Check(ReferenceEquals(buff, buff.Default(2.5f)), "FloatBuff.Default returns this");
        Eq(2.5f, buff.Value, "FloatBuff.Default sets Value");
        Check((float)buff == 2.5f, "FloatBuff implicit float conversion");
        Check(Equals(buff.ValueObj, (object)2.5f), "FloatBuff.ValueObj boxes Value");

        bool nullThrew = false;
        try
        {
            _ = (float)(SkillManager.FloatBuff)null;
        }
        catch (NullReferenceException)
        {
            nullThrew = true;
        }
        Check(nullThrew, "FloatBuff implicit conversion on null throws NullReferenceException");

        var perLevel = new SkillManager.FloatBuff();
        Check(ReferenceEquals(perLevel, perLevel.PerLevel(0.5f)), "FloatBuff.PerLevel returns this");
        perLevel.BaseRuleFunc(4);
        Eq(2f, perLevel.Value, "FloatBuff.PerLevel: Value = level * factor");

        var maxed = new SkillManager.FloatBuff();
        Check(ReferenceEquals(maxed, maxed.Max(100f)), "FloatBuff.Max returns this");
        maxed.BaseRuleFunc(10);
        Eq(20f, maxed.Value, "FloatBuff.Max: factor/50 * level");

        var custom = new SkillManager.FloatBuff();
        Check(ReferenceEquals(custom, custom.Custom(level => level * 3)), "FloatBuff.Custom returns this");
        custom.BaseRuleFunc(7);
        Eq(21f, custom.Value, "FloatBuff.Custom applies rule");

        var elite = new SkillManager.FloatBuff();
        Check(ReferenceEquals(elite, elite.Elite(9f)), "FloatBuff.Elite returns this");
        Check(elite.EliteRuleFunc != null, "FloatBuff.Elite sets EliteRuleFunc");
        elite.EliteRuleFunc();
        Eq(9f, elite.Value, "FloatBuff.Elite sets absolute value");

        bool refThrew = false;
        try
        {
            float v = 1f;
            new SkillManager.FloatBuff().Apply(ref v);
        }
        catch (NotImplementedException ex)
        {
            refThrew = ex.Message == "FloatBuff shall be applied manually";
        }
        Check(refThrew, "FloatBuff.Apply(ref) throws NotImplementedException with recovered message");

        bool valThrew = false;
        try
        {
            new SkillManager.FloatBuff().Apply(1f);
        }
        catch (NotImplementedException ex)
        {
            valThrew = ex.Message == "FloatBuff shall be applied manually";
        }
        Check(valThrew, "FloatBuff.Apply(float) throws NotImplementedException with recovered message");
    }

    // ---- GainBuff / LossBuff ----------------------------------------------

    private static void TestGainLossBuffs()
    {
        var gain = new SkillManager.GainBuff { Value = 0.25f };
        float v = 8f;
        gain.Apply(ref v);
        Eq(10f, v, "GainBuff.Apply(ref): (1+Value)*val");
        Eq(10f, gain.Apply(8f), "GainBuff.Apply(val): (1+Value)*val");

        var loss = new SkillManager.LossBuff { Value = 0.25f };
        v = 8f;
        loss.Apply(ref v);
        Eq(6f, v, "LossBuff.Apply(ref): (1-Value)*val");
        Eq(6f, loss.Apply(8f), "LossBuff.Apply(val): (1-Value)*val");
    }

    // ---- ProbabilityBuff ----------------------------------------------------

    private static void TestProbabilityBuff()
    {
        var buff = new SkillManager.ProbabilityBuff { Value = 0.5f };
        var results = new List<bool>();
        buff.OnResult += results.Add;

        UnityEngine.Random.NextValue = 0.25f;
        UnityEngine.Random.RangeCallCount = 0;
        Check(buff.Roll(), "ProbabilityBuff.Roll true when Value >= random");
        Check(
            UnityEngine.Random.RangeCallCount == 1 && UnityEngine.Random.LastMin == 0f && UnityEngine.Random.LastMax == 1f,
            "ProbabilityBuff.Roll draws Random.Range(0,1)"
        );

        UnityEngine.Random.NextValue = 0.75f;
        Check(!buff.Roll(), "ProbabilityBuff.Roll false when Value < random");
        Check(results.Count == 2 && results[0] && !results[1], "ProbabilityBuff.OnResult invoked with both results");

        Check(buff.Roll(0.5f), "ProbabilityBuff.Roll(precomputed) true at equality");
        Check(!buff.Roll(0.75f), "ProbabilityBuff.Roll(precomputed) false above Value");

        buff.OnResult -= results.Add;
        int countBefore = results.Count;
        buff.Roll(0f);
        Check(results.Count == countBefore, "ProbabilityBuff.OnResult remove stops invocation");

        var zero = new SkillManager.ProbabilityBuff { Value = 0f };
        bool zeroInvoked = false;
        zero.OnResult += _ => zeroInvoked = true;
        UnityEngine.Random.RangeCallCount = 0;
        Check(!zero.Roll(), "ProbabilityBuff.Roll with Value=0 returns false");
        Check(UnityEngine.Random.RangeCallCount == 0, "ProbabilityBuff.Roll with Value=0 does not draw random");
        Check(!zeroInvoked, "ProbabilityBuff.Roll with Value=0 does not invoke OnResult");
        Check(!zero.Roll(0f) && !zeroInvoked, "ProbabilityBuff.Roll(precomputed) with Value=0 returns false without invoke");

        var negative = new SkillManager.ProbabilityBuff { Value = -1f };
        Check(!negative.Roll(0f), "ProbabilityBuff.Roll with negative Value returns false");
        Check(!new SkillManager.ProbabilityBuff { Value = float.NaN }.Roll(0f), "ProbabilityBuff.Roll with NaN Value returns false");
    }

    // ---- BooleanBuff --------------------------------------------------------

    private static void TestBooleanBuff()
    {
        var buff = new SkillManager.BooleanBuff();
        Check(!buff.Value, "BooleanBuff default Value is false");
        buff.BaseRuleFunc(51);
        Check(!buff.Value, "BooleanBuff base rule sets Value=false");
        buff.EliteRuleFunc();
        Check(buff.Value, "BooleanBuff elite rule sets Value=true");
        bool asBool = buff;
        Check(asBool, "BooleanBuff implicit bool conversion");
        Check(Equals(buff.ValueObj, (object)true), "BooleanBuff.ValueObj boxes Value");
    }

    // ---- Buff<T> --------------------------------------------------------------

    private static void TestGenericBuff()
    {
        var buff = new SkillManager.Buff<int>();
        Check(ReferenceEquals(buff, buff.BaseRule(level => level * 2)), "Buff<T>.BaseRule returns this");
        int result = buff.BaseRuleFunc(21);
        Check(result == 42 && buff.Value == 42, "Buff<T> base rule stores and returns rule(level)");
        Check(ReferenceEquals(buff, buff.EliteRule(() => 7)), "Buff<T>.EliteRule returns this");
        Check(buff.EliteRuleFunc() == 7 && buff.Value == 7, "Buff<T> elite rule stores and returns rule()");
        int implicitValue = buff;
        Check(implicitValue == 7, "Buff<T> implicit conversion returns Value");
        Check(Equals(buff.ValueObj, (object)7), "Buff<T>.ValueObj boxes Value");
    }

    // ---- SkillAction ----------------------------------------------------------

    private static void TestSkillAction()
    {
        var action = new SkillManager.SkillAction();
        Eq(1f, action.FactorValue, "SkillAction..ctor sets FactorValue=1");

        var seen = new List<(SkillManager.SkillAction, float)>();
        action.ExternalEvent += (a, v) => seen.Add((a, v));
        action.Complete(2f);
        Check(
            seen.Count == 1 && ReferenceEquals(seen[0].Item1, action) && seen[0].Item2 == 2f,
            "SkillAction.Complete fast path invokes ExternalEvent with val*FactorValue"
        );

        action.FactorValue = 3f;
        action.Complete(2f);
        Check(seen.Count == 2 && seen[1].Item2 == 6f, "SkillAction.Complete fast path multiplies by FactorValue");

        UnityEngine.Time.time = 4f;
        action.Begin();
        UnityEngine.Time.time = 10f;
        action.Complete(999f);
        Check(seen.Count == 3 && seen[2].Item2 == 18f, "SkillAction.Complete slow path invokes with (now-StartTime)*FactorValue");
        action.Complete(1f);
        Check(seen.Count == 4 && seen[3].Item2 == 3f, "SkillAction.Complete slow path resets StartTime");

        UnityEngine.Time.time = 7f;
        var timed = new SkillManager.SkillAction();
        timed.Begin();
        timed.FactorValue = 2f;
        var timedSeen = new List<float>();
        timed.ExternalEvent += (_, v) => timedSeen.Add(v);
        UnityEngine.Time.time = 9f;
        timed.Complete(100f);
        Check(timedSeen.Count == 1 && timedSeen[0] == 4f, "SkillAction.Begin records Time.time as StartTime");

        var invoker = new SkillManager.SkillAction { FactorValue = 4f };
        float invoked = -1f;
        invoker.ExternalEvent += (_, v) => invoked = v;
        invoker.InvokeExternalForTest(0.5f);
        Eq(2f, invoked, "SkillAction.InvokeExternal multiplies by FactorValue");

        var logger = new SkillManager.SkillAction { FactorValue = 2f };
        Check(ReferenceEquals(logger, logger.Log("value={0}")), "SkillAction.Log returns this");
        UnityEngine.Debug.Logs.Clear();
        logger.Complete(3f);
        Check(
            UnityEngine.Debug.Logs.Count == 1 && (string)UnityEngine.Debug.Logs[0] == "value=6",
            "SkillAction.Log handler formats and logs the factored value"
        );

        var quiet = new SkillManager.SkillAction();
        quiet.Complete(1f);
        quiet.InvokeExternalForTest(1f);
        Check(true, "SkillAction with no subscribers completes without throwing");

        var removable = new SkillManager.SkillAction();
        int calls = 0;
        Action<SkillManager.SkillAction, float> handler = (_, _) => calls++;
        removable.ExternalEvent += handler;
        removable.Complete(1f);
        removable.ExternalEvent -= handler;
        removable.Complete(1f);
        Check(calls == 1, "SkillAction.ExternalEvent remove stops invocation");
    }

    // ---- SkillAction<T> -------------------------------------------------------

    private static void TestSkillActionGeneric()
    {
        var action = new SkillManager.SkillAction<int>();
        Eq(1f, action.FactorValue, "SkillAction<T>..ctor sets FactorValue=1 via base");

        var inner = new List<(float, int)>();
        action.InnerEvent += (v, f) => inner.Add((v, f));
        action.FactorValue = 2f;
        action.Complete(10, 3f);
        Check(
            inner.Count == 1 && inner[0].Item1 == 6f && inner[0].Item2 == 10,
            "SkillAction<T>.Complete fast path invokes InnerEvent with val*FactorValue"
        );

        UnityEngine.Time.time = 4f;
        action.Begin();
        UnityEngine.Time.time = 10f;
        action.Complete(20, 999f);
        Check(
            inner.Count == 2 && inner[1].Item1 == 6f && inner[1].Item2 == 20,
            "SkillAction<T>.Complete slow path invokes InnerEvent with elapsed time (no FactorValue)"
        );

        UnityEngine.Time.time = -5f;
        var negative = new SkillManager.SkillAction<int>();
        negative.Begin();
        var negInner = new List<float>();
        negative.InnerEvent += (v, _) => negInner.Add(v);
        UnityEngine.Time.time = 1f;
        negative.Complete(0, 100f);
        Check(negInner.Count == 1 && negInner[0] == 6f, "SkillAction<T>.Complete treats nonzero (negative) StartTime as slow path");

        var source = new SkillManager.SkillAction<int> { FactorValue = 3f };
        var filtered = source.Where(f => f > 5);
        Check(filtered != null && !ReferenceEquals(filtered, source), "SkillAction<T>.Where returns a new action");
        var filteredSeen = new List<float>();
        filtered.ExternalEvent += (_, v) => filteredSeen.Add(v);
        source.Complete(10, 2f);
        Check(
            filteredSeen.Count == 1 && filteredSeen[0] == 6f,
            "SkillAction<T>.Where forwards matching completions through InvokeExternal"
        );
        filteredSeen.Clear();
        source.Complete(1, 2f);
        Check(filteredSeen.Count == 0, "SkillAction<T>.Where drops non-matching completions");

        var removable = new SkillManager.SkillAction<int>();
        int calls = 0;
        Action<float, int> handler = (_, _) => calls++;
        removable.InnerEvent += handler;
        removable.Complete(0, 1f);
        removable.InnerEvent -= handler;
        removable.Complete(0, 1f);
        Check(calls == 1, "SkillAction<T>.InnerEvent remove stops invocation");
    }

    // ---- SkillDependency<T> ---------------------------------------------------

    private static void TestSkillDependencyGeneric()
    {
        // The public SkillDependency<T> constructor remains unrecovered (it
        // reads the deferred Settings chain), so instances for the recovered
        // Complete/Factor bodies are allocated without running constructors.
        var dependency = (SkillManager.SkillDependency<int>)
            RuntimeHelpers.GetUninitializedObject(typeof(SkillManager.SkillDependency<int>));
        dependency.FactorValue = 5f;

        var inner = new List<(float, int)>();
        dependency.InnerEvent += (v, f) => inner.Add((v, f));
        dependency.Complete(10, 3f);
        Check(
            inner.Count == 1 && inner[0].Item1 == 3f && inner[0].Item2 == 10,
            "SkillDependency<T>.Complete fast path invokes InnerEvent with raw val"
        );

        UnityEngine.Time.time = 4f;
        dependency.Begin();
        UnityEngine.Time.time = 11f;
        dependency.Complete(20, 999f);
        Check(
            inner.Count == 2 && inner[1].Item1 == 7f && inner[1].Item2 == 20,
            "SkillDependency<T>.Complete slow path invokes InnerEvent with elapsed time"
        );

        var silent = (SkillManager.SkillDependency<int>)RuntimeHelpers.GetUninitializedObject(typeof(SkillManager.SkillDependency<int>));
        silent.Complete(0, 1f);
        Check(true, "SkillDependency<T>.Complete with no InnerEvent subscribers returns quietly");

        var factored = dependency.Factor(f => f);
        Check(factored != null && !ReferenceEquals(factored, dependency), "SkillDependency<T>.Factor returns a new action");
        Check(factored.FactorValue == 1f, "SkillDependency<T>.Factor result has base FactorValue=1");
    }

    // ---- <>c cached lambdas (private nested type, exercised via reflection) --

    private static object NewPrivateNested(string typeName)
    {
        Type type = typeof(SkillManager).GetNestedType(typeName, BindingFlags.Public | BindingFlags.NonPublic);
        Check(type != null, $"nested type {typeName} exists");
        return Activator.CreateInstance(type, nonPublic: true);
    }

    private static object Invoke(object target, string methodName, params object[] args)
    {
        MethodInfo method = target
            .GetType()
            .GetMethod(methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        Check(method != null, $"method {methodName} exists");
        return method.Invoke(target, args);
    }

    private static void SetField(object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        Check(field != null, $"field {name} exists on {target.GetType().Name}");
        field.SetValue(target, value);
    }

    private static void TestCachedLambdas()
    {
        object cache = NewPrivateNested("_003C_003Ec");

        Eq(1f, (float)Invoke(cache, "_003CGetWeaponBuffs_003Eb__73_0", 123), "<>c GetWeaponBuffs b__73_0 returns 1");

        Check((bool)Invoke(cache, "_003CCreateMental_003Eb__133_0", true), "<>c CreateMental b__133_0 identity true");
        Check(!(bool)Invoke(cache, "_003CCreateMental_003Eb__133_0", false), "<>c CreateMental b__133_0 identity false");
        Check(!(bool)Invoke(cache, "_003CCreateMental_003Eb__133_1", true), "<>c CreateMental b__133_1 negates true");
        Check((bool)Invoke(cache, "_003CCreateMental_003Eb__133_1", false), "<>c CreateMental b__133_1 negates false");

        Check(
            (bool)Invoke(cache, "_003CCreateMental_003Eb__133_5", new Skill { Id = ESkillId.Lockpicking }),
            "<>c b__133_5 matches Lockpicking"
        );
        Check(
            !(bool)Invoke(cache, "_003CCreateMental_003Eb__133_5", new Skill { Id = ESkillId.Search }),
            "<>c b__133_5 rejects other skills"
        );
        Check((bool)Invoke(cache, "_003CCreateMental_003Eb__133_6", new Skill { Id = ESkillId.Crafting }), "<>c b__133_6 matches Crafting");
        Check(
            (bool)Invoke(cache, "_003CCreateMental_003Eb__133_2", new Skill { Id = ESkillId.Intellect }),
            "<>c b__133_2 matches Intellect"
        );
        Check(
            (bool)Invoke(cache, "_003CCreateMental_003Eb__133_3", new Skill { Id = ESkillId.Attention }),
            "<>c b__133_3 matches Attention"
        );
        Check(
            (bool)Invoke(cache, "_003CCreateMental_003Eb__133_4", new Skill { Id = ESkillId.Perception }),
            "<>c b__133_4 matches Perception"
        );

        Check((bool)Invoke(cache, "_003CCreatePhysical_003Eb__140_7", 0.5f), "<>c b__140_7 positive");
        Check(!(bool)Invoke(cache, "_003CCreatePhysical_003Eb__140_7", 0f), "<>c b__140_7 zero");
        Check(!(bool)Invoke(cache, "_003CCreatePhysical_003Eb__140_7", float.NaN), "<>c b__140_7 NaN is false");
        Check((bool)Invoke(cache, "_003CCreatePhysical_003Eb__140_8", 0.5f), "<>c b__140_8 positive");
        Check(!(bool)Invoke(cache, "_003CCreatePhysical_003Eb__140_8", -0.5f), "<>c b__140_8 negative");

        Near(1f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_2", 0), "<>c b__188_2 zero");
        Near(2f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_2", 100), "<>c b__188_2 hundred");
        Check(
            (bool)Invoke(cache, "_003CCreatePractical_003Eb__188_3", new Skill { Id = ESkillId.FirstAid }),
            "<>c b__188_3 matches FirstAid"
        );
        Check(
            (bool)Invoke(cache, "_003CCreatePractical_003Eb__188_3", new Skill { Id = ESkillId.FieldMedicine }),
            "<>c b__188_3 matches FieldMedicine"
        );
        Check(
            !(bool)Invoke(cache, "_003CCreatePractical_003Eb__188_3", new Skill { Id = ESkillId.Surgery }),
            "<>c b__188_3 rejects Surgery"
        );
        Check((bool)Invoke(cache, "_003CCreatePractical_003Eb__188_4", true), "<>c b__188_4 identity");

        var shot = new SkillManager.ShotParams
        {
            Distance = 70f,
            HoldBreath = true,
            BodyPart = EBodyPart.Head,
        };
        Check((bool)Invoke(cache, "_003CCreatePractical_003Eb__188_5", shot), "<>c b__188_5 boundary shot matches");
        shot.Distance = 69.5f;
        Check(!(bool)Invoke(cache, "_003CCreatePractical_003Eb__188_5", shot), "<>c b__188_5 short shot rejected");
        shot.Distance = 100f;
        shot.HoldBreath = false;
        Check(!(bool)Invoke(cache, "_003CCreatePractical_003Eb__188_5", shot), "<>c b__188_5 no hold-breath rejected");
        shot.HoldBreath = true;
        shot.BodyPart = EBodyPart.Chest;
        Check(!(bool)Invoke(cache, "_003CCreatePractical_003Eb__188_5", shot), "<>c b__188_5 non-head rejected");

        Eq(0f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_6", 0), "<>c b__188_6 zero");
        Eq(0.5f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_6", 5), "<>c b__188_6 five");
        Eq(1f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_6", 10), "<>c b__188_6 ten");
        Eq(2f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_6", 30), "<>c b__188_6 capped at 2");
        Eq(0f, (float)Invoke(cache, "_003CCreatePractical_003Eb__188_6", -50), "<>c b__188_6 negative is 0");
    }

    // ---- display-class lambdas (reflection) ----------------------------------

    private static void TestDisplayClassLambdas()
    {
        // DisplayClass245: mastering Id equality.
        object display245 = NewPrivateNested("_003C_003Ec__DisplayClass245_0");
        SetField(display245, "mastering", new SkillsDescriptor.MasteringInfoDescriptor { Id = "group-x" });
        Check(
            (bool)Invoke(display245, "_003C_002Ector_003Eb__0", new GlobalConfiguration.MasteringGroup { Id = "group-x" }),
            "DisplayClass245 b__0 matches mastering Id"
        );
        Check(
            !(bool)Invoke(display245, "_003C_002Ector_003Eb__0", new GlobalConfiguration.MasteringGroup { Id = "other" }),
            "DisplayClass245 b__0 rejects different Id"
        );

        // DisplayClass311: weapon template id equality.
        object display311 = NewPrivateNested("_003C_003Ec__DisplayClass311_0");
        SetField(display311, "weaponTemplateId", "tpl-1");
        Check(
            (bool)Invoke(display311, "_003CChangeMasteringLevel_003Eb__0", new GlobalConfiguration.MasteringGroup { Id = "tpl-1" }),
            "DisplayClass311 b__0 matches weaponTemplateId"
        );

        // DisplayClass320: new-skill-info Id equality.
        object display320 = NewPrivateNested("_003C_003Ec__DisplayClass320_0");
        SetField(display320, "newSkillInfo", new Skill { Id = ESkillId.Search });
        Check(
            (bool)Invoke(display320, "_003CApplyChanges_003Eb__0", new Skill { Id = ESkillId.Search }),
            "DisplayClass320 b__0 matches newSkillInfo Id"
        );
        Check(
            !(bool)Invoke(display320, "_003CApplyChanges_003Eb__0", new Skill { Id = ESkillId.Surgery }),
            "DisplayClass320 b__0 rejects different Id"
        );

        // DisplayClass317: template containment in mastering group templates.
        object display317 = NewPrivateNested("_003C_003Ec__DisplayClass317_0");
        SetField(display317, "templateId", "weapon-a");
        var pair = new KeyValuePair<string, Mastering>(
            "k",
            new Mastering { MasteringGroup = new GlobalConfiguration.MasteringGroup { Templates = new[] { "weapon-a", "weapon-b" } } }
        );
        Check((bool)Invoke(display317, "_003CGetMastering_003Eb__0", pair), "DisplayClass317 b__0 finds template");
        SetField(display317, "templateId", "weapon-z");
        Check(!(bool)Invoke(display317, "_003CGetMastering_003Eb__0", pair), "DisplayClass317 b__0 rejects missing template");

        // DisplayClass140 b__6: related-skill membership.
        object display140 = NewPrivateNested("_003C_003Ec__DisplayClass140_0");
        SetField(display140, "skillsRelatedToHealth", new[] { ESkillId.FirstAid, ESkillId.FieldMedicine });
        Check(
            (bool)Invoke(display140, "_003CCreatePhysical_003Eb__6", new Skill { Id = ESkillId.FirstAid }),
            "DisplayClass140 b__6 finds related skill"
        );
        Check(
            !(bool)Invoke(display140, "_003CCreatePhysical_003Eb__6", new Skill { Id = ESkillId.Surgery }),
            "DisplayClass140 b__6 rejects unrelated skill"
        );

        // DisplayClass246/312 event dispatchers against a real manager instance.
        var manager = (SkillManager)RuntimeHelpers.GetUninitializedObject(typeof(SkillManager));
        var skill = new Skill { Id = ESkillId.Search };
        var mastering = new Mastering();
        BaseSkill seenSkill = null;
        Mastering seenMastering = null;
        int masteringEvents = 0;
        manager.OnSkillLevelChanged += s => seenSkill = s;
        manager.OnSkillExperienceChanged += s => seenSkill = s;
        manager.WeaponMastered += m =>
        {
            seenMastering = m;
            masteringEvents++;
        };
        manager.OnMasteringExperienceChanged += m =>
        {
            seenMastering = m;
            masteringEvents++;
        };

        object display246 = NewPrivateNested("_003C_003Ec__DisplayClass246_0");
        SetField(display246, "skill", skill);
        SetField(display246, "_003C_003E4__this", manager);
        Invoke(display246, "_003C_002Ector_003Eb__0");
        Check(ReferenceEquals(seenSkill, skill), "DisplayClass246 b__0 raises OnSkillLevelChanged");
        seenSkill = null;
        Invoke(display246, "_003C_002Ector_003Eb__1");
        Check(ReferenceEquals(seenSkill, skill), "DisplayClass246 b__1 raises OnSkillExperienceChanged");

        object display312 = NewPrivateNested("_003C_003Ec__DisplayClass312_0");
        SetField(display312, "newMastering", mastering);
        SetField(display312, "_003C_003E4__this", manager);
        Invoke(display312, "_003CMasterNewWeapon_003Eb__0");
        Check(ReferenceEquals(seenMastering, mastering) && masteringEvents == 1, "DisplayClass312 b__0 raises WeaponMastered");
        Invoke(display312, "_003CMasterNewWeapon_003Eb__1");
        Check(
            ReferenceEquals(seenMastering, mastering) && masteringEvents == 2,
            "DisplayClass312 b__1 raises OnMasteringExperienceChanged"
        );
    }

    // ---- SkillManager accessors / events ---------------------------------------

    private static SkillManager NewManager() => (SkillManager)RuntimeHelpers.GetUninitializedObject(typeof(SkillManager));

    private static void SetManagerField(SkillManager manager, string name, object value) => SetField(manager, name, value);

    private static void TestManagerAccessorsAndEvents()
    {
        var manager = NewManager();
        SetManagerField(manager, "SearchDouble", new SkillManager.BooleanBuff { Value = true });
        SetManagerField(manager, "AttentionExamine", new SkillManager.FloatBuff { Value = 3f });
        SetManagerField(manager, "AttentionEliteLuckySearch", new SkillManager.FloatBuff { Value = 4f });
        SetManagerField(manager, "AttentionLootSpeed", new SkillManager.FloatBuff { Value = 5f });
        SetManagerField(manager, "SearchBuffSpeed", new SkillManager.FloatBuff { Value = 6f });
        SetManagerField(manager, "TroubleFixingExamineMalfElite", new SkillManager.BooleanBuff { Value = true });
        SetManagerField(manager, "MagDrillsInstantCheck", new SkillManager.BooleanBuff { Value = false });
        SetManagerField(manager, "StrengthBuffLiftWeightInc", new SkillManager.FloatBuff { Value = 0.25f });

        IInventoryProfileSkillInfo info = manager;
        Check(info.IsSearchDouble, "IsSearchDouble reads SearchDouble.Value");
        Eq(3f, info.AttentionExamineValue, "AttentionExamineValue reads AttentionExamine.Value");
        Eq(4f, info.AttentionEliteLuckySearchValue, "AttentionEliteLuckySearchValue reads AttentionEliteLuckySearch.Value");
        Eq(5f, info.AttentionLootSpeedValue, "AttentionLootSpeedValue reads AttentionLootSpeed.Value");
        Eq(6f, info.SearchBuffSpeedValue, "SearchBuffSpeedValue reads SearchBuffSpeed.Value");
        Check(info.IsTroubleFixingExamineMalfElite, "IsTroubleFixingExamineMalfElite reads buff Value");
        Check(!info.IsMagDrillsInstantCheck, "IsMagDrillsInstantCheck reads buff Value");
        Eq(1.25f, manager.CarryingWeightRelativeModifier, "CarryingWeightRelativeModifier is 1 + StrengthBuffLiftWeightInc.Value");

        var drills = new Skill
        {
            Current = 42f,
            ClampCurrentResult = 17f,
            GetLevelForValueResult = 9,
        };
        SetManagerField(manager, "MagDrills", drills);
        Check(manager.MagDrillsLevel == 9, "MagDrillsLevel returns GetLevelForValue result");
        Check(drills.LastClampInput == 42f && drills.ClampCallCount == 1, "MagDrillsLevel clamps Current first");
        Check(drills.LastGetLevelInput == 17f && drills.GetLevelCallCount == 1, "MagDrillsLevel passes clamped value to GetLevelForValue");

        // BonusController / Perks private setters round-trip through recovered getters.
        var bonus = new BonusController();
        var perks = new PerkManager();
        PropertyInfo bonusProp = typeof(SkillManager).GetProperty("BonusController", BindingFlags.Public | BindingFlags.Instance);
        bonusProp.GetSetMethod(true).Invoke(manager, new object[] { bonus });
        Check(ReferenceEquals(manager.BonusController, bonus), "BonusController setter stores value");
        PropertyInfo perksProp = typeof(SkillManager).GetProperty("Perks", BindingFlags.Public | BindingFlags.Instance);
        perksProp.GetSetMethod(true).Invoke(manager, new object[] { perks });
        Check(ReferenceEquals(manager.Perks, perks), "Perks setter stores value");

        // Events: subscribe, raise via backing delegate, unsubscribe.
        var eventManager = NewManager();
        int levelCalls = 0;
        Action<BaseSkill> levelHandler = _ => levelCalls++;
        eventManager.OnSkillLevelChanged += levelHandler;
        RaiseManagerEvent(eventManager, "m_OnSkillLevelChanged", new Skill());
        eventManager.OnSkillLevelChanged -= levelHandler;
        RaiseManagerEvent(eventManager, "m_OnSkillLevelChanged", new Skill());
        Check(levelCalls == 1, "OnSkillLevelChanged add/remove round-trip");

        int masteredCalls = 0;
        Action<Mastering> masteredHandler = _ => masteredCalls++;
        eventManager.WeaponMastered += masteredHandler;
        RaiseManagerEvent(eventManager, "m_WeaponMastered", new Mastering());
        eventManager.WeaponMastered -= masteredHandler;
        RaiseManagerEvent(eventManager, "m_WeaponMastered", new Mastering());
        Check(masteredCalls == 1, "WeaponMastered add/remove round-trip");

        // CreateCombat lambda: FastAimTimer.Value > 0 && Target == 0.
        var combatManager = NewManager();
        var blender = new Player.BetterValueBlender { Value = 1f, Target = 0f };
        SetManagerField(combatManager, "FastAimTimer", blender);
        MethodInfo combatLambda = typeof(SkillManager).GetMethod(
            "_003CCreateCombat_003Eb__110_0",
            BindingFlags.NonPublic | BindingFlags.Instance
        );
        Check(combatLambda != null, "CreateCombat b__110_0 exists");
        Check(
            (bool)combatLambda.Invoke(combatManager, new object[] { new Item() }),
            "CreateCombat b__110_0 true when Value>0 and Target==0"
        );
        blender.Target = 0.5f;
        Check(!(bool)combatLambda.Invoke(combatManager, new object[] { new Item() }), "CreateCombat b__110_0 false when Target!=0");
        blender.Target = 0f;
        blender.Value = 0f;
        Check(!(bool)combatLambda.Invoke(combatManager, new object[] { new Item() }), "CreateCombat b__110_0 false when Value==0");
    }

    private static void RaiseManagerEvent(SkillManager manager, string fieldName, object arg)
    {
        FieldInfo field = typeof(SkillManager).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        Check(field != null, $"event backing field {fieldName} exists");
        if (field?.GetValue(manager) is Delegate handler)
        {
            handler.DynamicInvoke(arg);
        }
    }
}

internal static class SkillActionTestExtensions
{
    // Test-only access to the protected InvokeExternal entry point.
    public static void InvokeExternalForTest(this SkillManager.SkillAction action, float val)
    {
        MethodInfo method = typeof(SkillManager.SkillAction).GetMethod("InvokeExternal", BindingFlags.NonPublic | BindingFlags.Instance);
        method.Invoke(action, new object[] { val });
    }
}
