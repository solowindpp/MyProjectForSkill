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
    public class ExitDoorControl : MonoBehaviour
    {
        public GameObject Block;
        public GameObject Trigger;

        private GameObject _model;

        private GateInfo _gateInfo;

        private SelectAreaTrigger _selectAreaTrigger;
        private Animator _animator;

        private ISpawnGameObject _doorSpawn;
        private ISpawnGameObject _modelSpawn;

        public void OnInit(GateInfo info, ISpawnGameObject doorSpawn, AreaController areaController)
        {
            if (info == null) return;

            this._gateInfo = info;
            this._doorSpawn = doorSpawn;

            this.Block.transform.position =
                areaController.TransformPosition(this._gateInfo.BlockTransformInfo.Position);
            this.Block.transform.rotation =
                areaController.TransformRotation(this._gateInfo.BlockTransformInfo.Rotation);
            this.Block.transform.localScale = this._gateInfo.BlockTransformInfo.Scale;

            this.Trigger.transform.position =
                areaController.TransformPosition(this._gateInfo.TriggerTransformInfo.Position);
            this.Trigger.transform.rotation =
                areaController.TransformRotation(this._gateInfo.TriggerTransformInfo.Rotation);
            this.Trigger.transform.localScale = this._gateInfo.TriggerTransformInfo.Scale;
            this._selectAreaTrigger = this.Trigger.GetComponent<SelectAreaTrigger>();
            this._selectAreaTrigger.SetAreaId(this._gateInfo.GetNextAreaId());

            this.Trigger.SetActive(false);

            var assetConfig = QUnity.That.Get<IMDBSystem>().GetTable<Model>().Rows.Find(c => c.ID == info.GateModelID);
            if (assetConfig == null)
            {
                QUnity.Logger.LogError($"ExitDoorControl: Model config not found for ID {info.GateModelID}");
                return;
            }

            this._modelSpawn = QUnity.That.Get<IReferencePoolSystem>().Spawn(assetConfig.Asset);
            Guard.RequireNotNull(this._modelSpawn);
            this._modelSpawn.Completed += (spawned) =>
            {
                this._model = this._modelSpawn.Go;
                this._model.transform.position =
                    areaController.TransformPosition(this._gateInfo.GateModelTransformInfo.Position);
                this._model.transform.rotation =
                    areaController.TransformRotation(this._gateInfo.GateModelTransformInfo.Rotation);
                this._model.transform.localScale = this._gateInfo.GateModelTransformInfo.Scale;

                this._animator = this._model.GetComponent<Animator>();
                this.CloseDoor();
            };
        }

        public void Restore()
        {
            this._doorSpawn.Restore();
            this._modelSpawn.Restore();
        }

        public void CanBeSelected()
        {
            this.Trigger.SetActive(true);
        }

        public void OnBeSelected(int selectedAreaId)
        {
            this.Trigger.SetActive(false);
            if (selectedAreaId == this._gateInfo.GetNextAreaId())
            {
                this.OpenDoor();
            }
            else
            {
                this.CloseDoor();
            }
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