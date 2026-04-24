using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Ivy
{
	// Token: 0x0200045B RID: 1115
	public class IvyView : AItemView
	{
		// Token: 0x06001D45 RID: 7493 RVA: 0x00009FA3 File Offset: 0x000081A3
		public override void Initialize()
		{
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00009FA5 File Offset: 0x000081A5
		public override void Spawn()
		{
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x00009FA7 File Offset: 0x000081A7
		public void SetHeight(int height, bool revealed)
		{
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x00009FA9 File Offset: 0x000081A9
		public void Prepare(Sorting sorting, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x00009FAB File Offset: 0x000081AB
		public override void Recycle()
		{
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x00009FAD File Offset: 0x000081AD
		public void PlayParticles()
		{
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x00009FAF File Offset: 0x000081AF
		public override void Show()
		{
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00009FB1 File Offset: 0x000081B1
		public override void Hide()
		{
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00009FB3 File Offset: 0x000081B3
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x00028E0C File Offset: 0x0002700C
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000FCE RID: 4046
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000FCF RID: 4047
		[SerializeField]
		private SpriteRenderer _spriteRendererForHeight1;

		// Token: 0x04000FD0 RID: 4048
		[SerializeField]
		private SpriteRenderer _spriteRendererForHeight2;

		// Token: 0x04000FD1 RID: 4049
		[SerializeField]
		private SpriteRenderer _spriteRendererForHeight3;

		// Token: 0x04000FD2 RID: 4050
		[SerializeField]
		private SpriteRenderer _spriteRendererForHeight4;

		// Token: 0x04000FD3 RID: 4051
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04000FD4 RID: 4052
		[SerializeField]
		private Transform _snitchTarget;

		// Token: 0x04000FD5 RID: 4053
		[SerializeField]
		private Sprite _revealedSprite;

		// Token: 0x04000FD6 RID: 4054
		[SerializeField]
		private Sprite _sprite;

		// Token: 0x04000FD7 RID: 4055
		[SerializeField]
		private SpriteRenderer _spriteRendererColor;
	}
}
