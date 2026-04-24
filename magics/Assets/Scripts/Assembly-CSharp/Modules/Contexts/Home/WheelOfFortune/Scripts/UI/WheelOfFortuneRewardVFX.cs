using System;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B7 RID: 1207
	public class WheelOfFortuneRewardVFX : MonoBehaviour
	{
		// Token: 0x0600228E RID: 8846 RVA: 0x0000BB88 File Offset: 0x00009D88
		public void OpenTrailSFX()
		{
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x0000BB8A File Offset: 0x00009D8A
		public void OpenRevealSFX()
		{
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x0000BB8C File Offset: 0x00009D8C
		public void Reset()
		{
		}

		// Token: 0x0400126B RID: 4715
		[SerializeField]
		private Transform _trailSFX;

		// Token: 0x0400126C RID: 4716
		[SerializeField]
		private ParticleSystem _revealSFX;
	}
}
