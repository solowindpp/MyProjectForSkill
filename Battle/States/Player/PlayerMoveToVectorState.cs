using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Cmds;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Cmd;
using QkFramework.Injection;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle.States
{
    /// <summary>
    ///  Walk & Run状态
    /// </summary>
    public class PlayerMoveToVectorState : PlayerBaseState
    {
        public override int StateType => EStates.PlayerMoveToState;
        private Vector3 _targetPosition;      // 目标坐标
        private float _moveTime;            // 移动总时长
        private float _endTime;             // 结束移动的时间
        private bool _isRun;                // 播放walk或run动画

        private bool _isFinishedMove;       // 是否完成移动

        private NavMeshPath _currentPath;
        private float _moveSpeed = 0f;
        private int _currentCornerIndex = 0;

        private Stash<AnimatorComponent> _animatorStash;
        private Stash<RotationComponent> _rotationStash;
        private float _rotationSpeed = 10f; // [新增] 旋转速度（可以调整）

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            this.Entity = element.Entity;

            // 从黑板读取参数
            _targetPosition = Blackboard.Get<Vector3>("targetPosition", Vector3.zero);
            _moveTime = Blackboard.Get<float>("moveTime", 0.0f);
            _isRun = Blackboard.Get<bool>("isRun", false);

            // 关键的除零保护
            if (_moveTime <= 0.01f)
            {
                QUnity.Logger.LogError($"Entity:{this.Entity.Id} MoveTime 为 0 或过小，无法开始移动。");
                _isFinishedMove = true;
                // 可以在这里直接切换到Idle状态，或者瞬移
                this.StopMoveOnError(true); // 传入一个参数表示是否瞬移
                return;
            }

            this._animatorStash = World.Default.GetStash<AnimatorComponent>();
            this._rotationStash = World.Default.GetStash<RotationComponent>();

            _endTime = Time.time + _moveTime;
            _isFinishedMove = false;
            _currentPath = new NavMeshPath();

            // 检查StartMove的返回值
            if (!this.StartMoveToTargetOverTime())
            {
                // 如果启动失败（例如找不到路径）
                this.StopMoveOnError(true); // 瞬移到目标点
                return;
            }

            if (this.Entity.IsAlive() && this._animatorStash.Has(this.Entity))
            {
                var anim = _isRun ? "Run_A" : "Walk_A";
                var animatorComp = this._animatorStash.Get(this.Entity);
                animatorComp.controller.PlayAnimation(anim);
            }
        }

        public override void Update(IFsmElement element)
        {
            base.Update(element);

            // [新增] 检查移动时间是否结束
            if (Time.time >= _endTime && !_isFinishedMove)
            {
                QUnity.Logger.Log($"Entity:{this.Entity.Id} 移动时间已到，强制停止。");
                // 即使时间到了，我们也可能希望玩家瞬移到最终位置
                this.StopMoveOnError(true);
            }

            // 如果已完成，则不应再更新导航
            if (_isFinishedMove)
            {
                // 可以在这里触发状态切换，例如切换到Idle
                element.Hsm.ChangeStateForce(EStates.IDLE);
                return;
            }

            // 更新导航移动
            this.UpdateNavigation(element);
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return false;
        }

        // 更新导航移动
        private void UpdateNavigation(IFsmElement element)
        {
            // 已经完成了移动
            if (this._isFinishedMove)
                return;

            // 检查实体是否存在且存活
            if (this.Entity == null || !this.Entity.IsAlive())
            {
                _isFinishedMove = true; // 实体没了，停止
                return;
            }

            // 使用PlayerMoveToTarget方法进行导航
            Vector3 nextMotion;

            bool result = this.GetNextMotion(
                Time.deltaTime,
                out nextMotion
            );

            // 如果导航成功，应用移动
            if (result)
            {
                // 应用移动
                this.Move(element, nextMotion);
            }
            else if (_isFinishedMove) // [新增] 检查是否是GetNextMotion内部设置的完成
            {
                // 移动正常完成
                QUnity.Logger.Log($"Entity:{this.Entity.Id} 已到达目标点。");
            }
            else
            {
                // 导航失败（例如路径中途失效，但GetNextMotion还没标记完成）
                this.StopMoveOnError(true); // 瞬移
            }
        }

        public override void Exit(IFsmElement element)
        {
            // 重置状态，确保下次进入时干净
            this._currentPath = null;
            this._isFinishedMove = true;
            this._moveSpeed = 0f;

            base.Exit(element);
        }

        //-----------------------------------------------------------------------------------------
        private void Move(IFsmElement element, Vector3 nextMotion)
        {
            // --- 1. 动画逻辑 (不变) ---
            // var anim = _isRun ? "Run_A" : "Walk_A";
            // var lastState = element.Hsm.LastState();
            // var animatorComp = this._animatorStash.Get(element.Entity);
            // if (lastState != null && lastState.StateType == EStates.IDLE)
            // {
            //     animatorComp.controller.PlayAnimation(anim);
            // }
            // else
            // {
            //     animatorComp.controller.PlayAnimation(anim, 0.2f);
            // }

            // --- 2. 旋转逻辑 [新增] ---

            // 获取要看向的方向（忽略Y轴）
            Vector3 lookDirection = nextMotion;
            lookDirection.y = 0;

            // 只有在有明显水平移动时才进行旋转
            // 使用 sqrMagnitude 避免开方，效率更高
            if (lookDirection.sqrMagnitude > 0.001f)
            {
                // 获取当前的旋转组件
                // (假设组件名为 RotationComponent，并且有一个 Quaternion 字段叫 rotation)
                ref var rotationComp = ref this._rotationStash.Get(this.Entity);

                // 计算目标旋转
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

                // 使用 Slerp (球面线性插值) 平滑地转向目标
                rotationComp.rotation = Quaternion.Slerp(
                    rotationComp.rotation,
                    targetRotation,
                    Time.deltaTime * _rotationSpeed
                );
            }

            // QUnity.Logger.Log($"Entity:{this.Entity.Id} Move: {nextMotion}");

            // --- 3. 位置移动逻辑 (不变) ---
            var comp = ECSHelper.Instance.ViewStash.Get(this.Entity);
            (comp.View as Player).Move(nextMotion);
        }

        private void StopMoveOnError(bool teleportToTarget)
        {
            this._isFinishedMove = true;
            this._moveSpeed = 0f;

            if (teleportToTarget && this.Entity != null && this.Entity.IsAlive())
            {
                // 直接将玩家移动到目标点
                ref var selfPositionComp = ref ECSHelper.Instance.PositionStash.Get(this.Entity);
                selfPositionComp.position = _targetPosition;
            }
        }

        // 您需要一个方法来启动这个过程
        private bool StartMoveToTargetOverTime()
        {
            // 0. 获取当前位置
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(this.Entity);
            Vector3 startPosition = selfPositionComp.position;

            // 1. 计算路径
            NavMeshPath path = this._currentPath; // [修正] 复用成员变量
            int areaMask = NavMesh.AllAreas;
            Vector3 actualTarget = this._targetPosition;

            if (NavMesh.SamplePosition(this._targetPosition, out var hit, 5f, areaMask))
            {
                actualTarget = hit.position;
                // 更新目标点为NavMesh上的有效点
                this._targetPosition = actualTarget;

                if (!NavMesh.CalculatePath(startPosition, actualTarget, areaMask, path) || path.status != NavMeshPathStatus.PathComplete)
                {
                    QUnity.Logger.LogError($"Entity:{this.Entity.Id}无法计算到目标点的完整路径。");
                    return false;
                }
            }
            else
            {
                QUnity.Logger.LogError($"Entity:{this.Entity.Id}目标点{this._targetPosition}不在NavMesh上。");
                return false;
            }

            // 2. 计算总路程
            float totalLength = GetPathTotalLength(path);
            // 已经很近了
            if (totalLength <= 0.1f)
            {
                // 距离近，直接标记完成，直接标记完成
                QUnity.Logger.Log($"Entity:{this.Entity.Id}目标点{this._targetPosition}距离过近，认为已到达。");
                _isFinishedMove = true;
                return true;
            }

            // 3. 计算并存储速度 (此时 _moveTime 已经确保 > 0)
            this._moveSpeed = totalLength / this._moveTime;

            // 4. 存储状态
            this._currentCornerIndex = 1; // 路径的[0]是起始点，我们从[1]开始
            this._isFinishedMove = false;

            return true;
        }

        // 这个方法在每帧调用，以获取 'nextMotion'
        public bool GetNextMotion(float deltaTime, out Vector3 nextMotion)
        {
            nextMotion = Vector3.zero;

            // 检查逻辑反了
            if (this._isFinishedMove || this._currentPath == null || this._currentCornerIndex >= this._currentPath.corners.Length)
            {
                this._isFinishedMove = true;
                return false;
            }

            // 1. 获取当前位置和目标拐点
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(this.Entity);
            Vector3 currentPosition = selfPositionComp.position;
            Vector3 targetCorner = _currentPath.corners[_currentCornerIndex];

            // 2. 计算本帧的移动能力
            float moveDistanceThisFrame = this._moveSpeed * deltaTime;

            // 3. 计算到目标拐点的向量和距离
            Vector3 directionToCorner = (targetCorner - currentPosition);
            // 避免Y轴影响距离和方向计算，如果角色只应在XZ平面移动
            directionToCorner.y = 0;
            float distanceToCorner = directionToCorner.magnitude;

            // 修复一个潜在的 distanceToCorner 为 0 导致的NaN问题
            if (distanceToCorner <= 0.001f)
            {
                // 我们已经在拐点上了，直接尝试下一个
                _currentCornerIndex++;
                if (_currentCornerIndex >= _currentPath.corners.Length)
                {
                    this._isFinishedMove = true; // 到达了最后一个点
                    return true; // 这是最后一次移动（移动量为0）
                }
                // 递归或在循环中处理，这里简单地在下一帧处理
                return true; // 本帧移动为0，下一帧将处理下一个拐点
            }


            // 4. 核心逻辑：处理“过冲”
            if (moveDistanceThisFrame >= distanceToCorner)
            {
                // 本帧可以到达或超过当前拐点

                // 我们还有多少移动力 "剩余"
                float remainingMoveDistance = moveDistanceThisFrame - distanceToCorner;

                // 移动到当前拐点
                nextMotion = directionToCorner;

                // 目标切换到下一个拐点
                _currentCornerIndex++;
                if (_currentCornerIndex >= _currentPath.corners.Length)
                {
                    // 到达了最后一个点，停止
                    this._isFinishedMove = true;
                    return true; // 这是最后一次移动
                }

                // (高级) 将剩余的移动力应用到下一个路径段
                Vector3 nextTargetCorner = _currentPath.corners[_currentCornerIndex];
                Vector3 nextDirection = (nextTargetCorner - targetCorner);
                nextDirection.y = 0; // 同样平坦化
                nextDirection.Normalize(); // 需要归一化

                nextMotion += nextDirection * remainingMoveDistance;
            }
            else
            {
                // 本帧无法到达拐点，正常朝向它移动
                nextMotion = directionToCorner.normalized * moveDistanceThisFrame;
            }

            return true;
        }

        private float GetPathTotalLength(NavMeshPath path)
        {
            if (path == null || path.corners.Length < 2)
            {
                return 0f;
            }

            float totalLength = 0f;
            for (int i = 0; i < path.corners.Length - 1; i++)
            {
                // 最好在XZ平面上计算距离，忽略Y轴，除非您需要3D寻路
                Vector3 a = path.corners[i];
                Vector3 b = path.corners[i + 1];
                a.y = 0;
                b.y = 0;
                totalLength += Vector3.Distance(a, b);
            }
            return totalLength;
        }
    }
}