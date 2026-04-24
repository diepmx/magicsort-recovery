using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Frog
{
	// Token: 0x02000466 RID: 1126
	public class FrogView : AItemView
	{
		// Token: 0x06001DCD RID: 7629 RVA: 0x0000A115 File Offset: 0x00008315
		public override void Initialize()
		{
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x0000A117 File Offset: 0x00008317
		public override void Spawn()
		{
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x0000A119 File Offset: 0x00008319
		public void Prepare(Sorting sorting, FrogType frogType)
		{
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x0000A11B File Offset: 0x0000831B
		private void SetType(FrogType frogType)
		{
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x0000A11D File Offset: 0x0000831D
		public override void Recycle()
		{
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x0000A11F File Offset: 0x0000831F
		public void PlayParticles()
		{
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x0000A121 File Offset: 0x00008321
		public override void Show()
		{
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x0000A123 File Offset: 0x00008323
		public override void Hide()
		{
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x0000A125 File Offset: 0x00008325
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x00028E84 File Offset: 0x00027084
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04001019 RID: 4121
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400101A RID: 4122
		[SerializeField]
		private SpriteRenderer _colorSpriteRenderer;

		// Token: 0x0400101B RID: 4123
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x0400101C RID: 4124
		[SerializeField]
		private Transform _snitchTarget;
	}
}
