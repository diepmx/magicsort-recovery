using System;
using UnityEngine;

namespace Modules.Contexts.Home.DailyReward.Scripts.UI
{
	// Token: 0x02000A5B RID: 2651
	public class DailyRewardLobbyButtonAnimation : MonoBehaviour
	{
		// Token: 0x06005A0F RID: 23055 RVA: 0x0001D7BE File Offset: 0x0001B9BE
		private void Update()
		{
		}

		// Token: 0x06005A10 RID: 23056 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
		public void OnEnable()
		{
		}

		// Token: 0x04003399 RID: 13209
		[SerializeField]
		private Animation _animation;

		// Token: 0x0400339A RID: 13210
		[SerializeField]
		private AnimationClip _animationClip;

		// Token: 0x0400339B RID: 13211
		[SerializeField]
		private float interval;

		// Token: 0x0400339C RID: 13212
		private float _timeElapsed;
	}
}
