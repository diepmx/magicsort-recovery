using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Prototyping
{
	public class SkeletonColorInitialize : MonoBehaviour
	{
		[Serializable]
		public class SlotSettings
		{
			[SpineSlot(null, null, false, true, false)]
			public string slot;

			public Color color;
		}

		public Color skeletonColor;

		public List<SlotSettings> slotSettings;

		private void Start()
		{
		}

		private void ApplySettings()
		{
		}
	}
}
