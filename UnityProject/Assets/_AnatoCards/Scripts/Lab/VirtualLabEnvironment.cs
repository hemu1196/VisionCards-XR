using UnityEngine;
using UnityEngine.Rendering;

namespace VisionCards.Lab
{
    /// <summary>
    /// Builds a clean, lightweight, Quest 3-friendly Virtual Science Laboratory backdrop:
    /// matte slate architectural floor, subtle curved horizon backdrop, accent ring light strip,
    /// and a dedicated card-scanning mat indicator. Zero expensive reflections or heavy shaders.
    /// </summary>
    public class VirtualLabEnvironment : MonoBehaviour
    {
        private GameObject _labRoot;

        public void BuildIfNeeded()
        {
            if (_labRoot != null) return;
            _labRoot = new GameObject("VirtualScienceLab_Backdrop");
            _labRoot.transform.SetParent(transform, false);

            var lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

            var floorMat = new Material(lit) { color = new Color(0.055f, 0.078f, 0.115f, 1f) };
            floorMat.SetFloat("_Smoothness", 0.18f);
            var wallMat = new Material(lit) { color = new Color(0.07f, 0.095f, 0.145f, 1f) };
            wallMat.SetFloat("_Smoothness", 0.12f);
            var cyanMat = new Material(unlit) { color = new Color(0.14f, 0.72f, 0.90f, 1f) };
            var padMat = new Material(lit) { color = new Color(0.08f, 0.12f, 0.18f, 1f) };

            // Lab floor well beneath pedestal
            var floor = CreatePrim(PrimitiveType.Cylinder, "Lab_Floor", new Vector3(0f, -0.34f, 0f), new Vector3(4.8f, 0.01f, 4.8f), floorMat, false);
            floor.transform.SetParent(_labRoot.transform, false);

            // Subtle cyan perimeter ring on floor
            var ring = CreatePrim(PrimitiveType.Cylinder, "Lab_FloorAccentRing", new Vector3(0f, -0.335f, 0f), new Vector3(1.55f, 0.004f, 1.55f), cyanMat, false);
            ring.transform.SetParent(_labRoot.transform, false);
            var inner = CreatePrim(PrimitiveType.Cylinder, "Lab_FloorInnerDisc", new Vector3(0f, -0.332f, 0f), new Vector3(1.48f, 0.005f, 1.48f), floorMat, false);
            inner.transform.SetParent(_labRoot.transform, false);

            // Card scanning zone indicator tray to the front-left of the pedestal
            var scanPad = CreatePrim(PrimitiveType.Cube, "Lab_CardScanPad", new Vector3(-0.32f, -0.155f, -0.12f), new Vector3(0.14f, 0.006f, 0.09f), padMat, false);
            scanPad.transform.SetParent(_labRoot.transform, false);
            var scanEdge = CreatePrim(PrimitiveType.Cube, "Lab_CardScanEdge", new Vector3(-0.32f, -0.158f, -0.12f), new Vector3(0.148f, 0.004f, 0.098f), cyanMat, false);
            scanEdge.transform.SetParent(_labRoot.transform, false);

            // Rear lab presentation wall panel framing models with calm depth
            var backWall = CreatePrim(PrimitiveType.Cube, "Lab_BackWall", new Vector3(0f, 0.42f, 1.45f), new Vector3(4.6f, 1.55f, 0.04f), wallMat, false);
            backWall.transform.SetParent(_labRoot.transform, false);
            var trim = CreatePrim(PrimitiveType.Cube, "Lab_WallAccentStrip", new Vector3(0f, -0.05f, 1.425f), new Vector3(3.8f, 0.012f, 0.01f), cyanMat, false);
            trim.transform.SetParent(_labRoot.transform, false);
        }

        public void SetVisible(bool visible)
        {
            if (_labRoot != null) _labRoot.SetActive(visible);
        }

        private static GameObject CreatePrim(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, bool keepCollider)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (!keepCollider)
            {
                var c = go.GetComponent<Collider>();
                if (c != null) Destroy(c);
            }
            var r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = mat;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = true;
            }
            return go;
        }
    }
}
