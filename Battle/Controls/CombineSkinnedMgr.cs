using UnityEngine;
using System.Collections.Generic;
using QkFramework;
using System.Linq;
using System.Threading.Tasks;

namespace NXII.Battle.Controls
{
    public class UCombineSkinnedMgr
    {
        /// <summary>
        /// Only for merge materials.
        /// </summary>
        private const int COMBINE_TEXTURE_MAX = 512;
        private const string COMBINE_DIFFUSE_TEXTURE = "_MainTex";

        /// <summary>
        /// Combine SkinnedMeshRenderers together and share one skeleton.
        /// Merge materials will reduce the drawcalls, but it will increase the size of memory.
        ///
        /// skeleton是一个只带transfrom的prefab，很形象，就是一个骨架。
        /// meshes 是各个身体部件上的SkinnedMeshRenderer组件。
        /// 因为最终要合并，所以并不用把各部件的骨头设置父节点成骨架。
        /// 然而武器就不一样了，武器并不参与合并，所以还是要设置父节点。
        /// </summary>
        /// <param name="skeleton">combine meshes to this skeleton(a gameobject)</param>
        /// <param name="meshes">meshes need to be merged</param>
        /// <param name="renderingLayerMask"></param>
        /// <param name="combine">merge materials or not</param>
        public void CombineObject (GameObject skeleton, List<SkinnedMeshRenderer> meshes, uint renderingLayerMask, bool combine = false)
        {
            // Fetch all bones of the skeleton
            // transforms是骨架上所有的transform组件的List
            List<Transform> transforms = new List<Transform>();
            transforms.AddRange(skeleton.GetComponentsInChildren<Transform>(true));

            // 创建骨骼名称映射字典，用于快速查找
            Dictionary<string, Transform> boneMap = new Dictionary<string, Transform>();
            foreach(Transform t in transforms)
            {
                if (!boneMap.ContainsKey(t.name)) boneMap.Add(t.name, t);
            }

            // the list of materials
            // materials是所有身体部件上的所有Material组成的List
            List<Material> materials = new List<Material>();
            // the list of meshes
            // combineInstances是所有身体部件上所有的mesh组成的List
            List<CombineInstance> combineInstances = new List<CombineInstance>();
            //the list of bones
            List<Transform> bones = new List<Transform>();

            // 用于保存bindposes和boneWeights
            List<Matrix4x4> bindposes = new List<Matrix4x4>();
            List<BoneWeight> boneWeights = new List<BoneWeight>();

            // Below informations only are used for merge materilas(bool combine = true)
            List<Vector2[]> oldUV = null;
            Material newMaterial = null;
            Texture2D newDiffuseTex = null;

            // 记录顶点偏移量，用于boneWeight处理
            int vertexOffset = 0;

            // Collect information from meshes
            // 这里分别把所有Material，Mesh，Transform(骨头)保存到对应的List
            for (int i = 0; i < meshes.Count; i++)
            {
                SkinnedMeshRenderer smr = meshes[i];
                // Collect materials
                materials.AddRange(smr.materials);

                // 收集并处理骨骼映射
                Dictionary<int, int> boneIndexMap = new Dictionary<int, int>();
                for (int j = 0; j < smr.bones.Length; j++)
                {
                    if(boneMap.TryGetValue(smr.bones[j].name, out Transform bone))
                    {
                        // 将原始骨骼索引映射到新的骨骼列表索引
                        boneIndexMap[j] = bones.Count;
                        bones.Add(bone);

                        // 收集bindposes (需要考虑原始bindposes的顺序与骨骼顺序一致)
                        bindposes.Add(smr.sharedMesh.bindposes[j]);
                    }
                    else
                    {
                        QUnity.Logger.LogError($"找不到骨骼: {smr.bones[j].name}");
                    }
                }

                // 收集并调整boneWeights
                BoneWeight[] meshBoneWeights = smr.sharedMesh.boneWeights;
                for (int w = 0; w < meshBoneWeights.Length; w++)
                {
                    BoneWeight bw = meshBoneWeights[w];

                    // 重新映射骨骼索引
                    if (bw.weight0 > 0 && boneIndexMap.ContainsKey(bw.boneIndex0))
                        bw.boneIndex0 = boneIndexMap[bw.boneIndex0];
                    if (bw.weight1 > 0 && boneIndexMap.ContainsKey(bw.boneIndex1))
                        bw.boneIndex1 = boneIndexMap[bw.boneIndex1];
                    if (bw.weight2 > 0 && boneIndexMap.ContainsKey(bw.boneIndex2))
                        bw.boneIndex2 = boneIndexMap[bw.boneIndex2];
                    if (bw.weight3 > 0 && boneIndexMap.ContainsKey(bw.boneIndex3))
                        bw.boneIndex3 = boneIndexMap[bw.boneIndex3];

                    boneWeights.Add(bw);
                }

                // Collect meshes
                for (int sub = 0; sub < smr.sharedMesh.subMeshCount; sub++)
                {
                    CombineInstance ci = new CombineInstance();
                    ci.mesh = smr.sharedMesh;
                    ci.subMeshIndex = sub;
                    combineInstances.Add(ci);
                }

                // 更新顶点偏移量
                vertexOffset += smr.sharedMesh.vertexCount;
            }

            // merge materials
            // Material合并，主要是处理贴图和其UV
            if (combine)
            {
                // newMaterial = materials[0];
                newMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                oldUV = new List<Vector2[]>();
                // merge the texture
                // 合并贴图（从收集的各Material中取）
                // Textures是所有贴图组成的列表
                List<Texture2D> Textures = new List<Texture2D>();
                for (int i = 0; i < materials.Count; i++)
                {
                    Textures.Add(materials[i].GetTexture(COMBINE_DIFFUSE_TEXTURE) as Texture2D);
                }
                //所有贴图合并到newDiffuseTex这张大贴图上
                newDiffuseTex = new Texture2D(COMBINE_TEXTURE_MAX, COMBINE_TEXTURE_MAX, TextureFormat.RGBA32, true);
                Rect[] uvs = newDiffuseTex.PackTextures(Textures.ToArray(), 0);
                newMaterial.mainTexture = newDiffuseTex;
                // reset uv
                // 根据原来单个上的uv算出合并后的uv，uva是单个的，uvb是合并后的。
                // uva取自combineInstances[j].mesh.uv
                // 用oldUV保存uva。为什么要保存uva？它不是单个吗？先跳过往下看
                // 计算好uvb赋值到到combineInstances[j].mesh.uv
                Vector2[] uva, uvb;
                for (int j = 0; j < combineInstances.Count; j++)
                {
                    //uva = (Vector2[])(combineInstances[j].mesh.uv);
                    uva = combineInstances[j].mesh.uv;
                    uvb = new Vector2[uva.Length];
                    for (int k = 0; k < uva.Length; k++)
                    {
                        uvb[k] = new Vector2((uva[k].x * uvs[j].width) + uvs[j].x, (uva[k].y * uvs[j].height) + uvs[j].y);
                    }
                    //oldUV.Add(combineInstances[j].mesh.uv);
                    oldUV.Add(uva);
                    combineInstances[j].mesh.uv = uvb;
                }
            }

            // Create a new SkinnedMeshRenderer
            SkinnedMeshRenderer oldSkinned = skeleton.GetComponent<SkinnedMeshRenderer>();
            if (oldSkinned != null)
            {
                GameObject.DestroyImmediate(oldSkinned);
            }
            SkinnedMeshRenderer r = skeleton.AddComponent<SkinnedMeshRenderer>();
            r.renderingLayerMask = renderingLayerMask;
            r.sharedMesh = new Mesh();

            // 设置索引格式为UInt32以支持更多顶点
            r.sharedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

            // 设置骨骼数据
            r.bones = bones.ToArray();

            // 尝试设置根骨骼（如果有）
            Transform rootBone = skeleton.transform.Find("Root");
            if (rootBone != null)
                r.rootBone = rootBone;
            else if (bones.Count > 0)
                r.rootBone = bones[0]; // 使用第一个骨骼作为根骨骼

            // Combine meshes
            r.sharedMesh.CombineMeshes(combineInstances.ToArray(), combine, false);

            // 设置bindposes和boneWeights
            r.sharedMesh.bindposes = bindposes.ToArray();
            r.sharedMesh.boneWeights = boneWeights.ToArray();

            // 重新计算边界，确保模型可见
            r.sharedMesh.RecalculateBounds();

            // 确保本地边界足够大
            r.localBounds = new Bounds(Vector3.zero, Vector3.one * 10f);

            if (combine)
            {
                QUnity.Logger.Log("combine " + combine);
                // r.material = newMaterial;
                for (int i = 0; i < combineInstances.Count; i++)
                {
                    // 这为什么要用oldUV，这不是保存的uva吗？它是单个的uv呀？
                    // 原因在于，这行代码其实并不影响显示，影响显示的是在Mesh合并前的uv。
                    // 这行的意义在于合并后，又要换部件时，在新的合并过程中找到正确的单个uv。
                    // 也是oldUV存在的意义。
                    combineInstances[i].mesh.uv = oldUV[i];
                    r.material = newMaterial;
                }
            }
            else
            {
                QUnity.Logger.Log("combine " + combine);
                r.materials = materials.ToArray();
            }

            // 添加调试信息
            QUnity.Logger.Log($"合批后网格 - 顶点数: {r.sharedMesh.vertexCount}, 三角形数: {r.sharedMesh.triangles.Length/3}");
            QUnity.Logger.Log($"骨骼数量: {r.bones.Length}, 材质数量: {r.materials.Length}");
            QUnity.Logger.Log($"Bounds: {r.bounds}, LocalBounds: {r.localBounds}");
        }
    }
}
