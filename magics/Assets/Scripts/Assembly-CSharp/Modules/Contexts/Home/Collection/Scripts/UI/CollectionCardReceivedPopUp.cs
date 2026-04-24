using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A8C RID: 2700
	public class CollectionCardReceivedPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005BAB RID: 23467 RVA: 0x0001DF30 File Offset: 0x0001C130
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005BAC RID: 23468 RVA: 0x0001DF32 File Offset: 0x0001C132
		private Transform GetTargetLayoutTransform(int cardIndex, int totalCardCount)
		{
			return null;
		}

		// Token: 0x06005BAD RID: 23469 RVA: 0x0001DF35 File Offset: 0x0001C135
		private void PlayCardReceivedAnimations()
		{
		}

		// Token: 0x06005BAE RID: 23470 RVA: 0x0001DF37 File Offset: 0x0001C137
		private void OnContinueButtonDown()
		{
		}

		// Token: 0x06005BAF RID: 23471 RVA: 0x0001DF39 File Offset: 0x0001C139
		private Tween ScaleOutDuplicatedCards()
		{
			return null;
		}

		// Token: 0x06005BB0 RID: 23472 RVA: 0x0001DF3C File Offset: 0x0001C13C
		private void CreateDuplicatedCarStarView(CollectionCardView cardView)
		{
		}

		// Token: 0x06005BB1 RID: 23473 RVA: 0x0001DF3E File Offset: 0x0001C13E
		private Tween SetTextAndPlayTextSequence()
		{
			return null;
		}

		// Token: 0x06005BB2 RID: 23474 RVA: 0x0001DF41 File Offset: 0x0001C141
		private Tween BottomTextScaleIn()
		{
			return null;
		}

		// Token: 0x06005BB3 RID: 23475 RVA: 0x0001DF44 File Offset: 0x0001C144
		private Tween BottomTextScaleOut()
		{
			return null;
		}

		// Token: 0x06005BB4 RID: 23476 RVA: 0x0001DF47 File Offset: 0x0001C147
		private Tween FadeInBackground()
		{
			return null;
		}

		// Token: 0x06005BB5 RID: 23477 RVA: 0x0001DF4A File Offset: 0x0001C14A
		private Tween FadeOutBackground()
		{
			return null;
		}

		// Token: 0x06005BB6 RID: 23478 RVA: 0x0001DF4D File Offset: 0x0001C14D
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005BB7 RID: 23479 RVA: 0x0001DF50 File Offset: 0x0001C150
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005BB8 RID: 23480 RVA: 0x0001DF53 File Offset: 0x0001C153
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040034CB RID: 13515
		[SerializeField]
		private ReceivedCardInfoView[] _receivedCardInfoViews;

		// Token: 0x040034CC RID: 13516
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x040034CD RID: 13517
		[SerializeField]
		private Button _continueButton;

		// Token: 0x040034CE RID: 13518
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x040034CF RID: 13519
		[SerializeField]
		private TextMeshPro _bottomText;

		// Token: 0x040034D0 RID: 13520
		[SerializeField]
		private BulkRewardAnimationConfig _bulkAnimationConfig;

		// Token: 0x040034D1 RID: 13521
		[SerializeField]
		private CollectionAnimationConfig _animationConfig;

		// Token: 0x040034D2 RID: 13522
		[SerializeField]
		private Transform _layoutsParent;

		// Token: 0x040034D3 RID: 13523
		[SerializeField]
		private Transform _duplicatedStarsMoveTransform;

		// Token: 0x040034D4 RID: 13524
		[SerializeField]
		private CollectionCardStarView _starViewPrefab;

		// Token: 0x040034D5 RID: 13525
		private List<CollectionCardStarView> _starViews;

		// Token: 0x040034D6 RID: 13526
		private CollectionService _service;

		// Token: 0x040034D7 RID: 13527
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
