using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity
{
	public class SkeletonAnimationMulti : MonoBehaviour
	{
		private const int MainTrackIndex = 0;

		public bool initialFlipX;

		public bool initialFlipY;

		public string initialAnimation;

		public bool initialLoop;

		[Space]
		public List<SkeletonDataAsset> skeletonDataAssets;

		[Header("Settings")]
		public MeshGenerator.Settings meshGeneratorSettings;

		private readonly List<SkeletonAnimation> skeletonAnimations;

		private readonly Dictionary<string, Animation> animationNameTable;

		private readonly Dictionary<Animation, SkeletonAnimation> animationSkeletonTable;

		private SkeletonAnimation currentSkeletonAnimation;

		public Dictionary<Animation, SkeletonAnimation> AnimationSkeletonTable => null;

		public Dictionary<string, Animation> AnimationNameTable => null;

		public SkeletonAnimation CurrentSkeletonAnimation => null;

		public List<SkeletonAnimation> SkeletonAnimations => null;

		private void Clear()
		{
		}

		private void SetActiveSkeleton(int index)
		{
		}

		private void SetActiveSkeleton(SkeletonAnimation skeletonAnimation)
		{
		}

		private void Awake()
		{
		}

		public void Initialize(bool overwrite)
		{
		}

		public Animation FindAnimation(string animationName)
		{
			return null;
		}

		public TrackEntry SetAnimation(string animationName, bool loop)
		{
			return null;
		}

		public TrackEntry SetAnimation(Animation animation, bool loop)
		{
			return null;
		}

		public void SetEmptyAnimation(float mixDuration)
		{
		}

		public void ClearAnimation()
		{
		}

		public TrackEntry GetCurrent()
		{
			return null;
		}
	}
}
