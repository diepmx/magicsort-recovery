using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.Objective;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Curtain
{
	// Token: 0x020003ED RID: 1005
	public class CurtainView : AItemView
	{
		// Token: 0x06001783 RID: 6019 RVA: 0x00008351 File Offset: 0x00006551
		public override void Initialize()
		{
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00008353 File Offset: 0x00006553
		public override void Show()
		{
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x00008355 File Offset: 0x00006555
		public override void Hide()
		{
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x00008357 File Offset: 0x00006557
		private void SetVariant(int variantId)
		{
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x00008359 File Offset: 0x00006559
		public override void Spawn()
		{
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0000835B File Offset: 0x0000655B
		public void Prepare(Sorting sorting, Color color, int blockerVariant)
		{
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0000835D File Offset: 0x0000655D
		private void TrySetIdleState()
		{
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0000835F File Offset: 0x0000655F
		public override void Recycle()
		{
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x00008361 File Offset: 0x00006561
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x00008363 File Offset: 0x00006563
		public void RevealWithoutAnimation()
		{
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x00008365 File Offset: 0x00006565
		public void Reveal()
		{
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x00008367 File Offset: 0x00006567
		public void RevealWithoutAnyDelay()
		{
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0002890C File Offset: 0x00026B0C
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000CB5 RID: 3253
		[SerializeField]
		private ObjectiveView _objectiveView;

		// Token: 0x04000CB6 RID: 3254
		[SerializeField]
		private Animation _targetAnimator;

		// Token: 0x04000CB7 RID: 3255
		[SerializeField]
		private string _targetIdleAnimationKey;

		// Token: 0x04000CB8 RID: 3256
		[SerializeField]
		private string _targetCompletedAnimationKey;

		// Token: 0x04000CB9 RID: 3257
		[SerializeField]
		private ParticleSystem _curtainRevealParticle;

		// Token: 0x04000CBA RID: 3258
		[SerializeField]
		private float _curtainRevealDelay;

		// Token: 0x04000CBB RID: 3259
		[SerializeField]
		private float _particlePlayDelay;

		// Token: 0x04000CBC RID: 3260
		[SerializeField]
		private float _targetCompletedAnimationDelay;

		// Token: 0x04000CBD RID: 3261
		[SerializeField]
		private Transform _snitchPivot;

		// Token: 0x04000CBE RID: 3262
		[SerializeField]
		private List<CurtainVariant> _curtainVariants;

		// Token: 0x04000CBF RID: 3263
		private CurtainVariant _curtainVariant;
	}
}
