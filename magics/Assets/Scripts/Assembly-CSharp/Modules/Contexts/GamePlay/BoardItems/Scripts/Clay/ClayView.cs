using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Clay
{
	// Token: 0x020003F1 RID: 1009
	public class ClayView : AItemView
	{
		// Token: 0x060017AC RID: 6060 RVA: 0x000083BD File Offset: 0x000065BD
		public override void Initialize()
		{
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x000083BF File Offset: 0x000065BF
		public override void Spawn()
		{
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000083C1 File Offset: 0x000065C1
		private void SetVariant(int variantId)
		{
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x000083C3 File Offset: 0x000065C3
		private void SetSprite()
		{
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x000083C5 File Offset: 0x000065C5
		public void Prepare(Sorting sorting, int blockerVariant)
		{
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x000083C7 File Offset: 0x000065C7
		public override void Recycle()
		{
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000083C9 File Offset: 0x000065C9
		public void PlayParticles()
		{
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x000083CB File Offset: 0x000065CB
		public void HideStaticView()
		{
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x000083CD File Offset: 0x000065CD
		public override void Show()
		{
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x000083CF File Offset: 0x000065CF
		public override void Hide()
		{
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000083D1 File Offset: 0x000065D1
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x0002893C File Offset: 0x00026B3C
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000CC8 RID: 3272
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000CC9 RID: 3273
		[SerializeField]
		private Transform _snitchTarget;

		// Token: 0x04000CCA RID: 3274
		[SerializeField]
		private GameObject _shadow;

		// Token: 0x04000CCB RID: 3275
		[SerializeField]
		private List<ClayVariant> _clayVariants;

		// Token: 0x04000CCC RID: 3276
		private ClayVariant _currentClayVariant;
	}
}
