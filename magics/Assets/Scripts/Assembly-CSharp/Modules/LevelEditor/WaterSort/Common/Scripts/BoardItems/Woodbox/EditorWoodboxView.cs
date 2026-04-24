using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Woodbox
{
	// Token: 0x02000084 RID: 132
	public class EditorWoodboxView : EditorAItemView
	{
		// Token: 0x060002BA RID: 698 RVA: 0x00002B4A File Offset: 0x00000D4A
		public override void Initialize()
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00002B4C File Offset: 0x00000D4C
		public void Prepare(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002B4E File Offset: 0x00000D4E
		public void SetLockType(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00002B50 File Offset: 0x00000D50
		public override void Spawn()
		{
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00002B52 File Offset: 0x00000D52
		public override void Hide()
		{
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00002B54 File Offset: 0x00000D54
		public override void Show()
		{
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00002B56 File Offset: 0x00000D56
		public override void Recycle()
		{
		}

		// Token: 0x040001F1 RID: 497
		[SerializeField]
		private SpriteLibrary _lockLibrary;

		// Token: 0x040001F2 RID: 498
		[SerializeField]
		public KeyAnimationConfig config;
	}
}
