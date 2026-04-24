using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x0200031C RID: 796
	public class DailyInLevelTimer : MonoBehaviour
	{
		// Token: 0x06000F00 RID: 3840 RVA: 0x000057EB File Offset: 0x000039EB
		private void OnEnable()
		{
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x000057ED File Offset: 0x000039ED
		public void SetLevelId(string levelId)
		{
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x000057EF File Offset: 0x000039EF
		private void OnDisable()
		{
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x000057F1 File Offset: 0x000039F1
		private void UpdateRemainingDuration(int remainingTime)
		{
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x000057F3 File Offset: 0x000039F3
		private void SetDateTime(DateTime dateTime)
		{
		}

		// Token: 0x0400081F RID: 2079
		[SerializeField]
		private TextMeshPro _dateText;

		// Token: 0x04000820 RID: 2080
		[SerializeField]
		private TextMeshPro _timeText;

		// Token: 0x04000821 RID: 2081
		[SerializeField]
		private TextMeshPro _levelId;
	}
}
