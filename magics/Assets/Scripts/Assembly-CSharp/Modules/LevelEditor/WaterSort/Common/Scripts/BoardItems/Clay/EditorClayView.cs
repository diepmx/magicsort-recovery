using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Clay
{
	// Token: 0x020000A5 RID: 165
	public class EditorClayView : EditorAItemView
	{
		// Token: 0x0600043D RID: 1085 RVA: 0x00002F9A File Offset: 0x0000119A
		public override void Initialize()
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00002F9C File Offset: 0x0000119C
		public void Prepare(Sorting sorting)
		{
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00002F9E File Offset: 0x0000119E
		public override void Spawn()
		{
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00002FA0 File Offset: 0x000011A0
		public void HideStaticView()
		{
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00002FA2 File Offset: 0x000011A2
		public override void Hide()
		{
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00002FA4 File Offset: 0x000011A4
		public override void Show()
		{
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00002FA6 File Offset: 0x000011A6
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00002FA8 File Offset: 0x000011A8
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00002FAA File Offset: 0x000011AA
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00002FAD File Offset: 0x000011AD
		public override void Recycle()
		{
		}

		// Token: 0x04000261 RID: 609
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
