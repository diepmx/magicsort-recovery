using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x02000340 RID: 832
	public class SnitchLevelTutorialPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600110F RID: 4367 RVA: 0x0000639B File Offset: 0x0000459B
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0000639D File Offset: 0x0000459D
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000063A0 File Offset: 0x000045A0
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000063A3 File Offset: 0x000045A3
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04000983 RID: 2435
		private SnitchInGameManager _snitchInGameManager;
	}
}
