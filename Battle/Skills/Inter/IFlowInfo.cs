using System;

namespace NXII.Battle
{
    public interface IFlowInfo
    {
        Action OnInit { get; set; }
        Action OnStart { get; set; }
        Action OnEnd { get; set; }
        Action OnUpdate { get; set; }
        Action OnPause { get; set; }
        Action OnResume { get; set; }
        Action OnBeforeDestroy { get; set; }

        #region Timeline Events

        Action<string, float> OnStartFlowNodeClip { get; set; }
        Action<string> OnUpdateFlowNodeClip { get; set; }
        Action<string> OnStopFlowNodeClip { get; set; }

        #endregion

        void Release();
    }
}
