using System.Collections.Generic;
using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Utils.IO;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取随机数（字符串）多Out")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取随机数（字符串）多Out")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetRandomStrMulOutNode : FlowControlNode
    {
        [SerializeField, ExposeField, DelayedField, GatherPortsCallback, Name("总数量")]
        private int _inputCount = 1;

        [SerializeField, ExposeField, Name("随机数量")]
        private int _outCount = 1;

        [SerializeField, ExposeField, Name("是否可重复")]
        private bool _canDouble = false;

        private AutomaticArray<string> _resultValue = new AutomaticArray<string>(1);
        private List<ValueInput<string>> _inputs = new();
        private FlowOutput _output;
        private AutomaticArray<int> _cache = new(1);

        protected override void RegisterPorts()
        {
            _output = AddFlowOutput("Out");
            AddValueOutput("值", () => _resultValue);

            for (int i = 0; i < this._inputCount; i++)
            {
                var valueInput = AddValueInput<string>(i.ToString());
                this._inputs.Add(valueInput);
            }

            AddFlowInput("In", (f) =>
            {
                if (this._outCount > this._inputCount)
                {
                    QUnity.Logger.LogError(
                        $" GetRandomIntMulOutNode Error: outCount {_outCount} > inputCount {_inputCount} ");
                    return;
                }

                this._resultValue.Clear();
                if (this._canDouble)
                {
                    for (int i = 0; i < this._outCount; i++)
                    {
                        int index = UnityEngine.Random.Range(0, this._outCount);
                        this._resultValue.Add(this._inputs[index].value);
                    }
                }
                else
                {
                    this._cache.Clear();
                    for (int i = 0; i < this._inputCount; i++)
                    {
                        this._cache.Add(i);
                    }

                    for (int i = 0; i < this._outCount; i++)
                    {
                        int v = UnityEngine.Random.Range(0, this._cache.Count);
                        int index = this._cache[v];
                        this._resultValue.Add(this._inputs[index].value);
                        this._cache.RemoveAt(v);
                    }
                }

                f.Call(_output);
            });
        }
    }
}
