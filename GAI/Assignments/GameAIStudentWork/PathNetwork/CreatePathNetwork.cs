// compile_check
// Remove the line above if you are subitting to GradeScope for a grade. But leave it if you only want to check
// that your code compiles and the autograder can access your public methods.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameAICourse
{

    public class CreatePathNetwork
    {

        public const string StudentAuthorName = "Jettapol Tuetrakul";

        // Helper method provided to help you implement this file. Leave as is.
        // Returns Vector2 converted to Vector2Int according to default scaling factor (1000)
        public static Vector2Int ConvertToInt(Vector2 v)
        {
            return CG.Convert(v);
        }

        // Helper method provided to help you implement this file. Leave as is.
        // Returns float converted to int according to default scaling factor (1000)
        public static int ConvertToInt(float v)
        {
            return CG.Convert(v);
        }

        // Helper method provided to help you implement this file. Leave as is.
        // Returns Vector2Int converted to Vector2 according to default scaling factor (1000)
        public static Vector2 ConvertToFloat(Vector2Int v)
        {
            float f = 1f / (float)CG.FloatToIntFactor;
            return new Vector2(v.x * f, v.y * f);
        }

        // Helper method provided to help you implement this file. Leave as is.
        // Returns int converted to float according to default scaling factor (1000)
        public static float ConvertToFloat(int v)
        {
            float f = 1f / (float)CG.FloatToIntFactor;
            return v * f;
        }


        // Helper method provided to help you implement this file. Leave as is.
        // Returns true is segment AB intersects CD properly or improperly
        static public bool Intersects(Vector2Int a, Vector2Int b, Vector2Int c, Vector2Int d)
        {
            return CG.Intersect(a, b, c, d);
        }


        //Get the shortest distance from a point to a line
        //Line is defined by the lineStart and lineEnd points
        public static float DistanceToLineSegment(Vector2Int point, Vector2Int lineStart, Vector2Int lineEnd)
        {
            return CG.DistanceToLineSegment(point, lineStart, lineEnd);
        }


        //Get the shortest distance from a point to a line
        //Line is defined by the lineStart and lineEnd points
        public static float DistanceToLineSegment(Vector2 point, Vector2 lineStart, Vector2 lineEnd)
        {
            return CG.DistanceToLineSegment(point, lineStart, lineEnd);
        }


        // Helper method provided to help you implement this file. Leave as is.
        // Determines if a point is inside/on a CCW polygon and if so returns true. False otherwise.
        public static bool IsPointInPolygon(Vector2Int[] polyPts, Vector2Int point)
        {
            return CG.PointPolygonIntersectionType.Outside != CG.InPoly1(polyPts, point);
        }

        // Returns true iff p is strictly to the left of the directed
        // line through a to b.
        // You can use this method to determine if 3 adjacent CCW-ordered
        // vertices of a polygon form a convex or concave angle

        public static bool Left(Vector2Int a, Vector2Int b, Vector2Int p)
        {
            return CG.Left(a, b, p);
        }

        // Vector2 version of above
        public static bool Left(Vector2 a, Vector2 b, Vector2 p)
        {
            return CG.Left(CG.Convert(a), CG.Convert(b), CG.Convert(p));
        }

        private static bool IsPathObstructed(List<Polygon> obstacles, Vector2Int nodeA, Vector2Int nodeB, int agentRadiusInt,
            Vector2Int? parentVtxA = null, Vector2Int? parentVtxB = null)
        {
            foreach (Polygon obstacle in obstacles)
            {
                Vector2Int[] points = obstacle.getIntegerPoints();
                int count = points.Length;

                for (int i = 0; i < count; i++)
                {
                    Vector2Int obstacleStart = points[i];
                    Vector2Int obstacleEnd = points[(i + 1) % count];

                    // 1. HARD CROSSING CHECK
                    // If a line physically slices through a solid wall, it's an absolute block.
                    if (Intersects(nodeA, nodeB, obstacleStart, obstacleEnd))
                    {
                        return true;
                    }

                    // 2. TWO-WAY VERTEX PROXIMITY CHECK
                    // Check if the physical corners of the wall are sitting too close to the path line.
                    // Skip this check if the corner vertex is one of the path nodes themselves.
                    if (obstacleStart != nodeA && obstacleStart != nodeB)
                    {
                        if (Mathf.FloorToInt(DistanceToLineSegment(obstacleStart, nodeA, nodeB)) <= agentRadiusInt - 1)
                        {
                            return true;
                        }
                    }
                    if (obstacleEnd != nodeA && obstacleEnd != nodeB)
                    {
                        if (Mathf.FloorToInt(DistanceToLineSegment(obstacleEnd, nodeA, nodeB)) <= agentRadiusInt - 1)
                        {
                            return true;
                        }
                    }

                    // 3. TWO-WAY WALL SURFACE PROXIMITY CHECK (With Vertex-Level Amnesty)
                    // A wall segment is fundamentally a "parent wall" if EITHER of its endpoints 
                    // matches the parent vertex that gave birth to the node.
                    bool isParentWallOfA = parentVtxA.HasValue && (obstacleStart == parentVtxA.Value || obstacleEnd == parentVtxA.Value);
                    bool isParentWallOfB = parentVtxB.HasValue && (obstacleStart == parentVtxB.Value || obstacleEnd == parentVtxB.Value);

                    // If this wall doesn't belong to nodeA's birth corner, check if nodeA is too close to it
                    if (!isParentWallOfA)
                    {
                        if (Mathf.FloorToInt(DistanceToLineSegment(nodeA, obstacleStart, obstacleEnd)) <= agentRadiusInt - 1)
                        {
                            return true;
                        }
                    }

                    // If this wall doesn't belong to nodeB's birth corner, check if nodeB is too close to it
                    if (!isParentWallOfB)
                    {
                        if (Mathf.FloorToInt(DistanceToLineSegment(nodeB, obstacleStart, obstacleEnd)) <= agentRadiusInt - 1)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static void generatePaths(Vector2 canvasOrigin, float canvasWidth, float canvasHeight, List<Vector2> pathNodes,
            List<List<int>> pathEdges, bool[] isNodeValid, List<Polygon> obstacles, float agentRadius,
            List<Vector2Int> parentVertices = null, float minDist = -1f, float maxDist = -1f)
        {
            Vector2Int topLeftCorner = ConvertToInt(canvasOrigin + new Vector2(0, canvasHeight));
            Vector2Int topRightCorner = ConvertToInt(canvasOrigin + new Vector2(canvasWidth, canvasHeight));
            Vector2Int bottomLeftCorner = ConvertToInt(canvasOrigin);
            Vector2Int bottomRightCorner = ConvertToInt(canvasOrigin + new Vector2(canvasWidth, 0));

            int agentRadiusInt = ConvertToInt(agentRadius);

            Debug.Log("Generating Paths....");

            for (int i = 0; i < pathNodes.Count; i++)
            {
                if (!isNodeValid[i]) continue;

                Vector2Int nodeA = ConvertToInt(pathNodes[i]);
                Vector2Int? parentA = (parentVertices != null && i < parentVertices.Count) ? parentVertices[i] : (Vector2Int?)null;

                for (int j = i + 1; j < pathNodes.Count; j++)
                {
                    if (!isNodeValid[j]) continue;


                    // Only enforce the range window if maxDist is a positive number restricting sight lines
                    //if (maxDist > 0f)
                    //{
                    //    float realSpaceDist = Vector2.Distance(pathNodes[i], pathNodes[j]);
                    //    if (realSpaceDist < minDist || realSpaceDist > maxDist)
                    //    {
                    //        continue; // Discard because it falls outside the range window
                    //    }
                    //}

                    Vector2Int nodeB = ConvertToInt(pathNodes[j]);
                    Vector2Int? parentB = (parentVertices != null && j < parentVertices.Count) ? parentVertices[j] : (Vector2Int?)null;

                    // Check outer map border safety
                    if (
                        Mathf.FloorToInt(DistanceToLineSegment(topLeftCorner, nodeA, nodeB)) <= agentRadiusInt - 1 ||
                        Mathf.FloorToInt(DistanceToLineSegment(topRightCorner, nodeA, nodeB)) <= agentRadiusInt - 1 ||
                        Mathf.FloorToInt(DistanceToLineSegment(bottomLeftCorner, nodeA, nodeB)) <= agentRadiusInt - 1 ||
                        Mathf.FloorToInt(DistanceToLineSegment(bottomRightCorner, nodeA, nodeB)) <= agentRadiusInt - 1
                       )
                    {
                        Debug.Log($"Edge {i} to {j} blocked by: CANVAS CORNER CLIPPING");
                        continue;
                    }

                    // Run our self-clipping-safe obstruction algorithm
                    if (IsPathObstructed(obstacles, nodeA, nodeB, agentRadiusInt, parentA, parentB))
                    {
                        Debug.Log($"Edge {i} to {j} blocked by: ISPATHOBSTRUCTED");
                        continue;
                    }
                    Debug.Log($"SUCCESS: Added edge between {i} and {j}");
                    pathEdges[i].Add(j);
                    pathEdges[j].Add(i);
                }
            }
        }

        public static void Create(Vector2 canvasOrigin, float canvasWidth, float canvasHeight,
            List<Polygon> obstacles, float agentRadius, float minPoVDist, float maxPoVDist, ref List<Vector2> pathNodes, out List<List<int>> pathEdges,
            PathNetworkMode pathNetworkMode)
        {
            

            if (pathNetworkMode == PathNetworkMode.Predefined)
            {

                pathEdges = new List<List<int>>(pathNodes.Count);

                bool[] isNodeValid = new bool[pathNodes.Count];
                for (int i = 0; i < pathNodes.Count; i++)
                {
                    pathEdges.Add(new List<int>());

                    bool insideCanvas =
                            pathNodes[i].x >= canvasOrigin.x + agentRadius &&
                            pathNodes[i].x <= canvasOrigin.x + canvasWidth - agentRadius &&
                            pathNodes[i].y >= canvasOrigin.y + agentRadius &&
                            pathNodes[i].y <= canvasOrigin.y + canvasHeight - agentRadius;

                    bool insideObstacle = false;
                    foreach (Polygon obstacle in obstacles)
                    {
                        Vector2Int[] points = obstacle.getIntegerPoints();
                        if (IsPointInPolygon(points, ConvertToInt(pathNodes[i])))
                        {
                            insideObstacle = true;
                            break;
                        }
                    }
                    isNodeValid[i] = insideCanvas && !insideObstacle;
                }

                generatePaths(canvasOrigin, canvasWidth, canvasHeight, pathNodes, pathEdges, isNodeValid, obstacles, agentRadius);
            }
            else
            {
                // --- POINTS OF VISIBILITY MODE ---
                pathNodes.Clear();
                List<Vector2Int> parentVertices = new List<Vector2Int>();

                // PHASE 1: PURE NODE GENERATION (Zero filtering)
                foreach (Polygon obstacle in obstacles)
                {
                    Vector2Int[] points = obstacle.getIntegerPoints();
                    int count = points.Length;
                    if (count < 3) continue;

                    for (int i = 0; i < count; i++)
                    {
                        int prev = (i - 1 + count) % count;
                        int curr = i;
                        int next = (i + 1) % count;

                        Vector2Int vertexA = points[prev];
                        Vector2Int vertexB = points[curr];
                        Vector2Int vertexC = points[next];

                        if (!Left(vertexA, vertexB, vertexC))
                        {
                            continue;
                        }

                        Vector2Int incomingDelta = vertexB - vertexA;
                        Vector2Int outgoingDelta = vertexC - vertexB;

                        Vector2 normalIncoming = new Vector2(incomingDelta.y, -incomingDelta.x).normalized;
                        Vector2 normalOutgoing = new Vector2(outgoingDelta.y, -outgoingDelta.x).normalized;
                        Vector2 bisector = (normalIncoming + normalOutgoing).normalized;

                        if (bisector.sqrMagnitude < 0.001f)
                        {
                            bisector = new Vector2(incomingDelta.y, -incomingDelta.x).normalized;
                        }

                        float safeOffset = agentRadius + 0.25f;
                        Vector2 projectedPoint = ConvertToFloat(vertexB) + bisector * safeOffset;

                        if (IsPointInPolygon(points, ConvertToInt(projectedPoint)))
                        {
                            bisector = -bisector;
                            projectedPoint = ConvertToFloat(vertexB) + bisector * safeOffset;
                        }

                        pathNodes.Add(projectedPoint);
                        parentVertices.Add(vertexB);
                    }
                }

                // PHASE 2: CLEAN EDGE GENERATION
                pathEdges = new List<List<int>>(pathNodes.Count);
                for (int i = 0; i < pathNodes.Count; i++) pathEdges.Add(new List<int>());

                Vector2Int topLeft = ConvertToInt(canvasOrigin + new Vector2(0, canvasHeight));
                Vector2Int topRight = ConvertToInt(canvasOrigin + new Vector2(canvasWidth, canvasHeight));
                Vector2Int bottomLeft = ConvertToInt(canvasOrigin);
                Vector2Int bottomRight = ConvertToInt(canvasOrigin + new Vector2(canvasWidth, 0));
                int agentRadiusInt = ConvertToInt(agentRadius);

                for (int i = 0; i < pathNodes.Count; i++)
                {
                    Vector2Int nodeA = ConvertToInt(pathNodes[i]);
                    Vector2Int parentA = parentVertices[i];

                    // Canvas Boundary Verification for Source Node
                    bool nodeAInsideCanvas =
                        pathNodes[i].x >= canvasOrigin.x + agentRadius &&
                        pathNodes[i].x <= canvasOrigin.x + canvasWidth - agentRadius &&
                        pathNodes[i].y >= canvasOrigin.y + agentRadius &&
                        pathNodes[i].y <= canvasOrigin.y + canvasHeight - agentRadius;

                    if (!nodeAInsideCanvas) continue;

                    for (int j = i + 1; j < pathNodes.Count; j++)
                    {
                        Vector2Int nodeB = ConvertToInt(pathNodes[j]);
                        Vector2Int parentB = parentVertices[j];

                        // Canvas Boundary Verification for Destination Node
                        bool nodeBInsideCanvas =
                            pathNodes[j].x >= canvasOrigin.x + agentRadius &&
                            pathNodes[j].x <= canvasOrigin.x + canvasWidth - agentRadius &&
                            pathNodes[j].y >= canvasOrigin.y + agentRadius &&
                            pathNodes[j].y <= canvasOrigin.y + canvasHeight - agentRadius;

                        if (!nodeBInsideCanvas) continue;

                        // 1. Canvas Frame Border Clearances
                        if (Mathf.FloorToInt(DistanceToLineSegment(topLeft, nodeA, nodeB)) <= agentRadiusInt - 1 ||
                            Mathf.FloorToInt(DistanceToLineSegment(topRight, nodeA, nodeB)) <= agentRadiusInt - 1 ||
                            Mathf.FloorToInt(DistanceToLineSegment(bottomLeft, nodeA, nodeB)) <= agentRadiusInt - 1 ||
                            Mathf.FloorToInt(DistanceToLineSegment(bottomRight, nodeA, nodeB)) <= agentRadiusInt - 1)
                        {
                            continue;
                        }

                        // 2. Midpoint Solid Blockage Safeguard
                        Vector2 midPointFloat = (pathNodes[i] + pathNodes[j]) * 0.5f;
                        bool midPointBuried = false;
                        foreach (Polygon obs in obstacles)
                        {
                            if (IsPointInPolygon(obs.getIntegerPoints(), ConvertToInt(midPointFloat)))
                            {
                                midPointBuried = true;
                                break;
                            }
                        }
                        if (midPointBuried) continue;

                        // 3. Complete Structural Obstruction Check (Using our updated method)
                        if (IsPathObstructed(obstacles, nodeA, nodeB, agentRadiusInt, parentA, parentB))
                        {
                            continue;
                        }

                        // All checks passed cleanly! Link the edges.
                        pathEdges[i].Add(j);
                        pathEdges[j].Add(i);
                    }
                }
            }

            Debug.Log("nodes count: " + pathNodes.Count);
            foreach (Vector2 i in pathNodes) Debug.Log(" - : " + i.ToString());

            Debug.Log("edges count: " + pathEdges.Count);
            foreach (List<int> j  in pathEdges)
            {
                foreach (int i in j) Debug.Log(" - : " + i.ToString());
            }
        }
    } 
 }