using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.QuestionMark
{
	// Token: 0x0200008D RID: 141
	public class EditorQuestionMarkItem : EditorABlockerItem
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00002C87 File Offset: 0x00000E87
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00002C8A File Offset: 0x00000E8A
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00002C8D File Offset: 0x00000E8D
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00002C8F File Offset: 0x00000E8F
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00002C91 File Offset: 0x00000E91
		public void Prepare(ColorAndColorId colorAndColorId, Vector3 localPosition)
		{
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00002C93 File Offset: 0x00000E93
		protected override void OnRecycle()
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00002C95 File Offset: 0x00000E95
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00002C97 File Offset: 0x00000E97
		public void HideQuestionMark()
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002C99 File Offset: 0x00000E99
		public void ShowQuestionMark()
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000278EC File Offset: 0x00025AEC
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002C9B File Offset: 0x00000E9B
		public bool IsVisible()
		{
			return false;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00002C9E File Offset: 0x00000E9E
		public override void Show()
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00002CA0 File Offset: 0x00000EA0
		public override void Hide()
		{
		}

		// Token: 0x04000216 RID: 534
		private ColorAndColorId _colorAndColorId;

		// Token: 0x04000217 RID: 535
		private EditorQuestionMarkView _questionMarkView;
	}
}
