using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.KeyAndLock.Key
{
	// Token: 0x02000094 RID: 148
	public class EditorKeyView : EditorAItemView
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00002D5E File Offset: 0x00000F5E
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00002D66 File Offset: 0x00000F66
		public Vector3 InLevelLocalPosition { get; set; }

		// Token: 0x0600037B RID: 891 RVA: 0x00002D6F File Offset: 0x00000F6F
		public override void Initialize()
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00002D71 File Offset: 0x00000F71
		public override void Spawn()
		{
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00002D73 File Offset: 0x00000F73
		public void SetType(KeyLockType keyLockType)
		{
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00002D75 File Offset: 0x00000F75
		public override void Show()
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00002D77 File Offset: 0x00000F77
		public override void Hide()
		{
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00002D79 File Offset: 0x00000F79
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00002D7B File Offset: 0x00000F7B
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00002D7D File Offset: 0x00000F7D
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00002D80 File Offset: 0x00000F80
		public override void Recycle()
		{
		}

		// Token: 0x04000228 RID: 552
		[SerializeField]
		private SpriteRenderer _keySpriteRenderer;

		// Token: 0x04000229 RID: 553
		[SerializeField]
		private Sprite _goldSprite;

		// Token: 0x0400022A RID: 554
		[SerializeField]
		private Sprite _metalSprite;

		// Token: 0x0400022B RID: 555
		[SerializeField]
		private Sprite _woodSprite;
	}
}
