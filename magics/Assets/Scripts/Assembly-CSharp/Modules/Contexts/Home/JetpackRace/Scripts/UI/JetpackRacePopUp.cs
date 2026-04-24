using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009CD RID: 2509
	public class JetpackRacePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060054D7 RID: 21719 RVA: 0x0001BBDE File Offset: 0x00019DDE
		private void Awake()
		{
		}

		// Token: 0x060054D8 RID: 21720 RVA: 0x0001BBE0 File Offset: 0x00019DE0
		private void OnDestroy()
		{
		}

		// Token: 0x060054D9 RID: 21721 RVA: 0x0001BBE2 File Offset: 0x00019DE2
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060054DA RID: 21722 RVA: 0x0001BBE4 File Offset: 0x00019DE4
		private void SetFallDownView()
		{
		}

		// Token: 0x060054DB RID: 21723 RVA: 0x0001BBE6 File Offset: 0x00019DE6
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x060054DC RID: 21724 RVA: 0x0001BBE8 File Offset: 0x00019DE8
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x060054DD RID: 21725 RVA: 0x0001BBEA File Offset: 0x00019DEA
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x060054DE RID: 21726 RVA: 0x0001BBED File Offset: 0x00019DED
		private void SetFirstShowEverView()
		{
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x0001BBEF File Offset: 0x00019DEF
		private void SetFirstShowView()
		{
		}

		// Token: 0x060054E0 RID: 21728 RVA: 0x0001BBF1 File Offset: 0x00019DF1
		private void SetInProgressView()
		{
		}

		// Token: 0x060054E1 RID: 21729 RVA: 0x0001BBF3 File Offset: 0x00019DF3
		private void SetResultView()
		{
		}

		// Token: 0x060054E2 RID: 21730 RVA: 0x0001BBF5 File Offset: 0x00019DF5
		private void SetResultViewButton()
		{
		}

		// Token: 0x060054E3 RID: 21731 RVA: 0x0001BBF7 File Offset: 0x00019DF7
		private List<JetpackRaceLeaderboardPlayerViewModel> GetRandom5Model()
		{
			return null;
		}

		// Token: 0x060054E4 RID: 21732 RVA: 0x0001BBFA File Offset: 0x00019DFA
		private void OnContinueButtonClick()
		{
		}

		// Token: 0x060054E5 RID: 21733 RVA: 0x0001BBFC File Offset: 0x00019DFC
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060054E6 RID: 21734 RVA: 0x0001BBFF File Offset: 0x00019DFF
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060054E7 RID: 21735 RVA: 0x0001BC02 File Offset: 0x00019E02
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040030AF RID: 12463
		private JetpackRaceService _jetpackRaceService;

		// Token: 0x040030B0 RID: 12464
		[SerializeField]
		private JetpackRaceView _jetpackRaceView;

		// Token: 0x040030B1 RID: 12465
		[SerializeField]
		private GameObject _continueButtonContainer;

		// Token: 0x040030B2 RID: 12466
		[SerializeField]
		private TextMeshPro _continueButtonText;

		// Token: 0x040030B3 RID: 12467
		[SerializeField]
		private Button _continueButton;

		// Token: 0x040030B4 RID: 12468
		[SerializeField]
		private GameObject _closeButton;

		// Token: 0x040030B5 RID: 12469
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
