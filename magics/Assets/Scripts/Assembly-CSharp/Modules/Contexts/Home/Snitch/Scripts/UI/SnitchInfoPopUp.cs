using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000661 RID: 1633
	public class SnitchInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060030E1 RID: 12513 RVA: 0x0001016E File Offset: 0x0000E36E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x00010170 File Offset: 0x0000E370
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x00010173 File Offset: 0x0000E373
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x00010175 File Offset: 0x0000E375
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x00010177 File Offset: 0x0000E377
		private void SubscribeButton()
		{
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x00010179 File Offset: 0x0000E379
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x0001017B File Offset: 0x0000E37B
		private void ClosePopup()
		{
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x0001017D File Offset: 0x0000E37D
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x00010180 File Offset: 0x0000E380
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x00010183 File Offset: 0x0000E383
		private void OnDestroy()
		{
		}

		// Token: 0x04001BB4 RID: 7092
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04001BB5 RID: 7093
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04001BB6 RID: 7094
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001BB7 RID: 7095
		[SerializeField]
		private TextMeshPro _maxLevelText;

		// Token: 0x04001BB8 RID: 7096
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001BB9 RID: 7097
		private Sequence _sequence;

		// Token: 0x04001BBA RID: 7098
		private const string max_level_localization_term = "SnitchInfoStep1";
	}
}
