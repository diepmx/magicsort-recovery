using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Plaster
{
	// Token: 0x020003E1 RID: 993
	public class PlasterView : AItemView
	{
		// Token: 0x060016BB RID: 5819 RVA: 0x00007ECD File Offset: 0x000060CD
		public override void Initialize()
		{
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x00007ECF File Offset: 0x000060CF
		public override void Spawn()
		{
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00007ED1 File Offset: 0x000060D1
		private void SetVariant(int variantId)
		{
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x00007ED3 File Offset: 0x000060D3
		private void SetSprite()
		{
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x00007ED5 File Offset: 0x000060D5
		public void Prepare(Sorting sorting, int blockerVariant)
		{
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x00007ED7 File Offset: 0x000060D7
		public override void Recycle()
		{
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x00007ED9 File Offset: 0x000060D9
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x00007EDB File Offset: 0x000060DB
		public void PlayParticles()
		{
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x00007EDD File Offset: 0x000060DD
		public void HidePlasterStaticView()
		{
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x00007EDF File Offset: 0x000060DF
		public override void Show()
		{
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x00007EE1 File Offset: 0x000060E1
		public override void Hide()
		{
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x00028864 File Offset: 0x00026A64
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000C4B RID: 3147
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000C4C RID: 3148
		[SerializeField]
		private Transform _snitchTarget;

		// Token: 0x04000C4D RID: 3149
		[SerializeField]
		private GameObject _shadow;

		// Token: 0x04000C4E RID: 3150
		[SerializeField]
		private List<PlasterVariant> _plasterVariants;

		// Token: 0x04000C4F RID: 3151
		private PlasterVariant _currentPlasterVariant;
	}
}
