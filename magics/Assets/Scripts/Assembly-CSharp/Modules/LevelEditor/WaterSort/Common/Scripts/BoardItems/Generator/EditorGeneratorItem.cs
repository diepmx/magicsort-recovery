using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Generator
{
	// Token: 0x02000099 RID: 153
	public class EditorGeneratorItem : EditorABlockerItem
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00002E02 File Offset: 0x00001002
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00002E05 File Offset: 0x00001005
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00002E08 File Offset: 0x00001008
		protected override void OnInitialize()
		{
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00002E0A File Offset: 0x0000100A
		protected override void OnSpawn()
		{
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00002E0C File Offset: 0x0000100C
		public void Prepare(Vector3 localPosition, EditorBottleItem belongingBottle, List<ColorId> colorsInBottle)
		{
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00002E0E File Offset: 0x0000100E
		public int GetColorsAmount()
		{
			return 0;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00002E11 File Offset: 0x00001011
		private void OnAmountTextChanged(int amount)
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00002E13 File Offset: 0x00001013
		public void ShowCanvas()
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00002E15 File Offset: 0x00001015
		protected override void OnRecycle()
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002E17 File Offset: 0x00001017
		public override void Show()
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00002E19 File Offset: 0x00001019
		public override void Hide()
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00002E1B File Offset: 0x0000101B
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00002E1E File Offset: 0x0000101E
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00002E21 File Offset: 0x00001021
		public List<ColorId> GetWaterColorIds()
		{
			return null;
		}

		// Token: 0x04000239 RID: 569
		private EditorGeneratorView _generatorView;

		// Token: 0x0400023A RID: 570
		private EditorBottleItem _belongingBottle;

		// Token: 0x0400023B RID: 571
		private List<ColorId> _colorsInBottle;
	}
}
