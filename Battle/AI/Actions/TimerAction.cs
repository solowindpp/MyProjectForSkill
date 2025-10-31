using NodeCanvas.Framework;
using NXII.Battle;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("计时器")]
    [Category("QUnity")]
    public class TimerAction : BaseActionTask
    {
        public BBParameter<float> SetTime;

        private float _lastTime;

        protected override string info => "计时器";

        protected override void OnExecute()
        {
            _lastTime = this.ownerSystemElapsedTime;
        }

        protected override void OnUpdate()
        {
            if (this.ownerSystemElapsedTime - _lastTime >= SetTime.value)
            {
                EndAction();
            }
        }

        protected override void OnStop()
        {
            _lastTime = 0;
        }
    }
}