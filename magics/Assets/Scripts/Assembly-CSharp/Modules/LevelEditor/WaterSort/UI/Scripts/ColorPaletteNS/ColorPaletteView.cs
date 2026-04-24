using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.LevelEditor.WaterSort.UI.Scripts.ColorPaletteNS
{
	// Token: 0x02000054 RID: 84
	public class ColorPaletteView : MonoBehaviour
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00002710 File Offset: 0x00000910
		public void Awake()
		{
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002712 File Offset: 0x00000912
		public void OnClick()
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000277FC File Offset: 0x000259FC
		public Color GetColor()
		{
			return default(Color);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002714 File Offset: 0x00000914
		private void SetUsageAmount(Dictionary<Color, int> amountByColors)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002716 File Offset: 0x00000916
		private void SetUsageAmount(int amount)
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002718 File Offset: 0x00000918
		public void SetColor(ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000271A File Offset: 0x0000091A
		public void OnDestroy()
		{
		}

		// Token: 0x0400017F RID: 383
		[SerializeField]
		private Image _image;

		// Token: 0x04000180 RID: 384
		[SerializeField]
		private TextMeshProUGUI _usageAmount;

		// Token: 0x04000181 RID: 385
		private ColorAndColorId _colorAndColorId;
	}
}
