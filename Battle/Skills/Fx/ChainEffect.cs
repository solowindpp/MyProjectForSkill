using System;
using UnityEngine;

namespace NoHotFix
{
    /// <summary>
    /// 锁链特效控制器
    /// </summary>
    public class ChainEffect : MonoBehaviour
    {
        [Header("Prefabs")] public GameObject beamLineRendererPrefab; //Put a prefab with a line renderer onto here.
        public GameObject beamStartPrefab; //This is a prefab that is put at the start of the beam.
        public GameObject beamEndPrefab; //Prefab put at end of beam.

        private GameObject beamStart;
        private GameObject beamEnd;
        private GameObject beam;
        private LineRenderer line;
        private float beamLength = 1; //Ingame beam length
        private new BoxCollider collider;
        
        
        
        [Header("Beam Options")] public float
            textureScrollSpeed = 0f; //How fast the texture scrolls along the beam, can be negative or positive.

        public float
            textureLengthScale =
                1f; //Set this to the horizontal length of your texture relative to the vertical. Example: if texture is 200 pixels in height and 600 in length, set this to 3

        [Header("Width Pulse Options")] public float widthMultiplier = 1.5f;
        private float customWidth;
        private float originalWidth;
        private float lerpValue = 0.0f;
        public float pulseSpeed = 1.0f;
        private bool pulseExpanding = true;
        private Vector3 _direction = Vector3.forward;
        void Start()
        {
            SpawnBeam();
            originalWidth = line.startWidth;
            customWidth = originalWidth * widthMultiplier;
            this.collider = this.GetComponent<BoxCollider>();
        }

        
        void FixedUpdate()
        {
            if (beam)
            {
                line.SetPosition(0, transform.position);
                Vector3 end = transform.position + (_direction * beamLength);
                line.SetPosition(1, end);
                beamStart.transform.position = transform.position;
                beamStart.transform.LookAt(end);
                beamEnd.transform.position = end;
                beamEnd.transform.LookAt(beamStart.transform.position);
                float distance = Vector3.Distance(transform.position, end);
                line.material.mainTextureScale =
                    new Vector2(distance / textureLengthScale,
                        1); //This sets the scale of the texture so it doesn't look stretched
                line.material.mainTextureOffset -=
                    new Vector2(Time.deltaTime * textureScrollSpeed,
                        0); //This scrolls the texture along the beam if not set to 0
            }

            // Pulse the width of the beam
            if (pulseExpanding)
            {
                lerpValue += Time.deltaTime * pulseSpeed;
            }
            else
            {
                lerpValue -= Time.deltaTime * pulseSpeed;
            }

            if (lerpValue >= 1.0f)
            {
                pulseExpanding = false;
                lerpValue = 1.0f;
            }
            else if (lerpValue <= 0.0f)
            {
                pulseExpanding = true;
                lerpValue = 0.0f;
            }

            float currentWidth = Mathf.Lerp(originalWidth, customWidth, Mathf.Sin(lerpValue * Mathf.PI));

            line.startWidth = currentWidth;
            line.endWidth = currentWidth;
        }

        /// <summary>
        /// 设置锁链 起点 终点
        /// </summary>
        /// <param name="length"></param>
        public void Set(Vector3 startPos,Vector3 endPos)
        {
            float length=Vector3.Distance(startPos,endPos);
            this._direction = (endPos - startPos).normalized;
            beamLength = length;
            this.transform.position = startPos;
            if (this.collider != null)
            {
                var size = this.collider.size;
                this.collider.size=new Vector3(size.x, size.y, length);
                var center = this.collider.center;
                this.collider.center=new Vector3(center.x, center.y, length / 2f);
            }
        }

        private void OnDisable()
        {
            if (line != null)
            {
                line.SetPosition(0, Vector3.zero);
                line.SetPosition(1, Vector3.zero);
            }
        }

        public void SpawnBeam()
        {
            if (beamLineRendererPrefab)
            {
                beam = Instantiate(beamLineRendererPrefab);
                beam.transform.position = transform.position;
                beam.transform.parent = transform;
                beam.transform.rotation = transform.rotation;

                line = beam.GetComponent<LineRenderer>();
                line.useWorldSpace = true;

#if UNITY_5_5_OR_NEWER
                line.positionCount = 2;
#else
			line.SetVertexCount(2);
#endif

                beamStart = beamStartPrefab ? Instantiate(beamStartPrefab, beam.transform) : null;
                beamEnd = beamEndPrefab ? Instantiate(beamEndPrefab, beam.transform) : null;
            }
            else
            {
                Debug.LogError(
                    "A prefab with a line renderer must be assigned to the `beamLineRendererPrefab` field in the PixelArsenalBeamStatic script on " +
                    gameObject.name);
            }
        }
    }
}