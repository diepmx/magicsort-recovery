using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Ice
{
	// Token: 0x02000098 RID: 152
	public class EditorIceView : EditorAItemView
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x00002DE5 File Offset: 0x00000FE5
		public override void Initialize()
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00002DE7 File Offset: 0x00000FE7
		public void Prepare(int id, Sorting sorting)
		{
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00002DE9 File Offset: 0x00000FE9
		public override void Spawn()
		{
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002DEB File Offset: 0x00000FEB
		public void HideStaticView()
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002DED File Offset: 0x00000FED
		public override void Hide()
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002DEF File Offset: 0x00000FEF
		public override void Show()
		{
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002DF1 File Offset: 0x00000FF1
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00002DF3 File Offset: 0x00000FF3
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002DF5 File Offset: 0x00000FF5
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00002DF8 File Offset: 0x00000FF8
		public override void Recycle()
		{
		}

		// Token: 0x04000237 RID: 567
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000238 RID: 568
		[SerializeField]
		private TextMeshPro _textMeshPro;
	}
}
