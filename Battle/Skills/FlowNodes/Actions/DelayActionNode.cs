using System;
using System.Collections;
using UnityEngine;
using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("延迟执行")]
    [Category("QUnity/Skill/Control")]
    [Description("延迟执行")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ControlColor)]
    public class DelayActionNode : FlowControlNode
    {
        private ValueInput<float> _interval;
        private ValueInput<int> _count;
        private ValueInput<float> _firstDelayTime;

        private FlowOutput _out;
        private FlowOutput _done;

        private int _index = 0;
        private Coroutine _delayCoroutine;

        protected override void RegisterPorts()
        {
            _out = AddFlowOutput("Out");
            _done = AddFlowOutput("Done");
            _count = AddValueInput<int>("Do Number");
            _firstDelayTime = AddValueInput<float>("First Delay Time");
            _interval = AddValueInput<float>("Interval");

            AddValueOutput("Index", () => this._index);
            AddFlowInput("In", (f) =>
            {
                // 停止之前的协程（如果存在）
                if (_delayCoroutine != null)
                {
                    StopCoroutine(_delayCoroutine);
                    _delayCoroutine = null;
                }

                float firstDelay = this._firstDelayTime.value;
                if (firstDelay == 0)
                {
                    _delayCoroutine = StartCoroutine(this.Do(f));
                    this._index = 0;
                    f.Call(_out);
                }
                else
                {
                    _delayCoroutine = StartCoroutine(this.DoWithFirstDelay(f, firstDelay));
                }
            });

            AddFlowInput("Break", (f) =>
            {
                if (_delayCoroutine != null)
                {
                    StopCoroutine(_delayCoroutine);
                    _delayCoroutine = null;
                }
            });
        }


        private IEnumerator DoWithFirstDelay(Flow f, float firstDelay)
        {
            yield return new WaitForSeconds(firstDelay);
            _delayCoroutine = StartCoroutine(this.Do(f));
            this._index = 0;
            f.Call(_out);
        }

        private IEnumerator Do(Flow f)
        {
            int count = this._count.value;
            if (count == 0) yield break;
            if (count == 1)
            {
                //只执行一次的话 无需 for 循环处理
                this._index = 0;
                f.Call(_out);
            }
            else
            {
                for (int i = 1; i < this._count.value; i++)
                {
                    yield return new WaitForSeconds(this._interval.value);
                    this._index = i;
                    f.Call(_out);
                }
            }

            f.Call(_done);
            _delayCoroutine = null;
        }


        public override void OnGraphDissable()
        {
            if (_delayCoroutine != null)
            {
                StopCoroutine(_delayCoroutine);
                _delayCoroutine = null;
            }
        }
    }
}
