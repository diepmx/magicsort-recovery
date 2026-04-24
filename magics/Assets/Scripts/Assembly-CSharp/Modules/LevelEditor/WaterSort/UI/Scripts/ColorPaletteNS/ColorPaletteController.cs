using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.UI.Scripts.ColorPaletteNS
{
	// Token: 0x02000053 RID: 83
	public class ColorPaletteController : MonoBehaviour
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000026F1 File Offset: 0x000008F1
		// (set) Token: 0x06000185 RID: 389 RVA: 0x000026F9 File Offset: 0x000008F9
		public Color SelectedColor { get; set; }

		// Token: 0x06000186 RID: 390 RVA: 0x00002702 File Offset: 0x00000902
		public void SelectColor(Color color)
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002704 File Offset: 0x00000904
		public void Awake()
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002706 File Offset: 0x00000906
		public void OnDestroy()
		{
		}

		// Token: 0x0400017A RID: 378
		[SerializeField]
		private List<ColorConfig> colorConfigs;

		// Token: 0x0400017C RID: 380
		[SerializeField]
		private ColorPaletteView _colorPaletteViewPrefab;

		// Token: 0x0400017D RID: 381
		private List<ColorPaletteView> _colorPaletteViews;

		// Token: 0x0400017E RID: 382
		[SerializeField]
		private Transform _paletteTransform;
	}
}
