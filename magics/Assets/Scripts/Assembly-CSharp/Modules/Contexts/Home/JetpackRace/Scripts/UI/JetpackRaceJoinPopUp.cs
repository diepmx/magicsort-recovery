using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C6 RID: 2502
	public class JetpackRaceJoinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060054A0 RID: 21664 RVA: 0x0001BAC0 File Offset: 0x00019CC0
		private void Awake()
		{
		}

		// Token: 0x060054A1 RID: 21665 RVA: 0x0001BAC2 File Offset: 0x00019CC2
		private void OnDestroy()
		{
		}

		// Token: 0x060054A2 RID: 21666 RVA: 0x0001BAC4 File Offset: 0x00019CC4
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060054A3 RID: 21667 RVA: 0x0001BAC6 File Offset: 0x00019CC6
		public void OnJoinButtonDown()
		{
		}

		// Token: 0x060054A4 RID: 21668 RVA: 0x0001BAC8 File Offset: 0x00019CC8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060054A5 RID: 21669 RVA: 0x0001BACB File Offset: 0x00019CCB
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060054A6 RID: 21670 RVA: 0x0001BACE File Offset: 0x00019CCE
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400308A RID: 12426
		private JetpackRaceService _jetpackRaceService;

		// Token: 0x0400308B RID: 12427
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400308C RID: 12428
		[SerializeField]
		private Button _button;

		// Token: 0x0400308D RID: 12429
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x0400308E RID: 12430
		[SerializeField]
		private GameObject _joinButtonWithLimitlessLifeView;

		// Token: 0x0400308F RID: 12431
		[SerializeField]
		private GameObject _joinButtonWithoutLimitlessLifeView;
	}
}
