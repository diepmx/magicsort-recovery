using UnityEngine;

namespace Spine.Unity.Examples
{
	public class HandleEventWithAudioExample : MonoBehaviour
	{
		public SkeletonAnimation skeletonAnimation;

		[SpineEvent(null, "skeletonAnimation", true, true, false)]
		public string eventName;

		[Space]
		public AudioSource audioSource;

		public AudioClip audioClip;

		public float basePitch;

		public float randomPitchOffset;

		[Space]
		public bool logDebugMessage;

		private EventData eventData;

		private void OnValidate()
		{
		}

		private void Start()
		{
		}

		private void HandleAnimationStateEvent(TrackEntry trackEntry, Event e)
		{
		}

		public void Play()
		{
		}
	}
}
