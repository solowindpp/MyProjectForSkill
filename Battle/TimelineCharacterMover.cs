using UnityEngine;

// 将此脚本挂载到带有 CharacterController 的角色对象上
[RequireComponent(typeof(CharacterController))]
public class TimelineCharacterMover : MonoBehaviour
{
    private CharacterController m_Controller;
    private Vector3 m_PreviousPosition;

    public Vector3 TargetPosition;

    void Awake()
    {
        m_Controller = GetComponent<CharacterController>();
        // 初始化位置，防止第一帧出错
        TargetPosition = transform.position;
        m_PreviousPosition = TargetPosition;
    }

    // 使用 LateUpdate 是为了确保 Timeline/Animation 的更新已经完成
    void LateUpdate()
    {
        if (m_PreviousPosition != TargetPosition)
        {
            // 计算本帧需要移动的向量
            Vector3 movement = TargetPosition - m_PreviousPosition;

            // 使用 CharacterController.Move() 来移动
            // 这会处理碰撞和重力（如果你需要的话可以额外加上）
            m_Controller.Move(movement);

            // 更新上一帧的位置
            m_PreviousPosition = TargetPosition;
        }
    }

    // 当 Timeline 结束控制时，最好将当前 Transform 位置同步给 TargetPosition
    // 这样可以避免在 Timeline 播放完毕后位置突变
    void OnDisable()
    {
        // 这个方法在脚本失活时调用，可以用来重置状态
        // 如果你的Timeline是通过Activation Track来控制这个脚本的，这就很有用
        TargetPosition = transform.position;
        m_PreviousPosition = transform.position;
    }
}