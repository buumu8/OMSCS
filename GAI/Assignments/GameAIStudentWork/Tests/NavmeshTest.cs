using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

using GameAICourse;

namespace Tests
{
    public class NavmeshTest
    {
        // You can run the tests in this class in the Unity Editor if you open
        // the Test Runner Window and choose the EditMode tab

        private void CreateSimpleMesh(
        out List<Polygon> origTris,
        out List<Polygon> navMeshPolys,
        out AdjacentPolygons adjPolys,
        out List<Vector2> pnodes,
        out List<List<int>> pedges)
        {
            Vector2 origin = new Vector2(-5f, -5f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = 1f;

            List<Polygon> obstacles = new List<Polygon>();

            Polygon tri = new Polygon();

            tri.SetPoints(new Vector2[]
            {
            new Vector2(0f,0f),
            new Vector2(1f,0f),
            new Vector2(1f,1f)
            });

            obstacles.Add(tri);

            var offsetObst =
                Utils.GenerateExpandedGeometry(
                    origin,
                    size.x,
                    size.y,
                    agentRadius,
                    obstacles);

            CreateNavMesh.Create(
                origin,
                size.x,
                size.y,
                offsetObst,
                agentRadius,
                out origTris,
                out navMeshPolys,
                out adjPolys,
                out pnodes,
                out pedges);
        }

        // Annotate methods with [Test] or [TestCase(...)] to create tests like this one!
        [Test]
        public void TestName()
        {
            // Tests are performed through assertions. You can Google NUnit Assertion
            // documentation to learn about them. Several examples follow.
            Assert.That(CreateNavMesh.StudentAuthorName, Is.Not.Contains("George P. Burdell"),
                "You forgot to change to your name!");
        }



        // TODO Write some tests! See GridTest and PathNetworkTest for more examples
        // PathNetworkTest(s) you have previously worked on will be useful
        // to validate you are creating a good path graph from your navmesh!

        [TestCase(true)]
        [TestCase(false)]
        public void TestNavMesh(bool useExpandedGeomtery)
        {

            Vector2 origin = new Vector2(-5f, -5f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = 1f;

            if (!useExpandedGeomtery)
                agentRadius = 0f;


            List<Polygon> obstacles = new List<Polygon>();

            Polygon tri = new Polygon();

            Vector2[] triPts =
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 1f)

            };

            tri.SetPoints(triPts);

            Assert.That(CG.Ccw(triPts), Is.True, "SETUP FAILURE: polygon verts not listed CCW");

            obstacles.Add(tri);

            var offsetObst = Utils.GenerateExpandedGeometry(
                    origin, size.x, size.y,
                    agentRadius, obstacles
                    );

            List<Polygon> origTris;
            List<Polygon> navMeshPolys;
            AdjacentPolygons adjPolys;
            List<Vector2> pnodes;
            List<List<int>> pedges;

            CreateNavMesh.Create(origin, size.x, size.y,
                    offsetObst, agentRadius,
                    out origTris,
                    out navMeshPolys,
                    out adjPolys,
                    out pnodes, out pedges
                    );

            Debug.Log($"Num Tris: {origTris.Count}");
            Debug.Log($"Num NavMeshPolys: {navMeshPolys.Count}");
            Debug.Log($"Num AdjPolys.Keys: {adjPolys.Keys.Count}");
            Debug.Log($"Num pnodes: {pnodes.Count}");
            Debug.Log($"Num pedges: {pedges.Count}");

            // TODO do validation
        }


        [TestCase(true)]
        [TestCase(false)]
        public void TestNavMesh_AllMergedPolygonsAreConvex(bool useExpandedGeometry)
        {
            Vector2 origin = new Vector2(-5f, -5f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = useExpandedGeometry ? 1f : 0f;

            List<Polygon> obstacles = new List<Polygon>();

            Polygon tri = new Polygon();
            tri.SetPoints(new Vector2[]
            {
            new Vector2(0f,0f),
            new Vector2(1f,0f),
            new Vector2(1f,1f)
                });

            obstacles.Add(tri);

            var offsetObst =
                Utils.GenerateExpandedGeometry(
                    origin, size.x, size.y,
                    agentRadius, obstacles);

            CreateNavMesh.Create(
                origin, size.x, size.y,
                offsetObst, agentRadius,
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            foreach (var poly in navMeshPolys)
            {
                Assert.That(
                    CreateNavMesh.IsConvex(poly.getIntegerPoints()),
                    Is.True,
                    "A merged navmesh polygon is not convex."
                );
            }
        }

        [Test]
        public void TestPathNodeCountMatchesPortals()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            int portalCount = 0;

            foreach (var edge in adjPolys.Keys)
            {
                if (!adjPolys[edge].IsBarrier)
                    portalCount++;
            }

            Assert.That(
                pnodes.Count,
                Is.EqualTo(portalCount),
                "Every portal should generate one path node."
            );
        }

        [Test]
        public void TestPathGraphIsBidirectional()
        {
            CreateSimpleMesh(
               out var origTris,
               out var navMeshPolys,
               out var adjPolys,
               out var pnodes,
               out var pedges);

            for (int i = 0; i < pedges.Count; i++)
            {
                foreach (int neighbor in pedges[i])
                {
                    Assert.That(
                        pedges[neighbor].Contains(i),
                        Is.True,
                        $"Graph edge {i}->{neighbor} is not reciprocal."
                    );
                }
            }
        }

        [Test]
        public void TestNoSelfEdges()
        {
            CreateSimpleMesh(
               out var origTris,
               out var navMeshPolys,
               out var adjPolys,
               out var pnodes,
               out var pedges);

            for (int i = 0; i < pedges.Count; i++)
            {
                Assert.That(
                    pedges[i].Contains(i),
                    Is.False,
                    $"Node {i} contains a self-loop."
                );
            }
        }

        [Test]
        public void TestNoDuplicateEdges()
        {
            CreateSimpleMesh(
               out var origTris,
               out var navMeshPolys,
               out var adjPolys,
               out var pnodes,
               out var pedges);

            for (int i = 0; i < pedges.Count; i++)
            {
                HashSet<int> unique =
                    new HashSet<int>(pedges[i]);

                Assert.That(
                    unique.Count,
                    Is.EqualTo(pedges[i].Count),
                    $"Node {i} contains duplicate neighbors."
                );
            }
        }

        [Test]
        public void TestPathNodesArePortalMidpoints()
        {
            CreateSimpleMesh(
               out var origTris,
               out var navMeshPolys,
               out var adjPolys,
               out var pnodes,
               out var pedges);

            HashSet<Vector2> expected =
                new HashSet<Vector2>();

            foreach (var edge in adjPolys.Keys)
            {
                var cp = adjPolys[edge];

                if (cp.IsBarrier)
                    continue;

                Vector2 a =
                    CreateNavMesh.ConvertToFloat(edge.A);

                Vector2 b =
                    CreateNavMesh.ConvertToFloat(edge.B);

                expected.Add((a + b) * 0.5f);
            }

            foreach (var node in pnodes)
            {
                Assert.That(
                    expected.Contains(node),
                    Is.True,
                    $"Path node {node} is not located on a portal midpoint."
                );
            }
        }

        [Test]
        public void TestTrianglesWereMerged()
        {
            CreateSimpleMesh(
               out var origTris,
               out var navMeshPolys,
               out var adjPolys,
               out var pnodes,
               out var pedges);

            Assert.That(
                navMeshPolys.Count,
                Is.LessThanOrEqualTo(origTris.Count),
                "Merging increased polygon count."
            );
        }

        [Test]
        public void Test_NoTriangleOverlaps()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            for (int i = 0; i < origTris.Count; i++)
            {
                for (int j = i + 1; j < origTris.Count; j++)
                {
                    bool overlap =
                        CreateNavMesh.IntersectsConvexPolygons(
                            origTris[i],
                            new List<Polygon> { origTris[j] });

                    Assert.That(
                        overlap,
                        Is.False,
                        $"Triangle {i} overlaps Triangle {j}");
                }
            }
        }

        [Test]
        public void Test_EveryPortalCreatesOneNode()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            int portalCount = 0;

            foreach (var edge in adjPolys.Keys)
            {
                if (!adjPolys[edge].IsBarrier)
                    portalCount++;
            }

            Assert.That(
                pnodes.Count,
                Is.EqualTo(portalCount),
                "Portal count does not match node count.");
        }

        [Test]
        public void Test_AllPortalNodesConnectedInsidePolygon()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            Dictionary<Polygon, List<int>> polyNodes =
                new Dictionary<Polygon, List<int>>();

            int nodeIndex = 0;

            foreach (var edge in adjPolys.Keys)
            {
                var cp = adjPolys[edge];

                if (cp.IsBarrier)
                    continue;

                if (!polyNodes.ContainsKey(cp.AB))
                    polyNodes[cp.AB] = new List<int>();

                if (!polyNodes.ContainsKey(cp.BA))
                    polyNodes[cp.BA] = new List<int>();

                polyNodes[cp.AB].Add(nodeIndex);
                polyNodes[cp.BA].Add(nodeIndex);

                nodeIndex++;
            }

            foreach (var kvp in polyNodes)
            {
                var nodes = kvp.Value;

                for (int i = 0; i < nodes.Count; i++)
                {
                    for (int j = i + 1; j < nodes.Count; j++)
                    {
                        Assert.That(
                            pedges[nodes[i]].Contains(nodes[j]),
                            Is.True,
                            $"Missing edge between nodes {nodes[i]} and {nodes[j]}"
                        );

                        Assert.That(
                            pedges[nodes[j]].Contains(nodes[i]),
                            Is.True,
                            $"Missing reverse edge between nodes {nodes[j]} and {nodes[i]}"
                        );
                    }
                }
            }
        }

        [Test]
        public void Test_NoDuplicateNeighbors()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            for (int i = 0; i < pedges.Count; i++)
            {
                HashSet<int> unique =
                    new HashSet<int>(pedges[i]);

                Assert.That(
                    unique.Count,
                    Is.EqualTo(pedges[i].Count),
                    $"Node {i} contains duplicate edges.");
            }
        }

        [Test]
        public void Test_NoSelfLoopEdges()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            for (int i = 0; i < pedges.Count; i++)
            {
                Assert.That(
                    pedges[i].Contains(i),
                    Is.False,
                    $"Node {i} connected to itself.");
            }
        }

        [Test]
        public void Test_TrianglesMergedIntoConvexPolygon()
        {
            Vector2 origin = new Vector2(-5, -5);
            Vector2 size = new Vector2(10, 10);

            List<Polygon> obstacles =
                new List<Polygon>();

            CreateNavMesh.Create(
                origin,
                size.x,
                size.y,
                obstacles,
                0f,
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            Assert.That(
                navMeshPolys.Count,
                Is.LessThan(origTris.Count),
                "No triangle merging occurred.");
        }

        [Test]
        public void TestPathEdgesAreSymmetric()
        {
            CreateSimpleMesh(
                out var origTris,
                out var navMeshPolys,
                out var adjPolys,
                out var pnodes,
                out var pedges);

            for (int i = 0; i < pedges.Count; i++)
            {
                foreach (int j in pedges[i])
                {
                    Assert.That(pedges[j].Contains(i),
                        $"Edge {i}->{j} exists but {j}->{i} does not.");
                }
            }
        }

        [Test]
        public void NavMesh_NoDegenerateTriangles_OnStandardLayout()
        {
            // Arrange: Set up a realistic canvas and a challenging square obstacle
            Vector2 origin = new Vector2(-5, -5);
            Vector2 size = new Vector2(10, 10);
            float agentRadius = 0.5f;

            List<Polygon> obstacles = new List<Polygon>();
            Polygon centerSquare = new Polygon();
            centerSquare.SetPoints(new Vector2[]
            {
        new Vector2(-1f, -1f),
        new Vector2(1f, -1f),
        new Vector2(1f, 1f),
        new Vector2(-1f, 1f)
            });
            obstacles.Add(centerSquare);

            // Generate geometry using your project's scaling systems
            var expanded = Utils.GenerateExpandedGeometry(origin, size.x, size.y, agentRadius, obstacles);

            // Act: Run the Phase I generator
            CreateNavMesh.Create(origin, size.x, size.y,
                expanded, agentRadius,
                out var tris,
                out _,
                out _,
                out _,
                out _);

            // Assert: Check every single triangle for structural validity
            Assert.That(tris, Is.Not.Null.And.Not.Empty, "No triangles were generated at all!");

            foreach (var t in tris)
            {
                var pts = t.getIntegerPoints();

                // 1. Verify we have exactly 3 points
                Assert.That(pts.Length, Is.EqualTo(3), "A triangle was generated with a corrupted vertex count!");

                // 2. Verify no two vertices are identical (collapsed edge)
                bool hasDuplicateVertices = (pts[0] == pts[1] || pts[1] == pts[2] || pts[0] == pts[2]);
                Assert.That(hasDuplicateVertices, Is.False,
                    $"Degenerate triangle detected! Triangle has collapsed/identical vertices: A:{pts[0]}, B:{pts[1]}, C:{pts[2]}");

                // 3. Verify vertices are not collinear (flat line)
                bool isCollinear = CG.Collinear(pts[0], pts[1], pts[2]);
                Assert.That(isCollinear, Is.False,
                    $"Degenerate triangle detected! Vertices are perfectly collinear (flat line): A:{pts[0]}, B:{pts[1]}, C:{pts[2]}");
            }
        }

        [Test]
        public void NavMesh_NodesShouldNotDuplicateWithinSamePolygon()
        {
            Vector2 origin = new Vector2(-5, -5);
            Vector2 size = new Vector2(10, 10);

            List<Polygon> obstacles = new List<Polygon>();

            Polygon box = new Polygon();
            box.SetPoints(new Vector2[]
            {
                new Vector2(1,1),
                new Vector2(3,1),
                new Vector2(3,3),
                new Vector2(1,3)
            });

            obstacles.Add(box);

            var expanded = Utils.GenerateExpandedGeometry(origin, size.x, size.y, 0f, obstacles);

            CreateNavMesh.Create(origin, size.x, size.y,
                expanded, 0f,
                out _,
                out _,
                out _,
                out var nodes,
                out var edges);

            // Every node should be unique per position
            var set = new HashSet<Vector2>();

            foreach (var n in nodes)
            {
                Assert.IsFalse(set.Contains(n),
                    $"Duplicate node detected at {n}");
                set.Add(n);
            }
        }

        [Test]
        public void NavMesh_ShouldMergeSimpleQuad()
        {
            Vector2 origin = new Vector2(-5, -5);
            Vector2 size = new Vector2(10, 10);

            List<Polygon> obstacles = new List<Polygon>();

            // Single square obstacle → should produce at least 2 triangles → mergeable into quad
            Polygon square = new Polygon();
            square.SetPoints(new Vector2[]
            {
                new Vector2(1,1),
                new Vector2(3,1),
                new Vector2(3,3),
                new Vector2(1,3)
            });

            obstacles.Add(square);

            var expanded = Utils.GenerateExpandedGeometry(origin, size.x, size.y, 0f, obstacles);

            CreateNavMesh.Create(origin, size.x, size.y,
                expanded, 0f,
                out var tris,
                out var polys,
                out _,
                out _,
                out _);

            Assert.IsTrue(polys.Count < tris.Count,
                "Phase II merge did not reduce polygon count");
        }

        [Test]
        public void NavMesh_PathGraph_ShouldNotHaveIsolatedNodes()
        {
            // Arrange: Create a standard map with a center obstacle to guarantee multiple portals
            Vector2 origin = new Vector2(-5, -5);
            Vector2 size = new Vector2(10, 10);
            float agentRadius = 0.5f;

            List<Polygon> obstacles = new List<Polygon>();
            Polygon centerSquare = new Polygon();
            centerSquare.SetPoints(new Vector2[]
            {
                new Vector2(-1f, -1f),
                new Vector2(1f, -1f),
                new Vector2(1f, 1f),
                new Vector2(-1f, 1f)
            });
            obstacles.Add(centerSquare);

            var expanded = Utils.GenerateExpandedGeometry(origin, size.x, size.y, agentRadius, obstacles);

            // Act: Build the NavMesh up through Phase 3
            CreateNavMesh.Create(origin, size.x, size.y,
                expanded, agentRadius,
                out _,
                out _,
                out _,
                out var nodes,
                out var edges);

            // Assert 1: Basic list structural sanity
            Assert.That(nodes, Is.Not.Null.And.Not.Empty, "The path graph generated zero nodes.");
            Assert.That(nodes.Count, Is.EqualTo(edges.Count), "The size of pathNodes does not match pathEdges.");

            // Assert 2: Strictly verify that NO individual node is isolated
            for (int i = 0; i < edges.Count; i++)
            {
                // Safety check to ensure the list bucket itself isn't null
                Assert.That(edges[i], Is.Not.Null, $"Null edge list instance encountered at node index {i}");

                // The Real Fix: Check that this specific node has a route to somewhere else
                Assert.That(edges[i].Count, Is.GreaterThan(0),
                    $"Isolated node detected at index {i} (Position: {nodes[i]}). This node has 0 connections to the rest of the path graph!");
            }
        }

        [Test]
        public void NavMesh_NodePositions_ShouldBeFiniteAndReasonable()
        {
            Vector2 origin = new Vector2(-5, -5);
            Vector2 size = new Vector2(10, 10);

            List<Polygon> obstacles = new List<Polygon>();

            var expanded = Utils.GenerateExpandedGeometry(origin, size.x, size.y, 0f, obstacles);

            CreateNavMesh.Create(origin, size.x, size.y,
                expanded, 0f,
                out _,
                out _,
                out _,
                out var nodes,
                out _);

            foreach (var n in nodes)
            {
                Assert.IsFalse(float.IsNaN(n.x) || float.IsNaN(n.y),
                    "NaN node detected");

                Assert.IsFalse(float.IsInfinity(n.x) || float.IsInfinity(n.y),
                    "Infinite node detected");

                Assert.IsTrue(n.x > origin.x - 1 && n.x < origin.x + size.x + 1,
                    "Node outside expected X bounds");

                Assert.IsTrue(n.y > origin.y - 1 && n.y < origin.y + size.y + 1,
                    "Node outside expected Y bounds");
            }
        }

    }
}
