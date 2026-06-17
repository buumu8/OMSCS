// compile_check
// Remove the line above if you are subitting to GradeScope for a grade. But leave it if you only want to check
// that your code compiles and the autograder can access your public methods.

using System.Collections;
using System.Collections.Generic;
using Priority_Queue;
using UnityEngine;


namespace GameAICourse
{


    public class AStarPathSearchImpl
    {

        // Please change this string to your name
        public const string StudentAuthorName = "Jettapol Tuetrakul";


        // Null Heuristic for Dijkstra
        public static float HeuristicNull(Vector2 nodeA, Vector2 nodeB)
        {
            return 0f;
        }

        // Null Cost for Greedy Best First
        public static float CostNull(Vector2 nodeA, Vector2 nodeB)
        {
            return 0f;
        }



        // Heuristic distance fuction implemented with manhattan distance
        public static float HeuristicManhattan(Vector2 nodeA, Vector2 nodeB)
        {
            //STUDENT CODE HERE

            // The following code is just a placeholder so that the method has a valid return
            // You will replace it with the correct implementation
            // Reference: Manhattan distance between two points https://simple.wikipedia.org/wiki/Manhattan_distance
            return Mathf.Abs(nodeA.x - nodeB.x) + Mathf.Abs(nodeA.y - nodeB.y);

            //END CODE 
        }

        // Heuristic distance function implemented with Euclidean distance
        public static float HeuristicEuclidean(Vector2 nodeA, Vector2 nodeB)
        {
            //STUDENT CODE HERE

            // The following code is just a placeholder so that the method has a valid return
            // You will replace it with the correct implementation
            // Reference: Eucledean distance (2D) https://en.wikipedia.org/wiki/Euclidean_distance
            return Mathf.Sqrt((nodeA.x - nodeB.x) * (nodeA.x - nodeB.x) + (nodeA.y - nodeB.y) * (nodeA.y - nodeB.y));

            //END CODE 
        }


        // Cost is only ever called on adjacent nodes. So we will always use Euclidean distance.
        // We could use Manhattan dist for 4-way connected grids and avoid sqrroot and mults.
        // But we will avoid that for simplicity.
        public static float Cost(Vector2 nodeA, Vector2 nodeB)
        {
            //STUDENT CODE HERE

            // The following code is just a placeholder so that the method has a valid return
            // You will replace it with the correct implementation
            // As instructed, the Euclidean distance also used here.
            // Reference: Eucledean distance (2D) https://en.wikipedia.org/wiki/Euclidean_distance
            return Mathf.Sqrt((nodeA.x - nodeB.x) * (nodeA.x - nodeB.x) + (nodeA.y - nodeB.y) * (nodeA.y - nodeB.y));

            //END STUDENT CODE
        }



        public static PathSearchResultType FindPathIncremental(
            GetNodeCount getNodeCount,
            GetNode getNode,
            GetNodeAdjacencies getAdjacencies,
            CostCallback G,
            CostCallback H,
            int startNodeIndex, int goalNodeIndex,
            int maxNumNodesToExplore, bool doInitialization,
            ref int currentNodeIndex,
            ref Dictionary<int, PathSearchNodeRecord> searchNodeRecords,
            ref SimplePriorityQueue<int, float> openNodes, ref HashSet<int> closedNodes, ref List<int> returnPath)
        {
            PathSearchResultType pathResult = PathSearchResultType.InProgress;

            var nodeCount = getNodeCount();

            if (startNodeIndex >= nodeCount || goalNodeIndex >= nodeCount ||
                startNodeIndex < 0 || goalNodeIndex < 0 ||
                maxNumNodesToExplore <= 0 ||
                (!doInitialization &&
                 (openNodes == null || closedNodes == null || currentNodeIndex < 0 ||
                  currentNodeIndex >= nodeCount )))
            { 
                searchNodeRecords = new Dictionary<int, PathSearchNodeRecord>();
                openNodes = new SimplePriorityQueue<int, float>();
                closedNodes = new HashSet<int>();

                return PathSearchResultType.InitializationError;
            }

            // STUDENT CODE HERE

            // The following code is just a placeholder so that the method has a valid return
            // You will replace it with the correct implementation



            // Follows along the updated Millington Pseudocode from the lecture
            // Reference: Ian Millington, AI for Games, 3rd edition
            // https://learning.oreilly.com/library/view/ai-for-games/9781351053280/

            Vector2 goalNode = getNode(goalNodeIndex);

            // Initialization
            // Similar to GreedySimplePathSearchImpl.cs
            if (doInitialization)
            {
                // Initialize the record for the start node.

                currentNodeIndex = startNodeIndex;
                searchNodeRecords = new Dictionary<int, PathSearchNodeRecord>();
                var startNodeRecord = new PathSearchNodeRecord(currentNodeIndex)
                {
                    FromNodeIndex = -1,
                    CostSoFar = 0f,
                    EstimatedTotalCost = H(getNode(startNodeIndex), goalNode)
                };
                searchNodeRecords.Add(startNodeRecord.NodeIndex, startNodeRecord);

                // Initialize the open and closed lists.

                openNodes = new SimplePriorityQueue<int, float>();
                openNodes.Enqueue(startNodeRecord.NodeIndex, startNodeRecord.EstimatedTotalCost);
                closedNodes = new HashSet<int>();
                returnPath = new List<int>();
            }

            // Iterate through processing each node.

            int nodesExploredThisFrame = 0;

            while ( openNodes.Count > 0)
            {


                // Find the smallest element in the open list (using the estimatedTotalCost)
                currentNodeIndex = openNodes.Dequeue();
                Vector2 current = getNode(currentNodeIndex);

                nodesExploredThisFrame++;

                // If it is the goal node, then terminate
                if (currentNodeIndex == goalNodeIndex)
                {
                    closedNodes.Add(currentNodeIndex);
                    break;
                }

                // Otherwise get its outgoing connections
                List<int> connections = getAdjacencies(currentNodeIndex);

                // Loop through each connection in turn
                foreach (int connection in connections) {

                    // Get the cost estimate for the end node.
                    int endNodeIndex = connection;
                    Vector2 endNode = getNode(endNodeIndex);

                    float endNodeCost = searchNodeRecords[currentNodeIndex].CostSoFar + G(current, endNode);
                    float endNodeHeuristic = H(endNode, goalNode);
                    float endNodeEstimatedTotal = endNodeCost + endNodeHeuristic;

                    // If the node is closed we may have to skip, or remove it from the closed list
                    if (closedNodes.Contains(endNodeIndex))
                    {
                        // Here we find the record in the closed list corresponding to the endnode
                        // If we didn't find a shorter route, skip
                        if (searchNodeRecords[endNodeIndex].EstimatedTotalCost <= endNodeEstimatedTotal)
                        {
                            continue;
                        }

                        // Otherwise remove it from the closed list.
                        closedNodes.Remove(endNodeIndex);
                    }
                    // Skip if the node is open and we've not found a better route
                    else if (openNodes.Contains(endNodeIndex))
                    {
                        // Here we find the record in the open list corresponding to the endNode
                        // If our route is no better, then skip.
                        if (searchNodeRecords[endNodeIndex].EstimatedTotalCost <= endNodeEstimatedTotal)
                        {
                            continue;
                        }
                    }
                    // Otherwise we know we've got an unvisited node, so make a record for it.
                    else
                    {
                        PathSearchNodeRecord newRecord = new PathSearchNodeRecord(endNodeIndex);
                        searchNodeRecords[endNodeIndex] = newRecord;
                    }

                    // We're here if we need to update the node. Update the cost. estimate and connection.
                    searchNodeRecords[endNodeIndex].CostSoFar = endNodeCost;
                    searchNodeRecords[endNodeIndex].FromNodeIndex = currentNodeIndex;
                    searchNodeRecords[endNodeIndex].EstimatedTotalCost = endNodeEstimatedTotal;

                    // And add it to the open list
                    if (!openNodes.Contains(endNodeIndex))
                    {
                        openNodes.Enqueue(endNodeIndex, searchNodeRecords[endNodeIndex].EstimatedTotalCost);
                    }
                    else
                    {
                        openNodes.UpdatePriority(endNodeIndex, searchNodeRecords[endNodeIndex].EstimatedTotalCost);
                    }
                }
                // We've finished looking at the connections for the current node, so add it to the closed list, and remove it from the open list.
                //openNodes.Remove(currentNodeIndex); <- already dequeue above
                closedNodes.Add(currentNodeIndex);

                // Exit loop if node explore count exceeding max
                if (nodesExploredThisFrame >= maxNumNodesToExplore && openNodes.Count > 0)
                {
                    pathResult = PathSearchResultType.InProgress;
                    break;
                }
            }

            // We're here if we've either found the goal, or if we've no more nodes to search, find which.

            if (currentNodeIndex == goalNodeIndex)
            {
                pathResult = PathSearchResultType.Complete;
            }
            // Referenced codes from BasicPathSearchImple.cs
            else if (openNodes.Count <= 0)
            {
                pathResult = PathSearchResultType.Partial;
                int closest = -1;
                float closestDist = float.MaxValue;
                foreach (var kv in searchNodeRecords)
                {
                    var nrec = kv.Value;
                    float d = H(getNode(nrec.NodeIndex), goalNode);
                    if (d < closestDist)
                    {
                        closest = kv.Key;
                        closestDist = d;
                    }
                }
                if (closest >= 0)
                {
                    currentNodeIndex = closest;
                }
            }
            else
            {
                pathResult = PathSearchResultType.InProgress;
            }

            // Compile the list of connections in the path. 
            // Referenced codes from BasicPathSearchImple.cs
            if (pathResult != PathSearchResultType.InProgress)
            {
                // processing complete, a path (possibly partial) can be generated returned
                returnPath = new List<int>();
                int traceNodeIndex = currentNodeIndex;

                while (traceNodeIndex != startNodeIndex)
                {
                    returnPath.Add(traceNodeIndex);
                    traceNodeIndex = searchNodeRecords[traceNodeIndex].FromNodeIndex;
                }
                returnPath.Add(startNodeIndex);
                returnPath.Reverse();
            }

            return pathResult;

            //END STUDENT CODE HERE
        }

    }

}