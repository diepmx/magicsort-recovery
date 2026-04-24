using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Shelf
{
	// Token: 0x02000448 RID: 1096
	public class ShelfItem : AItem
	{
		// Token: 0x06001C63 RID: 7267 RVA: 0x00009BBC File Offset: 0x00007DBC
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x00009BBE File Offset: 0x00007DBE
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00009BC0 File Offset: 0x00007DC0
		public override void Show()
		{
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00009BC2 File Offset: 0x00007DC2
		public override void Hide()
		{
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00009BC4 File Offset: 0x00007DC4
		public void Prepare(Bounds bounds, LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00009BC6 File Offset: 0x00007DC6
		protected override void OnRecycle()
		{
		}

		// Token: 0x04000F54 RID: 3924
		private ShelfView _view;
	}
}
