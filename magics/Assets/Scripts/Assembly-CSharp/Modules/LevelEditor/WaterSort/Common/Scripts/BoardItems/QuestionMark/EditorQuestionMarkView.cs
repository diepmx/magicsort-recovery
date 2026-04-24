using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.QuestionMark
{
	// Token: 0x0200008E RID: 142
	public class EditorQuestionMarkView : EditorAItemView
	{
		// Token: 0x06000339 RID: 825 RVA: 0x00002CAA File Offset: 0x00000EAA
		public override void Initialize()
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00002CAC File Offset: 0x00000EAC
		public override void Spawn()
		{
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002CAE File Offset: 0x00000EAE
		public bool IsActive()
		{
			return false;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002CB1 File Offset: 0x00000EB1
		public void HideAll()
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002CB3 File Offset: 0x00000EB3
		public void ShowAll()
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00002CB5 File Offset: 0x00000EB5
		public void ShowQuestionMark()
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00002CB7 File Offset: 0x00000EB7
		public void HideQuestionMark()
		{
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00002CB9 File Offset: 0x00000EB9
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00002CBB File Offset: 0x00000EBB
		public void SetSortingLayer(string animating)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00002CBD File Offset: 0x00000EBD
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00002CC0 File Offset: 0x00000EC0
		public override void Recycle()
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002CC2 File Offset: 0x00000EC2
		public override void Show()
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002CC4 File Offset: 0x00000EC4
		public override void Hide()
		{
		}

		// Token: 0x04000218 RID: 536
		[SerializeField]
		private SpriteRenderer _questionMarkSpriteRenderer;
	}
}
