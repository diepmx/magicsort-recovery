using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyBeginnerViewGraphic : MonoBehaviour
	{
		[Header("Components")]
		public SpineboyBeginnerModel model;

		public SkeletonGraphic skeletonGraphic;

		public AnimationReferenceAsset run;

		public AnimationReferenceAsset idle;

		public AnimationReferenceAsset aim;

		public AnimationReferenceAsset shoot;

		public AnimationReferenceAsset jump;

		public EventDataReferenceAsset footstepEvent;

		[Header("Audio")]
		public float footstepPitchOffset;

		public float gunsoundPitchOffset;

		public AudioSource footstepSource;

		public AudioSource gunSource;

		public AudioSource jumpSource;

		[Header("Effects")]
		public ParticleSystem gunParticles;

		private SpineBeginnerBodyState previousViewState;

		private void Start()
		{
		}

		private void HandleEvent(TrackEntry trackEntry, Event e)
		{
		}

		private void Update()
		{
		}

		private void PlayNewStableAnimation()
		{
		}

		private void PlayFootstepSound()
		{
		}

		[ContextMenu("Check Tracks")]
		private void CheckTracks()
		{
		}

		public void PlayShoot()
		{
		}

		public void StartPlayingAim()
		{
		}

		public void StopPlayingAim()
		{
		}

		public void Turn(bool facingLeft)
		{
		}

		public float GetRandomPitch(float maxPitchOffset)
		{
			return 0f;
		}
	}
}
