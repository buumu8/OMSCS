
// Remove the line above if you are submitting to GradeScope for a grade. But leave it if you only want to check
// that your code compiles and the autograder can access your public methods.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

using GameAI;
using MinionFSMData = GameAIStudent.BaseMinionStateMachine.MinionFSMData;


namespace GameAIStudent
{

    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(MinionScript))]
    public class MinionStateMachine : BaseMinionStateMachine
    {
        public const string StudentName = "Jettapol Tuetrakul";

        protected override string StudentNameText => StudentName;

        public const string GlobalTransitionStateName = "GlobalTransition";
        public const string CollectBallStateName = "CollectBall";
        public const string GoToThrowSpotStateName = "GoToThrowBall";
        public const string ThrowBallStateName = "ThrowBall";
        public const string DefensiveStateName = "Defensive";
        public const string GoToPrisonStateName = "GoToPrison";
        public const string LeavePrisonStateName = "LeavePrison";
        public const string GoHomeStateName = "GoHome";
        public const string RescueStateName = "Rescue";
        public const string RestStateName = "Rest";
        public const string GuardPrisonStateName = "GuardPrison";


        // For throws...
        //public static float MaxAllowedThrowPositionError = (0.25f + 0.5f) * 0.99f;
        public static float MaxAllowedThrowPositionError = 0.3f;

        // Example of extending TeamShare with custom data ("blackboard" style).
        // Add your own fields/methods here. In states, access it via GetTeamShare<MyTeamShare>().
        class MyTeamShare : TeamShare
        {
            // Example data: a label and a timestamp of when the share was created.
            public string TeamLabel { get; private set; }
            public float CreatedAtTime { get; private set; }

            public Dictionary<int, int> AttackTarget { get; private set; }
            public Dictionary<int, int> RescueTarget { get; private set; }

            public int CurrentGuardId { get; set; }

            public MyTeamShare(PrisonDodgeballManager.Team team, int teamSize, int numBalls)
                : base(team, teamSize, numBalls)
            {
                TeamLabel = $"Team {team} Share";
                CreatedAtTime = Time.timeSinceLevelLoad;
                AttackTarget = new Dictionary<int, int>();
                RescueTarget = new Dictionary<int, int>();

                CurrentGuardId = -1;

                for (int i = 0; i < teamSize; i++)
                {
                    AttackTarget.Add(i, -1);
                    RescueTarget.Add(i, -1);
                }
            }
        }

        // Override this method to provide your own TeamShare subtype with extra data.
        protected override TeamShare CreateTeamShare(PrisonDodgeballManager.Team team, int teamSize, int numBalls)
        {
            return new MyTeamShare(team, teamSize, numBalls);
        }

        // Example of extending the base state types for shared helpers.
        // Add common state utilities here and inherit from MinionStateCommon below.
        abstract class MinionStateCommon : MinionState
        {
            // Example helper for accessing custom TeamShare data in any state.
            protected MyTeamShare Shared => GetTeamShare<MyTeamShare>();
        }

        // Generic variants so parameterized states can share helpers too.
        abstract class MinionStateCommon<S0> : MinionState<S0>
        {
            protected MyTeamShare Shared => GetTeamShare<MyTeamShare>();
        }

        abstract class MinionStateCommon<S0, S1> : MinionState<S0, S1>
        {
            protected MyTeamShare Shared => GetTeamShare<MyTeamShare>();
        }

        // Go get a ball!
        class CollectBallState : MinionStateCommon
        {
            public override string Name => CollectBallStateName;

            bool hasDestBall = false;
            PrisonDodgeballManager.DodgeballInfo destBall;


            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);

            }

            public override void Enter()
            {
                base.Enter();

                if (FindClosestAvailableDodgeball(out destBall))
                {
                    hasDestBall = true;
                    Minion.GoTo(destBall.Pos);
                }

            }

            public override void Exit(bool globalTransition)
            {

            }

            public override StateTransitionBase<MinionFSMData> Update()
            {

                // could pick up a ball accidentally before getting to desired ball
                if (Minion.HasBall)
                    return ParentFSM.CreateStateTransition(GoToThrowSpotStateName);

                var dbInfo = TeamData.DBInfo;

                if (dbInfo == null)
                    return null;

                if (hasDestBall)
                {
                    destBall = dbInfo[destBall.Index];

                    if (destBall.IsHeld || destBall.State != PrisonDodgeballManager.DodgeballState.Neutral || !destBall.Reachable)
                    {
                        hasDestBall = false;
                    }

                }

                if (!hasDestBall)
                {
                    if (FindClosestAvailableDodgeball(out destBall))
                    {
                        hasDestBall = true;

                    }
                }

                if (hasDestBall)
                {
                    // The ball might be moving, so keep updating. GoTo() is smart enough
                    // to not keep performing full A* if it doesn't need to, so safe to call often.
                    Minion.GoTo(destBall.NavMeshPos);
                }
                else
                {
                    // No ball, so focus on defense
                    return ParentFSM.CreateStateTransition(DefensiveStateName);
                }

                return null;
            }
        }


        // This state gets the minion close to the enemy for a throw (or a rescue of a buddy)
        class GoToThrowSpotState : MinionStateCommon
        {
            public override string Name => GoToThrowSpotStateName;

            private float lastEvade = 0f;

            private bool isOpeningKickOff = false;

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }

            public override void Enter()
            {
                base.Enter();
                lastEvade = Time.timeSinceLevelLoad;

                int activeTeammates = 0;
                int teamsize = (TeamData != null) ? TeamData.TeamSize : 5;
                if (TeamData != null)
                {
                    for (int i = 0; i < teamsize; i++)
                        if (!TeamData.TeamMates[i].IsPrisoner) activeTeammates++;
                }

                if (!isOpeningKickOff)
                {
                    Vector3 advancePos = Mgr.TeamAdvance(Team).position;
                    Vector3 finalDestination = advancePos;

                    if (activeTeammates >= 3)
                    {
                        // Assign unique lanes based on SpawnIndex (0, 1, 2, 3)
                        switch (Minion.SpawnIndex % 4)
                        {
                            case 0: // Center-Left Striker
                                finalDestination += Minion.transform.right * -1.5f;
                                break;
                            case 1: // Center-Right Striker
                                finalDestination += Minion.transform.right * 1.5f;
                                break;
                            case 2: // Hard Left Flanker
                                finalDestination += Minion.transform.right * -6.0f;
                                break;
                            case 3: // Hard Right Flanker
                                finalDestination += Minion.transform.right * 6.0f;
                                break;
                        }
                    }
                    else
                    {
                        advancePos = Mgr.TeamAdvance(Team).position;

                        float splitDirection = (Minion.SpawnIndex % 2 == 0) ? 1f : -1f;

                        Vector3 flankOffset = Minion.transform.right * (5f * splitDirection);

                        finalDestination = advancePos + flankOffset;
                    }

                    Minion.GoTo(finalDestination);
                    isOpeningKickOff = true;
                }
                else
                {
                    Minion.GoTo(Mgr.TeamAdvance(Team).position);
                }
            }

            public override void Exit(bool globalTransition)
            {
            }

            public override StateTransitionBase<MinionFSMData> Update()
            {
                // Safety check
                if (!Minion.HasBall)
                {
                    return ParentFSM.CreateStateTransition(CollectBallStateName);
                }

                CheckAndEvadeIncomingThreats();

                // CALCULATE TEAM STATUS
                int activeTeammateCount = 0;
                int activeEnemyCount = 0;
                int teamsize = (TeamData != null) ? TeamData.TeamSize : 5;

                if (TeamData != null)
                {
                    for (int i = 0; i < teamsize; i++)
                    {
                        MinionScript teammate = TeamData.TeamMates[i];
                        if (!teammate.IsPrisoner)
                        {
                            activeTeammateCount++;
                        }

                        if (!Mgr.GetOpponentInfo(Team, i, out var opp))
                            continue;

                        if (!opp.IsPrisoner)
                            activeEnemyCount++;
                    }
                }

                // If I am the last survivor
                bool isLastSurvivor = (activeTeammateCount == 1);

                bool canEvaluateTactics;
                if (!Minion.ReachedTarget() && Time.timeSinceLevelLoad - lastEvade < 3.0f)
                {
                    canEvaluateTactics = false;
                }
                else
                {
                    canEvaluateTactics = Minion.ReachedTarget() || isLastSurvivor;
                }

                if (canEvaluateTactics)
                {
                    // Rescue condition evaluation
                    if (activeTeammateCount < activeEnemyCount && FindRescuableTeammate(out var m))
                    {
                        if (Shared != null)
                        {
                            int currentLockOwner = Shared.RescueTarget[m.SpawnIndex];

                            // If someone else holds the lock, check if that teammate is currently a prisoner
                            if (currentLockOwner != -1 && currentLockOwner != Minion.SpawnIndex)
                            {
                                for (int i = 0; i < teamsize; i++)
                                {
                                    MinionScript teammate = TeamData.TeamMates[i];
                                    if (teammate.SpawnIndex == currentLockOwner && teammate.IsPrisoner)
                                    {
                                        // The original rescuer is in prison! Clear their lock.
                                        Shared.RescueTarget[m.SpawnIndex] = -1;
                                        currentLockOwner = -1;
                                        break;
                                    }
                                }
                            }

                            // Attempt allocation if the target is now verified free
                            if (currentLockOwner == -1)
                            {
                                Shared.RescueTarget[m.SpawnIndex] = Minion.SpawnIndex;
                                return ParentFSM.CreateStateTransition<MinionScript>(RescueStateName, m, true);
                            }
                        }

                        // If the target was locked by an ALIVE teammate, fall back to throwing if stable
                        if (Minion.ReachedTarget())
                        {
                            return ParentFSM.CreateStateTransition(ThrowBallStateName);
                        }
                    }
                    // No teammates left to rescue, but we've reached our destination line. Open fire!
                    else if (Minion.ReachedTarget())
                    {
                        return ParentFSM.CreateStateTransition(ThrowBallStateName);
                    }
                }

                return null;
            }


            protected bool CheckAndEvadeIncomingThreats()
            {
                var dbInfo = TeamData.DBInfo;
                if (dbInfo != null && Time.timeSinceLevelLoad - lastEvade >= Minion.EvadeCoolDownTimeSec)
                {
                    for (int i = 0; i < dbInfo.Length; i++)
                    {
                        var ball = dbInfo[i];
                        if (ball.Vel.magnitude > 5f)
                        {
                            Vector3 toMinion = Minion.transform.position - ball.Pos;
                            float distance = toMinion.magnitude;
                            float alignment = Vector3.Dot(ball.Vel.normalized, toMinion.normalized);

                            if (alignment > 0.95f && distance < 15f)
                            {
                                lastEvade = Time.timeSinceLevelLoad;

                                MinionScript.EvasionDirection ev = Random.value > 0.5f ?
                                    MinionScript.EvasionDirection.Left :
                                    MinionScript.EvasionDirection.Right;

                                Minion.Evade(ev, 1.0f);
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
        }

        // Rescue a buddy
        class RescueState : MinionStateCommon<MinionScript>
        {
            public override string Name => RescueStateName;

            MinionScript buddy;
            private bool ballThrownSuccessfully = false;

            private float aimStartTime = 0f;
            private const float MaxAimTime = 3.0f;

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }

            public override void Enter(MinionScript m)
            {
                base.Enter(m);

                buddy = m;
                ballThrownSuccessfully = false;

                aimStartTime = Time.time;

                Minion.FaceTowards(buddy.transform.position);

            }

            public override void Exit(bool globalTransition)
            {
                base.Exit(globalTransition);

                if (Shared != null && buddy != null)
                {
                    if (Shared.RescueTarget.TryGetValue(buddy.SpawnIndex, out int rescuingMinion) && rescuingMinion == Minion.SpawnIndex)
                    {
                        Shared.RescueTarget[buddy.SpawnIndex] = -1;
                    }
                }

                buddy = null;
            }

            public override StateTransitionBase<MinionFSMData> Update()
            {

                // just in case something bad happened
                if (!Minion.HasBall)
                {
                    return ParentFSM.CreateStateTransition(CollectBallStateName);
                }

                if (buddy == null || !buddy.CanBeRescued || (Shared != null && Shared.RescueTarget[buddy.SpawnIndex] != Minion.SpawnIndex))
                {

                    if (!FindRescuableTeammate(out buddy))
                    {
                        // No Rescuable buddy
                        buddy = null;
                        return ParentFSM.CreateStateTransition(ThrowBallStateName);
                    }
                    else
                    {
                        // Found a new buddy
                        if (Shared != null)
                        {
                            Shared.RescueTarget[buddy.SpawnIndex] = Minion.SpawnIndex;
                        }
                    }

                }

                // Nothing to do without buddy in prison...
                if (buddy == null)
                    // we should have a ball still...
                    return ParentFSM.CreateStateTransition(ThrowBallStateName);

                if (Time.time - aimStartTime > MaxAimTime)
                {
                    //Debug.Log($"{Minion.SpawnIndex} timed out aiming at {buddy.SpawnIndex}. Switching to attack mode!");
                    return ParentFSM.CreateStateTransition(ThrowBallStateName);
                }


                var canThrow = ThrowMethods.PredictThrow(Minion.HeldBallPosition, Minion.ThrowSpeed, Physics.gravity, buddy.transform.position,
                                buddy.Velocity, buddy.transform.forward, MaxAllowedThrowPositionError,
                                out var univVDir, out var speedScalar, out var interceptT, out var altT);


                var intercept = Minion.HeldBallPosition + univVDir * speedScalar * interceptT;
                Minion.FaceTowardsForThrow(intercept);

                if (canThrow)
                {
                    var speedNorm = speedScalar / Minion.ThrowSpeed;

                    if (Minion.ThrowBall(univVDir, speedNorm))
                    {
                        ballThrownSuccessfully = true;
                        //Debug.Log($"{Minion.SpawnIndex} threw ball to {buddy.SpawnIndex}. Ball is in the air!");
                        return ParentFSM.CreateStateTransition(CollectBallStateName);
                    }
                }

                return null;
            }
        }


        // Throw the ball at the enemy
        class ThrowBallState : MinionStateCommon
        {
            public override string Name => ThrowBallStateName;

            int opponentIndex = -1;
            PrisonDodgeballManager.OpponentInfo opponentInfo;
            bool hasOpponent = false;

            private float aimStartTime = 0f;
            private const float MaxAimTime = 3.0f; 

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }

            public override void Enter()
            {
                base.Enter();
                aimStartTime = Time.time;
                AcquireNewTarget();
            }

            public override void Exit(bool globalTransition)
            {
                base.Exit(globalTransition);
                ReleaseCurrentTarget();
            }

            public override StateTransitionBase<MinionFSMData> Update()
            {
                if (!Minion.HasBall)
                {
                    return ParentFSM.CreateStateTransition(CollectBallStateName);
                }

                // Check if opponent still valid
                if (!(hasOpponent = Mgr.GetOpponentInfo(Team, opponentIndex, out opponentInfo)) ||
                    opponentInfo.IsPrisoner || opponentInfo.IsFreedPrisoner)
                {
                    AcquireNewTarget();
                }

                if (!hasOpponent)
                    return ParentFSM.CreateStateTransition(DefensiveStateName);

                int navmask = NavMesh.AllAreas;

                if (!Mgr.ThrowTestEnabled || Mgr.ThrowTestRestrictTargetToSideEnabled)
                {
                    int oppTeamNavMask = 0;
                    if (Minion.Team == PrisonDodgeballManager.Team.TeamA)
                        oppTeamNavMask = Mgr.TeamBNavMeshAreaIndex;
                    else
                        oppTeamNavMask = Mgr.TeamANavMeshAreaIndex;

                    navmask = (1 << Mgr.NeutralNavMeshAreaIndex) | (1 << oppTeamNavMask) | (1 << Mgr.WalkableNavMeshAreaIndex);
                }

                if (Time.time - aimStartTime > MaxAimTime)
                {
                    ReleaseCurrentTarget();
                    AcquireNewTarget();
                    aimStartTime = Time.time;
                }

                var selection = ShotSelection.SelectThrow(Minion, opponentInfo, navmask, MaxAllowedThrowPositionError, Time.deltaTime, out var projectileDir, out var projectileSpeed, out var interceptT, out var interceptPos);

                if (selection == ShotSelection.SelectThrowReturn.DoThrow)
                {
                    Vector3 toTarget = (interceptPos - Minion.transform.position).normalized;
                    toTarget.y = 0;

                    Vector3 minionForward = Minion.transform.forward;
                    minionForward.y = 0;

                    float alignment = Vector3.Dot(minionForward.normalized, toTarget.normalized);

                    if (alignment > 0.86f)
                    {
                        var speedFactor = Mathf.Min(1f, projectileSpeed / Minion.ThrowSpeed);
                        var throwRes = Minion.ThrowBall(projectileDir, speedFactor);

                        if (throwRes)
                        {
                            return ParentFSM.CreateStateTransition(CollectBallStateName);
                        }
                    }
                }

                Vector3 intercept;
                if (selection == ShotSelection.SelectThrowReturn.NoThrowTargettingFailed)
                    intercept = opponentInfo.Pos;
                else
                    intercept = interceptPos;

                Minion.FaceTowardsForThrow(intercept);

                return null;
            }

            private void AcquireNewTarget()
            {
                ReleaseCurrentTarget();

                int bestTargetIndex = -1;
                float bestScore = float.MaxValue; // Low score = better target

                int backupTargetIndex = -1;
                float bestBackupScore = float.MaxValue;

                int teamsize = (TeamData != null) ? TeamData.TeamSize : 5;

                for (int i = 0; i < teamsize; i++)
                {
                    if (Mgr.GetOpponentInfo(Team, i, out var opp) && !opp.IsPrisoner && !opp.IsFreedPrisoner)
                    {
                        float dist = Vector3.Distance(Minion.transform.position, opp.Pos);
                        int nearbyEnemies = 0;

                        for (int j = 0; j < teamsize; j++)
                        {
                            if (i != j && Mgr.GetOpponentInfo(Team, j, out var teammate) && !teammate.IsPrisoner)
                            {
                                if (Vector3.Distance(opp.Pos, teammate.Pos) < 5f)
                                {
                                    nearbyEnemies++;
                                }
                            }
                        }

                        // REWARD CLUSTERS: Subtract distance values for clustered targets 
                        float clusterScore = dist - (nearbyEnemies * 2.5f);

                        if (Shared != null && Shared.AttackTarget[i] == -1)
                        {
                            if (clusterScore < bestScore)
                            {
                                bestScore = clusterScore;
                                bestTargetIndex = i;
                            }
                        }
                        else
                        {
                            if (clusterScore < bestBackupScore)
                            {
                                bestBackupScore = clusterScore;
                                backupTargetIndex = i;
                            }
                        }
                    }
                }

                opponentIndex = (bestTargetIndex != -1) ? bestTargetIndex : backupTargetIndex;

                if (opponentIndex != -1)
                {
                    hasOpponent = Mgr.GetOpponentInfo(Team, opponentIndex, out opponentInfo);
                    Minion.FaceTowards(opponentInfo.Pos);

                    if (Shared != null)
                    {
                        Shared.AttackTarget[opponentIndex] = Minion.SpawnIndex;
                    }
                }
                else
                {
                    hasOpponent = false;
                }
            }

            private void ReleaseCurrentTarget()
            {
                if (opponentIndex != -1 && Shared != null)
                {
                    if (Shared.AttackTarget.TryGetValue(opponentIndex, out int attackingMinion) && attackingMinion == Minion.SpawnIndex)
                    {
                        Shared.AttackTarget[opponentIndex] = -1;
                    }
                }
            }
        }


        // Defensive Strategy
        class DefensiveState : MinionStateCommon
        {
            public override string Name => DefensiveStateName;

            float lastEvade;
            bool doPause = false;
            float pauseStart;
            float pauseDuration;

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }

            public override void Enter()
            {
                base.Enter();

                TacticalGoTo();

                lastEvade = Time.timeSinceLevelLoad;
            }

            public override void Exit(bool globalTransition)
            {

            }

            public override StateTransitionBase<MinionFSMData> Update()
            {

                if (Minion.HasBall)
                    return ParentFSM.CreateStateTransition(GoToThrowSpotStateName);

                if (FindClosestAvailableDodgeball(out PrisonDodgeballManager.DodgeballInfo destBall))
                {
                    return ParentFSM.CreateStateTransition(CollectBallStateName);
                }

                bool isThreatened = false;
                var dbInfo = TeamData.DBInfo;

                if (dbInfo != null)
                {
                    for (int i = 0; i < dbInfo.Length; i++)
                    {
                        var ball = dbInfo[i];

                        // If the ball has significant velocity (it was thrown)
                        if (ball.Vel.magnitude > 5f)
                        {
                            Vector3 toMinion = Minion.transform.position - ball.Pos;
                            float distance = toMinion.magnitude;

                            // Is the ball's velocity vector pointing directly at us?
                            float alignment = Vector3.Dot(ball.Vel.normalized, toMinion.normalized);

                            if (alignment > 0.95f && distance < 18f)
                            {
                                isThreatened = true;
                                break;
                            }
                        }
                    }
                }

                // Check whether should be a guard
                int activeTeammates = 0;
                int activeEnemiesPrisoner = 0;
                int teamsize = (TeamData != null) ? TeamData.TeamSize : 5;
                int myGuardRank = 0; // Tracks my place in line for the guard job

                if (TeamData != null && TeamData.TeamMates != null)
                {
                    for (int i = 0; i < teamsize; i++)
                    {
                        if (!TeamData.TeamMates[i].IsPrisoner)
                        {
                            activeTeammates++;
                            // If this teammate is alive and has a lower ID than me, my rank drops
                            if (i < Minion.SpawnIndex)
                            {
                                myGuardRank++;
                            }
                        }
                    }

                    for (int i = 0; i < teamsize; i++)
                    {
                        if (Mgr.GetOpponentInfo(Team, i, out var opp) && opp.IsPrisoner)
                        {
                            activeEnemiesPrisoner++;
                        }
                    }
                }

                // We have the advantage AND I am the highest-ranking active minion (Rank 0)
                if (activeEnemiesPrisoner > 0 && activeTeammates >= 2 && myGuardRank == 0)
                {
                    return ParentFSM.CreateStateTransition(GuardPrisonStateName);
                }

                // Proactive Defense
                bool needsToRelocate = false;

                if (TeamData != null)
                {
                    for (int i = 0; i < teamsize; i++)
                    {
                        if (Mgr.GetOpponentInfo(Team, i, out var enemyInfo))
                        {
                            if (enemyInfo.HasBall)
                            {
                                float distToEnemy = Vector3.Distance(Minion.transform.position, enemyInfo.Pos);

                                // If an armed enemy is closer than 12 units, we are in the danger zone
                                if (distToEnemy < 12f)
                                {
                                    needsToRelocate = true;
                                    break;
                                }
                            }
                        }
                    }
                }

                if (needsToRelocate && doPause)
                {
                    doPause = false;
                    TacticalGoTo();
                }

                // Reactive Defense
                // Only evade if a ball is actually coming, and the cooldown is ready
                if (isThreatened && Time.timeSinceLevelLoad - lastEvade >= Minion.EvadeCoolDownTimeSec)
                {
                    lastEvade = Time.timeSinceLevelLoad;

                    // Never brake against an incoming ball. Always sidestep left or right.
                    MinionScript.EvasionDirection ev = Random.value > 0.5f ?
                        MinionScript.EvasionDirection.Left :
                        MinionScript.EvasionDirection.Right;

                    Minion.Evade(ev, 1.0f);

                    // Break our pause so we start moving again after the dodge
                    doPause = false;
                    TacticalGoTo();
                }

                if (!doPause && Minion.ReachedTarget())
                {
                    pauseStart = Time.timeSinceLevelLoad;
                    doPause = true;
                    pauseDuration = Random.value * 3f;
                }

                if (doPause)
                {
                    //var oppTeam = (Team == PrisonDodgeballManager.Team.TeamA) ?
                    //              PrisonDodgeballManager.Team.TeamB :
                    //              PrisonDodgeballManager.Team.TeamA;

                    //Minion.FaceTowards(Mgr.TeamPrison(oppTeam).position);

                    Minion.FaceTowards(Mgr.TeamPrison(Team).position);

                    if (Time.timeSinceLevelLoad - pauseStart >= pauseDuration)
                    {
                        doPause = false;
                        TacticalGoTo();
                    }
                }

                return null;
            }

            protected bool TacticalGoTo()
            {
                Vector3 fleeVector = Vector3.zero;
                bool enemyPushing = false;

                int teamsize = (TeamData != null) ? TeamData.TeamSize : 5;
                for (int i = 0; i < teamsize; i++)
                {
                    if (Mgr.GetOpponentInfo(Team, i, out var enemyInfo) && enemyInfo.HasBall)
                    {
                        float dist = Vector3.Distance(Minion.transform.position, enemyInfo.Pos);

                        // If they are within a 15-unit threat radius
                        if (dist < 15f)
                        {
                            // Create a vector pointing AWAY from the enemy. 
                            fleeVector += (Minion.transform.position - enemyInfo.Pos).normalized * (15f - dist);
                            enemyPushing = true;
                        }
                    }
                }

                Vector3 targetDestination;
                if (enemyPushing)
                {
                    // Add a slight sidestep so we don't back up in a perfectly straight line
                    Vector3 randomSidestep = Vector3.Cross(fleeVector, Vector3.up).normalized * Random.Range(-4f, 4f);

                    targetDestination = Minion.transform.position + fleeVector.normalized * 6f + randomSidestep;

                    targetDestination = Vector3.Lerp(targetDestination, Mgr.TeamHome(Team).position, 0.3f);
                }
                else
                {
                    targetDestination = Mgr.TeamHome(Team).position + 10f * (new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-0.5f, 1f)));
                }

                var r = Minion.GoTo(targetDestination);

                if (!r)
                {
                    //Debug.LogWarning("Could not GOTO in DefensiveState");
                }

                return r;
            }

        }

        // Guard the prison
        class GuardPrisonState : MinionStateCommon
        {
            public override string Name => GuardPrisonStateName;

            public override void Enter()
            {
                base.Enter();
                Shared.CurrentGuardId = Minion.SpawnIndex;
            }

            public override void Exit(bool globalTransition)
            {
                base.Exit(globalTransition);

                if (Shared.CurrentGuardId == Minion.SpawnIndex)
                {
                    Shared.CurrentGuardId = -1;
                }
            }

            public override StateTransitionBase<MinionFSMData> Update()
            {
                if (Minion.HasBall)
                {
                    return ParentFSM.CreateStateTransition(GoToThrowSpotStateName);
                }

                int activeTeammates = 0;

                int teamSize = TeamData != null ? TeamData.TeamSize : 5;

                int activeEnemyPrisoner = 0;

                if (TeamData != null)
                {
                    for (int i = 0; i < teamSize; i++)
                    {
                        MinionScript teammate = TeamData.TeamMates[i];
                        if (!teammate.IsPrisoner)
                        {
                            activeTeammates++;
                        }

                        if (!Mgr.GetOpponentInfo(Team, i, out var opp))
                            continue;

                        if (!opp.IsPrisoner)
                            activeEnemyPrisoner++;
                    }
                }

                if (activeTeammates < 2 || activeEnemyPrisoner <= 0)
                    return ParentFSM.CreateStateTransition(DefensiveStateName);

                if (Shared != null && Shared.CurrentGuardId != Minion.SpawnIndex)
                {
                    return ParentFSM.CreateStateTransition(DefensiveStateName);
                }

                var oppTeam = (Team == PrisonDodgeballManager.Team.TeamA) ?
                               PrisonDodgeballManager.Team.TeamB :
                               PrisonDodgeballManager.Team.TeamA;

                Vector3 enemyPrisonCenter = Mgr.TeamPrison(oppTeam).position;
                Vector3 homeCenter = Mgr.TeamHome(oppTeam).position; 

                // FIND THE MOST "FRONTED" PRISONER
                bool foundPrisoner = false;
                Vector3 targetPrisonerPos = enemyPrisonCenter;
                float closestDistToLine = float.MaxValue;

                activeEnemyPrisoner = 0;
                for (int i = 0; i < teamSize; i++)
                {
                    if (Mgr.GetOpponentInfo(Team, i, out var opp) && opp.IsPrisoner)
                    {

                        activeEnemyPrisoner++;

                        // Check if the prisoner has actually arrived at the prison zone
                        float distToPrisonCenter = Vector3.Distance(opp.Pos, enemyPrisonCenter);
                        if (distToPrisonCenter > 7f)
                        {
                            continue;
                        }

                        // The prisoner closest to the main court (homeCenter) is the most "fronted"
                        float distToLine = Vector3.Distance(opp.Pos, homeCenter);
                        if (distToLine < closestDistToLine)
                        {
                            closestDistToLine = distToLine;
                            targetPrisonerPos = opp.Pos;
                            foundPrisoner = true;
                        }
                    }
                }

                if (activeEnemyPrisoner <= 0)
                    return ParentFSM.CreateStateTransition(DefensiveStateName);

                homeCenter.y = Minion.transform.position.y;
                targetPrisonerPos.y = Minion.transform.position.y;
                enemyPrisonCenter.y = Minion.transform.position.y;

                float tightGuardRadius = 1.5f;
                float wiggleSpeed = 3.5f;
                float wiggleAmplitude = 0.8f;

                // Determine what to block
                Vector3 anchorPos = foundPrisoner ? targetPrisonerPos : enemyPrisonCenter;
                Vector3 directionToCourt = (homeCenter - anchorPos).normalized;
                Vector3 baseBlockPos = anchorPos + (directionToCourt * tightGuardRadius);
                Vector3 rightAxis = Vector3.Cross(Vector3.up, directionToCourt).normalized;
                Vector3 wiggleOffset = rightAxis * (Mathf.Sin(Time.time * wiggleSpeed) * wiggleAmplitude);
                Vector3 finalBlockPos = baseBlockPos + wiggleOffset;

                Minion.GoTo(finalBlockPos);
                Minion.FaceTowards(homeCenter);

                return null;
            }
        }

        // Go directly to jail. Do not pass go. Do not collect $200 
        class GoToPrisonState : MinionStateCommon
        {
            public override string Name => GoToPrisonStateName;

            int waypointIndex = 0;


            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }


            public override void Enter()
            {
                base.Enter();

                waypointIndex = 0;

                Minion.GoTo(Mgr.TeamGutterEntranceLeft(Team).position);
            }

            public override void Exit(bool globalTransition)
            {

            }

            public override StateTransitionBase<MinionFSMData> Update()
            {

                if (!Minion.IsPrisoner)
                {
                    return ParentFSM.CreateStateTransition(LeavePrisonStateName);
                }

                if (Minion.ReachedTarget())
                {
                    if (waypointIndex == 0)
                    {
                        ++waypointIndex;
                        Minion.GoTo(Mgr.TeamGutterEndLeft(Team).position);
                    }
                    else if (waypointIndex == 1)
                    {
                        ++waypointIndex;

                        Vector3 centerPos = Mgr.TeamPrison(Team).position;
                        float spacing = 1.5f; 
                        float offsetX = (Minion.SpawnIndex % 4) * spacing - (spacing * 1.5f);
                        float offsetZ = (Minion.SpawnIndex / 4) * spacing; 

                        Vector3 uniquePrisonPos = centerPos + new Vector3(offsetX, 0, offsetZ);

                        Minion.GoTo(uniquePrisonPos);
                    }
                    else
                    {
                        Minion.FaceTowards(Mgr.TeamHome(Team).position);
                    }
                }

                return null;
            }
        }

        // Free! 
        class LeavePrisonState : MinionStateCommon
        {
            public override string Name => LeavePrisonStateName;

            int waypointIndex = 0;

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }


            public override void Enter()
            {
                base.Enter();

                waypointIndex = 0;

                Minion.GoTo(Mgr.TeamGutterEndRight(Team).position);
            }

            public override void Exit(bool globalTransition)
            {

            }

            public override StateTransitionBase<MinionFSMData> Update()
            {

                if (Minion.ReachedTarget())
                {
                    if (waypointIndex == 0)
                    {
                        ++waypointIndex;
                        Minion.GoTo(Mgr.TeamGutterEntranceRight(Team).position);
                    }
                    else
                    {
                        if (Minion.HasBall)
                            return ParentFSM.CreateStateTransition(GoToThrowSpotStateName);
                        else
                            return ParentFSM.CreateStateTransition(GoHomeStateName);
                    }
                }

                return null;
            }
        }


        // Going home. Maybe after a jailbreak
        class GoHomeState : MinionStateCommon
        {
            public override string Name => GoHomeStateName;

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }


            public override void Enter()
            {
                base.Enter();

                if (!Minion.GoTo(Mgr.TeamHome(Team).position))
                {
                    //Debug.LogWarning($"Could not find a way home! NavMesh Mask: {Minion.NavMeshMaskToString()}");
                }
            }

            public override void Exit(bool globalTransition)
            {

            }

            public override StateTransitionBase<MinionFSMData> Update()
            {

                if (Minion.ReachedTarget())
                {
                    return ParentFSM.CreateStateTransition(CollectBallStateName);
                }

                return null;
            }
        }


        class RestState : MinionStateCommon
        {
            public override string Name => RestStateName;

            public override void Enter()
            {
                base.Enter();

                if (!Minion.GoTo(Mgr.TeamHome(Team).position))
                {
                    //Debug.LogWarning($"Could not find a way home! NavMesh Mask: {Minion.NavMeshMaskToString()}");
                }
            }

            public override StateTransitionBase<MinionFSMData> Update()
            {
                return null;
            }
        }


        // This is a special state that never exits. It coexists with the current state.
        // It's always evaluated first. It's only job is supposed to identify global/wildcard
        // transitions (it shouldn't do anything that modifies anything externally other than
        // return a desired transition).
        class GlobalTransitionState : MinionStateCommon
        {
            public override string Name => GlobalTransitionStateName;

            bool wasPrisioner = false;

            public override void Init(IFiniteStateMachine<MinionFSMData> parentFSM, MinionFSMData minFSMData)
            {
                base.Init(parentFSM, minFSMData);
            }


            public override void Enter()
            {
                base.Enter();
            }

            // The global state never exits
            //public override void Exit(bool globalTransition)
            //{
            //}

            public override StateTransitionBase<MinionFSMData> Update()
            {

                if (Mgr.IsGameOver && !ParentFSM.CurrentState.Name.Equals(RestStateName))
                {
                    return ParentFSM.CreateStateTransition(RestStateName);
                }
                else if (Minion.IsPrisoner && !wasPrisioner)
                {
                    // Just switched to prisoner! Uh oh. Gotta head to prison. :-(

                    wasPrisioner = true;

                    return ParentFSM.CreateStateTransition(GoToPrisonStateName);
                }
                else if (!Minion.IsPrisoner && wasPrisioner)
                {
                    wasPrisioner = false;
                }

                return null;
            }
        }


        protected override void ConfigureFSM(FiniteStateMachine<MinionFSMData> fsm)
        {
            // Handles global/wildcard transitions. This state is a co-state that
            // never exits. Triggered transitions only change the current state.
            // The global state should only handle initiating transitions
            fsm.SetGlobalTransitionState(new GlobalTransitionState());

            fsm.AddState(new CollectBallState(), true);
            fsm.AddState(new GoToThrowSpotState());
            fsm.AddState(new ThrowBallState());
            fsm.AddState(new DefensiveState());
            fsm.AddState(new GoToPrisonState());
            fsm.AddState(new LeavePrisonState());
            fsm.AddState(new GoHomeState());
            fsm.AddState(new RescueState());
            fsm.AddState(new RestState());
            fsm.AddState(new GuardPrisonState());

            //MinionStateMachine, GameAIStudentWork, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
            //Debug.Log(this.GetType().AssemblyQualifiedName);
        }

    }
}