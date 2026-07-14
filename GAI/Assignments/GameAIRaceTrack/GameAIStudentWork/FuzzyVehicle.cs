
// Remove the line above if you are submitting to GradeScope for a grade. But leave it if you only want to check
// that your code compiles and the autograder can access your public methods.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using GameAI;

// All the Fuzz
using Tochas.FuzzyLogic;
using Tochas.FuzzyLogic.MembershipFunctions;
using Tochas.FuzzyLogic.Evaluators;
using Tochas.FuzzyLogic.Mergers;
using Tochas.FuzzyLogic.Defuzzers;
using Tochas.FuzzyLogic.Expressions;
using Tochas.FuzzyLogic.Utils;
using static Tochas.FuzzyLogic.FuzzyCrossfade;
using static Tochas.FuzzyLogic.FuzzyDiscreteSet;
using static Tochas.FuzzyLogic.FuzzyVisualize;

namespace GameAI
{

    public class FuzzyVehicle : AIVehicle
    {

        // TODO create some Fuzzy Set enumeration types, and member variables for:
        // Fuzzy Sets (input and output), one or more Fuzzy Value Sets, and Fuzzy
        // Rule Sets for each output.
        // Also, create some methods to instantiate each of the member variables

        // Here are some basic examples to get you started
        enum FzOutputThrottle { Brake, PartialBrake, SlightBrake, TinyBrake, Coast, Accelerate }
        enum FzOutputWheel { TurnHardLeft, TurnSlightLeft, GoStraight, TurnSlightRight, TurnHardRight }

        enum FzInputSpeed { TooSlow, Slow, Medium, Fast, Superfast }
        enum FzRoadPosition { Left, Center, Right }
        enum FzCarHeading { HardLeft, SlightLeft, Straight, SlightRight, HardRight }
        enum FzCurveAhead { None, Gentle, Sharp }

        FuzzySet<FzInputSpeed> fzSpeedSet;
        FuzzySet<FzRoadPosition> fzRoadPositionSet;
        FuzzySet<FzCarHeading> fzCarHeadingSet;
        FuzzySet<FzCurveAhead> fzCurveAheadSet;

        FuzzySet<FzOutputThrottle> fzThrottleSet;
        FuzzyRuleSet<FzOutputThrottle> fzThrottleRuleSet;

        FuzzySet<FzOutputWheel> fzWheelSet;
        FuzzyRuleSet<FzOutputWheel> fzWheelRuleSet;

        FuzzyValueSet fzInputValueSet = new FuzzyValueSet();

        // These are used for debugging (see ApplyFuzzyRules() call
        // in Update()
        FuzzyValueSet mergedThrottle = new FuzzyValueSet();
        FuzzyValueSet mergedWheel = new FuzzyValueSet();



        private FuzzySet<FzInputSpeed> GetSpeedSet()
        {
            FuzzySet<FzInputSpeed> set = null;

            // TODO: Define this fuzzy input variable using GenerateCrossfadeFuzzySet<T>().
            // Each enum label should have overlapping triangular or trapezoidal DoM functions.
            // Example (pseudocode):
            // set = GenerateCrossfadeFuzzySet<FzInputSpeed>( ... );
            // replace the following:

            set = GenerateCrossfadeFuzzySet<FzInputSpeed>(
                (0f, 50f), //TooSlow
                (55f, 75f), //Slow
                (80f, 120f), //Medium
                (135f, 150f), //Fast
                (160f, 306f) //Superfast
                );

            // You can then print the ASCII visualization for debugging:
            // Debug.Log(RenderFuzzySetAscii(set));

            return set;
        }

        private FuzzySet<FzRoadPosition> GetRoadPositionSet()
        {
            FuzzySet<FzRoadPosition> set = null;

            set = GenerateCrossfadeFuzzySet<FzRoadPosition>(
                (-1f, -0.45f), // Left
                (-0.35f, 0.35f),  // Center
                (0.45f, 1f)    // Right
                );

            // You can then print the ASCII visualization for debugging:
            // Debug.Log(RenderFuzzySetAscii(set));

            return set;
        }

        private FuzzySet<FzCarHeading> GetCarHeading()
        {
            FuzzySet<FzCarHeading> set = null;

            set = GenerateCrossfadeFuzzySet<FzCarHeading>(
                (-1.0f, -0.7f),  // HardLeft
                (-0.5f, -0.3f),  // SlightLeft
                (-0.1f, 0.1f),   // Straight
                (0.3f, 0.5f),    // SlightRight
                (0.7f, 1.0f)     // HardRight
            );

            // You can then print the ASCII visualization for debugging:
            // Debug.Log(RenderFuzzySetAscii(set));

            return set;
        }
        private FuzzySet<FzCurveAhead> GetCurveAheadSet()
        {
            FuzzySet<FzCurveAhead> set = null;

            set = GenerateCrossfadeFuzzySet<FzCurveAhead>(
                (0, 14f),       // None
                (22f, 29f),     // Gentle
                (35f, 180f)    // Sharp
            );

            // You can then print the ASCII visualization for debugging:
            // Debug.Log(RenderFuzzySetAscii(set));

            return set;
        }

        private FuzzySet<FzOutputThrottle> GetThrottleSet()
        {
            FuzzySet<FzOutputThrottle> set = null;

            // TODO: Define this fuzzy output variable using GenerateDiscreteFuzzySet<T>().

            // Example (pseudocode):
            // set = GenerateDiscreteFuzzySet<FzOutputThrottle>( ... );
            // replace the following:

            set = GenerateDiscreteFuzzySet<FzOutputThrottle>(
                -1f, //Brake
                -0.8f, //PartialBrake
                -0.4f, //SlightBrake
                -0.3f, //TinyBrake
                0f, //Coast
                1f //Accelerate
                );

            // Use RenderFuzzySetAscii(set) to visualize the shape of your output terms.

            return set;
        }

        private FuzzySet<FzOutputWheel> GetWheelSet()
        {
            FuzzySet<FzOutputWheel> set = null;

            // TODO: Define this fuzzy output variable using GenerateDiscreteFuzzySet<T>().
            // Each enum label should have a representative crisp value for steering direction.

            // Example (pseudocode):
            // set = GenerateDiscreteFuzzySet<FzOutputWheel>( ... );
            // replace the following:

            set = GenerateDiscreteFuzzySet<FzOutputWheel>(
                -1.0f,  // TurnHardLeft
                -0.6f,  // TurnSlightLeft
                 0.0f,  // GoStraight
                 0.6f,  // TurnSlightRight
                 1.0f   // TurnHardRight
            );

            // You may test with: Debug.Log(RenderFuzzySetAscii(set));

            //Debug.Log(RenderFuzzySetAscii(set));

            return set;
        }


        private FuzzyRuleSet<FzOutputThrottle> GetThrottleRuleSet(FuzzySet<FzOutputThrottle> throttle)
        {
            FuzzyRule<FzOutputThrottle>[] rules =
            {
                If(FzInputSpeed.TooSlow).Then(FzOutputThrottle.Accelerate),
                If(FzInputSpeed.Slow).Then(FzOutputThrottle.Accelerate),
                If(FzCurveAhead.None).Then(FzOutputThrottle.Accelerate),


                If(And(FzCurveAhead.Gentle, FzInputSpeed.Slow)).Then(FzOutputThrottle.Accelerate),
                If(And(FzCurveAhead.Gentle, FzInputSpeed.Medium)).Then(FzOutputThrottle.Accelerate),
                If(And(FzCurveAhead.Gentle, FzInputSpeed.Fast)).Then(FzOutputThrottle.SlightBrake),
                If(And(FzCurveAhead.Gentle, FzInputSpeed.Superfast)).Then(FzOutputThrottle.Brake),

                If(And(FzCurveAhead.Sharp, FzInputSpeed.Slow)).Then(FzOutputThrottle.TinyBrake),
                If(And(FzCurveAhead.Sharp, FzInputSpeed.Medium)).Then(FzOutputThrottle.Brake),
                If(And(FzCurveAhead.Sharp, FzInputSpeed.Fast)).Then(FzOutputThrottle.Brake),
                If(And(FzCurveAhead.Sharp, FzInputSpeed.Superfast)).Then(FzOutputThrottle.Brake),
            };

            return new FuzzyRuleSet<FzOutputThrottle>(throttle, rules);
        }

        private FuzzyRuleSet<FzOutputWheel> GetWheelRuleSet(FuzzySet<FzOutputWheel> wheel)
        {
            FuzzyRule<FzOutputWheel>[] rules =
            {
                If(FzCarHeading.HardLeft).Then(FzOutputWheel.TurnHardLeft),
                If(FzCarHeading.SlightLeft).Then(FzOutputWheel.TurnSlightLeft),
                If(FzCarHeading.Straight).Then(FzOutputWheel.GoStraight),
                If(FzCarHeading.SlightRight).Then(FzOutputWheel.TurnSlightRight),
                If(FzCarHeading.HardRight).Then(FzOutputWheel.TurnHardRight),

                If(And(FzRoadPosition.Left, FzCarHeading.Straight)).Then(FzOutputWheel.TurnSlightRight),
                If(And(FzRoadPosition.Right, FzCarHeading.Straight)).Then(FzOutputWheel.TurnSlightLeft),

                If(And(FzRoadPosition.Left, FzCarHeading.SlightLeft)).Then(FzOutputWheel.TurnHardRight),
                If(And(FzRoadPosition.Right, FzCarHeading.SlightRight)).Then(FzOutputWheel.TurnHardLeft)
            };

            return new FuzzyRuleSet<FzOutputWheel>(wheel, rules);
        }


        protected override void Awake()
        {
            base.Awake();

            StudentName = "Jettapol Tuetrakul";

            // DO NOT INITIALIZE FUZZY STUFF HERE!!! Use Start() instead.
        }

        protected override void Start()
        {
            base.Start();

            // TODO: You can initialize a bunch of Fuzzy stuff here like more fuzzy inputs
            fzSpeedSet = this.GetSpeedSet();
            fzRoadPositionSet = this.GetRoadPositionSet();
            fzCarHeadingSet = this.GetCarHeading();
            fzCurveAheadSet = this.GetCurveAheadSet();

            fzThrottleSet = this.GetThrottleSet();
            fzThrottleRuleSet = this.GetThrottleRuleSet(fzThrottleSet);

            fzWheelSet = this.GetWheelSet();
            fzWheelRuleSet = this.GetWheelRuleSet(fzWheelSet);
        }

        System.Text.StringBuilder strBldr = new System.Text.StringBuilder();


        float maxSpeed = 0f;
        float maxSpeedKMH = 0f;

        override protected void Update()
        {

            // TODO Do all your input fuzzification here and then
            // pass your fuzzy rule sets to ApplyFuzzyRules()

            // Remove the following hardcode calls once you get your fuzzy rules working.
            // You can leave one hardcoded while you work on the other.
            // Both steering and throttle must be implemented with variable
            // control and not fixed/hardcoded!

            //HardCodeSteering(0f);
            //HardCodeThrottle(0.5f);
            if (!Racetrack.IsInitialized)
            {
                base.Update();
                return;
            }

            if (Speed > maxSpeed)
            {
                maxSpeed = Speed;
                maxSpeedKMH = Speed_kph;
            }

            float roadPosition = getRoadPosition();
            float carHeading = getCarHeading();
            float curveAhead = getCurveAhead();

            // Simple example of fuzzification of vehicle state
            // The Speed is fuzzified and stored in fzInputValueSet
            fzSpeedSet.Evaluate(Speed_kph, fzInputValueSet);
            fzRoadPositionSet.Evaluate(roadPosition, fzInputValueSet);
            fzCarHeadingSet.Evaluate(carHeading, fzInputValueSet);
            fzCurveAheadSet.Evaluate(curveAhead, fzInputValueSet);

            // ApplyFuzzyRules evaluates your rules and assigns Thottle and Steering accordingly
            // Also, some intermediate values are passed back for debugging purposes
            // Defuzzification output values as defined below are automatically assigned by ApplyFuzzyRules.
            // Throttle: [-1f, 1f] -1 is full brake, 0 is neutral, 1 is full throttle
            // Steering: [-1f, 1f] -1 if full left, 0 is neutral, 1 is full right
            // Note that you MUST use ApplyFuzzyRules(). You cannot direclty assign Throttle and Steering.

            ApplyFuzzyRules<FzOutputThrottle, FzOutputWheel>(
                fzThrottleRuleSet,
                fzWheelRuleSet,
                fzInputValueSet,
                // access to intermediate state for debugging
                out var throttleRuleOutput,
                out var wheelRuleOutput,
                ref mergedThrottle,
                ref mergedWheel
                );


            // Use vizText for debugging output
            // You might also use Debug.DrawLine() to draw vectors on Scene view
            // When you are done implementing, you can comment out this entire if statement.
            if (vizText != null)
            {
                strBldr.Clear();

                //strBldr.AppendLine($"Demo Output");
                //strBldr.AppendLine($"Comment out before submission");
                //strBldr.AppendLine($"Max Speed: {maxSpeed:F2} m/s");
                //strBldr.AppendLine($"Max Speed: {maxSpeedKMH:F2} km/h");
                //strBldr.AppendLine($"Road Position: {roadPosition:F2}");
                //strBldr.AppendLine($"Car Heading: {carHeading:F2}");
                //strBldr.AppendLine($"Curve Ahead: {curveAhead:F2}");

                // You will probably want to selectively enable/disable printing
                // of certain fuzzy states or rules as you progress.

                DiagnosticPrintFuzzyValueSet<FzInputSpeed>(fzInputValueSet, strBldr);

                DiagnosticPrintRuleSet<FzOutputThrottle>(fzThrottleRuleSet, throttleRuleOutput, strBldr);
                DiagnosticPrintRuleSet<FzOutputWheel>(fzWheelRuleSet, wheelRuleOutput, strBldr);

                vizText.text = strBldr.ToString();
            }

            // Keep the base Update call at the end, after all your FuzzyVehicle code so that
            // control inputs can be processed properly (e.g. Throttle, Steering). base.Update() must be called or
            // autograder will fail.
            base.Update();
        }

        private float getRoadPosition()
        {
            if (!Racetrack.IsInitialized) return 0f;

            Vector3 flatCarPos = transform.position;
            flatCarPos.y = 0f;

            Vector3 closestPoint = Racetrack.ClosestPointOnPath;
            closestPoint.y = 0f;

            Vector3 centerToCar = flatCarPos - closestPoint;
            float distance = centerToCar.magnitude;

            Vector3 pathForward = Racetrack.ClosestPointDirectionOnPath;
            pathForward.y = 0f;

            float angle = Vector3.SignedAngle(pathForward, centerToCar, Vector3.up);
            float sideSign = Mathf.Sign(angle); // 1 = right, -1 = left

            return (distance * sideSign) / Racetrack.HalfRoadWidth;
        }

        private float getCarHeading()
        {
            if (!Racetrack.IsInitialized) return 0f;

            Vector3 carPos = transform.position;
            carPos.y = 0f;

            float steeringLookAhead = Mathf.Clamp(Speed * 0.6f, 5f, 30f);

            Vector3 targetPoint = Racetrack.GetPointAhead(steeringLookAhead);
            targetPoint.y = 0f;

            Vector3 vectorToTarget = targetPoint - carPos;

            float angle = Vector3.SignedAngle(transform.forward, vectorToTarget, Vector3.up);

            return Mathf.Clamp(angle / 30f, -1f, 1f);
        }

        private float getCurveAhead()
        {
            if (!Racetrack.IsInitialized) return 0f;

            Vector3 currentTrackDir = Racetrack.ClosestPointDirectionOnPath;
            currentTrackDir.y = 0f;
            currentTrackDir.Normalize();

            float lookAheadMeters = Mathf.Lerp(5f, 45f, Mathf.InverseLerp(40f, 120f, Speed_kph));

            Vector3 futureTrackDir = Racetrack.GetDirectionAhead(lookAheadMeters);
            futureTrackDir.y = 0f;
            futureTrackDir.Normalize();

            return Math.Abs(Vector3.SignedAngle(currentTrackDir, futureTrackDir, Vector3.up));
        }

    }
}