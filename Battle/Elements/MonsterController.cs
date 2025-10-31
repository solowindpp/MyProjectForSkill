using Cysharp.Threading.Tasks;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using QkFramework.Utils;
using UnityEngine;

namespace NXII.Battle
{
    public class MonsterController : SingletonClass<MonsterController>
    {
        // [Inject] public IReferencePoolSystem PoolSystem { get; set; }
        //
        // public async UniTask<GameObject> GetMonster(int monsterId)
        // {
        //     string asset = $"Avatar/Monster/Monster_22001.prefab";
        //     
        //     var spawn = await PoolSystem.SpawnAsync(asset);
        //     Guard.RequireNotNull(spawn, $"不存在的buff资源：{asset}");
        //     return spawn.Go;
        // }
    }
}