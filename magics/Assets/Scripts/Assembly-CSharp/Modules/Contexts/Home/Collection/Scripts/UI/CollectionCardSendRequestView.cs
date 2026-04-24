using System;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Clock.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A8E RID: 2702
	public class CollectionCardSendRequestView : MonoBehaviour
	{
		// Token: 0x06005BC2 RID: 23490 RVA: 0x0001DF74 File Offset: 0x0001C174
		public void Initialize(CollectionCardView cardView, CollectionCardData cardData)
		{
		}

		// Token: 0x06005BC3 RID: 23491 RVA: 0x0001DF76 File Offset: 0x0001C176
		private void OnEnable()
		{
		}

		// Token: 0x06005BC4 RID: 23492 RVA: 0x0001DF78 File Offset: 0x0001C178
		private void OnDisable()
		{
		}

		// Token: 0x06005BC5 RID: 23493 RVA: 0x0001DF7A File Offset: 0x0001C17A
		private void OnCloseButtonClicked()
		{
		}

		// Token: 0x06005BC6 RID: 23494 RVA: 0x0001DF7C File Offset: 0x0001C17C
		private void MoveCardViewToCenter()
		{
		}

		// Token: 0x06005BC7 RID: 23495 RVA: 0x0001DF7E File Offset: 0x0001C17E
		private void MoveCardViewBack()
		{
		}

		// Token: 0x06005BC8 RID: 23496 RVA: 0x0001DF80 File Offset: 0x0001C180
		private void UpdateViewState()
		{
		}

		// Token: 0x06005BC9 RID: 23497 RVA: 0x0001DF82 File Offset: 0x0001C182
		private void UpdateRequestTimer(CardSendRequestState cardState)
		{
		}

		// Token: 0x06005BCA RID: 23498 RVA: 0x0001DF84 File Offset: 0x0001C184
		private void UpdateDailyLimitTexts()
		{
		}

		// Token: 0x06005BCB RID: 23499 RVA: 0x0001DF86 File Offset: 0x0001C186
		private void OnSendRequestButtonClicked()
		{
		}

		// Token: 0x040034DD RID: 13533
		[SerializeField]
		private Transform _viewsContainer;

		// Token: 0x040034DE RID: 13534
		[SerializeField]
		private Transform _sendAvailableView;

		// Token: 0x040034DF RID: 13535
		[SerializeField]
		private Transform _sendNoLimitView;

		// Token: 0x040034E0 RID: 13536
		[SerializeField]
		private Transform _sendNoDuplicateView;

		// Token: 0x040034E1 RID: 13537
		[SerializeField]
		private Transform _sendGoldCardView;

		// Token: 0x040034E2 RID: 13538
		[SerializeField]
		private Transform _requestAvailableView;

		// Token: 0x040034E3 RID: 13539
		[SerializeField]
		private Transform _requestNoLimitView;

		// Token: 0x040034E4 RID: 13540
		[SerializeField]
		private Transform _requestGoldCardView;

		// Token: 0x040034E5 RID: 13541
		[SerializeField]
		private Transform _cardMovePoint;

		// Token: 0x040034E6 RID: 13542
		[SerializeField]
		private TextMeshPro[] _dailySendLimitTexts;

		// Token: 0x040034E7 RID: 13543
		[SerializeField]
		private TextMeshPro[] _dailyRequestLimitTexts;

		// Token: 0x040034E8 RID: 13544
		[SerializeField]
		private Button[] _sendRequestButtons;

		// Token: 0x040034E9 RID: 13545
		[SerializeField]
		private Button _closeButton;

		// Token: 0x040034EA RID: 13546
		[SerializeField]
		private CollectionAnimationConfig _animationConfig;

		// Token: 0x040034EB RID: 13547
		[SerializeField]
		private ClockAnimationView _clockAnimationView;

		// Token: 0x040034EC RID: 13548
		[SerializeField]
		private TextMeshPro _timerText;

		// Token: 0x040034ED RID: 13549
		[SerializeField]
		private Transform _timerParent;

		// Token: 0x040034EE RID: 13550
		private CollectionCardView _cardView;

		// Token: 0x040034EF RID: 13551
		private CollectionCardData _cardData;

		// Token: 0x040034F0 RID: 13552
		private CollectionService _service;

		// Token: 0x040034F1 RID: 13553
		private TeamsService _teamsService;

		// Token: 0x040034F2 RID: 13554
		private GameObject _duplicatedCardObject;

		// Token: 0x040034F3 RID: 13555
		private Vector3 _cardInitialPosition;

		// Token: 0x040034F4 RID: 13556
		private float _cardInitialScale;

		// Token: 0x040034F5 RID: 13557
		private const string daily_limit_localization_term = "CollectionDailyLimit";

		// Token: 0x040034F6 RID: 13558
		private const string card_sent_localization_term = "CardSent";

		// Token: 0x040034F7 RID: 13559
		private const string card_requested_localization_term = "CardRequested";

		// Token: 0x040034F8 RID: 13560
		private const string you_can_send_localization_term = "CollectionYouCanSend";

		// Token: 0x040034F9 RID: 13561
		private const string send_duplicate_localization_term = "CollectionSendDuplicate";

		// Token: 0x040034FA RID: 13562
		private const string already_requested_localization_term = "CollectionAlreadyRequested";

		// Token: 0x040034FB RID: 13563
		private const string need_join_team_localization_term = "CollectionNeedJoinTeam";
	}
}
