using System.Collections.Generic;
using Mirror;
using NXII.Configs;
using NXII.UI.BattleLobby;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.UI;
using UnityEngine;

namespace NXII.Battle.Scenes.GameHall
{
    public class GameHall : NetworkBehaviour
    {
        [SyncVar] public bool isOpenSea;

        private static GameHall _instance;
        public static GameHall Instance => _instance;

        private IUISystem _uiSystem;
        public SeaController seaController;

        public GameObject DropPoints;

        private void Awake()
        {
            _instance = this;
        }

        public override void OnStartClient()
        {
            _uiSystem = QUnity.That.Get<IUISystem>();
            _uiSystem.Open<BattleLobbyUIView>();

            if (isOpenSea)
            {
                seaController.DestroyOpenSeaTrigger();
            }
        }

        [Server]
        public void OpenSea()
        {
            if (isOpenSea) return;
            isOpenSea = true;
            seaController.PlayOpenSeaAnimation();
            RpcDestroyOpenSeaTrigger();
        }

        [ClientRpc]
        public void RpcDestroyOpenSeaTrigger()
        {
            seaController.DestroyOpenSeaTrigger();
        }

        public List<Vector3> GetStartDropPoints()
        {
            var dropPoints = new List<Vector3>();
            for (int i = 0; i < DropPoints.transform.childCount; i++)
            {
                var dropPoint = DropPoints.transform.GetChild(i);
                dropPoints.Add(dropPoint.position);
            }
            return dropPoints;
        }
    }
}