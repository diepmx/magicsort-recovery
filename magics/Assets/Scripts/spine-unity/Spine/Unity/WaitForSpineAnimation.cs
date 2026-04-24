using System;
using System.Collections;

namespace Spine.Unity
{
	public class WaitForSpineAnimation : IEnumerator
	{
		[Flags]
		public enum AnimationEventTypes
		{
			Start = 1,
			Interrupt = 2,
			End = 4,
			Dispose = 8,
			Complete = 0x10
		}

		private bool m_WasFired;

		object IEnumerator.Current => null;

		public WaitForSpineAnimation(TrackEntry trackEntry, AnimationEventTypes eventsToWaitFor)
		{
		}

		public WaitForSpineAnimation NowWaitFor(TrackEntry trackEntry, AnimationEventTypes eventsToWaitFor)
		{
			return null;
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		protected void SafeSubscribe(TrackEntry trackEntry, AnimationEventTypes eventsToWaitFor)
		{
		}

		private void HandleComplete(TrackEntry trackEntry)
		{
		}
	}
}
