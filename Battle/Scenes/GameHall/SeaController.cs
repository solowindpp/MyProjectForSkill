using UnityEngine;

namespace NXII.Battle.Scenes.GameHall
{
    public class SeaController : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _openSeaTrigger;
        [SerializeField] private Transform _changeNextSceneTrigger;

        public void PlayOpenSeaAnimation()
        {
            _animator.Play("OpenSea_a");
        }

        public void DestroyOpenSeaTrigger()
        {
            Destroy(_openSeaTrigger.gameObject);
        }
    }
}
