// compile_check
// Remove the line above if you are subitting to GradeScope for a grade. But leave it if you only want to check
// that your code compiles and the autograder can access your public methods.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Linq;

namespace GameAICourse {

    public class CreateGrid
    {

        // Please change this string to your name
        public const string StudentAuthorName = "Jettapol Tuetrakul";


        // Helper method provided to help you implement this file. Leave as is.
        // Returns true if point p is inside (or on edge) the polygon defined by pts (CCW winding). False, otherwise
        static bool IsPointInsidePolygon(Vector2Int[] pts, Vector2Int p)
        {
            return CG.InPoly1(pts, p) != CG.PointPolygonIntersectionType.Outside;
        }

        // Helper method provided to help you implement this file. Leave as is.
        // Returns true if point p is strictly inside the polygon defined by pts (CCW winding). False, otherwise
        static bool IsPointStrictlyInsidePolygon(Vector2Int[] pts, Vector2Int p)
        {
            return CG.InPoly1(pts, p) == CG.PointPolygonIntersectionType.Inside;
        }


        // Helper method provided to help you implement this file. Leave as is.
        // Returns float converted to int according to default scaling factor (1000)
        static int Convert(float v)
        {
            return CG.Convert(v);
        }

        // Helper method provided to help you implement this file. Leave as is.
        // Returns Vector2 converted to Vector2Int according to default scaling factor (1000)
        static Vector2Int Convert(Vector2 v)
        {
            return CG.Convert(v);
        }

        // Helper method provided to help you implement this file. Leave as is.
        // Returns true if segment AB intersects CD properly or improperly
        static bool Intersects(Vector2Int a, Vector2Int b, Vector2Int c, Vector2Int d)
        {
            return CG.Intersect(a, b, c, d);
        }

        // Return true if segment AB strictly intersects CD properly
        static bool IntersectsProperly(Vector2Int a, Vector2Int b, Vector2Int c, Vector2Int d)
        {
            return CG.IntersectProp(a, b, c, d);
        }


        // IsPointInsideAxisAlignedBoundingBox(): Determines whether a point (Vector2Int:p) is On/Inside a bounding box (such as a grid cell) defined by
        // minCellBounds and maxCellBounds (both Vector2Int's).
        // Returns true if the point is ON/INSIDE the cell and false otherwise
        // This method should return true if the point p is on one of the edges of the cell.
        // This is more efficient than PointInsidePolygon() for an equivalent dimension poly
        // Preconditions: minCellBounds <= maxCellBounds, per dimension
        static bool IsPointInsideAxisAlignedBoundingBox(Vector2Int minCellBounds, Vector2Int maxCellBounds, Vector2Int p)
        {
            //TODO IMPLEMENT
            return p.x >= minCellBounds.x + 1 && p.x <= maxCellBounds.x - 1 && p.y >= minCellBounds.y + 1 && p.y <= maxCellBounds.y - 1;
        }


        // IsRangeOverlapping(): Determines if the range (inclusive) from min1 to max1 overlaps the range (inclusive) from min2 to max2.
        // The ranges are considered to overlap if one or more values is within the range of both.
        // Returns true if overlap, false otherwise.
        // Preconditions: min1 <= max1 AND min2 <= max2
        static bool IsRangeOverlapping(int min1, int max1, int min2, int max2)
        {
            // TODO IMPLEMENT
            return max1 >= min2 && max2 >= min1;
        }

        // IsAxisAlignedBoundingBoxOverlapping(): Determines if the AABBs defined by min1,max1 and min2,max2 overlap or touch
        // Returns true if overlap, false otherwise.
        // Preconditions: min1 <= max1, per dimension. min2 <= max2 per dimension
        static bool IsAxisAlignedBoundingBoxOverlapping(Vector2Int min1, Vector2Int max1, Vector2Int min2, Vector2Int max2)
        {

            // TODO IMPLEMENT
            // HINT: Call IsRangeOverlapping()

            return IsRangeOverlapping(min1.x, max1.x, min2.x, max2.x) && IsRangeOverlapping(min1.y, max1.y, min2.y, max2.y);
        }





        // IsTraversable(): returns true if the grid is traversable from grid[x,y] in the direction dir, false otherwise.
        // The grid boundaries are not traversable. If the grid position x,y is itself not traversable but the grid cell in direction
        // dir is traversable, the function will return false.
        // returns false if the grid is null, grid rank is not 2 dimensional, or any dimension of grid is zero length
        // returns false if x,y is out of range
        // Note: public methods are autograded
        public static bool IsTraversable(bool[,] grid, int x, int y, TraverseDirection dir)
        {

            // TODO IMPLEMENT
            // Edge case: Return false if the grid is null, or any dimension of grid is zero length
            if (grid == null || grid.GetLength(0) == 0 || grid.GetLength(1) == 0)
            {
                return false;
            }

            // Edge case: Return false if x,y is out of range
            if (x < 0 || x >= grid.GetLength(0) || y < 0 || y >= grid.GetLength(1))
            {
                return false;
            }

            // Edge case: Return false if grid[x,y] itself is not traversable
            if (grid[x,y] == false)
            {
                return false;
            }

            switch (dir)
            {
                case TraverseDirection.Up:
                    return y < grid.GetLength(1) - 1 && grid[x, y + 1];
                case TraverseDirection.Down:
                    return y > 0 && grid[x, y - 1];
                case TraverseDirection.Left:
                    return x > 0 && grid[x - 1, y];
                case TraverseDirection.Right:
                    return x < grid.GetLength(0) - 1 && grid[x + 1, y];
                case TraverseDirection.UpLeft:
                    return x > 0 && y < grid.GetLength(1) - 1 && grid[x - 1, y + 1];
                case TraverseDirection.UpRight:
                    return x < grid.GetLength(0) - 1 && y < grid.GetLength(1) - 1 && grid[x + 1, y + 1];
                case TraverseDirection.DownLeft:
                    return x > 0 && y > 0 && grid[x - 1, y - 1];
                case TraverseDirection.DownRight:
                    return x < grid.GetLength(0) - 1 && y > 0 && grid[x + 1, y - 1];
                default:
                    return false;
                }
        }


        // Create(): Creates a grid lattice discretized space for navigation.
        // canvasOrigin: bottom left corner of navigable region in world coordinates
        // canvasWidth: width of navigable region in world dimensions
        // canvasHeight: height of navigable region in world dimensions
        // cellWidth: target cell width (of a grid cell) in world dimensions
        // obstacles: a list of collider obstacles
        // grid: an array of bools. A cell is true if navigable, false otherwise
        //    Example: grid[x_pos, y_pos]

        public static void Create(Vector2 canvasOrigin, float canvasWidth, float canvasHeight, float cellWidth,
            List<Polygon> obstacles,
            out bool[,] grid
            )
        {
            // ignoring the obstacles for this limited demo; 
            // Marks cells of the grid untraversable if geometry intersects interior!
            // Carefully consider all possible geometry interactions

            // also ignoring the world boundary defined by canvasOrigin and canvasWidth and canvasHeight


            //grid = new bool[1, 1];
            //grid[0, 0] = true;
            int gridWidth = Mathf.FloorToInt(canvasWidth / cellWidth);
            int gridHeight = Mathf.FloorToInt(canvasHeight / cellWidth);
            grid = new bool[gridWidth, gridHeight];

            // Loop over grid cells
            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    grid[i, j] = true;

                    // Define Cell Center
                    Vector2 centerPoint = new Vector2(
                        canvasOrigin.x + (i + 0.5f) * cellWidth,
                        canvasOrigin.y + (j + 0.5f) * cellWidth
                    );

                    // Define Cell Bounds
                    Vector2 minCellBounds = new Vector2(canvasOrigin.x + i * cellWidth, canvasOrigin.y + j * cellWidth);
                    Vector2 maxCellBounds = minCellBounds + new Vector2(cellWidth, cellWidth);

                    // Define Cell Corners
                    Vector2Int bottomLeftCorner = Convert(minCellBounds);
                    Vector2Int bottomRightCorner = Convert(new Vector2(maxCellBounds.x, minCellBounds.y));
                    Vector2Int topLeftCorner = Convert(maxCellBounds);
                    Vector2Int topRightCorner = Convert(new Vector2(minCellBounds.x, maxCellBounds.y));

                    // Loop over obstacles
                    foreach (Polygon obstacle in obstacles)
                    {
                        Vector2Int[] pts = obstacle.getIntegerPoints();
                        bool isBreak = false;


                        // Test against Cell Center
                        if (IsPointInsidePolygon(obstacle.getIntegerPoints(), Convert(centerPoint)))
                        {
                            grid[i, j] = false;
                            break;
                        }

                        // Test against Cell Boundary
                        foreach (Vector2Int pt in pts)
                        {
                            if (IsPointInsideAxisAlignedBoundingBox(Convert(minCellBounds), Convert(maxCellBounds), pt))
                            {
                                grid[i, j] = false;
                                isBreak = true;
                                break;
                            }
                        }

                        // Test against Cell Corners
                        //if (IsPointStrictlyInsidePolygon(pts, bottomLeftCorner) ||
                        //    IsPointStrictlyInsidePolygon(pts, bottomRightCorner) ||
                        //    IsPointStrictlyInsidePolygon(pts, topLeftCorner) ||
                        //    IsPointStrictlyInsidePolygon(pts, topRightCorner))
                        //{
                        //    grid[i, j] = false;
                        //    break;
                        //}

                        // Test against Cell Edges
                        for (int k = 0; k < pts.Length; k++)
                        {
                            Vector2Int a = pts[k];
                            Vector2Int b = pts[(k + 1) % pts.Length];

                            if (IntersectsProperly(a, b, bottomLeftCorner, bottomRightCorner) ||
                                IntersectsProperly(a, b, bottomRightCorner, topRightCorner) ||
                                IntersectsProperly(a, b, topRightCorner, topLeftCorner) ||
                                IntersectsProperly(a, b, topLeftCorner, bottomLeftCorner))
                            {
                                grid[i, j] = false;
                                isBreak = true;
                                break;
                            }
                        }

                        if (isBreak)
                        {
                            break;
                        }
                    }

                }
            }

        }

    }

}
