using System.Collections.Generic;
using UnityEngine;

namespace SilentPavilion.Final
{
    public sealed class FinalJaw : MonoBehaviour
    {
        public Material bark, teeth, sap;
        Transform upper, lower;
        Mesh cavity;
        Mesh[] generated;
        readonly Vector3[] lining = new Vector3[22 * 4];
        static readonly Vector3 Hinge = new(0, .025f, .097f);
        public Transform Lower => lower;
        public Transform Upper => upper;

        static Vector3 Arch(float t)
        {
            float a = (t - .5f) * Mathf.PI;
            return new Vector3(Mathf.Sin(a) * .164f + .012f,
                .004f + Mathf.Sin(a * 3 + .42f) * .013f,
                .07f - .234f * Mathf.Cos(a) + .019f * Mathf.Sin(a));
        }

        void Awake()
        {
            var upperWood = new MidMeshBuilder();
            var lowerWood = new MidMeshBuilder();
            var upperTeeth = new MidMeshBuilder();
            var lowerTeeth = new MidMeshBuilder();
            var upperLip = new Vector3[9];
            var lowerLip = new Vector3[9];
            var radii = new float[9];
            for (int i = 0; i < upperLip.Length; ++i)
            {
                float t = i / 8f;
                Vector3 p = Arch(t);
                radii[i] = Mathf.Lerp(.024f, .043f, Mathf.Sin(t * Mathf.PI));
                upperLip[i] = p + new Vector3(0, .053f, .009f);
                lowerLip[i] = p + new Vector3(0, -.053f, .01f);
            }

            upperWood.AddTube(upperLip, radii, 26, 9, .76f, .13f, .12f, 4);
            lowerWood.AddTube(lowerLip, radii, 26, 9, .78f, .16f, -.09f, 4);
            foreach (int side in new[] { -1, 1 })
            {
                upperWood.AddTube(new[] { new Vector3(side*.13f,.075f,.072f),
                    new Vector3(side*.10f,.118f,-.028f), new Vector3(side*.06f,.138f,-.075f) },
                    new[] { .033f,.027f,.006f }, 12, 7, .77f, .14f);
                lowerWood.AddTube(new[] { new Vector3(side*.145f,-.045f,.064f),
                    new Vector3(side*.095f,-.09f,-.067f), new Vector3(.016f,-.145f,-.127f) },
                    new[] { .035f,.034f,.007f }, 14, 8, .79f, .12f, .08f);
            }
            for (int i = 0; i < 11; ++i)
            {
                float t = (i + .35f) / 11f;
                Vector3 p = Arch(t);
                float varied = .035f + .027f * Mathf.Abs(Mathf.Sin(i * 7.7f));
                Tooth(upperTeeth, p + new Vector3(0,.027f,.006f), -varied, i);
                Tooth(lowerTeeth, Arch(t + .025f) + new Vector3(0,-.02f,.016f), varied * .78f, i + 3);
            }
            generated = new[] { upperWood.Build("Upper jaw timber"), lowerWood.Build("Lower jaw timber"),
                upperTeeth.Build("Upper splinters"), lowerTeeth.Build("Lower splinters") };
            upper = Part("Upper jaw", transform, generated[0], bark);
            lower = Part("Lower jaw", transform, generated[1], bark);
            Part("Upper wooden teeth", upper, generated[2], teeth);
            Part("Lower wooden teeth", lower, generated[3], teeth);

            cavity = new Mesh { name = "Stretching sap and recessed palate" };
            cavity.MarkDynamic();
            var indices = new List<int>();
            var uv = new Vector2[lining.Length];
            for (int i = 0; i < 22; ++i)
            {
                float t = i / 21f;
                for (int j = 0; j < 4; ++j) uv[i * 4 + j] = new Vector2(t, j / 3f);
                if (i == 21) continue;
                for (int band = 0; band < 3; ++band)
                {
                    int a = i * 4 + band, b = a + 4;
                    indices.Add(a); indices.Add(b); indices.Add(a + 1);
                    indices.Add(b); indices.Add(b + 1); indices.Add(a + 1);
                }
            }
            cavity.vertices = lining;
            cavity.uv = uv;
            cavity.SetTriangles(indices, 0);
            Part("Dark palate and stretching cheek tissue", transform, cavity, sap);
            Apply(0);
        }

        static void Tooth(MidMeshBuilder builder, Vector3 p, float height, int index)
        {
            var tip = p + new Vector3(.012f*Mathf.Sin(index*6.1f),height,.013f + .007f*Mathf.Cos(index*2));
            var bend = Vector3.Lerp(p,tip,.45f) + new Vector3(0,0,-.006f);
            builder.AddTube(new[] {p,bend,tip},new[] {.012f,.0075f,.001f},5,5,.67f,.12f,.08f,3);
        }

        static Transform Part(string name, Transform parent, Mesh mesh, Material material)
        {
            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent,false);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }

        public void Apply(float amount)
        {
            if (lower == null) return;
            float open = Mathf.Clamp01(amount);
            upper.localPosition = Vector3.up * (.017f * open);
            lower.localRotation = Quaternion.Euler(-62 * open, 4 * open, 6 * open);
            lower.localPosition = Hinge - lower.localRotation * Hinge + new Vector3(.018f,-.236f,-.10f) * open;
            for (int i = 0; i < 22; ++i)
            {
                float t = i / 21f;
                Vector3 edge = Arch(t);
                // Keep the central membrane recessed while cheek fibres follow the two lip edges.
                float recess = Mathf.Pow(Mathf.Max(0, Mathf.Sin(t * Mathf.PI)), .56f);
                Vector3 a = edge + new Vector3(0,.035f,.112f*recess) + upper.localPosition;
                Vector3 b = lower.localRotation * (edge + new Vector3(0,-.024f,.132f*recess)) + lower.localPosition;
                float drape = .013f * Mathf.Sin(45*t) + .008f*Mathf.Sin(81*t);
                lining[4*i] = a;
                lining[4*i+1] = Vector3.Lerp(a,b,.31f) + new Vector3(drape,0,.015f);
                lining[4*i+2] = Vector3.Lerp(a,b,.71f) + new Vector3(-drape,0,.021f);
                lining[4*i+3] = b;
            }
            cavity.vertices = lining;
            cavity.RecalculateNormals();
            cavity.RecalculateBounds();
        }

        void OnDestroy()
        {
            if (generated != null)
                foreach (var mesh in generated) Destroy(mesh);
            if (cavity != null) Destroy(cavity);
        }
    }
}
