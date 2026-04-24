using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D2 RID: 1746
	public class SkyJumpTimer : MonoBehaviour
	{
		// Token: 0x060036AA RID: 13994 RVA: 0x0001232B File Offset: 0x0001052B
		private void Awake()
		{
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x0001232D File Offset: 0x0001052D
		public void UpdateTimerView()
		{
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x0001232F File Offset: 0x0001052F
		private void OnEnable()
		{
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x00012331 File Offset: 0x00010531
		private void OnDisable()
		{
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x00012333 File Offset: 0x00010533
		public void OnDestroy()
		{
		}

		// Token: 0x04001EAF RID: 7855
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001EB0 RID: 7856
		private SkyJumpService _service;
	}
}
