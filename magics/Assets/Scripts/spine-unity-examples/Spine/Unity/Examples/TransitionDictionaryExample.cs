using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public sealed class TransitionDictionaryExample : MonoBehaviour
	{
		[Serializable]
		public struct SerializedEntry
		{
			public AnimationReferenceAsset from;

			public AnimationReferenceAsset to;

			public AnimationReferenceAsset transition;
		}

		[SerializeField]
		private List<SerializedEntry> transitions;

		private readonly Dictionary<AnimationStateData.AnimationPair, Animation> dictionary;

		private void Start()
		{
		}

		public Animation GetTransition(Animation from, Animation to)
		{
			return null;
		}
	}
}
