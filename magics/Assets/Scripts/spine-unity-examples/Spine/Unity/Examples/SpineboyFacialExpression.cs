using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyFacialExpression : MonoBehaviour
	{
		public SpineboyFootplanter footPlanter;

		[SpineSlot(null, null, false, true, false)]
		public string eyeSlotName;

		[SpineSlot(null, null, false, true, false)]
		public string mouthSlotName;

		[SpineAttachment(true, false, false, "eyeSlotName", null, null, true, false)]
		public string shockEyeName;

		[SpineAttachment(true, false, false, "eyeSlotName", null, null, true, false)]
		public string normalEyeName;

		[SpineAttachment(true, false, false, "mouthSlotName", null, null, true, false)]
		public string shockMouthName;

		[SpineAttachment(true, false, false, "mouthSlotName", null, null, true, false)]
		public string normalMouthName;

		public Slot eyeSlot;

		public Slot mouthSlot;

		public Attachment shockEye;

		public Attachment normalEye;

		public Attachment shockMouth;

		public Attachment normalMouth;

		public float balanceThreshold;

		public float shockDuration;

		[Header("Debug")]
		public float shockTimer;

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
