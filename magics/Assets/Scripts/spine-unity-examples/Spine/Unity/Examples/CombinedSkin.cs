using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class CombinedSkin : MonoBehaviour
	{
		[SpineSkin(null, null, false, false, false, false)]
		public List<string> skinsToCombine;

		private Skin combinedSkin;

		private void Start()
		{
		}
	}
}
