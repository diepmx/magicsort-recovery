using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000936 RID: 2358
	public class MagicLabProgressBar : MonoBehaviour
	{
		// Token: 0x06004E94 RID: 20116 RVA: 0x000199FE File Offset: 0x00017BFE
		public void Initialize(int currentAmount, int requiredAmount)
		{
		}

		// Token: 0x04002D3A RID: 11578
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x04002D3B RID: 11579
		[SerializeField]
		private SpriteRenderer _progressBarSpriteRenderer;

		// Token: 0x04002D3C RID: 11580
		[SerializeField]
		private MagicLabPopUpConfig _magicLabPopUpConfig;
	}
}
