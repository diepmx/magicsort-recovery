using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C7 RID: 2503
	public class JetpackRaceJoinTimer : MonoBehaviour
	{
		// Token: 0x060054A8 RID: 21672 RVA: 0x0001BAD9 File Offset: 0x00019CD9
		private void Awake()
		{
		}

		// Token: 0x060054A9 RID: 21673 RVA: 0x0001BADB File Offset: 0x00019CDB
		public void UpdateTimerView()
		{
		}

		// Token: 0x060054AA RID: 21674 RVA: 0x0001BADD File Offset: 0x00019CDD
		private void OnEnable()
		{
		}

		// Token: 0x060054AB RID: 21675 RVA: 0x0001BADF File Offset: 0x00019CDF
		private void OnDisable()
		{
		}

		// Token: 0x060054AC RID: 21676 RVA: 0x0001BAE1 File Offset: 0x00019CE1
		public void OnDestroy()
		{
		}

		// Token: 0x04003090 RID: 12432
		[SerializeField]
		private Timer _timer;

		// Token: 0x04003091 RID: 12433
		private JetpackRaceService _jetpackRaceService;
	}
}
