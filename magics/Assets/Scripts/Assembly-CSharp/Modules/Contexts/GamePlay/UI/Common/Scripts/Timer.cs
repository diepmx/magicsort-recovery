using System;
using Modules.Contexts.Home.UI.Clock.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.Cauldron;
using Modules.Infrastructure.DI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000327 RID: 807
	public class Timer : MonoBehaviour, ISecondUpdate
	{
		// Token: 0x06000F3B RID: 3899 RVA: 0x000058AC File Offset: 0x00003AAC
		public void Initialize(DateTime endDateTime, Action onFinished = null)
		{
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000058AE File Offset: 0x00003AAE
		public void SecondUpdate()
		{
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000058B0 File Offset: 0x00003AB0
		private void UpdateTimerText()
		{
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000058B2 File Offset: 0x00003AB2
		private void ContinueTimerAnimation()
		{
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000058B4 File Offset: 0x00003AB4
		private void StopTimerAnimation()
		{
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000058B6 File Offset: 0x00003AB6
		private void OnEnable()
		{
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000058B8 File Offset: 0x00003AB8
		private void OnDisable()
		{
		}

		// Token: 0x0400084F RID: 2127
		public Action OnTimeIsUp;

		// Token: 0x04000850 RID: 2128
		[SerializeField]
		private TextMeshPro _timetext;

		// Token: 0x04000851 RID: 2129
		[SerializeField]
		private TMProWarpText _TMProWarpText;

		// Token: 0x04000852 RID: 2130
		[SerializeField]
		private ClockAnimationView _clockAnimationView;

		// Token: 0x04000853 RID: 2131
		private DateTime _endDate;

		// Token: 0x04000854 RID: 2132
		private bool _timeIsUp;

		// Token: 0x04000855 RID: 2133
		private Action _onFinished;

		// Token: 0x04000856 RID: 2134
		private string _localizedFinished;
	}
}
