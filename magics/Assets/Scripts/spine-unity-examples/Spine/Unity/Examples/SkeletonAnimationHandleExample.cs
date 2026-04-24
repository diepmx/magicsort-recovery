using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SkeletonAnimationHandleExample : MonoBehaviour
	{
		[Serializable]
		public class StateNameToAnimationReference
		{
			public string stateName;

			public AnimationReferenceAsset animation;
		}

		[Serializable]
		public class AnimationTransition
		{
			public AnimationReferenceAsset from;

			public AnimationReferenceAsset to;

			public AnimationReferenceAsset transition;
		}

		public SkeletonAnimation skeletonAnimation;

		public List<StateNameToAnimationReference> statesAndAnimations;

		public List<AnimationTransition> transitions;

		public Animation TargetAnimation { get; private set; }

		private void Awake()
		{
		}

		public void SetFlip(float horizontal)
		{
		}

		public void PlayAnimationForState(string stateShortName, int layerIndex)
		{
		}

		public void PlayAnimationForState(int shortNameHash, int layerIndex)
		{
		}

		public Animation GetAnimationForState(string stateShortName)
		{
			return null;
		}

		public Animation GetAnimationForState(int shortNameHash)
		{
			return null;
		}

		public void PlayNewAnimation(Animation target, int layerIndex)
		{
		}

		public void PlayOneShot(Animation oneShot, int layerIndex)
		{
		}

		private Animation TryGetTransition(Animation from, Animation to)
		{
			return null;
		}

		private Animation GetCurrentAnimation(int layerIndex)
		{
			return null;
		}

		private int StringToHash(string s)
		{
			return 0;
		}
	}
}
