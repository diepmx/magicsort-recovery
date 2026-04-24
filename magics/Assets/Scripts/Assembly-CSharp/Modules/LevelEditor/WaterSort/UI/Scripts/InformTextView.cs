using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.UI.Scripts
{
	// Token: 0x02000042 RID: 66
	public class InformTextView : MonoBehaviour
	{
		// Token: 0x06000157 RID: 343 RVA: 0x00002637 File Offset: 0x00000837
		public void Awake()
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002639 File Offset: 0x00000839
		private void OnInformTextSignal(string text)
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000263B File Offset: 0x0000083B
		private void ShowNextInformation()
		{
		}

		// Token: 0x0400016A RID: 362
		[SerializeField]
		private TextMeshProUGUI _textMeshProUGUI;

		// Token: 0x0400016B RID: 363
		private Queue<string> _informTextQueue;

		// Token: 0x0400016C RID: 364
		private bool _isShowing;
	}
}
