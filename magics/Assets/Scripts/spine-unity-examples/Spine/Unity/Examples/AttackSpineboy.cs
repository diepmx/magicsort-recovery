using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Spine.Unity.Examples
{
	public class AttackSpineboy : MonoBehaviour
	{
		public SkeletonAnimation spineboy;

		public SkeletonAnimation attackerSpineboy;

		public SpineGauge gauge;

		public Text healthText;

		private int currentHealth;

		private const int maxHealth = 100;

		public AnimationReferenceAsset shoot;

		public AnimationReferenceAsset hit;

		public AnimationReferenceAsset idle;

		public AnimationReferenceAsset death;

		public UnityEvent onAttack;

		private void Update()
		{
		}
	}
}
