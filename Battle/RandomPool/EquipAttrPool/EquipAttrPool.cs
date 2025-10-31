using System;
using System.Collections.Generic;
using System.Linq;
using NXII.Configs;
using QkFramework;

namespace NXII.Battle.RandomPool
{
    namespace NXII.Battle.RandomPool
    {
        /// <summary>
        /// 业务参考实现（几百条配置最佳实践）：
        /// - 线性遍历（冲突优先提前退出）+ Fisher–Yates 随机
        /// - Need 子条件：空/0/空串 => True；否则【命中任一】为 True
        /// - NeedType=1 => 所有Need子条件都True；NeedType=2 => 任一True
        /// - Conflict 子条件：空/0/空串 => False（不冲突）；否则【命中任一】为 True
        /// - 随机抽取时按 ConflictID 动态剔除互斥组合，且不重复
        ///
        /// 对外接口：
        /// 1) Init(IEnumerable<EquipAttr>) —— 初始化
        /// 2) AddItem(EquipAttr) —— 新增单条（保留）
        /// 3) RandAttr(int mainTag, string[] subTags, int quality, int randCount, ISet<int> existingAttrIds = null, Random rng = null) —— 随机挑选
        /// </summary>
        public class EquipAttrPool
        {
            // 全量持有，支持线性遍历
            private readonly List<EquipAttr> _all = new();

            #region 初始化 / 添加

            public void OnInit(IEnumerable<EquipAttr> all)
            {
                _all.Clear();
                if (all == null) return;
                foreach (var a in all)
                    if (a != null)
                        _all.Add(a);
            }

            // 按你的要求保留 AddItem；若你外部仍在用 AddEquipAttr，这里也兼容一下
            public void AddEquipAttr(EquipAttr cfg)
            {
                if (cfg != null) _all.Add(cfg);
            }

            #endregion

            #region 对外随机接口

            /// <summary>
            /// 传入 mainTag / subTags / quality / randCount
            /// 先以 Conflict 优先排除，再做 Need 判定，最后无重复随机返回 ID。
            /// existingAttrIds：已有选中词条ID（可选），用于 ConflictID 剔除。
            /// </summary>
            public List<int> RandAttr(
                int mainTag,
                string[] subTags,
                int quality,
                int randCount,
                ISet<int> existingAttrIds = null,
                Random rng = null)
            {
                QUnity.Logger.Log(
                    $"随机词条, MainTag:{mainTag}, SubTag:{string.Join(",", subTags)}, Quality:{quality}, RandCount:{randCount}, ExistingAttrIds:{(existingAttrIds != null ? String.Join(",", existingAttrIds) : "null")}");

                // 当前纳秒时间戳做种
                rng ??= new Random((int)(DateTime.Now.Ticks % 10000));
                var subSet = NormalizeTagSet(subTags);
                var exist = existingAttrIds != null ? new HashSet<int>(existingAttrIds) : null;

                // 1) 单次线性扫描：冲突优先 -> Need 判定
                var candidates = new List<EquipAttr>(_all.Count);
                for (int i = 0; i < _all.Count; i++)
                {
                    var cfg = _all[i];
                    if (cfg == null) continue;

                    // —— Conflict 优先（空/0/空串 => 不冲突；任一命中 => 冲突）——
                    if (ConflictIdTrue(cfg, exist)) continue; // 与已有组合互斥
                    if (ConflictMainTrue(cfg, mainTag)) continue; // 主标签冲突
                    if (ConflictSubTrue(cfg, subSet)) continue; // 子标签冲突

                    // —— Need 判定（空/0/空串 => True；NeedType 控制 AND/OR）——
                    if (!NeedTrue(cfg, mainTag, subSet, quality)) continue;

                    candidates.Add(cfg);
                }

                QUnity.Logger.Log($"随机词条, 筛选结果:{String.Join(",", candidates.Select(c => c.ID))}");

                // 候选为空/不足
                if (candidates.Count == 0) return new List<int>();
                if (candidates.Count <= randCount) return DedupIds(candidates);

                // 2) Fisher–Yates 洗牌 + 动态 ConflictID 组合剔除 + 去重
                FisherYatesShuffle(candidates, rng);
                var pickedIds = new List<int>(randCount);
                var seenIds = new HashSet<int>(randCount);
                var pickedCfg = new List<EquipAttr>(randCount);

                for (int i = 0; i < candidates.Count && pickedIds.Count < randCount; i++)
                {
                    var c = candidates[i];
                    int id = c.ID;

                    // 与已选组合双向互斥检查（按 ConflictID）
                    if (IsConflictedWithSelected(c, pickedCfg)) continue;
                    // 与外部 existingAttrIds 互斥
                    if (exist != null && ConflictsWithAny(c, exist)) continue;

                    if (!seenIds.Add(id)) continue; // 去重
                    pickedIds.Add(id);
                    pickedCfg.Add(c);
                }

                return pickedIds;
            }

            #endregion

            #region Need 规则

            private static bool NeedTrue(EquipAttr cfg, int mainTag, HashSet<string> subSet, int quality)
            {
                bool m = NeedMainTrue(cfg, mainTag);
                bool s = NeedSubTrue(cfg, subSet);
                bool q = NeedQualityTrue(cfg, quality);

                // NeedType: 1 => AND；2 => OR；其它默认 OR
                return (cfg.NeedType == 1) ? (m && s && q) : (m || s || q);
            }

            // NeedMainTag：空/缺省 => True；包含0 => True；否则入参 mainTag 命中任一 => True
            private static bool NeedMainTrue(EquipAttr cfg, int mainTag)
            {
                var arr = cfg.NeedMainTag;
                if (arr == null || arr.Length == 0) return true;
                if (mainTag == 0) return true;
                for (int i = 0; i < arr.Length; i++)
                {
                    int v = arr[i];
                    if (v == 0) return true;
                    if (v == mainTag) return true;
                }

                return false;
            }

            // NeedSubTag：空/缺省 => True；元素含空串 => True；否则与 subSet 任一相交 => True
            private static bool NeedSubTrue(EquipAttr cfg, HashSet<string> subSet)
            {
                var arr = cfg.NeedSubTag;
                if (arr == null || arr.Length == 0) return true;
                if (subSet == null || subSet.Count == 0) return true; // 入参空 => 视为不限制（True）
                for (int i = 0; i < arr.Length; i++)
                {
                    var s = arr[i];
                    if (string.IsNullOrWhiteSpace(s)) return true;
                    if (subSet.Contains(Norm(s))) return true;
                }

                return false;
            }

            // NeedQuality：空/缺省 => True；包含0 => True；否则与 quality 任一相等 => True
            private static bool NeedQualityTrue(EquipAttr cfg, int quality)
            {
                var arr = cfg.NeedQuality;
                if (arr == null || arr.Length == 0) return true;
                if (quality == 0) return true;
                for (int i = 0; i < arr.Length; i++)
                {
                    int v = arr[i];
                    if (v == 0) return true;
                    if (v == quality) return true;
                }

                return false;
            }

            #endregion

            #region Conflict 规则（空/0/空串 => False：不冲突；命中任一 => True）

            private static bool ConflictMainTrue(EquipAttr cfg, int mainTag)
            {
                var arr = cfg.ConflictMainTag;
                if (arr == null || arr.Length == 0) return false;
                if (mainTag == 0) return false;
                for (int i = 0; i < arr.Length; i++)
                {
                    int v = arr[i];
                    if (v == 0) return false; // 按你的最新口径：0 => 不冲突
                    if (v == mainTag) return true;
                }

                return false;
            }

            private static bool ConflictSubTrue(EquipAttr cfg, HashSet<string> subSet)
            {
                var arr = cfg.ConflictSubTag;
                if (arr == null || arr.Length == 0) return false;
                if (subSet == null || subSet.Count == 0) return false;
                for (int i = 0; i < arr.Length; i++)
                {
                    var s = arr[i];
                    if (string.IsNullOrWhiteSpace(s)) return false; // 空串 => 不冲突
                    if (subSet.Contains(Norm(s))) return true;
                }

                return false;
            }

            private static bool ConflictIdTrue(EquipAttr cfg, ISet<int> exist)
            {
                if (exist == null || exist.Count == 0) return false;
                var arr = cfg.ConflictID;
                if (arr == null || arr.Length == 0) return false;
                for (int i = 0; i < arr.Length; i++)
                {
                    int v = arr[i];
                    if (v == 0) return false; // 0 => 不冲突
                    if (exist.Contains(v)) return true;
                }

                return false;
            }

            // 与“已选集合”双向互斥（按 ConflictID）
            private static bool IsConflictedWithSelected(EquipAttr candidate, List<EquipAttr> picked)
            {
                var cArr = candidate.ConflictID;
                for (int i = 0; i < picked.Count; i++)
                {
                    var p = picked[i];

                    if (cArr != null)
                        for (int k = 0; k < cArr.Length; k++)
                            if (cArr[k] == p.ID)
                                return true;

                    var pArr = p.ConflictID;
                    if (pArr != null)
                        for (int k = 0; k < pArr.Length; k++)
                            if (pArr[k] == candidate.ID)
                                return true;
                }

                return false;
            }

            // 与 existingAttrIds 互斥
            private static bool ConflictsWithAny(EquipAttr candidate, ISet<int> exist)
            {
                var arr = candidate.ConflictID;
                if (arr == null || arr.Length == 0 || exist == null || exist.Count == 0) return false;
                for (int i = 0; i < arr.Length; i++)
                {
                    int v = arr[i];
                    if (v == 0) continue; // 0 忽略
                    if (exist.Contains(v)) return true;
                }

                return false;
            }

            #endregion

            #region 工具

            private static void FisherYatesShuffle<T>(List<T> list, Random rng)
            {
                for (int i = list.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (list[i], list[j]) = (list[j], list[i]);
                }
            }

            private static List<int> DedupIds(List<EquipAttr> list)
            {
                var seen = new HashSet<int>(list.Count);
                var ids = new List<int>(list.Count);
                for (int i = 0; i < list.Count; i++)
                {
                    int id = list[i].ID;
                    if (seen.Add(id)) ids.Add(id);
                }

                return ids;
            }

            private static HashSet<string> NormalizeTagSet(string[] tags)
            {
                var set = new HashSet<string>();
                if (tags == null) return set;
                for (int i = 0; i < tags.Length; i++)
                {
                    var k = Norm(tags[i]);
                    if (k.Length > 0) set.Add(k);
                }

                return set;
            }

            private static string Norm(string s)
                => string.IsNullOrWhiteSpace(s) ? "" : s.Trim().ToLowerInvariant();

            #endregion
        }
    }
}
