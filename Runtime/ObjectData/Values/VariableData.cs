using Naninovel;
using System;

namespace NaninovelSceneAssistant
{
    public interface IVariableData
    {
        string Name { get; }

        void DisplayField(IVariableLayout layout);
    }

    public abstract class VariableData<T> : IDisposable, IVariableData where T : IConvertible
    {
        public string Name { get; }
        public abstract T Value { get; set; }
        public bool Changed { get; set; }

        protected SceneAssistantManager SceneAssistantManager => Engine.GetService<SceneAssistantManager>();
        protected IVariableManager VariableManager => Engine.GetService<IVariableManager>();


        public VariableData(string name)
        {
            Name = name;
            SceneAssistantManager.OnSceneAssistantReset += HandleReset;
        }

        private void HandleReset()
        {
            //todo get the previous state, not initial value
            Changed = false;
        }

        public abstract void DisplayField(IVariableLayout layout);
        public void Dispose()
        {
            SceneAssistantManager.OnSceneAssistantReset -= HandleReset;
        }
    }

    public class NumericVariableData : VariableData<float>
    {
        public NumericVariableData(string name) : base(name)
        {
            Value = VariableManager.GetValue(Name).Value.Number;
        }
        public override float Value { get => VariableManager.GetValue(Name).Value.Number; set => VariableManager.SetValue(Name, new VariableValue(value)); }
        public override void DisplayField(IVariableLayout layout) => layout.NumericVariableField(this);

    }

    public class BooleanVariableData : VariableData<bool>
    {
        public BooleanVariableData(string name) : base(name)
        {
            Value = VariableManager.GetValue(Name).Value.Boolean;
        }

        public override bool Value { get => VariableManager.GetValue(Name).Value.Boolean; set => VariableManager.SetValue(Name, new VariableValue(value)); }
        public override void DisplayField(IVariableLayout layout) => layout.BooleanVariableField(this);

    }

    public class StringVariableData : VariableData<string>
    {
        public StringVariableData(string name) : base(name)
        {
            Value = VariableManager.GetValue(name).Value.String;
        }

        public override string Value { get => VariableManager.GetValue(Name).Value.String; set => VariableManager.SetValue(Name, new VariableValue(value)); }
        public override void DisplayField(IVariableLayout layout) => layout.StringVariableField(this);

    }
}
