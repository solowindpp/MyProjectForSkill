using NXII.Battle.Scenes;
using NXII.Configs;
using NXII.MapEditor;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using QkFramework.Utils;
using UnityEngine;

namespace NXII.Battle.DoorControl
{
    public class EnterDoorControl : MonoBehaviour
    {
        public GameObject Block;
        public GameObject EnterTrigger;
        public GameObject ExitTrigger;

        private GameObject _model; // 模型

        private EnterCheck _enterInfo;

        private Animator _animator;

        private ISpawnGameObject _doorSpawn;
        private ISpawnGameObject _modelSpawn;

        public void OnInit(EnterCheck info, ISpawnGameObject doorSpawn, AreaController areaController)
        {
            if (info == null) return;

            this._enterInfo = info;
            this._doorSpawn = doorSpawn;

            this.Block.transform.position =
                areaController.TransformPosition(this._enterInfo.BlockTransformInfo.Position);
            this.Block.transform.rotation =
                areaController.TransformRotation(this._enterInfo.BlockTransformInfo.Rotation);
            this.Block.transform.localScale = this._enterInfo.BlockTransformInfo.Scale;

            this.EnterTrigger.transform.position =
                areaController.TransformPosition(this._enterInfo.EnterCheckTransform.Position);
            this.EnterTrigger.transform.rotation =
                areaController.TransformRotation(this._enterInfo.EnterCheckTransform.Rotation);
            this.EnterTrigger.transform.localScale = this._enterInfo.EnterCheckTransform.Scale;
            this.EnterTrigger.SetActive(true);

            this.ExitTrigger.transform.position =
                areaController.TransformPosition(this._enterInfo.ExitCheckTransform.Position);
            this.ExitTrigger.transform.rotation =
                areaController.TransformRotation(this._enterInfo.ExitCheckTransform.Rotation);
            this.ExitTrigger.transform.localScale = this._enterInfo.ExitCheckTransform.Scale;
            this.ExitTrigger.SetActive(true);

            var assetConfig = QUnity.That.Get<IMDBSystem>().GetTable<Model>().Rows.Find(c => c.ID == 500001);
            if (assetConfig == null)
            {
                QUnity.Logger.LogError($"EnterDoorControl: Model config not found for ID {500001}");
                return;
            }

            this._modelSpawn = QUnity.That.Get<IReferencePoolSystem>().Spawn(assetConfig.Asset);
            Guard.RequireNotNull(this._modelSpawn);
            this._modelSpawn.Completed += (spawned) =>
            {
                this._model = this._modelSpawn.Go;
                this._model.transform.position =
                    areaController.TransformPosition(this._enterInfo.EnterModelTransformInfo.Position);
                this._model.transform.rotation =
                    areaController.TransformRotation(this._enterInfo.EnterModelTransformInfo.Rotation);
                this._model.transform.localScale = this._enterInfo.EnterModelTransformInfo.Scale;

                this._animator = this._model.GetComponent<Animator>();
                this.OpenDoor();
            };
        }

        public void Restore()
        {
            this._doorSpawn.Restore();
            this._modelSpawn.Restore();
        }

        public void OnAreaStartFight()
        {
            this.EnterTrigger.SetActive(false);
            this.ExitTrigger.SetActive(false);
            this.CloseDoor();
        }

        private void CloseDoor()
        {
            this.Block.SetActive(true);
            this._animator.SetBool("open", false);
        }

        private void OpenDoor()
        {
            this.Block.SetActive(false);
            this._animator.SetBool("open", true);
        }
    }
}
