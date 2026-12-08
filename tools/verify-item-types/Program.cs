using System;
using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;

internal static class Program
{
    private static int _checks;

    private static void Main()
    {
        VerifyReferenceAndNullTemplates();
        VerifyValueTemplates();
        VerifyDeclarations();
        VerifyInterfaceUse();
        Console.WriteLine("ITEM_TYPES_MANAGED_OK checks=" + _checks);
    }

    private static void VerifyReferenceAndNullTemplates()
    {
        var template = new ReferenceTemplate { Value = 7 };
        var component = new ReadonlyItemComponent<ReferenceTemplate>(template);
        Check(ReferenceEquals(component.Template, template), "Reference identity must be preserved.");
        Check(component.Serialized, "The observed native getter returns true.");
        Check(((IReadonlyItemComponent)component).Serialized, "Readonly interface dispatch must report true.");
        Check(((IItemComponent)component).Serialized, "Item interface dispatch must report true.");
        template.Value = 9;
        Check(component.Template.Value == 9, "Mutating the referenced template remains visible.");

        var nullComponent = new ReadonlyItemComponent<ReferenceTemplate>(null);
        Check(nullComponent.Template == null, "Null must be accepted without replacement or validation.");
        Check(nullComponent.Serialized, "Null does not change serialization classification.");
        var interfaceTemplate = new ReadonlyItemComponent<IItemTemplate>(template);
        Check(ReferenceEquals(interfaceTemplate.Template, template), "An interface type argument is valid.");
        var derived = new HiddenGetterComponent(template);
        Check(
            !derived.Serialized && ((ReadonlyItemComponent<ReferenceTemplate>)derived).Serialized,
            "The original class is unsealed but its interface getter implementation is non-overridable."
        );
    }

    private static void VerifyValueTemplates()
    {
        var original = new ValueTemplate { Value = 5, Text = "reference-in-value" };
        var component = new ReadonlyItemComponent<ValueTemplate>(original);
        original.Value = 8;
        Check(component.Template.Value == 5, "A struct template must be copied by value.");
        Check(component.Template.Text == "reference-in-value", "Value copies preserve embedded references.");
        Check(component.Serialized, "Struct template uses the same true getter.");
        var empty = new ReadonlyItemComponent<ValueTemplate>(default);
        Check(empty.Template.Value == 0 && empty.Template.Text == null, "Default struct template is preserved.");
        Check(((IItemComponent)empty).Serialized, "Interface dispatch also works with a default struct template.");
    }

    private static void VerifyDeclarations()
    {
        Type marker = typeof(IItemTemplate);
        Check(marker.IsInterface && marker.GetMembers().Length == 0, "IItemTemplate is an empty interface.");
        Check(marker.Assembly.GetName().Name == "ItemTemplate.Types", "Original template assembly identity.");
        Check(typeof(IItemComponent).Assembly.GetName().Name == "ItemComponent.Types", "Original component assembly identity.");
        Check(marker.Assembly.GetName().Version == new Version(0, 0, 0, 0), "Template assembly version.");
        Check(typeof(IItemComponent).Assembly.GetName().Version == new Version(0, 0, 0, 0), "Component assembly version.");

        Type definition = typeof(ReadonlyItemComponent<>);
        Check(!definition.IsSealed && definition.IsClass && definition.IsPublic, "Original public unsealed component class.");
        FieldInfo field = definition.GetField("Template");
        Check(field != null && field.IsPublic && field.IsInitOnly && !field.IsStatic, "Template is a public readonly instance field.");
        Check(field.FieldType.IsGenericParameter && field.FieldType.Name == "TItemTemplate", "Template uses the original type parameter.");
        PropertyInfo serialized = definition.GetProperty("Serialized");
        Check(serialized.PropertyType == typeof(bool) && serialized.SetMethod == null, "Serialized is get-only Boolean.");
        Check(serialized.GetMethod.IsVirtual && serialized.GetMethod.IsFinal, "The implicit interface getter is final virtual.");
        Check(definition.GetConstructors().Single().GetParameters().Single().Name == "template", "Original constructor parameter name.");
        CheckGenericConstraint(definition, typeof(IItemTemplate), "TItemTemplate");
        CheckGenericConstraint(typeof(ITogglableComponentContainer<>), typeof(ITogglableComponent), "TITogglableComponent");

        Check(typeof(IReadonlyItemComponent).GetInterfaces().SequenceEqual(new[] { typeof(IItemComponent) }), "Readonly interface parent.");
        Check(typeof(ITogglableComponent).GetInterfaces().SequenceEqual(new[] { typeof(IItemComponent) }), "Toggle interface parent.");
        Check(typeof(IRelativeComponent).GetInterfaces().SequenceEqual(new[] { typeof(IItemComponent) }), "Relative interface parent.");
        Check(typeof(IRelativeComponent).GetProperty("RelativeValue").PropertyType == typeof(float), "RelativeValue is Single.");
        Check(typeof(ITogglableComponent).GetProperty("On").PropertyType == typeof(bool), "On is Boolean.");
        Check(typeof(ITogglableComponent).GetMethod("Toggle").ReturnType == typeof(void), "Toggle returns void.");
        Check(typeof(ITogglableComponent).GetMethod("ToggleSilent").ReturnType == typeof(void), "ToggleSilent returns void.");
        Check(
            typeof(ITogglableComponentContainer).GetProperty("Togglable").PropertyType == typeof(ITogglableComponent),
            "Nongeneric container property."
        );
        Check(
            typeof(ITogglableComponentContainer<>).GetProperty("Togglable").PropertyType.IsGenericParameter,
            "Generic container hides with its exact type parameter."
        );
        try
        {
            definition.MakeGenericType(typeof(string));
            throw new InvalidOperationException("Invalid template generic constraint was not enforced.");
        }
        catch (ArgumentException)
        {
            _checks++;
        }
    }

    private static void CheckGenericConstraint(Type definition, Type constraint, string name)
    {
        Type parameter = definition.GetGenericArguments().Single();
        Check(parameter.Name == name, "Original generic parameter name.");
        Check(parameter.GenericParameterAttributes == GenericParameterAttributes.None, "No added class/struct/new/variance constraint.");
        Check(parameter.GetGenericParameterConstraints().SequenceEqual(new[] { constraint }), "Exact original interface constraint.");
    }

    private static void VerifyInterfaceUse()
    {
        var toggle = new ToggleFixture();
        var holder = new HolderFixture(toggle);
        Check(ReferenceEquals(holder.Togglable, toggle), "Typed container API preserves type and identity.");
        Check(ReferenceEquals(((ITogglableComponentContainer)holder).Togglable, toggle), "Nongeneric container API remains available.");
        ITogglableComponent contract = holder.Togglable;
        contract.Toggle();
        Check(contract.On, "Toggle contract can be implemented by downstream code.");
        contract.ToggleSilent();
        Check(!contract.On && toggle.Serialized, "ToggleSilent and Serialized remain separate interface members.");
        IRelativeComponent relative = new RelativeFixture();
        Check(relative.RelativeValue == 0.25f && relative.Serialized, "Relative component contract can be implemented downstream.");
    }

    private static void Check(bool condition, string message)
    {
        _checks++;
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class ReferenceTemplate : IItemTemplate
    {
        public int Value;
    }

    private struct ValueTemplate : IItemTemplate
    {
        public int Value;
        public string Text;
    }

    private sealed class HiddenGetterComponent : ReadonlyItemComponent<ReferenceTemplate>
    {
        internal HiddenGetterComponent(ReferenceTemplate template)
            : base(template) { }

        public new bool Serialized => false;
    }

    // These verifier fixtures exercise interface usability; their bodies are
    // test code and are not claimed as recovered game implementations.
    private sealed class ToggleFixture : ITogglableComponent
    {
        public bool Serialized => true;
        public bool On { get; private set; }

        public void Toggle() => On = !On;

        public void ToggleSilent() => On = !On;
    }

    private sealed class HolderFixture : ITogglableComponentContainer<ToggleFixture>
    {
        internal HolderFixture(ToggleFixture toggle)
        {
            Togglable = toggle;
        }

        public ToggleFixture Togglable { get; }
        ITogglableComponent ITogglableComponentContainer.Togglable => Togglable;
        public bool Serialized => true;
    }

    private sealed class RelativeFixture : IRelativeComponent
    {
        public float RelativeValue => 0.25f;
        public bool Serialized => true;
    }
}
