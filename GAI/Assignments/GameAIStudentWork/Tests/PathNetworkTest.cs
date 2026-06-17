using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

using System.Linq;

using GameAICourse;
using System.Text;

namespace Tests
{
    public class PathNetworkTest
    {
        // You can run the tests in this class in the Unity Editor if you open
        // the Test Runner Window and choose the EditMode tab


        // Annotate methods with [Test] or [TestCase(...)] to create tests like this one!
        [Test]
        public void TestName()
        {
            // Tests are performed through assertions. You can Google NUnit Assertion
            // documentation to learn about them. Several examples follow.
            Assert.That(CreatePathNetwork.StudentAuthorName, Is.Not.Contains("George P. Burdell"),
                "You forgot to change to your name!");
        }


        [Test]
        public void ExampleTest()
        {
            // Set up some parameters for testing

            Vector2 origin = new Vector2(-5f, -5f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>();
            float agentRadius = 1f;
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(0f, 0f), //<-- In the middle of the canvas
                new Vector2(4.5f, 0f) //<-- Close to the middle of the right edge of the canvas boundary
            };

            // output param

            List<List<int>> pathEdges;


            //Execute your code!

            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, agentRadius+0.01f, agentRadius*2.5f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            //Various assertions to validate your returned result

            Assert.That(pathEdges, Is.Not.Null);
            Assert.That(pathEdges, Has.Count.EqualTo(pathNodes.Count));
            Assert.That(pathEdges, Is.All.Not.Null);

            for (int i = 0; i < pathEdges.Count; ++i)
            {
                var edges = pathEdges[i];

                Debug.Log($"[{i}]:{string.Join(",", edges)}");

                //TODO check for self edges, dupe edges, out of range edge ends, etc...

            }

            // Nodes are not expected to connect because right node is too close to canvas boundary

            Assert.That(pathEdges, Is.All.Empty);


            // TODO add more asserts for things not tested in this example
        }

        // TODO write more tests!

        // Node Completely Outside of Boundary
        [Test]
        public void TestNodeCompletelyOutsideBoundary()
        {
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>();
            float agentRadius = 0.5f;

            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(5f, 5f),    // Safe central node
                new Vector2(12f, 5f)    // X is 12, which is outside the 0-10 width boundary!
            };

            List<List<int>> pathEdges;

            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // The out-of-bounds node should be completely isolated
            Assert.That(pathEdges[0], Is.Empty, "Node 0 should not connect to an out-of-bounds node.");
            Assert.That(pathEdges[1], Is.Empty, "Node 1 is out of bounds and should have no connections.");
        }

        // Obstacle Blocks all paths (total obstruction)
        [Test]
        public void TestObstacleBlocksAllPaths()
        {
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = 0.2f;

            // Create a tall, thin rectangular obstacle blocking the middle (X from 4.5 to 5.5)
            Polygon wall = new Polygon();
            wall.SetPoints(new Vector2[] {
                new Vector2(4.5f, 0f),
                new Vector2(4.5f, 10f),
                new Vector2(5.5f, 10f),
                new Vector2(5.5f, 0f)
            });

            List<Polygon> obstacles = new List<Polygon> { wall };

            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(2f, 5f), // Left side of the wall
                new Vector2(8f, 5f)  // Right side of the wall
            };

            List<List<int>> pathEdges;

            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            Assert.That(pathEdges[0], Is.Empty, "Path should be blocked by the solid wall obstacle.");
            Assert.That(pathEdges[1], Is.Empty, "Path should be blocked by the solid wall obstacle.");
        }

        // Concave "Dent" Clearance (Proximity Check)
        [Test]
        public void TestConcaveCornerProximityClipping()
        {
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = 1.5f; // Large radius to force a proximity failure

            // Create an L-shaped concave block in the center. Inner corner is at (5,5)
            Polygon LShape = new Polygon();
            LShape.SetPoints(new Vector2[] {
                new Vector2(0f, 5f),
                new Vector2(5f, 5f),  // <-- The sharp inner corner point
                new Vector2(5f, 0f),
                new Vector2(6f, 0f),
                new Vector2(6f, 6f),
                new Vector2(0f, 6f)
            });

            List<Polygon> obstacles = new List<Polygon> { LShape };

            // These nodes try to cut right past the corner of the L-shape
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(4.5f, 6.5f),
                new Vector2(6.5f, 4.5f)
            };

            List<List<int>> pathEdges;

            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            Assert.That(pathEdges[0], Is.Empty, "Nodes shouldn't connect; the path clips the inner corner within agentRadius.");
        }

        // Graph Integrity Check (Duplicates & Self-Edges)
        [Test]
        public void TestGraphIntegrityNoSelfOrDuplicateEdges()
        {
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>(); // Wide open space
            float agentRadius = 0.1f;

            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(3f, 3f),
                new Vector2(7f, 7f)
            };

            List<List<int>> pathEdges;

            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // 1. Basic connection check
            Assert.That(pathEdges[0], Contains.Item(1), "Node 0 should connect to Node 1.");
            Assert.That(pathEdges[1], Contains.Item(0), "Node 1 should connect back to Node 0.");

            // 2. Self-edge check
            Assert.That(pathEdges[0], Is.Not.Contains(0), "Node 0 should never create an edge to itself.");

            // 3. Duplicate edge check
            var uniqueEdgesNode0 = pathEdges[0].Distinct().Count();
            Assert.That(pathEdges[0].Count, Is.EqualTo(uniqueEdgesNode0), "Node 0 list contains duplicate edge entries.");
        }

        // Test NodeBoundaries 
        [TestCase(0f, 0f, true)]   // Test 1: Node in the center (Safe) -> Expected: true
        [TestCase(4.5f, 0f, false)] // Test 2: Node too close to right wall -> Expected: false
        [TestCase(12f, 5f, false)]  // Test 3: Node completely out of bounds -> Expected: false
        public void TestNodeBoundariesParameterized(float nodeX, float nodeY, bool shouldConnect)
        {
            Vector2 origin = new Vector2(-5f, -5f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>(); // Keep it empty for this test
            float agentRadius = 1f;

            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(-4f, 0f),       // Fixed safe node on the left
                new Vector2(nodeX, nodeY)  // Dynamic node passed from the TestCase!
            };

            List<List<int>> pathEdges;

            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            if (shouldConnect)
            {
                Assert.That(pathEdges[0], Contains.Item(1), $"Nodes should have connected at ({nodeX}, {nodeY})");
            }
            else
            {
                Assert.That(pathEdges[0], Is.Empty, $"Nodes should NOT have connected at ({nodeX}, {nodeY})");
            }
        }

        // Integrity Test
        [Test]
        public void TestGraphIntegrityAndStructure()
        {
            // 1. Set up a basic open canvas with 4 nodes where everything should connect
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>();
            float agentRadius = 0.1f;

            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(2f, 2f),
                new Vector2(2f, 8f),
                new Vector2(8f, 8f),
                new Vector2(8f, 2f)
            };

            List<List<int>> pathEdges;

            // 2. Execute your path network creation code
            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // 3. Basic structural validations
            Assert.That(pathEdges, Is.Not.Null, "The outer pathEdges list must not be null.");
            Assert.That(pathEdges.Count, Is.EqualTo(pathNodes.Count), "The outer list size must match the number of pathNodes.");

            // 4. Run the deep loops to verify graph rules
            for (int i = 0; i < pathEdges.Count; i++)
            {
                List<int> neighbors = pathEdges[i];

                Assert.That(neighbors, Is.Not.Null, $"The sub-list at pathEdges[{i}] is null.");

                // Rule A: No Self-Edges
                Assert.That(neighbors, Is.Not.Contains(i), $"Node {i} contains a self-edge linking back to itself.");

                // Rule B: No Duplicate Edges
                var uniqueCount = neighbors.Distinct().Count();
                Assert.That(neighbors.Count, Is.EqualTo(uniqueCount), $"Node {i} has duplicate identical connections in its sub-list.");

                // Rule C: Out of Range Edge Ends
                foreach (int neighborIndex in neighbors)
                {
                    Assert.That(neighborIndex, Is.GreaterThanOrEqualTo(0),
                        $"Node {i} has an invalid edge pointing to a negative index: {neighborIndex}.");
                    Assert.That(neighborIndex, Is.LessThan(pathNodes.Count),
                        $"Node {i} has an out-of-range edge pointing to {neighborIndex} (Total nodes: {pathNodes.Count}).");

                    // Rule D: Bidirectional Asymmetry Check
                    // If i connects to neighborIndex, neighborIndex must connect back to i
                    List<int> reverseNeighbors = pathEdges[neighborIndex];
                    Assert.That(reverseNeighbors, Contains.Item(i),
                        $"Graph asymmetry found! Node {i} connects to Node {neighborIndex}, but Node {neighborIndex} does not connect back to Node {i}.");
                }
            }
        }

        // Test Case 1: Standard 10x10 map at (0,0) -> Node close to edge should fail
        [TestCase(0f, 0f, 10f, 10f, 9.5f, 5f, 1f, false, "Node too close to right edge")]

        // Test Case 2: Shipped map into negative space (-50, -50) with 100x100 size -> Safe node should pass
        [TestCase(-50f, -50f, 100f, 100f, 0f, 0f, 1f, true, "Safe node inside large shifted canvas")]

        // Test Case 3: Ultra small map (2x2) -> Node completely outside should fail
        [TestCase(0f, 0f, 2f, 2f, 5f, 5f, 0.1f, false, "Node completely outside tiny map")]

        public void TestCustomizableMapBoundaries(
            float originX, float originY,
            float width, float height,
            float targetNodeX, float targetNodeY,
            float agentRadius, bool expectConnection, string description)
        {
            // 1. Assign customizable canvas inputs dynamically
            Vector2 canvasOrigin = new Vector2(originX, originY);
            List<Polygon> obstacles = new List<Polygon>(); // Keeping it clear of obstacles

            // Place Node A safely in the exact center of this customized canvas
            Vector2 centerNode = canvasOrigin + new Vector2(width / 2f, height / 2f);

            // Place Node B at the customizable test coordinates
            Vector2 testNode = new Vector2(targetNodeX, targetNodeY);

            List<Vector2> pathNodes = new List<Vector2>() { centerNode, testNode };
            List<List<int>> pathEdges;

            // 2. Execute with custom variables
            CreatePathNetwork.Create(
                canvasOrigin, width, height,
                obstacles, agentRadius, 1f, 2f,
                ref pathNodes, out pathEdges,
                PathNetworkMode.Predefined
            );

            // 3. Assert results dynamically based on expectations
            if (expectConnection)
            {
                Assert.That(pathEdges[0], Contains.Item(1),
                    $"Failed: '{description}'. Nodes should have connected on canvas at origin ({originX},{originY}) size ({width}x{height})");
            }
            else
            {
                Assert.That(pathEdges[0], Is.Empty,
                    $"Failed: '{description}'. Nodes should NOT have connected on canvas at origin ({originX},{originY}) size ({width}x{height})");
            }
        }

        // Parallel Wall Clearance

        [Test]
        public void TestInvalid_ParallelWallProximityClipping()
        {
            // 1. Set up canvas parameters
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);

            // An agent with a wide radius of 1.5 units
            float agentRadius = 1.5f;

            // 2. Create a flat, wide rectangular obstacle at the bottom (Y goes from 0.0 to 2.0)
            Polygon flatWall = new Polygon();
            flatWall.SetPoints(new Vector2[] {
                new Vector2(1f, 0f),
                new Vector2(1f, 2f), // Top surface of the wall is at Y = 2.0
                new Vector2(9f, 2f),
                new Vector2(9f, 0f)
            });
            List<Polygon> obstacles = new List<Polygon> { flatWall };

            // 3. Define path nodes running parallel right above the top surface
            // The path line stays flat at Y = 2.5. 
            // Distance to wall surface: 2.5 - 2.0 = 0.5 units (Which is < agentRadius of 1.5!)
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(2f, 2.5f), // Node A
                new Vector2(8f, 2.5f)  // Node B
            };

            List<List<int>> pathEdges;

            // 4. Run your network generation
            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // 5. Assert that the edge was successfully rejected
            Assert.That(pathEdges[0], Is.Empty,
                "The path line runs parallel inside the agent's radius comfort zone and must be blocked.");
            Assert.That(pathEdges[1], Is.Empty);
        }

        // Both nodes trap inside an obstacle
        [Test]
        public void TestInvalid_BothNodesInsideSameObstacle()
        {
            // 1. Set up canvas parameters
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = 0.2f;

            // 2. Create a solid square obstacle from coordinates 2 to 8 on both axes
            Polygon solidBlock = new Polygon();
            solidBlock.SetPoints(new Vector2[] {
                new Vector2(2f, 2f),
                new Vector2(2f, 8f),
                new Vector2(8f, 8f),
                new Vector2(8f, 2f)
            });
            List<Polygon> obstacles = new List<Polygon> { solidBlock };

            // 3. Place BOTH nodes completely inside the solid block
            // The line connecting them stays entirely inside, never crossing the outer walls!
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(4f, 5f), // Node A (Inside)
                new Vector2(6f, 5f)  // Node B (Inside)
            };

            List<List<int>> pathEdges;

            // 4. Run your network generation
            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // 5. Assert that these nodes are isolated and no edge is created between them
            Assert.That(pathEdges[0], Is.Empty,
                "Nodes trapped inside the same solid obstacle should be marked invalid and must not connect.");
            Assert.That(pathEdges[1], Is.Empty);
        }

        [Test]
        public void TestValid_PathParallelToObstacleAtExactClearance()
        {
            // 1. Setup canvas dimensions
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);

            // Using a clean agent radius value
            float agentRadius = 0.5f;

            // 2. Create a solid square obstacle from X: [2 to 5], Y: [2 to 6]
            // The top flat edge of this obstacle sits perfectly at Y = 6.0
            Polygon obstacle = new Polygon();
            obstacle.SetPoints(new Vector2[] {
                new Vector2(2f, 2f),
                new Vector2(2f, 6f), // Top-left corner
                new Vector2(5f, 6f), // Top-right corner
                new Vector2(5f, 2f)
            });
            List<Polygon> obstacles = new List<Polygon> { obstacle };

            // 3. Define path nodes running horizontally at Y = 6.5
            // The vertical distance from the path (Y=6.5) to the wall (Y=6.0) is exactly 0.5.
            // This matches our agentRadius perfectly, meaning it touches the safety limit but doesn't overlap it!
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(2f, 6.5f), // Node 0 (Start)
                new Vector2(8f, 6.5f)  // Node 1 (End)
            };

            List<List<int>> pathEdges;

            // 4. Run your network generation
            CreatePathNetwork.Create(
                origin,
                size.x,
                size.y,
                obstacles,
                agentRadius,
                1f, 2f,
                ref pathNodes,
                out pathEdges,
                PathNetworkMode.Predefined
            );

            // 5. Assertions
            // Node 0 and Node 1 must successfully form a bidirectional edge connection
            Assert.That(pathEdges[0], Contains.Item(1),
                "The path runs exactly parallel to the obstacle wall at the safety radius threshold. It should be traversable.");
            Assert.That(pathEdges[1], Contains.Item(0),
                "The reverse edge link should also exist in the adjacency list.");
        }

        // Exactly Same location nodes
        [Test]
        public void TestValid_NodesArbitrarilyCloseOrIdentical()
        {
            // 1. Set up standard open canvas parameters
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>(); // Keep clear of obstructions
            float agentRadius = 0.1f;

            // 2. Define nodes with overlapping and microscopic separations
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(5f, 5f),      // Node 0: Exact same spot as Node 1
                new Vector2(5f, 5f),      // Node 1: Exact same spot as Node 0
                new Vector2(2f, 2f),      // Node 2: Microscopic distance from Node 3
                new Vector2(2f, 2.00001f) // Node 3: Only 0.00001 units away!
            };

            List<List<int>> pathEdges;

            // 3. Run your network generation
            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // 4. Assert that the identical nodes (0 and 1) successfully connected
            Assert.That(pathEdges[0], Contains.Item(1),
                "Nodes at the exact same location in open space should be successfully connected.");
            Assert.That(pathEdges[1], Contains.Item(0));

            // 5. Assert that the microscopically close nodes (2 and 3) successfully connected
            Assert.That(pathEdges[2], Contains.Item(3),
                "Nodes located arbitrarily close to each other in open space should be successfully connected.");
            Assert.That(pathEdges[3], Contains.Item(2));
        }

        [Test]
        public void TestGraphCharacteristicsAndFullReachability()
        {
            // 1. Set up a standard open canvas with 4 nodes forming a clear path loop
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>();
            float agentRadius = 0.1f;

            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(5f, 2f), // Node 0 (Bottom)
                new Vector2(2f, 5f), // Node 1 (Left)
                new Vector2(5f, 8f), // Node 2 (Top)
                new Vector2(8f, 5f)  // Node 3 (Right)
            };

            List<List<int>> pathEdges;

            // 2. Execute network generation
            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // =========================================================================
            // PART A: GRAPH CHARACTERISTICS VALIDATION
            // =========================================================================

            // Rule: PathNodes and pathEdges must be the same length
            Assert.That(pathEdges, Is.Not.Null, "The outer pathEdges list must not be null.");
            Assert.That(pathEdges.Count, Is.EqualTo(pathNodes.Count), "PathNodes and pathEdges must be the exact same length.");

            // Track which nodes actually ended up being valid (clipping nodes won't have edges)
            HashSet<int> expectedValidNodeIndices = new HashSet<int>();
            for (int i = 0; i < pathNodes.Count; i++)
            {
                // Simple bounds check matching your algorithm's filter criteria
                if (pathNodes[i].x >= origin.x + agentRadius &&
                    pathNodes[i].x <= origin.x + size.x - agentRadius &&
                    pathNodes[i].y >= origin.y + agentRadius &&
                    pathNodes[i].y <= origin.y + size.y - agentRadius)
                {
                    expectedValidNodeIndices.Add(i);
                }
            }

            for (int i = 0; i < pathEdges.Count; i++)
            {
                List<int> neighbors = pathEdges[i];

                // Rule: Edge lists should never be null (empty is allowed)
                Assert.That(neighbors, Is.Not.Null, $"Edge list at index {i} is null.");

                // Rule: Nodes should not have an edge directly back to itself (No Self-Edges)
                Assert.That(neighbors, Is.Not.Contains(i), $"Node {i} contains a self-edge linking back to itself.");

                // Rule: There should be no duplicate edges in each edge list
                var uniqueNeighborsCount = neighbors.Distinct().Count();
                Assert.That(neighbors.Count, Is.EqualTo(uniqueNeighborsCount), $"Node {i} contains duplicate connections in its neighbor list.");

                foreach (int neighborIndex in neighbors)
                {
                    // Rule: Edge lists should not reference non-existent node indexes
                    Assert.That(neighborIndex, Is.GreaterThanOrEqualTo(0), $"Node {i} references a negative node index: {neighborIndex}.");
                    Assert.That(neighborIndex, Is.LessThan(pathNodes.Count), $"Node {i} references an out-of-range node index: {neighborIndex}.");

                    // Rule: Valid edges should have a corresponding edge going opposite direction (Bidirectional Symmetry)
                    List<int> reverseNeighbors = pathEdges[neighborIndex];
                    Assert.That(reverseNeighbors, Contains.Item(i),
                        $"Graph asymmetry found! Node {i} links to Node {neighborIndex}, but Node {neighborIndex} does not link back to Node {i}.");
                }
            }

            // =========================================================================
            // PART B: REACHABILITY VALIDATION (BFS Traversal)
            // =========================================================================
            if (expectedValidNodeIndices.Count > 0)
            {
                // Start traversal from the first valid node found
                int startNode = expectedValidNodeIndices.First();

                Queue<int> queue = new Queue<int>();
                HashSet<int> visited = new HashSet<int>();

                queue.Enqueue(startNode);
                visited.Add(startNode);

                while (queue.Count > 0)
                {
                    int current = queue.Dequeue();

                    foreach (int neighbor in pathEdges[current])
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                // Rule: An agent must be able to navigate from any path node to any other path node
                // The number of visited nodes via edges must match our total expected valid nodes count
                Assert.That(visited.Count, Is.EqualTo(expectedValidNodeIndices.Count),
                    $"Graph is disconnected! Traversal could only reach {visited.Count} out of {expectedValidNodeIndices.Count} valid nodes. " +
                    "An agent cannot navigate seamlessly across the entire network.");
            }

            
        }

        [Test]
        public void TestInvalid_NoSelfEdgesAllowed()
        {
            // 1. Setup a basic canvas with a single node in open space
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            List<Polygon> obstacles = new List<Polygon>();
            float agentRadius = 0.5f;

            List<Vector2> pathNodes = new List<Vector2>()
                {
                    new Vector2(5f, 5f) // Node 0
                };

            List<List<int>> pathEdges;

            // 2. Run network generation
            CreatePathNetwork.Create(origin, size.x, size.y, obstacles, agentRadius, 1f, 2f, ref pathNodes, out pathEdges, PathNetworkMode.Predefined);

            // 3. Assert that Node 0 has absolutely no connections, especially not to index 0
            Assert.That(pathEdges[0], Is.Empty, "A path network node must never form a direct edge back to itself.");
        }

        //[Test]
        public void TestValid_NodeTouchingCornerMovingSouthwest()
        {
            // 1. Setup canvas dimensions
            Vector2 origin = new Vector2(0f, 0f);
            Vector2 size = new Vector2(10f, 10f);
            float agentRadius = 0.5f;

            // 2. Create a square obstacle from X: [2 to 4], Y: [4 to 6]
            // The bottom-right corner vertex sits perfectly at (4.0, 4.0)
            Polygon obstacle = new Polygon();
            obstacle.SetPoints(new Vector2[] {
                new Vector2(2f, 6f), // Top-Left
                new Vector2(4f, 6f), // Top-Right
                new Vector2(4f, 4f), // Bottom-Right Corner Vertex!
                new Vector2(2f, 4f)  // Bottom-Left
            });
            List<Polygon> obstacles = new List<Polygon> { obstacle };

            // 3. Define path nodes
            // Node 0 sits exactly on the bottom-right vertex (4, 4)
            // Node 1 sits exactly 2 units away at a 45-degree angle southwest (2, 2)
            List<Vector2> pathNodes = new List<Vector2>()
            {
                new Vector2(4f, 4f), // Node 0 (Touches bottom-right corner)
                new Vector2(2f, 2f)  // Node 1 (45 degrees Southwest in open space)
            };

            List<List<int>> pathEdges;

            // 4. Run your network generation
            CreatePathNetwork.Create(
                origin,
                size.x,
                size.y,
                obstacles,
                agentRadius,
                1f, 2f,
                ref pathNodes,
                out pathEdges,
                PathNetworkMode.Predefined
            );

            // 5. Assertions
            // Thanks to the 'startPoint != nodeAInt' exclusion bypass, Node 0 and Node 1 
            // should now successfully connect!
            Assert.That(pathEdges[0], Contains.Item(1),
                "Node 0 is touching the corner vertex but traveling away into open space. The edge should be successfully created.");
            Assert.That(pathEdges[1], Contains.Item(0),
                "The reverse edge link from Node 1 back to Node 0 must also exist.");
        }

        // PoV

        // The Concave Obstacle Corner Inversion
        [Test]
        public void TestPoV_InvertsBisectorOnConcaveCorner()
        {
            // 1. Setup canvas dimensions
            Vector2 origin = new Vector2(0f, 0f);
            float width = 20f;
            float height = 20f;
            float agentRadius = 1.0f;

            // 2. Create an L-shaped obstacle creating a prominent concave corner at (10, 10)
            Polygon LObstacle = new Polygon();
            LObstacle.SetPoints(new Vector2[] {
                new Vector2(5f, 5f),
                new Vector2(15f, 5f),
                new Vector2(15f, 15f),
                new Vector2(10f, 15f),
                new Vector2(10f, 10f), // Concave target vertex!
                new Vector2(5f, 10f)
            });
            List<Polygon> obstacles = new List<Polygon> { LObstacle };

            List<Vector2> pathNodes = new List<Vector2>();
            List<List<int>> pathEdges;

            // 3. Run network in Points of Visibility mode
            CreatePathNetwork.Create(
                origin, width, height,
                obstacles, agentRadius,
                0f, 0f,
                ref pathNodes, out pathEdges,
                PathNetworkMode.PointsOfVisibility
            );

            // 4. Assertions
            // Ensure that at least one generated node sits comfortably clear of the corner 
            // out in open southwest space (x < 10 and y < 10)
            bool foundValidOpenNode = false;
            foreach (Vector2 node in pathNodes)
            {
                if (node.x < 10f && node.y < 10f)
                {
                    foundValidOpenNode = true;
                    break;
                }
            }

            Assert.IsTrue(foundValidOpenNode,
                "The PoV algorithm left the node inside or on the boundary edge of the concave corner pocket instead of extending it safely into clear navigable space.");
        }

        // The Colinear Edge Division by zero protection
        [Test]
        public void TestPoV_HandlesCollinearVerticesWithoutCrashing()
        {
            Vector2 origin = new Vector2(0f, 0f);
            float width = 15f;
            float height = 15f;
            float agentRadius = 0.5f;

            // 2. Create an artificial polygon containing a completely flat vertical line stretch: 
            // Point (5,5) to (5,10) to (5,15). The intermediate vertex at (5,10) has a collinear 180-degree turn angle.
            Polygon flatWallObstacle = new Polygon();
            flatWallObstacle.SetPoints(new Vector2[] {
                new Vector2(5f, 5f),
                new Vector2(5f, 10f),  // Perfectly straight collinear node!
                new Vector2(5f, 15f),
                // Close out shape
                new Vector2(2f, 15f),
                new Vector2(2f, 5f)
            });
            List<Polygon> obstacles = new List<Polygon> { flatWallObstacle };

            List<Vector2> pathNodes = new List<Vector2>();
            List<List<int>> pathEdges;

            // 3. Execution (Assert it doesn't drop to infinite scale or freeze code execution loops)
            Assert.DoesNotThrow(() => {
                CreatePathNetwork.Create(
                    origin, width, height,
                    obstacles, agentRadius,
                    0f, 0f,
                    ref pathNodes, out pathEdges,
                    PathNetworkMode.PointsOfVisibility
                );
            }, "The bisector logic threw an exception or dropped into a division-by-zero loop on a flat collinear wall segment.");
        }

        // The Multi-Obstacle Sight Blockage Guardrail
        [Test]
        public void TestPoV_ConnectsVisibleNodesButBlocksThroughForeignObstacles()
        {
            Vector2 origin = new Vector2(0f, 0f);
            float width = 30f;
            float height = 30f;
            float agentRadius = 0.5f;

            // Obstacle 1: Box sitting on left flank
            Polygon boxLeft = new Polygon();
            boxLeft.SetPoints(new Vector2[] {
                new Vector2(2f, 12f), new Vector2(6f, 12f), new Vector2(6f, 8f), new Vector2(2f, 8f)
            });

            // Obstacle 2: Box sitting directly in the center, blocking direct cross-sight
            Polygon boxCenterBlocker = new Polygon();
            boxCenterBlocker.SetPoints(new Vector2[] {
                new Vector2(12f, 14f), new Vector2(16f, 14f), new Vector2(16f, 6f), new Vector2(12f, 6f)
            });

            // Obstacle 3: Box sitting on right flank
            Polygon boxRight = new Polygon();
            boxRight.SetPoints(new Vector2[] {
                new Vector2(22f, 12f), new Vector2(26f, 12f), new Vector2(26f, 8f), new Vector2(22f, 8f)
            });

            List<Polygon> obstacles = new List<Polygon> { boxLeft, boxCenterBlocker, boxRight };
            List<Vector2> pathNodes = new List<Vector2>();
            List<List<int>> pathEdges;

            // 3. Run network in PoV Mode
            CreatePathNetwork.Create(
                origin, width, height,
                obstacles, agentRadius,
                0f, 0f,
                ref pathNodes, out pathEdges,
                PathNetworkMode.PointsOfVisibility
            );

            // 4. Identify indices of interest
            // Find the node that belongs to the rightmost corner of boxLeft (around x ~ 6.5, y ~ 12.5)
            // Find the node that belongs to the leftmost corner of boxRight (around x ~ 21.5, y ~ 12.5)
            int leftNodeIndex = -1;
            int rightNodeIndex = -1;

            for (int i = 0; i < pathNodes.Count; i++)
            {
                if (pathNodes[i].x > 6f && pathNodes[i].x < 7f) leftNodeIndex = i;
                if (pathNodes[i].x > 21f && pathNodes[i].x < 22f) rightNodeIndex = i;
            }

            // 5. Run Structural Assertions
            if (leftNodeIndex != -1 && rightNodeIndex != -1)
            {
                Assert.That(pathEdges[leftNodeIndex], Does.Not.Contain(rightNodeIndex.ToString()),
                    "A visibility edge was incorrectly sliced right through the solid center blocking obstacle!");
            }
        }

        // A too small obstacle (smaller than agent)

        [Test]
        public void TestPoV_MicroObstacleNodesDoNotCrossOverCenter()
        {
            Vector2 origin = new Vector2(0f, 0f);
            float width = 15f;
            float height = 15f;
            float agentRadius = 1.0f;

            Polygon squishedObstacle = new Polygon();
            squishedObstacle.SetPoints(new Vector2[] {
                new Vector2(5.0f, 5.3f), // Top-Left (Index 0)
                new Vector2(6.5f, 5.3f), // Top-Right
                new Vector2(6.5f, 5.0f), // Bottom-Right
                new Vector2(5.0f, 5.0f)  // Bottom-Left
            });
            List<Polygon> obstacles = new List<Polygon> { squishedObstacle };

            List<Vector2> pathNodes = new List<Vector2>();
            List<List<int>> pathEdges;

            CreatePathNetwork.Create(
                origin, width, height,
                obstacles, agentRadius,
                0f, 0f,
                ref pathNodes, out pathEdges,
                PathNetworkMode.PointsOfVisibility
            );

            // The center point of our squished rectangle sits at X = 5.75, Y = 5.15
            // The waypoint generated by the Top-Left vertex (5.0, 5.3) MUST remain 
            // to the Left (X < 5.75) and Top (Y > 5.15) of the center.
            if (pathNodes.Count >= 4)
            {
                Vector2 topLeftWaypoint = pathNodes[0]; // Matching the first corner processed

                Assert.IsTrue(topLeftWaypoint.x < 5.75f, "Top-Left waypoint overshot past the obstacle's right flank!");
                Assert.IsTrue(topLeftWaypoint.y > 5.15f, "Top-Left waypoint overshot underneath the obstacle's bottom flank!");
            }
        }

    }
}
