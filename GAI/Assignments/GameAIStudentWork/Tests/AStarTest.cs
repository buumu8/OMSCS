using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

using GameAICourse;

namespace Tests
{
    public class AStarTest
    {
        // You can run the tests in this class in the Unity Editor if you open
        // the Test Runner Window and choose the EditMode tab


        // Annotate methods with [Test] or [TestCase(...)] to create tests like this one!
        [Test]
        public void TestName()
        {
            // Tests are performed through assertions. You can Google NUnit Assertion
            // documentation to learn about them. Several examples follow.
            Assert.That(AStarPathSearchImpl.StudentAuthorName, Is.Not.Contains("George P. Burdell"),
                "You forgot to change to your name!");
        }


        [TestCase(true)]
        [TestCase(false)]
        public void BasicTest(bool incrementalSearch)
        {

            Vector2[] _nodes = new Vector2[] {
                new Vector2(0.0f, 0.0f), //0
                new Vector2(0.0f, 1.0f), //1
                new Vector2(0.0f, 2.0f), //2
                new Vector2(0.0f, 3.0f), //3
                new Vector2(0.0f, 4.0f), //4
                new Vector2(0.0f, 5.0f), //5
            };
            int[][] _edges = new int[][] {
                new int[] {1 },         //0
                new int[] {2, 0 },      //1
                new int[] {3, 1 },      //2
                new int[] {4, 2 },      //3
                new int[] {5, 3 },      //4
                new int[] {4 }          //5
            };

            List<Vector2> nodes = new List<Vector2>(_nodes);
            List<List<int>> edges = new List<List<int>>();

            foreach (var eArray in _edges)
            {
                var elist = new List<int>(eArray);
                edges.Add(elist);
            }

            CostCallback G = AStarPathSearchImpl.Cost;
            CostCallback H = AStarPathSearchImpl.HeuristicEuclidean;

            var startNode = 0;
            var goalNode = nodes.Count - 1;

            var maxNumNodesToExplore = incrementalSearch ? 1 : int.MaxValue;

            int currentNodeIndex = 0;

            Dictionary<int, PathSearchNodeRecord> searchNodeRecord = null;

            Priority_Queue.SimplePriorityQueue<int, float> openNodes = null;

            HashSet<int> closedNodes = null;

            List<int> returnPath = null;

            var ret = PathSearchResultType.InProgress;

            int attempts = 0;

            int maxAllowedAttempts = 20;

            do
            {
                var init = attempts <= 0;

                ++attempts;

                ret = AStarPathSearchImpl.FindPathIncremental(
                    () => { return nodes.Count; },
                    (nindex) => { return nodes[nindex]; },
                    (nindex) => { return edges[nindex]; },
                    G, H,
                    startNode, goalNode, maxNumNodesToExplore, init,
                    ref currentNodeIndex, ref searchNodeRecord, ref openNodes, ref closedNodes,
                    ref returnPath);
            }
            while (ret == PathSearchResultType.InProgress && attempts < maxAllowedAttempts);

            Debug.Log($"Number of updates: {attempts}");

            Assert.That(ret, Is.EqualTo(PathSearchResultType.Complete));
            Assert.That(returnPath, Does.Contain(goalNode));

            if (incrementalSearch)
                Assert.That(attempts, Is.GreaterThan(1));
            else
                Assert.That(attempts, Is.EqualTo(1));

            // TODO write some good assertions as this test is incomplete

        }

        // TODO write more tests!
        private List<Vector2> simpleNodes;
        private List<List<int>> simpleEdges;

        [SetUp]
        public void Init()
        {
            // Direct 6-node linear path graph setup
            simpleNodes = new List<Vector2>
            {
                new Vector2(0.0f, 0.0f), // 0
                new Vector2(0.0f, 1.0f), // 1
                new Vector2(0.0f, 2.0f), // 2
                new Vector2(0.0f, 3.0f), // 3
                new Vector2(0.0f, 4.0f), // 4
                new Vector2(0.0f, 5.0f), // 5
            };

            // Bidirectional explicit connections to ensure structural optimization runs accurately
            simpleEdges = new List<List<int>>
            {
                new List<int> { 1 },       // 0 -> 1
                new List<int> { 0, 2 },    // 1 -> 0, 2
                new List<int> { 1, 3 },    // 2 -> 1, 3
                new List<int> { 2, 4 },    // 3 -> 2, 4
                new List<int> { 3, 5 }, // 4 -> 3, 5
                new List<int> { 4 }        // 5 -> 4
            };
        }

        [Test]
        public void Test_DijkstraMode_NullHeuristic()
        {
            CostCallback G = AStarPathSearchImpl.Cost;
            CostCallback H = AStarPathSearchImpl.HeuristicNull;

            int startNode = 0;
            int goalNode = 3;

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> searchNodeRecord = null;
            Priority_Queue.SimplePriorityQueue<int, float> openNodes = null;
            HashSet<int> closedNodes = null;
            List<int> returnPath = null;

            var ret = PathSearchResultType.InProgress;
            int attempts = 0;

            do
            {
                var init = attempts <= 0;
                ++attempts;

                ret = AStarPathSearchImpl.FindPathIncremental(
                    () => simpleNodes.Count,
                    (idx) => simpleNodes[idx],
                    (idx) => simpleEdges[idx],
                    G, H,
                    startNode, goalNode, int.MaxValue, init,
                    ref currentNodeIndex, ref searchNodeRecord, ref openNodes, ref closedNodes, ref returnPath
                );
            } while (ret == PathSearchResultType.InProgress && attempts < 20);

            Assert.That(ret, Is.EqualTo(PathSearchResultType.Complete), "Dijkstra loop failed to reach goal node.");
            Assert.That(returnPath, Is.Not.Null);
            Assert.That(returnPath[0], Is.EqualTo(startNode));
            Assert.That(returnPath[returnPath.Count - 1], Is.EqualTo(goalNode));
        }

        [Test]
        public void Test_GreedyBestFirstMode_NullCost()
        {
            CostCallback G = AStarPathSearchImpl.CostNull;
            CostCallback H = AStarPathSearchImpl.HeuristicManhattan;

            int startNode = 0;
            int goalNode = 5;

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> searchNodeRecord = null;
            Priority_Queue.SimplePriorityQueue<int, float> openNodes = null;
            HashSet<int> closedNodes = null;
            List<int> returnPath = null;

            var ret = PathSearchResultType.InProgress;
            int attempts = 0;

            do
            {
                var init = attempts <= 0;
                ++attempts;

                ret = AStarPathSearchImpl.FindPathIncremental(
                    () => simpleNodes.Count,
                    (idx) => simpleNodes[idx],
                    (idx) => simpleEdges[idx],
                    G, H,
                    startNode, goalNode, int.MaxValue, init,
                    ref currentNodeIndex, ref searchNodeRecord, ref openNodes, ref closedNodes, ref returnPath
                );
            } while (ret == PathSearchResultType.InProgress && attempts < 20);

            Assert.That(ret, Is.EqualTo(PathSearchResultType.Complete), "Greedy Best-First loop failed to reach goal node.");
            Assert.That(returnPath, Is.Not.Null);
            Assert.That(returnPath[0], Is.EqualTo(startNode));
            Assert.That(returnPath[returnPath.Count - 1], Is.EqualTo(goalNode));
        }

        [Test]
        public void Test_InitializationError_ValidationGuards()
        {
            int invalidStartNode = -5;
            int goalNode = 2;

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> searchNodeRecord = null;
            Priority_Queue.SimplePriorityQueue<int, float> openNodes = null;
            HashSet<int> closedNodes = null;
            List<int> returnPath = null;

            PathSearchResultType result = AStarPathSearchImpl.FindPathIncremental(
                () => simpleNodes.Count,
                (idx) => simpleNodes[idx],
                (idx) => simpleEdges[idx],
                AStarPathSearchImpl.Cost, AStarPathSearchImpl.HeuristicEuclidean,
                invalidStartNode, goalNode, int.MaxValue, true,
                ref currentNodeIndex, ref searchNodeRecord, ref openNodes, ref closedNodes, ref returnPath
            );

            Assert.That(result, Is.EqualTo(PathSearchResultType.InitializationError));
            Assert.That(searchNodeRecord, Is.Not.Null);
            Assert.That(openNodes, Is.Not.Null);
            Assert.That(closedNodes, Is.Not.Null);
        }

        [Test]
        public void Test_GreedyBestFirst_EqualCostPaths()
        {
            List<Vector2> nodes = new List<Vector2>
            {
                new Vector2(0,0), //0
                new Vector2(1,0), //1
                new Vector2(2,0), //2
                new Vector2(3,0)  //3
            };

            List<List<int>> edges = new List<List<int>>
            {
                new List<int>{1},      //0
                new List<int>{0,2},    //1
                new List<int>{1,3},    //2
                new List<int>{2}       //3
            };

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            var result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Count,
                i => nodes[i],
                i => edges[i],
                AStarPathSearchImpl.CostNull,
                AStarPathSearchImpl.HeuristicManhattan,
                0,
                3,
                int.MaxValue,
                true,
                ref currentNodeIndex,
                ref records,
                ref open,
                ref closed,
                ref path
            );

            Assert.That(result, Is.EqualTo(PathSearchResultType.Complete));
            Assert.That(path, Is.EqualTo(new List<int> { 0, 1, 2, 3 }));
        }

        [Test]
        public void Test_ReopenClosedNode_BetterPathFound()
        {
            List<Vector2> nodes = new List<Vector2>
            {
                new Vector2(0,0), //0
                new Vector2(10,0), //1
                new Vector2(1,0) //2
            };

            List<List<int>> edges = new List<List<int>>
            {
                new List<int>{1,2}, //0
                new List<int>{},    //1
                new List<int>{1}    //2
            };

            CostCallback customCost = (a, b) =>
            {
                if (a == nodes[0] && b == nodes[1]) return 100f;
                return 1f;
            };

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            var result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Count,
                i => nodes[i],
                i => edges[i],
                customCost,
                AStarPathSearchImpl.HeuristicNull,
                0,
                1,
                int.MaxValue,
                true,
                ref currentNodeIndex,
                ref records,
                ref open,
                ref closed,
                ref path
            );

            Assert.That(result, Is.EqualTo(PathSearchResultType.Complete));

            Assert.That(records[1].CostSoFar, Is.EqualTo(2f));

            Assert.That(path, Is.EqualTo(new List<int> { 0, 2, 1 }));
        }

        //[Test]
        //public void Test_BetterG_WorseF_StillUpdates()
        //{
        //    List<Vector2> nodes = new List<Vector2>
        //    {
        //        new Vector2(0,0), //0
        //        new Vector2(5,0), //1
        //        new Vector2(1,0), //2
        //        new Vector2(2,0)  //3
        //    };

        //    List<List<int>> edges = new List<List<int>>
        //    {
        //        new List<int>{1,2}, //0
        //        new List<int>{},    //1
        //        new List<int>{3},   //2
        //        new List<int>{1}    //3
        //    };

        //    CostCallback customCost = (a, b) =>
        //    {
        //        if (a == nodes[0] && b == nodes[1]) return 10f;

        //        return 1f;
        //    };

        //    CostCallback misleadingHeuristic = (a, b) =>
        //    {
        //        if (a == nodes[2]) return 100f;

        //        return 0f;
        //    };

        //    int currentNodeIndex = 0;
        //    Dictionary<int, PathSearchNodeRecord> records = null;
        //    Priority_Queue.SimplePriorityQueue<int, float> open = null;
        //    HashSet<int> closed = null;
        //    List<int> path = null;

        //    var result = AStarPathSearchImpl.FindPathIncremental(
        //        () => nodes.Count,
        //        i => nodes[i],
        //        i => edges[i],
        //        customCost,
        //        misleadingHeuristic,
        //        0,
        //        1,
        //        int.MaxValue,
        //        true,
        //        ref currentNodeIndex,
        //        ref records,
        //        ref open,
        //        ref closed,
        //        ref path
        //    );

        //    Assert.That(result, Is.EqualTo(PathSearchResultType.Complete));

        //    Assert.That(records[1].CostSoFar, Is.EqualTo(3f));

        //    Assert.That(path, Is.EqualTo(new List<int> { 0, 2, 3, 1 }));
        //}

        [Test]
        public void Test_UnreachableGoal_ReturnsClosestNode()
        {
            List<Vector2> nodes = new List<Vector2>
            {
                new Vector2(0,0), //0
                new Vector2(1,0), //1
                new Vector2(2,0), //2
                new Vector2(10,0) //3 isolated goal
            };

                    List<List<int>> edges = new List<List<int>>
            {
                new List<int>{1},
                new List<int>{2},
                new List<int>{},
                new List<int>{}
            };

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            var result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Count,
                i => nodes[i],
                i => edges[i],
                AStarPathSearchImpl.Cost,
                AStarPathSearchImpl.HeuristicEuclidean,
                0,
                3,
                int.MaxValue,
                true,
                ref currentNodeIndex,
                ref records,
                ref open,
                ref closed,
                ref path
            );

            Assert.That(result, Is.EqualTo(PathSearchResultType.Partial));

            Assert.That(currentNodeIndex, Is.EqualTo(2));

            Assert.That(path, Is.EqualTo(new List<int> { 0, 1, 2 }));
        }

        [Test]
        public void Test_UnreachableGoal_ReturnsClosestReachableNode()
        {
            List<Vector2> nodes = new List<Vector2>
            {
                new Vector2(0,0), //0 start
                new Vector2(1,0), //1
                new Vector2(2,0), //2 closest reachable
                new Vector2(10,0) //3 unreachable goal
            };

            List<List<int>> edges = new List<List<int>>
            {
                new List<int>{1}, //0
                new List<int>{2}, //1
                new List<int>{},  //2 dead end
                new List<int>{}   //3 isolated
            };

            int currentNodeIndex = 0;

            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            var result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Count,
                i => nodes[i],
                i => edges[i],
                AStarPathSearchImpl.Cost,
                AStarPathSearchImpl.HeuristicEuclidean,
                0,
                3,
                int.MaxValue,
                true,
                ref currentNodeIndex,
                ref records,
                ref open,
                ref closed,
                ref path
            );

            Assert.That(result, Is.EqualTo(PathSearchResultType.Partial));

            // Should stop at node 2
            Assert.That(currentNodeIndex, Is.EqualTo(2));

            // Returned path should be valid
            Assert.That(path, Is.EqualTo(new List<int> { 0, 1, 2 }));
        }

        [Test]
        public void Test_ClosestNodeCanExistInOpenSet()
        {
            List<Vector2> nodes = new List<Vector2>
            {
                new Vector2(0,0), //0
                new Vector2(1,0), //1
                new Vector2(2,0), //2
                new Vector2(3,0), //3 closest discovered
                new Vector2(100,0) //4 unreachable goal
            };

            List<List<int>> edges = new List<List<int>>
            {
                new List<int>{1},
                new List<int>{2},
                new List<int>{3},
                new List<int>{},
                new List<int>{}
            };

            int currentNodeIndex = 0;

            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            PathSearchResultType result = PathSearchResultType.InProgress;

            int attempts = 0;

            do
            {
                bool init = attempts == 0;

                result = AStarPathSearchImpl.FindPathIncremental(
                    () => nodes.Count,
                    i => nodes[i],
                    i => edges[i],
                    AStarPathSearchImpl.Cost,
                    AStarPathSearchImpl.HeuristicEuclidean,
                    0,
                    4,
                    1, // incremental
                    init,
                    ref currentNodeIndex,
                    ref records,
                    ref open,
                    ref closed,
                    ref path
                );

                attempts++;

            } while (result == PathSearchResultType.InProgress && attempts < 10);

            Assert.That(result, Is.EqualTo(PathSearchResultType.Partial));

            // Closest reachable node should be node 3
            Assert.That(currentNodeIndex, Is.EqualTo(3));

            Assert.That(path, Is.EqualTo(new List<int> { 0, 1, 2, 3 }));
        }

        [Test]
        public void Test_ReachableGoal_DoesNotReturnPartial()
        {
            List<Vector2> nodes = new List<Vector2>
            {
                new Vector2(0,0),
                new Vector2(1,0),
                new Vector2(2,0)
            };

            List<List<int>> edges = new List<List<int>>
            {
                new List<int>{1},
                new List<int>{2},
                new List<int>{}
            };

            int currentNodeIndex = 0;

            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            var result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Count,
                i => nodes[i],
                i => edges[i],
                AStarPathSearchImpl.Cost,
                AStarPathSearchImpl.HeuristicEuclidean,
                0,
                2,
                int.MaxValue,
                true,
                ref currentNodeIndex,
                ref records,
                ref open,
                ref closed,
                ref path
            );

            Assert.That(result, Is.EqualTo(PathSearchResultType.Complete));

            Assert.That(path, Is.EqualTo(new List<int> { 0, 1, 2 }));
        }

        [Test]
        public void Test_UnreachableGoal_ReturnsClosestNode2()
        {
            Vector2[] nodes = new Vector2[]
            {
        new Vector2(0, 0), // 0 start cluster
        new Vector2(1, 0), // 1
        new Vector2(2, 0), // 2

        new Vector2(10, 10), // 3 (isolated cluster)
        new Vector2(11, 10), // 4
        new Vector2(12, 10), // 5 goal cluster
            };

            // Disconnected graph: two separate components
            int[][] edges = new int[][]
            {
        new int[] {1},    // 0
        new int[] {2},    // 1
        new int[] {1},    // 2

        new int[] {4},    // 3
        new int[] {5},    // 4
        new int[] {4},    // 5
            };

            List<Vector2> nodeList = new List<Vector2>(nodes);
            List<List<int>> edgeList = new List<List<int>>();

            foreach (var e in edges)
                edgeList.Add(new List<int>(e));

            int startNode = 0;
            int goalNode = 5; // unreachable from start cluster

            int currentNodeIndex = 0;
            Dictionary<int, PathSearchNodeRecord> records = null;
            Priority_Queue.SimplePriorityQueue<int, float> open = null;
            HashSet<int> closed = null;
            List<int> path = null;

            PathSearchResultType result;

            int attempts = 0;

            do
            {
                bool init = attempts == 0;
                attempts++;

                result = AStarPathSearchImpl.FindPathIncremental(
                    () => nodeList.Count,
                    (i) => nodeList[i],
                    (i) => edgeList[i],
                    AStarPathSearchImpl.Cost,
                    AStarPathSearchImpl.HeuristicEuclidean,
                    startNode,
                    goalNode,
                    int.MaxValue,
                    init,
                    ref currentNodeIndex,
                    ref records,
                    ref open,
                    ref closed,
                    ref path
                );

            } while (result == PathSearchResultType.InProgress && attempts < 50);

            Debug.Log("Result: " + result);
            Debug.Log("Closest Node Returned: " + currentNodeIndex);

            // Must NOT fail outright
            Assert.That(result, Is.EqualTo(PathSearchResultType.Partial));

            // Path must still be valid and start from start node
            Assert.That(path, Is.Not.Null);
            Assert.That(path[0], Is.EqualTo(startNode));

            // IMPORTANT: should end at closest reachable node (not goal)
            Assert.That(path[path.Count - 1], Is.Not.EqualTo(goalNode));

            // Ensure it is actually one of the explored nodes
            Assert.That(records.ContainsKey(currentNodeIndex), Is.True);
        }

        private float MockDistance(Vector2 a, Vector2 b)
        => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));

        [Test]
        public void Test_PerfectStraightLinePath_ReturnsComplete()
        {
            // Setup: A simple 3-node linear graph: (0) -> (1) -> (2)
            Vector2[] nodes = {
            new Vector2(0, 0), // Start (0)
            new Vector2(1, 0), // Mid   (1)
            new Vector2(2, 0)  // Goal  (2)
        };

            Dictionary<int, List<int>> adjacencies = new Dictionary<int, List<int>> {
            { 0, new List<int> { 1 } },
            { 1, new List<int> { 0, 2 } },
            { 2, new List<int> { 1 } }
        };

            // Out ref tracking variables required by FindPathIncremental
            int currentNodeIndex = -1;
            var searchNodeRecords = new Dictionary<int, PathSearchNodeRecord>();
            var openNodes = new Priority_Queue.SimplePriorityQueue<int, float>();
            var closedNodes = new HashSet<int>();
            var returnPath = new List<int>();

            PathSearchResultType result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Length,
                (idx) => nodes[idx],
                (idx) => adjacencies[idx],
                MockDistance,
                MockDistance,
                0, 2, // Start at 0, Goal at 2
                100,  // High iteration limit to finish in one run
                true, // doInitialization
                ref currentNodeIndex,
                ref searchNodeRecords,
                ref openNodes,
                ref closedNodes,
                ref returnPath
            );

            Assert.AreEqual(PathSearchResultType.Complete, result);
            Assert.AreEqual(3, returnPath.Count);
            Assert.AreEqual(0, returnPath[0]);
            Assert.AreEqual(1, returnPath[1]);
            Assert.AreEqual(2, returnPath[2]);
        }

        [Test]
        public void Test_IncrementalBudgetExhaustion_ReturnsInProgress()
        {
            // Setup: A long linear path of 5 nodes
            Vector2[] nodes = {
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(2, 0), new Vector2(3, 0), new Vector2(4, 0)
        };
            Dictionary<int, List<int>> adjacencies = new Dictionary<int, List<int>> {
            { 0, new List<int> { 1 } },
            { 1, new List<int> { 2 } },
            { 2, new List<int> { 3 } },
            { 3, new List<int> { 4 } },
            { 4, new List<int>() }
        };

            int currentNodeIndex = -1;
            var searchNodeRecords = new Dictionary<int, PathSearchNodeRecord>();
            var openNodes = new Priority_Queue.SimplePriorityQueue<int, float>();
            var closedNodes = new HashSet<int>();
            var returnPath = new List<int>();

            // Force an early suspension by setting maxNumNodesToExplore to only 2 nodes
            PathSearchResultType firstTickResult = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Length, (idx) => nodes[idx], (idx) => adjacencies[idx],
                MockDistance, MockDistance, 0, 4,
                2, true, // Max 2 iterations, initialize true
                ref currentNodeIndex, ref searchNodeRecords, ref openNodes, ref closedNodes, ref returnPath
            );

            Assert.AreEqual(PathSearchResultType.InProgress, firstTickResult);
            Assert.Greater(openNodes.Count, 0, "Open nodes should retain elements for subsequent frames");

            // Simulate subsequent frame update processing
            PathSearchResultType secondTickResult = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Length, (idx) => nodes[idx], (idx) => adjacencies[idx],
                MockDistance, MockDistance, 0, 4,
                100, false, // Process remaining nodes, initialize false
                ref currentNodeIndex, ref searchNodeRecords, ref openNodes, ref closedNodes, ref returnPath
            );

            Assert.AreEqual(PathSearchResultType.Complete, secondTickResult);
            Assert.AreEqual(5, returnPath.Count);
        }

        [Test]
        public void Test_CompletelyUnreachableGoal_ReturnsPartialWithoutCrashing()
        {
            // Setup: Node 0 and 1 are linked, but Goal (Node 2) is completely cut off on an island
            Vector2[] nodes = {
            new Vector2(0, 0), // Start (0)
            new Vector2(1, 0), // Dead End (1)
            new Vector2(5, 5)  // Isolated Goal (2)
        };
            Dictionary<int, List<int>> adjacencies = new Dictionary<int, List<int>> {
            { 0, new List<int> { 1 } },
            { 1, new List<int> { 0 } },
            { 2, new List<int>() }
        };

            int currentNodeIndex = -1;
            var searchNodeRecords = new Dictionary<int, PathSearchNodeRecord>();
            var openNodes = new Priority_Queue.SimplePriorityQueue<int, float>();
            var closedNodes = new HashSet<int>();
            var returnPath = new List<int>();

            // This test actively catches the FromNodeIndex backtrace bug (-1 Index KeyNotFoundException)
            Assert.DoesNotThrow(() => {
                PathSearchResultType result = AStarPathSearchImpl.FindPathIncremental(
                    () => nodes.Length, (idx) => nodes[idx], (idx) => adjacencies[idx],
                    MockDistance, MockDistance, 0, 2,
                    100, true,
                    ref currentNodeIndex, ref searchNodeRecords, ref openNodes, ref closedNodes, ref returnPath
                );

                Assert.AreEqual(PathSearchResultType.Partial, result);
                // Closest reachable node to the goal (5,5) is Node 1 (1,0)
                Assert.AreEqual(1, currentNodeIndex);
                Assert.Contains(0, returnPath);
                Assert.Contains(1, returnPath);
            });
        }

        [Test]
        public void Test_InvalidInputBoundaries_ReturnsInitializationError()
        {
            Vector2[] nodes = { new Vector2(0, 0), new Vector2(1, 1) };
            Dictionary<int, List<int>> adjacencies = new Dictionary<int, List<int>> {
            { 0, new List<int>() }, { 1, new List<int>() }
        };

            int currentNodeIndex = -1;
            var searchNodeRecords = new Dictionary<int, PathSearchNodeRecord>();
            var openNodes = new Priority_Queue.SimplePriorityQueue<int, float>();
            var closedNodes = new HashSet<int>();
            var returnPath = new List<int>();

            // Scenario: Requesting out-of-bounds start node index (99)
            PathSearchResultType result = AStarPathSearchImpl.FindPathIncremental(
                () => nodes.Length, (idx) => nodes[idx], (idx) => adjacencies[idx],
                MockDistance, MockDistance, 99, 1,
                100, true,
                ref currentNodeIndex, ref searchNodeRecords, ref openNodes, ref closedNodes, ref returnPath
            );

            Assert.AreEqual(PathSearchResultType.InitializationError, result);
        }
    }
}
