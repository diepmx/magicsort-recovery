using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyFootplanter : MonoBehaviour
	{
		[Serializable]
		public class FootMovement
		{
			public AnimationCurve xMoveCurve;

			public AnimationCurve raiseCurve;

			public float maxRaise;

			public float minDistanceCompensate;

			public float maxDistanceCompensate;
		}

		[Serializable]
		public class Foot
		{
			public Vector2 worldPos;

			public float displacementFromCenter;

			public float distanceFromCenter;

			[Space]
			public float lerp;

			public Vector2 worldPosPrev;

			public Vector2 worldPosNext;

			public bool IsStepInProgress => false;

			public bool IsPrettyMuchDoneStepping => false;

			public void UpdateDistance(float centerOfGravityX)
			{
			}

			public void StartNewStep(float newDistance, float centerOfGravityX, float tentativeY, float footRayRaise, RaycastHit2D[] hits, Vector2 footSize)
			{
			}

			public void UpdateStepProgress(float deltaTime, float stepSpeed, float shuffleDistance, FootMovement forwardMovement, FootMovement backwardMovement)
			{
			}

			public static float GetNewDisplacement(float otherLegDisplacementFromCenter, float comfyDistance, float minimumFootDistanceX, float maxNewStepDisplacement, FootMovement forwardMovement, FootMovement backwardMovement)
			{
				return 0f;
			}
		}

		public float timeScale;

		[SpineBone(null, null, true, false)]
		public string nearBoneName;

		[SpineBone(null, null, true, false)]
		public string farBoneName;

		[Header("Settings")]
		public Vector2 footSize;

		public float footRayRaise;

		public float comfyDistance;

		public float centerOfGravityXOffset;

		public float feetTooFarApartThreshold;

		public float offBalanceThreshold;

		public float minimumSpaceBetweenFeet;

		public float maxNewStepDisplacement;

		public float shuffleDistance;

		public float baseLerpSpeed;

		public FootMovement forward;

		public FootMovement backward;

		[Header("Debug")]
		[SerializeField]
		private float balance;

		[SerializeField]
		private float distanceBetweenFeet;

		[SerializeField]
		protected Foot nearFoot;

		[SerializeField]
		protected Foot farFoot;

		private Skeleton skeleton;

		private Bone nearFootBone;

		private Bone farFootBone;

		private RaycastHit2D[] hits;

		public float Balance => 0f;

		private void Start()
		{
		}

		private void UpdateLocal(ISkeletonAnimation animated)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
