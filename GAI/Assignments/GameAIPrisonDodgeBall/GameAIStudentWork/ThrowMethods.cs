
// Remove the line above if you are submitting to GradeScope for a grade. But leave it if you only want to check
// that your code compiles and the autograder can access your public methods.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

using GameAI;
using PlasticPipe.Client;


namespace GameAIStudent
{

    public class ThrowMethods
    {

        public const string StudentName = "Jettapol Tuetrakul";

        private struct FiringSolution
        {
            public Vector3 Direction;
            public float Speed;
            public float InterceptTime;
            public float AltTime;
        }


        // Private Method Implement Static Targetting
        // Following along Millington 3.5.3 pseudocode
        private static FiringSolution? CalculateFiringSolution(Vector3 start, Vector3 end, float muzzleV, Vector3 gravity)
        {
            // Calculate the vector from the target back to the start.
            // Swap Start and End for a correct direction.
            Vector3 delta = end - start;

            // Edge case: Zero gravity

            if (gravity.sqrMagnitude < 0.0001f)
            {
                if (muzzleV <= 0f) return null;

                float distance = delta.magnitude;
                float t = distance / muzzleV;

                return new FiringSolution
                {
                    Direction = distance > 0.001f ? delta / distance : Vector3.forward,
                    Speed = muzzleV,
                    InterceptTime = t,
                    AltTime = -1f
                };
            }

            // Calculate the real-valued a,b,c coefficients of a conventional quadratic equation.
            float a = gravity.sqrMagnitude;
            float b = -4f * (Vector3.Dot(gravity, delta) + muzzleV * muzzleV);
            float c = 4f * delta.sqrMagnitude;

            // Check for no real solutions.
            float b2minus4ac = b * b - 4f * a * c;
            if (b2minus4ac < 0f) return null;

            // Find the candidate times.
            float sqrtB2minus4ac = Mathf.Sqrt(b2minus4ac);

            float root0 = (-b + sqrtB2minus4ac) / (2f * a);
            float root1 = (-b - sqrtB2minus4ac) / (2f * a);

            float time0 = root0 >= 0f ? Mathf.Sqrt(root0) : -1f;
            float time1 = root1 >= 0f ? Mathf.Sqrt(root1) : -1f;

            float ttt = -1f;
            float altt = -1f;

            // Find the time to target.
            if (time0 < 0f)
            {
                if (time1 < 0f) return null; // we have no valid times.
                else ttt = time1;

            }
            else
            {
                if (time1 < 0f) ttt = time0;
                else
                {
                    ttt = Mathf.Min(time0, time1);
                    altt = Mathf.Max(time0, time1);
                }
            }

            // Return the firing vector.
            //return (delta * 2 - gravity * (ttt * ttt)) / (2 * muzzleV * ttt);
            Vector3 velocity = (delta * 2f - gravity * (ttt * ttt)) / (2f * ttt);
            float speed = velocity.magnitude;
            Vector3 unitVector = velocity.normalized;

            return new FiringSolution { Direction = unitVector, Speed = speed, InterceptTime = ttt, AltTime = altt };


        }

        // Note: You have to implement the following method with prediction:
        // Either directly solved (e.g. Law of Cosines or similar) or iterative.
        // You cannot modify the method signature. However, if you want to do more advanced
        // prediction (such as analysis of the navmesh) then you can make another method that calls
        // this one. 
        // Be sure to run the editor mode unit test to confirm that this method runs without
        // any gamemode-only logic
        public static bool PredictThrow(
            // The initial launch position of the projectile
            Vector3 projectilePos,
            // The initial ballistic speed of the projectile
            float maxProjectileSpeed,
            // The gravity vector affecting the projectile (likely passed as Physics.gravity)
            Vector3 projectileGravity,
            // The initial position of the target
            Vector3 targetInitPos,
            // The constant velocity of the target (zero acceleration assumed)
            Vector3 targetConstVel,
            // The forward facing direction of the target. Possibly of use if the target
            // velocity is zero
            Vector3 targetForwardDir,
            // For algorithms that approximate the solution, this sets a limit for how far
            // the target and projectile can be from each other at the interceptT time
            // and still count as a successful prediction
            float maxAllowedErrorDist,
            // Output param: The solved projectileDir for ballistic trajectory that intercepts target
            out Vector3 projectileDir,
            // Output param: The speed the projectile is launched at in projectileDir such that
            // there is a collision with target. projectileSpeed must be <= maxProjectileSpeed
            out float projectileSpeed,
            // Output param: The time at which the projectile and target collide
            out float interceptT,
            // Output param: An alternate time at which the projectile and target collide
            // Note that this is optional to use and does NOT coincide with the solved projectileDir
            // and projectileSpeed. It is possibly useful to pass on to an incremental solver.
            // It only exists to simplify compatibility with the ShootingRange
            out float altT)
        {
            // TODO implement an accurate throw with prediction. This is just a placeholder

            // Initialization
            projectileDir = Vector3.forward;
            projectileSpeed = maxProjectileSpeed;
            interceptT = 0f;
            altT = -1f;

            // Iterative Refinement 
            // As describe in Lecture Note page 55


            // Assume target is not moving
            Vector3 currentTarget = targetInitPos;

            // Preserve previous valid to return if future iterations fails to refine
            FiringSolution? lastValidSolution = null;
            Vector3 lastValidTarget = targetInitPos;

            // Cap the number of iteration (around 3 to 6 times)
            int CAP_ITERATION = 6;
            for (int i = 0; i < CAP_ITERATION; i++)
            {
                FiringSolution? solution = CalculateFiringSolution(projectilePos, currentTarget, maxProjectileSpeed, projectileGravity);

                if (!solution.HasValue)
                {
                    // Fails immediately if First attemp fails
                    if (i == 0) return false;

                    if (!lastValidSolution.HasValue) return false;

                    currentTarget = lastValidTarget;

                    break;
                }

                // Preserve previous valid attempt
                lastValidSolution = solution;
                lastValidTarget = currentTarget;

                float interceptTime = solution.Value.InterceptTime;

                Vector3 nextTarget = targetInitPos + (targetConstVel * interceptTime);

                // Repeat until a terminating condition (like depth count or minimal change in position)
                if (Vector3.Distance(currentTarget, nextTarget) < 0.01f)
                {
                    currentTarget = nextTarget;
                    break;
                }

                currentTarget = nextTarget;

            }

            // Fails if there no any valid solution
            if (!lastValidSolution.HasValue) return false;

            if (lastValidSolution.Value.Speed > maxProjectileSpeed + 0.01f)
                return false;

            projectileDir = lastValidSolution.Value.Direction.normalized;
            projectileSpeed = lastValidSolution.Value.Speed;
            interceptT = lastValidSolution.Value.InterceptTime;
            altT = lastValidSolution.Value.AltTime;

            // Sanity check final intercept time via kinematic equations

            Vector3 finalProjectilePos = projectilePos +
                    (projectileDir * projectileSpeed * interceptT) +
                    (0.5f * projectileGravity * interceptT * interceptT);

            Vector3 finalTargetPos = targetInitPos + (targetConstVel * interceptT);

            return Vector3.Distance(finalProjectilePos, finalTargetPos) <= maxAllowedErrorDist;




            // FYI, if Minion.transform.position is sent via param targetPos,
            // be aware that this is the midpoint of Minion's capsuleCollider
            // (Might not be true of other agents in Unity though. Just keep in mind for future game dev)

            // Only going 2D for simple demo. this is not useful for proper prediction
            // Basically, avoiding throwing down at enemies since we aren't predicting accurately here.
            //var targetPos2d = new Vector3(targetInitPos.x, 0f, targetInitPos.z);
            //var launchPos2d = new Vector3(projectilePos.x, 0f, projectilePos.z);

            //var relVec = (targetPos2d - launchPos2d);
            //interceptT = relVec.magnitude / maxProjectileSpeed;
            //altT = -1f;

            // This is a hard-coded approximate sort of of method to figure out a loft angle
            // This is NOT the right thing to do for your prediction code!
            // Refer to assignment reqs and ballistic trajectory lecture!
            //var normAngle = Mathf.Lerp(0f, 20f, interceptT * 0.007f);
            //var v = Vector3.Slerp(relVec.normalized, Vector3.up, normAngle);

            // Make sure this is normalized! (The direction of your throw)
            //projectileDir = v;

            // You'll probably want to leave this as is. For some prediction methods you can slow your throw down
            // You don't need to predict the speed of your throw. Only the direction assuming full speed.
            // Note that Law of Cosines with holdback WILL require adjusting this.
            //projectileSpeed = maxProjectileSpeed;

            // TODO return true or false based on whether target can actually be hit
            // This implementation just thinks, "I guess so?", and returns true.
            // Implementations that don't exactly solve intercepts will need to test the approximate
            // solution with maxAllowedErrorDist. If your solution does solve exactly, you will
            // probably want to add a debug assertion to check your solution against it.
            //return true;

        }



    }

}