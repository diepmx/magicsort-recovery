using System.Collections;

namespace Spine.Unity
{
	public class WaitForSpineAnimationComplete : WaitForSpineAnimation, IEnumerator
	{
		public WaitForSpineAnimationComplete(TrackEntry trackEntry, bool includeEndEvent = false)
			: base(null, default(AnimationEventTypes))
		{
		}

		public WaitForSpineAnimationComplete NowWaitFor(TrackEntry trackEntry, bool includeEndEvent = false)
		{
			return null;
		}
	}
}
