using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Spine.Unity.Prototyping
{
	public class SpineEventUnityHandler : MonoBehaviour
	{
		[Serializable]
		public class EventPair
		{
			[SpineEvent(null, null, true, false, false)]
			public string spineEvent;

			public UnityEvent unityHandler;

			public AnimationState.TrackEntryEventDelegate eventDelegate;
		}

		public List<EventPair> events;

		private ISkeletonComponent skeletonComponent;

		private IAnimationStateComponent animationStateComponent;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
