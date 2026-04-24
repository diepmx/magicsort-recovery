using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.QuestionMark
{
	// Token: 0x02000452 RID: 1106
	public class QuestionMarkItem : ABlockerItem
	{
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x00009E9F File Offset: 0x0000809F
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00009EA2 File Offset: 0x000080A2
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00009EA4 File Offset: 0x000080A4
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00009EA6 File Offset: 0x000080A6
		public void Prepare(Vector3 viewOffset, int sortOrder, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00009EA8 File Offset: 0x000080A8
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x00009EAA File Offset: 0x000080AA
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x00009EAC File Offset: 0x000080AC
		public void HideQuestionMark()
		{
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x00009EAE File Offset: 0x000080AE
		public void ShowQuestionMark()
		{
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x00009EB0 File Offset: 0x000080B0
		public void Complete()
		{
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x00028D68 File Offset: 0x00026F68
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x00009EB2 File Offset: 0x000080B2
		public bool IsVisible()
		{
			return false;
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00009EB5 File Offset: 0x000080B5
		public override void Show()
		{
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00009EB7 File Offset: 0x000080B7
		public override void Hide()
		{
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00009EB9 File Offset: 0x000080B9
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00028D80 File Offset: 0x00026F80
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00009EBC File Offset: 0x000080BC
		public void ResetViewRotation()
		{
		}

		// Token: 0x04000FA5 RID: 4005
		private ColorAndColorId _colorAndColorId;

		// Token: 0x04000FA6 RID: 4006
		private QuestionMarkView _questionMarkView;
	}
}
