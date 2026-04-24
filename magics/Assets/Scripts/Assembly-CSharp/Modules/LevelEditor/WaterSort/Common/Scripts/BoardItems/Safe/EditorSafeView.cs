using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Safe
{
	// Token: 0x0200008C RID: 140
	public class EditorSafeView : EditorAItemView
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600031D RID: 797 RVA: 0x00002C65 File Offset: 0x00000E65
		// (remove) Token: 0x0600031E RID: 798 RVA: 0x00002C67 File Offset: 0x00000E67
		public event Action<int> OnAmountTextChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002C69 File Offset: 0x00000E69
		public override void Initialize()
		{
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00002C6B File Offset: 0x00000E6B
		public override void Spawn()
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00002C6D File Offset: 0x00000E6D
		public void ShowCanvas()
		{
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00002C6F File Offset: 0x00000E6F
		public void OnSetTextFromEditor()
		{
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00002C71 File Offset: 0x00000E71
		public void Prepare(Sorting sorting, int requiredAmount, SafeType safeType)
		{
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00002C73 File Offset: 0x00000E73
		public void SetType(SafeType safeType)
		{
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00002C75 File Offset: 0x00000E75
		public void SetRequiredAmount(int requiredAmount)
		{
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00002C77 File Offset: 0x00000E77
		public override void Recycle()
		{
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00002C79 File Offset: 0x00000E79
		public override void Show()
		{
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00002C7B File Offset: 0x00000E7B
		public override void Hide()
		{
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00002C7D File Offset: 0x00000E7D
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x04000210 RID: 528
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000211 RID: 529
		[SerializeField]
		private Transform _bottomPivot;

		// Token: 0x04000212 RID: 530
		[SerializeField]
		private TMP_InputField _textMeshPro;

		// Token: 0x04000213 RID: 531
		[SerializeField]
		private GameObject _canvas;

		// Token: 0x04000214 RID: 532
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
