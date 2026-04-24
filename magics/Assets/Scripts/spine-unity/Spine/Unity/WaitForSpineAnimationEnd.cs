using System.Collections;

namespace Spine.Unity
{
	public class WaitForSpineAnimationEnd : WaitForSpineAnimation, IEnumerator
	{
		public WaitForSpineAnimationEnd(TrackEntry trackEntry)
			: base(null, default(AnimationEventTypes))
		{
		}

		public WaitForSpineAnimationEnd NowWaitFor(TrackEntry trackEntry)
		{
			return null;
		}
	}
}
