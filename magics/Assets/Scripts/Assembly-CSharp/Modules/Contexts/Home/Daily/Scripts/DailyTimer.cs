using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B24 RID: 2852
	public class DailyTimer : MonoBehaviour
	{
		// Token: 0x0600625B RID: 25179 RVA: 0x00020104 File Offset: 0x0001E304
		private void Awake()
		{
		}

		// Token: 0x0600625C RID: 25180 RVA: 0x00020106 File Offset: 0x0001E306
		public void UpdateTimerView()
		{
		}

		// Token: 0x0600625D RID: 25181 RVA: 0x00020108 File Offset: 0x0001E308
		private void OnEnable()
		{
		}

		// Token: 0x0600625E RID: 25182 RVA: 0x0002010A File Offset: 0x0001E30A
		private void OnDisable()
		{
		}

		// Token: 0x0600625F RID: 25183 RVA: 0x0002010C File Offset: 0x0001E30C
		public void OnDestroy()
		{
		}

		// Token: 0x040038B9 RID: 14521
		[SerializeField]
		private Timer _timer;

		// Token: 0x040038BA RID: 14522
		[SerializeField]
		private TextMeshPro _dailyDateText;

		// Token: 0x040038BB RID: 14523
		private DailyService _dailyService;
	}
}
