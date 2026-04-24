using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A8F RID: 2703
	public class CollectionCardStarView : MonoBehaviour
	{
		// Token: 0x06005BCF RID: 23503 RVA: 0x0001DF94 File Offset: 0x0001C194
		public void Initialize(int starCount)
		{
		}

		// Token: 0x06005BD0 RID: 23504 RVA: 0x0001DF96 File Offset: 0x0001C196
		public Tween MoveToTarget(Transform target)
		{
			return null;
		}

		// Token: 0x06005BD1 RID: 23505 RVA: 0x0001DF99 File Offset: 0x0001C199
		private void PlayParticle(Transform target)
		{
		}

		// Token: 0x040034FC RID: 13564
		[SerializeField]
		private Transform _starVisualParent;

		// Token: 0x040034FD RID: 13565
		[SerializeField]
		private TextMeshPro _starCountText;

		// Token: 0x040034FE RID: 13566
		[SerializeField]
		private AnimationCurve _starsMoveCurve;

		// Token: 0x040034FF RID: 13567
		[SerializeField]
		private ParticleSystem _moveEndParticle;
	}
}
