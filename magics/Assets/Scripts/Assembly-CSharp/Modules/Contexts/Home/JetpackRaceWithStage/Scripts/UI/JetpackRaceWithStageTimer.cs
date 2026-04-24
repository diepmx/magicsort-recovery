using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x020009A1 RID: 2465
	public class JetpackRaceWithStageTimer : MonoBehaviour
	{
		// Token: 0x060052C2 RID: 21186 RVA: 0x0001B008 File Offset: 0x00019208
		public void UpdateTimerView()
		{
		}

		// Token: 0x060052C3 RID: 21187 RVA: 0x0001B00A File Offset: 0x0001920A
		private void OnEnable()
		{
		}

		// Token: 0x060052C4 RID: 21188 RVA: 0x0001B00C File Offset: 0x0001920C
		private void OnDisable()
		{
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x0001B00E File Offset: 0x0001920E
		public void OnDestroy()
		{
		}

		// Token: 0x04002F95 RID: 12181
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002F96 RID: 12182
		[SerializeField]
		private TextMeshPro _joinText;
	}
}
