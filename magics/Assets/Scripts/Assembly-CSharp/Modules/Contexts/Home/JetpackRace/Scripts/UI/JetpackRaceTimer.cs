using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009CF RID: 2511
	public class JetpackRaceTimer : MonoBehaviour
	{
		// Token: 0x060054EE RID: 21742 RVA: 0x0001BC1D File Offset: 0x00019E1D
		public void UpdateTimerView()
		{
		}

		// Token: 0x060054EF RID: 21743 RVA: 0x0001BC1F File Offset: 0x00019E1F
		private void OnEnable()
		{
		}

		// Token: 0x060054F0 RID: 21744 RVA: 0x0001BC21 File Offset: 0x00019E21
		private void OnDisable()
		{
		}

		// Token: 0x060054F1 RID: 21745 RVA: 0x0001BC23 File Offset: 0x00019E23
		public void OnDestroy()
		{
		}

		// Token: 0x040030BC RID: 12476
		[SerializeField]
		private Timer _timer;

		// Token: 0x040030BD RID: 12477
		[SerializeField]
		private TextMeshPro _joinText;
	}
}
