using System.Collections.Generic;

namespace Spine.Unity.Examples
{
	public class AnimationMatchModifierAsset : SkeletonDataModifierAsset
	{
		public static class AnimationTools
		{
			public static void MatchAnimationTimelines(IEnumerable<Animation> animations, SkeletonData skeletonData)
			{
			}

			private static Timeline GetFillerTimeline(Timeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static RotateTimeline GetFillerTimeline(RotateTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static TranslateTimeline GetFillerTimeline(TranslateTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static ScaleTimeline GetFillerTimeline(ScaleTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static ShearTimeline GetFillerTimeline(ShearTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static AttachmentTimeline GetFillerTimeline(AttachmentTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static RGBATimeline GetFillerTimeline(RGBATimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static RGBA2Timeline GetFillerTimeline(RGBA2Timeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static DeformTimeline GetFillerTimeline(DeformTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static DrawOrderTimeline GetFillerTimeline(DrawOrderTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static IkConstraintTimeline GetFillerTimeline(IkConstraintTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static TransformConstraintTimeline GetFillerTimeline(TransformConstraintTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static PathConstraintPositionTimeline GetFillerTimeline(PathConstraintPositionTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static PathConstraintSpacingTimeline GetFillerTimeline(PathConstraintSpacingTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}

			private static PathConstraintMixTimeline GetFillerTimeline(PathConstraintMixTimeline timeline, SkeletonData skeletonData)
			{
				return null;
			}
		}

		public bool matchAllAnimations;

		public override void Apply(SkeletonData skeletonData)
		{
		}
	}
}
