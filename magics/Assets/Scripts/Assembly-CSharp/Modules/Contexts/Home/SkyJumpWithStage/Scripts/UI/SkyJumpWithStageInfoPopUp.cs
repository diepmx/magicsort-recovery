using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200068C RID: 1676
	public class SkyJumpWithStageInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600335E RID: 13150 RVA: 0x00011135 File Offset: 0x0000F335
		private void OnDestroy()
		{
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x00011137 File Offset: 0x0000F337
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x00011139 File Offset: 0x0000F339
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x0001113B File Offset: 0x0000F33B
		private void SubscribeButton()
		{
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x0001113D File Offset: 0x0000F33D
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x0001113F File Offset: 0x0000F33F
		private void ClosePopup()
		{
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x00011141 File Offset: 0x0000F341
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x00011143 File Offset: 0x0000F343
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x00011146 File Offset: 0x0000F346
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x00011149 File Offset: 0x0000F349
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001CDB RID: 7387
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04001CDC RID: 7388
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04001CDD RID: 7389
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001CDE RID: 7390
		[SerializeField]
		private TextMeshPro _beatLevelsText;

		// Token: 0x04001CDF RID: 7391
		[SerializeField]
		private TextMeshPro _winCoinText;

		// Token: 0x04001CE0 RID: 7392
		[SerializeField]
		private Transform[] _stageChestTransforms;

		// Token: 0x04001CE1 RID: 7393
		[SerializeField]
		private Transform[] _stageProgressTransforms;

		// Token: 0x04001CE2 RID: 7394
		[SerializeField]
		private Transform[] _stageChecksTransforms;

		// Token: 0x04001CE3 RID: 7395
		private const string beat_levels_text_localization_term = "SkyJumpWithStageInfoPopupStep2";

		// Token: 0x04001CE4 RID: 7396
		private const string win_coin_text_localization_term = "SkyJumpWithStageInfoPopupStep3";

		// Token: 0x04001CE5 RID: 7397
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001CE6 RID: 7398
		private Sequence _sequence;
	}
}
