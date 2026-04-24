using UnityEngine;

namespace Spine.Unity
{
	[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonMecanimRootMotion")]
	public class SkeletonMecanimRootMotion : SkeletonRootMotionBase
	{
		private const int DefaultMecanimLayerFlags = -1;

		public int mecanimLayerFlags;

		protected Vector2 movementDelta;

		protected float rotationDelta;

		private SkeletonMecanim skeletonMecanim;

		public SkeletonMecanim SkeletonMecanim => null;

		public override Vector2 GetRemainingRootMotion(int layerIndex)
		{
			return default(Vector2);
		}

		public override RootMotionInfo GetRootMotionInfo(int layerIndex)
		{
			return default(RootMotionInfo);
		}

		protected override void Reset()
		{
		}

		public override void Initialize()
		{
		}

		private void OnClipApplied(Animation animation, int layerIndex, float weight, float time, float lastTime, bool playsBackward)
		{
		}

		protected override Vector2 CalculateAnimationsMovementDelta()
		{
			return default(Vector2);
		}

		protected override float CalculateAnimationsRotationDelta()
		{
			return 0f;
		}
	}
}
