using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Infrastructure.UI.PopUp.HighScorePopUp.Scripts
{
	// Token: 0x02000152 RID: 338
	public class HighScorePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600080E RID: 2062 RVA: 0x00003DD6 File Offset: 0x00001FD6
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00003DD8 File Offset: 0x00001FD8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00003DDB File Offset: 0x00001FDB
		private void PlayAnimation()
		{
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00003DDD File Offset: 0x00001FDD
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00003DE0 File Offset: 0x00001FE0
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400045B RID: 1115
		private HighScorePopUpArguments _highScorePopUpArguments;
	}
}
