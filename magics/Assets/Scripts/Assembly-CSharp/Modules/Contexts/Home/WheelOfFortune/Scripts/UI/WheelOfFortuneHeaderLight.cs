using System;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004AB RID: 1195
	[Serializable]
	public class WheelOfFortuneHeaderLight : MonoBehaviour
	{
		// Token: 0x06002226 RID: 8742 RVA: 0x0000B9D2 File Offset: 0x00009BD2
		public void OpenLight()
		{
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x0000B9D4 File Offset: 0x00009BD4
		public void CloseLight()
		{
		}

		// Token: 0x0400121A RID: 4634
		[SerializeField]
		private GameObject _lightsOff;

		// Token: 0x0400121B RID: 4635
		[SerializeField]
		private GameObject _lightsOn;
	}
}
