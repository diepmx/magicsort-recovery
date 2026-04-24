using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000998 RID: 2456
	public class JetpackRaceWithStageJoinTimer : MonoBehaviour
	{
		// Token: 0x06005277 RID: 21111 RVA: 0x0001AEB1 File Offset: 0x000190B1
		private void Awake()
		{
		}

		// Token: 0x06005278 RID: 21112 RVA: 0x0001AEB3 File Offset: 0x000190B3
		public void UpdateTimerView()
		{
		}

		// Token: 0x06005279 RID: 21113 RVA: 0x0001AEB5 File Offset: 0x000190B5
		private void OnEnable()
		{
		}

		// Token: 0x0600527A RID: 21114 RVA: 0x0001AEB7 File Offset: 0x000190B7
		private void OnDisable()
		{
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x0001AEB9 File Offset: 0x000190B9
		public void OnDestroy()
		{
		}

		// Token: 0x04002F63 RID: 12131
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002F64 RID: 12132
		private JetpackRaceWithStageService _jetpackRaceWithStageService;
	}
}
