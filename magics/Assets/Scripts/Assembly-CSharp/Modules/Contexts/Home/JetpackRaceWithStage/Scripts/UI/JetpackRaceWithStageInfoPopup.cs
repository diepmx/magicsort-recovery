using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000995 RID: 2453
	public class JetpackRaceWithStageInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005260 RID: 21088 RVA: 0x0001AE5E File Offset: 0x0001905E
		private void OnDestroy()
		{
		}

		// Token: 0x06005261 RID: 21089 RVA: 0x0001AE60 File Offset: 0x00019060
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06005262 RID: 21090 RVA: 0x0001AE62 File Offset: 0x00019062
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06005263 RID: 21091 RVA: 0x0001AE64 File Offset: 0x00019064
		private void SubscribeButton()
		{
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x0001AE66 File Offset: 0x00019066
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x0001AE68 File Offset: 0x00019068
		private void ClosePopup()
		{
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x0001AE6A File Offset: 0x0001906A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005267 RID: 21095 RVA: 0x0001AE6C File Offset: 0x0001906C
		private void SetInfoTexts()
		{
		}

		// Token: 0x06005268 RID: 21096 RVA: 0x0001AE6E File Offset: 0x0001906E
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005269 RID: 21097 RVA: 0x0001AE71 File Offset: 0x00019071
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600526A RID: 21098 RVA: 0x0001AE74 File Offset: 0x00019074
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002F4D RID: 12109
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002F4E RID: 12110
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002F4F RID: 12111
		[SerializeField]
		private List<Transform> _keepProgressOnLoseTransforms;

		// Token: 0x04002F50 RID: 12112
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002F51 RID: 12113
		[SerializeField]
		private Transform _resetInfoText;

		// Token: 0x04002F52 RID: 12114
		[SerializeField]
		private Transform _headerText;

		// Token: 0x04002F53 RID: 12115
		[SerializeField]
		private TextMeshPro _sequence1Text;

		// Token: 0x04002F54 RID: 12116
		private const string JetpackRaceWithStageInfoPopUpKey = "JetpackRaceWithStageInfoPopUp2!";

		// Token: 0x04002F55 RID: 12117
		private const string JetpackRaceWithStageKeepProgressOnLoseInfoPopUpKey = "JetpackRaceWithStageKeepProgressOnLoseInfoPopUp2!";

		// Token: 0x04002F56 RID: 12118
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002F57 RID: 12119
		private Sequence _sequence;
	}
}
