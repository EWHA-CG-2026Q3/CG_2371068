using System.Collections.Generic;
using UnityEngine;

namespace SilentPavilion.Final
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class FinalMask : MonoBehaviour
    {
        [Range(20, 56)] public int facets = 36;
        [Range(.2f, .7f)] public float width = .46f;
        [Range(.3f, .9f)] public float height = .72f;
        [Range(0, .65f)] public float asymmetry = .31f;
        Mesh generated, original;
        bool rebuild;

        void OnEnable()
        {
            original = GetComponent<MeshFilter>().sharedMesh;
            Rebuild();
        }

        void OnValidate() => rebuild = true;

        void Update()
        {
            if (rebuild && Application.isPlaying) Rebuild();
        }

        void OnDisable()
        {
            if (generated == null) return;
            GetComponent<MeshFilter>().sharedMesh = original;
            Destroy(generated);
            generated = null;
        }

        static float Bulge(float x, float y, float cx, float cy, float sx, float sy)
        {
            float dx = (x - cx) / sx, dy = (y - cy) / sy;
            return Mathf.Exp(-dx * dx - dy * dy);
        }

        public Mesh Build()
        {
            int columns = Mathf.Clamp(facets, 20, 56);
            int rows = Mathf.CeilToInt(columns * 1.22f);
            var front = new Vector3[(columns + 1) * (rows + 1)];
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var boundary = new HashSet<(int from, int to)>();

            for (int j = 0; j <= rows; ++j)
            for (int i = 0; i <= columns; ++i)
            {
                float y = 2f * j / rows - 1;
                float s = 2f * i / columns - 1;
                float silhouette = Mathf.Lerp(.22f, 1, Mathf.SmoothStep(0, 1, (y + 1) * .97f))
                    * (1 - .31f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.57f, 1, y)))
                    * (1 + .045f * Mathf.Sin(16 * y + s * 3));
                float x = s * silhouette + asymmetry * (.20f * y + .09f * Mathf.Sin(7 * y));
                float slant = asymmetry * (.17f * x + .017f * Mathf.Sin(s * 15));
                float z = .025f * (1 - s * s)
                    + .050f * Bulge(x, y, -.46f, .03f, .23f, .37f)
                    + .044f * Bulge(x, y, .46f, -.035f, .24f, .35f)
                    + .048f * Bulge(x, y, -.37f, .41f, .36f, .10f)
                    + .036f * Bulge(x, y, .36f, .35f, .38f, .10f)
                    + .081f * Bulge(x, y, -.045f, .16f, .15f, .43f)
                    + .073f * Bulge(x, y, -.025f, -.045f, .21f, .15f)
                    + .047f * Bulge(x, y, -.06f, -.70f, .23f, .26f)
                    - .018f * Bulge(x, y, .02f, -.33f, .38f, .13f);
                z += .0025f * Mathf.Sin(69 * x + 4 * Mathf.Sin(y * 9)) + .002f * Mathf.Cos(19 * x - 11 * y);
                float cutEnds = Mathf.Pow(Mathf.Abs(y), 11) * (.035f * Mathf.Sin(15 * s) + .022f * Mathf.Cos(31 * s));
                front[j * (columns + 1) + i] = new Vector3(width * .5f * x, height * .5f * (y + slant + cutEnds), z);
            }

            bool Opening(Vector3 p)
            {
                float x = 2 * p.x / width;
                float y = 2 * p.y / height - asymmetry * .17f * x;
                float eyeLeft = Bulge(x, y + .25f * (x + .36f), -.38f, .22f, .25f, .101f);
                float eyeRight = Bulge(x, y - .29f * (x - .35f), .35f, .185f, .225f, .118f);
                float mouth = Bulge(x, y - .12f * x - .03f * Mathf.Sin(x * 18), -.05f, -.414f, .31f, .067f);
                return Mathf.Max(Mathf.Max(eyeLeft, eyeRight), mouth) > .35f;
            }

            Vector3 Back(int i) => new(front[i].x, front[i].y, -.026f - .012f * Mathf.Abs(front[i].x) / width);

            void Face(Vector3 a, Vector3 b, Vector3 c, bool cut = false)
            {
                Add(a); Add(b); Add(c);
                void Add(Vector3 p)
                {
                    points.Add(p);
                    uv.Add(new Vector2(p.x / width + .5f + (cut ? p.z * 2.6f : 0), p.y / height + .5f));
                }
            }

            void Edge(int a, int b)
            {
                if (!boundary.Remove((b, a))) boundary.Add((a, b));
            }

            void Tile(int a, int b, int c)
            {
                if (Opening((front[a] + front[b] + front[c]) / 3)) return;
                Face(front[a], front[b], front[c]);
                Face(Back(c), Back(b), Back(a));
                Edge(a, b); Edge(b, c); Edge(c, a);
            }

            for (int j = 0; j < rows; ++j)
            for (int i = 0; i < columns; ++i)
            {
                int a = j * (columns + 1) + i, b = a + 1, c = a + columns + 1, d = c + 1;
                if ((i + j) % 2 == 0) { Tile(a, b, d); Tile(a, d, c); }
                else { Tile(a, b, c); Tile(b, d, c); }
            }

            foreach (var edge in boundary)
            {
                int a = edge.from, b = edge.to;
                Face(front[b], front[a], Back(a), true);
                Face(front[b], Back(a), Back(b), true);
            }

            var mesh = new Mesh { name = "Carved asymmetric timber mask" };
            mesh.SetVertices(points);
            mesh.SetUVs(0, uv);
            var triangles = new int[points.Count];
            for (int i = 0; i < triangles.Length; ++i) triangles[i] = i;
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        void Rebuild()
        {
            rebuild = false;
            if (generated != null) Destroy(generated);
            generated = Build();
            GetComponent<MeshFilter>().sharedMesh = generated;
        }
    }
}

