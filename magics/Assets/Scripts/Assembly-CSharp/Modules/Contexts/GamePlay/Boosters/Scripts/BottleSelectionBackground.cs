using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003BE RID: 958
	public class BottleSelectionBackground : MonoBehaviour
	{
		// Token: 0x0600155C RID: 5468 RVA: 0x000077D0 File Offset: 0x000059D0
		public void Awake()
		{
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x000077D2 File Offset: 0x000059D2
		private void Show(InputMode inputMode)
		{
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x000077D4 File Offset: 0x000059D4
		private void SetInitialPositionOfBottomInputBlocker(int bottleRowCount)
		{
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000077D6 File Offset: 0x000059D6
		private void HideText()
		{
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x000077D8 File Offset: 0x000059D8
		private void SetText(InputMode inputMode)
		{
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000077DA File Offset: 0x000059DA
		private void CancelSelection()
		{
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000077DC File Offset: 0x000059DC
		private void Hide()
		{
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000077DE File Offset: 0x000059DE
		public void OnDestroy()
		{
		}

		// Token: 0x04000B7A RID: 2938
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000B7B RID: 2939
		private Color _initialColor;

		// Token: 0x04000B7C RID: 2940
		private Color _initialTextColor;

		// Token: 0x04000B7D RID: 2941
		[SerializeField]
		private GameObject _container;

		// Token: 0x04000B7E RID: 2942
		[SerializeField]
		private TextMeshPro _text;

		// Token: 0x04000B7F RID: 2943
		private Tween _tween;

		// Token: 0x04000B80 RID: 2944
		private Tween _textTween;

		// Token: 0x04000B81 RID: 2945
		[SerializeField]
		private Button _cancelSelectionButton1;

		// Token: 0x04000B82 RID: 2946
		[SerializeField]
		private Button _cancelSelectionButton2;

		// Token: 0x04000B83 RID: 2947
		private const string ShuffleTextKey = "GameBoosterShuffleInfo";

		// Token: 0x04000B84 RID: 2948
		private const string RevealTextKey = "GameBoosterRevealInfo";
	}
}
