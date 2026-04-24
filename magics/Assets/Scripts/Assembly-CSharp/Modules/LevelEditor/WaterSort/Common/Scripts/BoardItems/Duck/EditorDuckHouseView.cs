using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D.Animation;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Duck
{
	// Token: 0x0200009F RID: 159
	public class EditorDuckHouseView : EditorAItemView
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x00002EE3 File Offset: 0x000010E3
		public override void Initialize()
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00002EE5 File Offset: 0x000010E5
		public override void Spawn()
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00002EE7 File Offset: 0x000010E7
		public void Prepare(Sorting sorting, DuckType duckType)
		{
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00002EE9 File Offset: 0x000010E9
		private void SetType(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00002EEB File Offset: 0x000010EB
		public void SetDuckType(DuckType duckType)
		{
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00002EED File Offset: 0x000010ED
		public override void Recycle()
		{
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00002EEF File Offset: 0x000010EF
		public override void Show()
		{
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002EF1 File Offset: 0x000010F1
		public override void Hide()
		{
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00002EF3 File Offset: 0x000010F3
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x0400024D RID: 589
		[SerializeField]
		public KeyAnimationConfig config;

		// Token: 0x0400024E RID: 590
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x0400024F RID: 591
		[SerializeField]
		private SpriteLibrary _lockLibrary;

		// Token: 0x04000250 RID: 592
		[SerializeField]
		private Transform _bottomPivot;

		// Token: 0x04000251 RID: 593
		[SerializeField]
		private WoodboxSizeContainer _container;

		// Token: 0x04000252 RID: 594
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000253 RID: 595
		private DuckType _duckType;
	}
}
