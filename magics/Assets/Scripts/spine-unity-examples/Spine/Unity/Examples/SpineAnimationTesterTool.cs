using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Spine.Unity.Examples
{
	public class SpineAnimationTesterTool : MonoBehaviour, IHasSkeletonDataAsset, ISpineComponent, IHasSkeletonComponent
	{
		[Serializable]
		public struct AnimationControl
		{
			[SpineAnimation(null, null, true, false, false)]
			public string animationName;

			public bool loop;

			public KeyCode key;

			[Space]
			public bool useCustomMixDuration;

			public float mixDuration;
		}

		[Serializable]
		public class ControlledTrack
		{
			public List<AnimationControl> controls;
		}

		public SkeletonAnimation skeletonAnimation;

		public bool useOverrideMixDuration;

		public float overrideMixDuration;

		public bool useOverrideAttachmentThreshold;

		[Range(0f, 1f)]
		public float attachmentThreshold;

		public bool useOverrideDrawOrderThreshold;

		[Range(0f, 1f)]
		public float drawOrderThreshold;

		[Space]
		public List<ControlledTrack> trackControls;

		[Header("UI")]
		public Text boundAnimationsText;

		public Text skeletonNameText;

		public SkeletonDataAsset SkeletonDataAsset => null;

		public ISkeletonComponent SkeletonComponent => null;

		private void OnValidate()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
