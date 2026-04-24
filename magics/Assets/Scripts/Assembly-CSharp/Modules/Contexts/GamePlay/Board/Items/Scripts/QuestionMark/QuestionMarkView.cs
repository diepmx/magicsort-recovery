using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.QuestionMark
{
	// Token: 0x02000453 RID: 1107
	public class QuestionMarkView : AItemView
	{
		// Token: 0x06001CF7 RID: 7415 RVA: 0x00009EC6 File Offset: 0x000080C6
		public override void Initialize()
		{
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00009EC8 File Offset: 0x000080C8
		public override void Spawn()
		{
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x00009ECA File Offset: 0x000080CA
		public void Prepare(int sortOrder)
		{
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00009ECC File Offset: 0x000080CC
		public override void Recycle()
		{
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x00009ECE File Offset: 0x000080CE
		public void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x00009ED0 File Offset: 0x000080D0
		public void ShowQuestionMark()
		{
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x00009ED2 File Offset: 0x000080D2
		public void HideQuestionMark()
		{
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x00009ED4 File Offset: 0x000080D4
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00009ED6 File Offset: 0x000080D6
		public override void Show()
		{
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x00009ED8 File Offset: 0x000080D8
		public override void Hide()
		{
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00028D98 File Offset: 0x00026F98
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000FA7 RID: 4007
		[SerializeField]
		private SpriteRenderer _questionMarkSpriteRenderer;

		// Token: 0x04000FA8 RID: 4008
		[SerializeField]
		private ParticleSystem _revealParticleSystem;

		// Token: 0x04000FA9 RID: 4009
		[SerializeField]
		private QuestionMarkAnimationConfig _config;

		// Token: 0x04000FAA RID: 4010
		private Tween _sequence;
	}
}
