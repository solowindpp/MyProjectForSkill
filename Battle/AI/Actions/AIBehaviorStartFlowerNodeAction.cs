using System;
using System.Collections;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("触发FlowerNode节点")]
    [Category("QUnity")]
    public class AIBehaviorStartFlowerNodeAction : BaseActionTask
    {
        public string Key = Guid.NewGuid().ToString();

        public BBParameter<float> TimeThreshold = 5f;

        private Coroutine _waitCoroutine;
        private Action _callback;

        protected override string info => "触发FlowerNode节点";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!self.IsAlive())
            {
                this.EndAction(false);
                return;
            }

            _callback = Success;
            this.ownerSystem.SendEvent<(string, Action)>(SkillDefine.OnAIBehaviorAction, (this.Key, _callback), this);
            _waitCoroutine = QUnity.Mono.StartCoroutine(WaitForTimeThreshold());
        }

        private void Success()
        {
            Debug.LogError("AIFlowerNode success, key: " + Key);
            this.EndAction(true);
        }

        protected override void OnStop()
        {
            if (_waitCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(_waitCoroutine);
                _waitCoroutine = null;
            }
        }

        private IEnumerator WaitForTimeThreshold()
        {
            yield return new WaitForSeconds(TimeThreshold.value);

            QUnity.Logger.LogError($"AIFlowerNode timeout, key: {Key}");
            this.EndAction(false);
        }
    }
}
