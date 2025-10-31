using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using QkFramework.Utils;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public class HudController : DisposableObject
    {
        private static HudController _instance;

        public static HudController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new HudController();
                }

                return _instance;
            }
        }

        HudController()
        {
            QUnity.That.Inject(this);
        }

        [Inject] public IUISystem UISystem { get; set; }


        /// <summary>
        /// 世界坐标转UI坐标
        /// </summary>
        /// <param name="worldPosition"></param>
        /// <returns></returns>
        public Vector3 GetScreenPosition(Vector3 worldPosition)
        {
            var myPlayer = BattleGlobal.Instance.MyPlayer;
            var cameraComp = ECSHelper.Instance.CameraStash.Get(myPlayer);

            Vector3 uiPoint = Vector3.zero;
            if (this.UISystem.Canvas.worldCamera != null)
            {
                var viewPoint = cameraComp.cc.MainCamera.WorldToViewportPoint(worldPosition);
                 uiPoint = this.UISystem.Canvas.worldCamera.ViewportToWorldPoint(viewPoint);
            }
            else
            {
                 uiPoint = cameraComp.cc.MainCamera.WorldToScreenPoint(worldPosition);
            }

            return uiPoint;
        }
    }
}
