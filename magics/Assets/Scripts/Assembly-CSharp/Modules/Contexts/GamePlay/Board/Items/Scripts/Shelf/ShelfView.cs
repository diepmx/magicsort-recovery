using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Shelf
{
	// Token: 0x0200044A RID: 1098
	public class ShelfView : AItemView
	{
		// Token: 0x06001C6B RID: 7275 RVA: 0x00009BD0 File Offset: 0x00007DD0
		public override void Initialize()
		{
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x00009BD2 File Offset: 0x00007DD2
		public override void Spawn()
		{
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00009BD4 File Offset: 0x00007DD4
		public void Prepare(Bounds bounds, LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x00009BD6 File Offset: 0x00007DD6
		public override void Recycle()
		{
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00009BD8 File Offset: 0x00007DD8
		public override void Show()
		{
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00009BDA File Offset: 0x00007DDA
		public override void Hide()
		{
		}

		// Token: 0x04000F57 RID: 3927
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000F58 RID: 3928
		[SerializeField]
		private ShelfConfig _shelfConfig;

		// Token: 0x04000F59 RID: 3929
		[SerializeField]
		private SpriteSetterByDifficultyType _spriteSetterByDifficultyType;
	}
}
