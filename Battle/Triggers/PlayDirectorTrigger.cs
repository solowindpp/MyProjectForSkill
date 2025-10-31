using Mirror;
using UnityEngine;
using UnityEngine.Playables;

namespace NXII.Battle
{
    public class PlayDirectorTrigger : MonoBehaviour
    {
        public PlayableDirector Director;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.IsMy()) return;
            if (!NetworkClient.ready)
            {
                NetworkClient.Ready();
            }

            if (Director == null) return;

            Director.Play();
        }
    }
}