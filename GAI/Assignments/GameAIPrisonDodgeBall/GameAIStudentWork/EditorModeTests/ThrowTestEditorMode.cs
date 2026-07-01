using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Tests
{
    public class ThrowTestEditorMode
    {
 
        //[Test]
        //public void ThrowTest()
        //{

        //    // This test is a template to show you how to create a test.
        //    // You should make several more!

        //    Vector3 projectilePos = Vector3.zero;
        //    float maxProjectileSpeed = 5f;
        //    Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);
        //    Vector3 targetInitPos = new Vector3(0f, -5f, 0f);
        //    Vector3 targetConstVel = new Vector3(0f, 0f, 0f);
        //    Vector3 targetForwardDir = Vector3.left;
        //    float maxAllowedErrorDist = 1f;
        //    Vector3 projectileDir = Vector3.zero;
        //    float projectileSpeed = 0f;
        //    float interceptT = -1f;
        //    float altT = -1f;

        //    var ret = GameAIStudent.ThrowMethods.PredictThrow(
        //        projectilePos, maxProjectileSpeed, projectileGravity,
        //        targetInitPos, targetConstVel, targetForwardDir, maxAllowedErrorDist, 
        //        out projectileDir, out projectileSpeed, out interceptT, out altT);

        //    Assert.That(ret, Is.True);

        //    // TODO actually check if collision occurs at interceptT
        //}

        [Test]
        public void ThrowTest_HorizontalArc()
        {
            // Setup a clean horizontal throwing test case
            Vector3 projectilePos = new Vector3(0f, 2f, 0f);       // Launcher is 2 units up
            float maxProjectileSpeed = 15f;                        // Fast throw
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f); // Standard gravity
            Vector3 targetInitPos = new Vector3(12f, 0f, 0f);      // Target is 12 units away on flat ground
            Vector3 targetConstVel = new Vector3(-2f, 0f, 0f);     // Target running towards launcher
            Vector3 targetForwardDir = Vector3.left;
            float maxAllowedErrorDist = 0.5f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos, maxProjectileSpeed, projectileGravity,
                targetInitPos, targetConstVel, targetForwardDir, maxAllowedErrorDist,
                out projectileDir, out projectileSpeed, out interceptT, out altT);

            // 1. Assert the solver says it can hit
            Assert.That(ret, Is.True, "PredictThrow returned false for a perfectly reachable target.");

            // 2. Recalculate physical intercept locations using pure kinematics
            Vector3 finalProjPos = projectilePos + (projectileDir * projectileSpeed * interceptT) + (0.5f * projectileGravity * interceptT * interceptT);
            Vector3 finalTargetPos = targetInitPos + (targetConstVel * interceptT);

            float distanceError = Vector3.Distance(finalProjPos, finalTargetPos);

            // 3. Assert the physical distance error is within your allowance
            Assert.That(distanceError, Is.LessThanOrEqualTo(maxAllowedErrorDist),
                $"The ball missed the target in simulation! Error distance was: {distanceError}");
        }

        [Test]
        public void ThrowTest_HighArc_Fallback_Target()
        {
            // Target is behind a low wall or needs a high-arcing lob.
            // Testing if our solver handles a slower muzzle speed / higher gravity combo gracefully.
            Vector3 projectilePos = new Vector3(0f, 1f, 0f);
            float maxProjectileSpeed = 12f;
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);
            Vector3 targetInitPos = new Vector3(8f, 1f, 0f); // 8 units away at the same height
            Vector3 targetConstVel = Vector3.zero; // Stationary
            Vector3 targetForwardDir = Vector3.forward;
            float maxAllowedErrorDist = 0.2f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos, maxProjectileSpeed, projectileGravity,
                targetInitPos, targetConstVel, targetForwardDir, maxAllowedErrorDist,
                out projectileDir, out projectileSpeed, out interceptT, out altT);

            Assert.That(ret, Is.True, "Failed to calculate a valid parabolic lob trajectory.");

            Vector3 finalProjPos = projectilePos + (projectileDir * projectileSpeed * interceptT) + (0.5f * projectileGravity * interceptT * interceptT);
            Assert.That(Vector3.Distance(finalProjPos, targetInitPos), Is.LessThanOrEqualTo(maxAllowedErrorDist));
        }

        [Test]
        public void ThrowTest_FastMovingTarget_CrossShot()
        {
            // Target is running horizontally across the thrower's field of view at high speed (5 m/s).
            // This heavily stresses the iterative prediction logic to make sure it "leads" the shot correctly.
            Vector3 projectilePos = new Vector3(0f, 1.5f, 0f);
            float maxProjectileSpeed = 20f;
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);
            Vector3 targetInitPos = new Vector3(15f, 0f, -3f); // Starts off-center to the left
            Vector3 targetConstVel = new Vector3(0f, 0f, 5f);  // Running hard to the right (Z-axis)
            Vector3 targetForwardDir = Vector3.forward;
            float maxAllowedErrorDist = 0.5f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos, maxProjectileSpeed, projectileGravity,
                targetInitPos, targetConstVel, targetForwardDir, maxAllowedErrorDist,
                out projectileDir, out projectileSpeed, out interceptT, out altT);

            Assert.That(ret, Is.True, "Failed to lead the fast-moving cross-running target.");

            // Kinematic prediction location verification
            Vector3 finalProjPos = projectilePos + (projectileDir * projectileSpeed * interceptT) + (0.5f * projectileGravity * interceptT * interceptT);
            Vector3 finalTargetPos = targetInitPos + (targetConstVel * interceptT);

            Assert.That(Vector3.Distance(finalProjPos, finalTargetPos), Is.LessThanOrEqualTo(maxAllowedErrorDist),
                "Prediction did not lead the target accurately enough.");
        }

        [Test]
        public void ThrowTest_ThrowingUpward_ToHighPlatform()
        {
            // Testing a classic dodgeball scenario: throwing up at an opponent standing on top of a gymnasium stage/platform.
            Vector3 projectilePos = new Vector3(0f, 0f, 0f);
            float maxProjectileSpeed = 18f;
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);
            Vector3 targetInitPos = new Vector3(10f, 4f, 0f); // Target is 4 units higher up in the air
            Vector3 targetConstVel = new Vector3(-1f, 0f, 0f); // Pacing slowly on the platform
            Vector3 targetForwardDir = Vector3.left;
            float maxAllowedErrorDist = 0.3f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos, maxProjectileSpeed, projectileGravity,
                targetInitPos, targetConstVel, targetForwardDir, maxAllowedErrorDist,
                out projectileDir, out projectileSpeed, out interceptT, out altT);

            Assert.That(ret, Is.True, "Failed to calculate an uphill trajectory solution.");

            Vector3 finalProjPos = projectilePos + (projectileDir * projectileSpeed * interceptT) + (0.5f * projectileGravity * interceptT * interceptT);
            Vector3 finalTargetPos = targetInitPos + (targetConstVel * interceptT);

            Assert.That(Vector3.Distance(finalProjPos, finalTargetPos), Is.LessThanOrEqualTo(maxAllowedErrorDist));
        }

        [Test]
        public void ThrowTest_ZeroVelocity_UsesForwardDirFallback()
        {
            // If a target's velocity is completely zero, your prediction should gracefully fall back 
            // to hitting them exactly where they stand without blowing up or dividing by zero.
            Vector3 projectilePos = new Vector3(2f, 1f, 2f);
            float maxProjectileSpeed = 15f;
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);
            Vector3 targetInitPos = new Vector3(-5f, 1f, -5f);
            Vector3 targetConstVel = Vector3.zero; // Completely still
            Vector3 targetForwardDir = Vector3.right;
            float maxAllowedErrorDist = 0.1f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos, maxProjectileSpeed, projectileGravity,
                targetInitPos, targetConstVel, targetForwardDir, maxAllowedErrorDist,
                out projectileDir, out projectileSpeed, out interceptT, out altT);

            Assert.That(ret, Is.True, "Static target failed when velocity vector was completely zero.");

            Vector3 finalProjPos = projectilePos + (projectileDir * projectileSpeed * interceptT) + (0.5f * projectileGravity * interceptT * interceptT);
            Assert.That(Vector3.Distance(finalProjPos, targetInitPos), Is.LessThanOrEqualTo(maxAllowedErrorDist));
        }

        [Test]
        public void ThrowTest_UnreachableTarget_ReturnsFalse()
        {
            Vector3 projectilePos = Vector3.zero;
            float maxProjectileSpeed = 5f;
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);

            // Far beyond the maximum ballistic range
            Vector3 targetInitPos = new Vector3(100f, 0f, 0f);

            Vector3 targetConstVel = Vector3.zero;
            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 1f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.False,
                "Solver reported a hit on a target that should be physically unreachable.");
        }

        [Test]
        public void ThrowTest_TargetMovingAwayTooFast_ReturnsFalse()
        {
            Vector3 projectilePos = Vector3.zero;

            float maxProjectileSpeed = 10f;

            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);

            Vector3 targetInitPos = new Vector3(20f, 0f, 0f);

            // Running directly away faster than projectile speed
            Vector3 targetConstVel = new Vector3(20f, 0f, 0f);

            Vector3 targetForwardDir = Vector3.right;

            float maxAllowedErrorDist = 0.5f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.False,
                "Solver should not predict a hit when target is moving away faster than projectile.");
        }

        [Test]
        public void ThrowTest_AlternateArcExists()
        {
            Vector3 projectilePos = new Vector3(0f, 1f, 0f);

            float maxProjectileSpeed = 12f;

            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);

            Vector3 targetInitPos = new Vector3(8f, 1f, 0f);

            Vector3 targetConstVel = Vector3.zero;

            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 0.2f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.True);

            Assert.That(interceptT, Is.GreaterThan(0f));

            Assert.That(altT, Is.GreaterThan(interceptT),
                "Expected a second valid ballistic arc but altT was not populated.");
        }

        [Test]
        public void ThrowTest_TargetDirectlyAbove()
        {
            Vector3 projectilePos = Vector3.zero;

            float maxProjectileSpeed = 15f;

            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);

            Vector3 targetInitPos = new Vector3(0f, 5f, 0f);

            Vector3 targetConstVel = Vector3.zero;

            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 0.2f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.True);

            Vector3 finalProjPos =
                projectilePos +
                projectileDir * projectileSpeed * interceptT +
                0.5f * projectileGravity * interceptT * interceptT;

            Assert.That(
                Vector3.Distance(finalProjPos, targetInitPos),
                Is.LessThanOrEqualTo(maxAllowedErrorDist));
        }

        [Test]
        public void ThrowTest_OutputSanity()
        {
            Vector3 projectilePos = Vector3.zero;

            float maxProjectileSpeed = 15f;

            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);

            Vector3 targetInitPos = new Vector3(10f, 0f, 0f);

            Vector3 targetConstVel = Vector3.zero;

            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 0.25f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.True);

            Assert.That(interceptT, Is.GreaterThan(0f));

            Assert.That(
                projectileDir.magnitude,
                Is.EqualTo(1f).Within(0.001f));

            Assert.That(
                projectileSpeed,
                Is.LessThanOrEqualTo(maxProjectileSpeed + 0.001f));
        }

        [Test]
        public void ThrowTest_OutputValuesAreValid()
        {
            Vector3 projectilePos = Vector3.zero;
            float maxProjectileSpeed = 15f;
            Vector3 projectileGravity = new Vector3(0f, -9.8f, 0f);

            Vector3 targetInitPos = new Vector3(10f, 0f, 0f);
            Vector3 targetConstVel = Vector3.zero;
            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 0.2f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.True);

            Assert.That(interceptT, Is.GreaterThan(0f));

            Assert.That(
                projectileDir.magnitude,
                Is.EqualTo(1f).Within(0.001f),
                "Projectile direction should be normalized.");

            Assert.That(
                projectileSpeed,
                Is.LessThanOrEqualTo(maxProjectileSpeed + 0.001f),
                "Projectile speed exceeded maxProjectileSpeed.");
        }

        [Test]
        public void Test_ZeroGravity_StraightLineIntercept()
        {
            Vector3 projectilePos = Vector3.zero;

            float maxProjectileSpeed = 10f;

            Vector3 projectileGravity = Vector3.zero;

            Vector3 targetInitPos = new Vector3(20f, 0f, 0f);

            Vector3 targetConstVel = Vector3.zero;

            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 0.01f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.True);

            Assert.That(interceptT,
                Is.EqualTo(2f).Within(0.001f));

            Vector3 finalProjPos =
                projectilePos +
                projectileDir * projectileSpeed * interceptT;

            Assert.That(
                Vector3.Distance(finalProjPos, targetInitPos),
                Is.LessThanOrEqualTo(maxAllowedErrorDist));
        }

        [Test]
        public void Test_ZeroGravity_MovingTarget()
        {
            Vector3 projectilePos = Vector3.zero;

            float maxProjectileSpeed = 20f;

            Vector3 projectileGravity = Vector3.zero;

            Vector3 targetInitPos = new Vector3(20f, 0f, 0f);

            Vector3 targetConstVel = new Vector3(0f, 0f, 5f);

            Vector3 targetForwardDir = Vector3.forward;

            float maxAllowedErrorDist = 0.1f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.True);

            Vector3 finalProjPos =
                projectilePos +
                projectileDir * projectileSpeed * interceptT;

            Vector3 finalTargetPos =
                targetInitPos +
                targetConstVel * interceptT;

            Assert.That(
                Vector3.Distance(finalProjPos, finalTargetPos),
                Is.LessThanOrEqualTo(maxAllowedErrorDist));
        }

        [Test]
        public void Test_ZeroGravity_TargetTooFast()
        {
            Vector3 projectilePos = Vector3.zero;

            float maxProjectileSpeed = 10f;

            Vector3 projectileGravity = Vector3.zero;

            Vector3 targetInitPos = new Vector3(20f, 0f, 0f);

            Vector3 targetConstVel = new Vector3(15f, 0f, 0f);

            Vector3 targetForwardDir = Vector3.right;

            float maxAllowedErrorDist = 0.1f;

            Vector3 projectileDir;
            float projectileSpeed;
            float interceptT;
            float altT;

            bool ret = GameAIStudent.ThrowMethods.PredictThrow(
                projectilePos,
                maxProjectileSpeed,
                projectileGravity,
                targetInitPos,
                targetConstVel,
                targetForwardDir,
                maxAllowedErrorDist,
                out projectileDir,
                out projectileSpeed,
                out interceptT,
                out altT);

            Assert.That(ret, Is.False);
        }




    }
}
