using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Woodbox
{
	// Token: 0x02000083 RID: 131
	public class EditorWoodboxKeyView : EditorAItemView
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x00002B34 File Offset: 0x00000D34
		public override void Initialize()
		{
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002B36 File Offset: 0x00000D36
		public void Prepare(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00002B38 File Offset: 0x00000D38
		public void SetKeyTypeLibrary(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002B3A File Offset: 0x00000D3A
		public override void Spawn()
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00002B3C File Offset: 0x00000D3C
		public override void Hide()
		{
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00002B3E File Offset: 0x00000D3E
		public override void Show()
		{
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002B40 File Offset: 0x00000D40
		public override void Recycle()
		{
		}

		// Token: 0x040001EF RID: 495
		[SerializeField]
		private SpriteLibrary _keyLibrary;

		// Token: 0x040001F0 RID: 496
		[SerializeField]
		private KeyAnimationConfig _config;
	}
}
