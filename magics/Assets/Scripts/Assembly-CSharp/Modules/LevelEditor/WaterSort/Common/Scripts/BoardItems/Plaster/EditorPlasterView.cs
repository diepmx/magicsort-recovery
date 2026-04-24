using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Plaster
{
	// Token: 0x02000090 RID: 144
	public class EditorPlasterView : EditorAItemView
	{
		// Token: 0x06000352 RID: 850 RVA: 0x00002CEE File Offset: 0x00000EEE
		public override void Initialize()
		{
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public override void Spawn()
		{
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00002CF2 File Offset: 0x00000EF2
		public void Prepare(Sorting sorting)
		{
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002CF4 File Offset: 0x00000EF4
		public void HidePlasterStaticView()
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002CF6 File Offset: 0x00000EF6
		public override void Hide()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public override void Show()
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00002CFA File Offset: 0x00000EFA
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00002CFC File Offset: 0x00000EFC
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00002CFE File Offset: 0x00000EFE
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00002D01 File Offset: 0x00000F01
		public override void Recycle()
		{
		}

		// Token: 0x0400021B RID: 539
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
