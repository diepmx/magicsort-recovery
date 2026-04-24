using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200099E RID: 2462
	public class JetpackRaceWithStagePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060052A6 RID: 21158 RVA: 0x0001AFB6 File Offset: 0x000191B6
		private void Awake()
		{
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x0001AFB8 File Offset: 0x000191B8
		private void OnDestroy()
		{
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x0001AFBA File Offset: 0x000191BA
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x0001AFBC File Offset: 0x000191BC
		private void SetFallDownView()
		{
		}

		// Token: 0x060052AA RID: 21162 RVA: 0x0001AFBE File Offset: 0x000191BE
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x060052AB RID: 21163 RVA: 0x0001AFC0 File Offset: 0x000191C0
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x060052AC RID: 21164 RVA: 0x0001AFC2 File Offset: 0x000191C2
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x060052AD RID: 21165 RVA: 0x0001AFC5 File Offset: 0x000191C5
		private void SetFirstShowEverView()
		{
		}

		// Token: 0x060052AE RID: 21166 RVA: 0x0001AFC7 File Offset: 0x000191C7
		private void SetFirstShowView()
		{
		}

		// Token: 0x060052AF RID: 21167 RVA: 0x0001AFC9 File Offset: 0x000191C9
		private void SetInProgressView()
		{
		}

		// Token: 0x060052B0 RID: 21168 RVA: 0x0001AFCB File Offset: 0x000191CB
		private void SetResultView()
		{
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x0001AFCD File Offset: 0x000191CD
		private void SetResultViewButton()
		{
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x0001AFCF File Offset: 0x000191CF
		private List<JetpackRaceWithStageLeaderboardPlayerViewModel> GetRandom5Model()
		{
			return null;
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x0001AFD2 File Offset: 0x000191D2
		private void OnContinueButtonClick()
		{
		}

		// Token: 0x060052B4 RID: 21172 RVA: 0x0001AFD4 File Offset: 0x000191D4
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060052B5 RID: 21173 RVA: 0x0001AFD7 File Offset: 0x000191D7
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060052B6 RID: 21174 RVA: 0x0001AFDA File Offset: 0x000191DA
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002F83 RID: 12163
		private JetpackRaceWithStageService _jetpackRaceWithStageService;

		// Token: 0x04002F84 RID: 12164
		[SerializeField]
		private JetpackRaceWithStageView _jetpackRaceWithStageView;

		// Token: 0x04002F85 RID: 12165
		[SerializeField]
		private GameObject _continueButtonContainer;

		// Token: 0x04002F86 RID: 12166
		[SerializeField]
		private TextMeshPro _continueButtonText;

		// Token: 0x04002F87 RID: 12167
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04002F88 RID: 12168
		[SerializeField]
		private GameObject _closeButton;

		// Token: 0x04002F89 RID: 12169
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002F8A RID: 12170
		private const string JetpackRaceWithStagePopUpDescriptionKey = "JetpackRaceWithStagePopUpDescription";

		// Token: 0x04002F8B RID: 12171
		private const string JetpackRaceWithStageKeepProgressOnLosePopUpDescriptionKey = "JetpackRaceWithStageKeepProgressOnLosePopUpDescription";
	}
}
