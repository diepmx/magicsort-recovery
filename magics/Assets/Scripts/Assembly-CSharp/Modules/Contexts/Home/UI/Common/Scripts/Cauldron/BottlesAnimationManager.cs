using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts.Cauldron
{
	// Token: 0x02000710 RID: 1808
	public class BottlesAnimationManager : MonoBehaviour
	{
		// Token: 0x060038E9 RID: 14569 RVA: 0x00012D95 File Offset: 0x00010F95
		[Button]
		public Tween PlayBottleAnimations(int bottleCount)
		{
			return null;
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x00012D98 File Offset: 0x00010F98
		private List<BottleAnimationController> GetBottleAnimationControllers(int bottleCount)
		{
			return null;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x00012D9B File Offset: 0x00010F9B
		private void SetIdle()
		{
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x00012D9D File Offset: 0x00010F9D
		[Button]
		public void PlaySmokeForRegularLevels()
		{
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x00012D9F File Offset: 0x00010F9F
		[Button]
		public void PlaySmokeForSuperHardAndHardLevels()
		{
		}

		// Token: 0x0400205C RID: 8284
		[SerializeField]
		private List<BottleAnimationController> _bottleAnimationControllers4;

		// Token: 0x0400205D RID: 8285
		[SerializeField]
		private List<BottleAnimationController> _bottleAnimationControllers6;

		// Token: 0x0400205E RID: 8286
		[SerializeField]
		private List<BottleAnimationController> _bottleAnimationControllers8;

		// Token: 0x0400205F RID: 8287
		[SerializeField]
		private List<BottleAnimationController> _bottleAnimationControllers;

		// Token: 0x04002060 RID: 8288
		[SerializeField]
		private float _delayBetweenBottles;

		// Token: 0x04002061 RID: 8289
		[SerializeField]
		private ParticleSystem _cauldronParticleSystem;

		// Token: 0x04002062 RID: 8290
		[SerializeField]
		private ParticleSystem _cauldronSmokeParticleSystem;
	}
}
