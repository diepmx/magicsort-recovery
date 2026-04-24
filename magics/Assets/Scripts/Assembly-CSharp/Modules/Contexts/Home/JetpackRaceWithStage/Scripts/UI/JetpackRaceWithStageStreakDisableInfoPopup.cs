using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x020009A0 RID: 2464
	public class JetpackRaceWithStageStreakDisableInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060052BD RID: 21181 RVA: 0x0001AFF5 File Offset: 0x000191F5
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060052BE RID: 21182 RVA: 0x0001AFF7 File Offset: 0x000191F7
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060052BF RID: 21183 RVA: 0x0001AFFA File Offset: 0x000191FA
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060052C0 RID: 21184 RVA: 0x0001AFFD File Offset: 0x000191FD
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002F92 RID: 12178
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04002F93 RID: 12179
		[SerializeField]
		private List<GameObject> _viewsByStages;

		// Token: 0x04002F94 RID: 12180
		private JetpackRaceWithStageService _jetpackRaceWithStageService;
	}
}
