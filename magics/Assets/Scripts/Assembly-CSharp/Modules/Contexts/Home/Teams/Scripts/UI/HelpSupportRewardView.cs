using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000555 RID: 1365
	public class HelpSupportRewardView : BasicView
	{
		// Token: 0x06002932 RID: 10546 RVA: 0x0000DF06 File Offset: 0x0000C106
		public void PlayAnimation(Vector3 initialPosition, int rewardAmount)
		{
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002933 RID: 10547 RVA: 0x0000DF08 File Offset: 0x0000C108
		// (set) Token: 0x06002934 RID: 10548 RVA: 0x0000DF10 File Offset: 0x0000C110
		public override int Id { get; set; }

		// Token: 0x06002935 RID: 10549 RVA: 0x0000DF19 File Offset: 0x0000C119
		public override void Initialize()
		{
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x0000DF1B File Offset: 0x0000C11B
		public override void Recycle()
		{
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x0000DF1D File Offset: 0x0000C11D
		private void OnDisable()
		{
		}

		// Token: 0x040015F4 RID: 5620
		[SerializeField]
		private float _scaleDuration;

		// Token: 0x040015F5 RID: 5621
		[SerializeField]
		private Ease _scaleEase;

		// Token: 0x040015F6 RID: 5622
		[SerializeField]
		private float _fadeInDuration;

		// Token: 0x040015F7 RID: 5623
		[SerializeField]
		private float _moveHeight;

		// Token: 0x040015F8 RID: 5624
		[SerializeField]
		private float _moveDuration;

		// Token: 0x040015F9 RID: 5625
		[SerializeField]
		private Ease _moveEase;

		// Token: 0x040015FA RID: 5626
		[SerializeField]
		private float _moveDelay;

		// Token: 0x040015FB RID: 5627
		[SerializeField]
		private float _fadeDelay;

		// Token: 0x040015FC RID: 5628
		[SerializeField]
		private float _fadeoutDuration;

		// Token: 0x040015FD RID: 5629
		[SerializeField]
		private TMP_Text _amountText;

		// Token: 0x040015FE RID: 5630
		[SerializeField]
		private SpriteRenderer _rewardSprite;
	}
}
