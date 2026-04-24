using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Chest.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A93 RID: 2707
	public class CollectionCompletedPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005BE8 RID: 23528 RVA: 0x0001DFF0 File Offset: 0x0001C1F0
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005BE9 RID: 23529 RVA: 0x0001DFF2 File Offset: 0x0001C1F2
		private void PlayCollectionCompletedSequence()
		{
		}

		// Token: 0x06005BEA RID: 23530 RVA: 0x0001DFF4 File Offset: 0x0001C1F4
		private void OnTapToOpenButtonDown()
		{
		}

		// Token: 0x06005BEB RID: 23531 RVA: 0x0001DFF6 File Offset: 0x0001C1F6
		private void OnContinueButtonDown()
		{
		}

		// Token: 0x06005BEC RID: 23532 RVA: 0x0001DFF8 File Offset: 0x0001C1F8
		private void OnTokenEquipButtonDown()
		{
		}

		// Token: 0x06005BED RID: 23533 RVA: 0x0001DFFA File Offset: 0x0001C1FA
		private void CreateChestRewardCurrencies()
		{
		}

		// Token: 0x06005BEE RID: 23534 RVA: 0x0001DFFC File Offset: 0x0001C1FC
		private void UpdatePlayerView()
		{
		}

		// Token: 0x06005BEF RID: 23535 RVA: 0x0001DFFE File Offset: 0x0001C1FE
		private void PlayTokenRotateLoopAnimation()
		{
		}

		// Token: 0x06005BF0 RID: 23536 RVA: 0x0001E000 File Offset: 0x0001C200
		private Tween SetTextAndPlayTextSequence()
		{
			return null;
		}

		// Token: 0x06005BF1 RID: 23537 RVA: 0x0001E003 File Offset: 0x0001C203
		private Tween BottomTextScaleIn()
		{
			return null;
		}

		// Token: 0x06005BF2 RID: 23538 RVA: 0x0001E006 File Offset: 0x0001C206
		private Tween BottomTextScaleOut()
		{
			return null;
		}

		// Token: 0x06005BF3 RID: 23539 RVA: 0x0001E009 File Offset: 0x0001C209
		private Tween FadeInBackground()
		{
			return null;
		}

		// Token: 0x06005BF4 RID: 23540 RVA: 0x0001E00C File Offset: 0x0001C20C
		private Tween FadeOutBackground()
		{
			return null;
		}

		// Token: 0x06005BF5 RID: 23541 RVA: 0x0001E00F File Offset: 0x0001C20F
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005BF6 RID: 23542 RVA: 0x0001E012 File Offset: 0x0001C212
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005BF7 RID: 23543 RVA: 0x0001E015 File Offset: 0x0001C215
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400351C RID: 13596
		[SerializeField]
		private ProfileSpriteConfig _profileSpriteConfig;

		// Token: 0x0400351D RID: 13597
		[SerializeField]
		private TextMeshPro _titleText;

		// Token: 0x0400351E RID: 13598
		[SerializeField]
		private ChestView _chestView;

		// Token: 0x0400351F RID: 13599
		[SerializeField]
		private CollectionAnimationConfig _animationConfig;

		// Token: 0x04003520 RID: 13600
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x04003521 RID: 13601
		[SerializeField]
		private TextMeshPro _bottomText;

		// Token: 0x04003522 RID: 13602
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04003523 RID: 13603
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04003524 RID: 13604
		[SerializeField]
		private Button _tapToOpenButton;

		// Token: 0x04003525 RID: 13605
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04003526 RID: 13606
		[SerializeField]
		private Transform[] _rewardCurrencyMovePoints;

		// Token: 0x04003527 RID: 13607
		[SerializeField]
		private Transform _rewardCurrencySpawnPoint;

		// Token: 0x04003528 RID: 13608
		[SerializeField]
		private Transform _tokenEffect;

		// Token: 0x04003529 RID: 13609
		[SerializeField]
		private Transform _tokenUIParent;

		// Token: 0x0400352A RID: 13610
		[SerializeField]
		private Button _tokenEquipButton;

		// Token: 0x0400352B RID: 13611
		[SerializeField]
		private Transform _tokenRotatorParent;

		// Token: 0x0400352C RID: 13612
		[SerializeField]
		private ParticleSystem _chestParticle;

		// Token: 0x0400352D RID: 13613
		[SerializeField]
		private TextMeshPro _playerLevelText;

		// Token: 0x0400352E RID: 13614
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400352F RID: 13615
		[SerializeField]
		private TextMeshPro _tokenInfoText;

		// Token: 0x04003530 RID: 13616
		[SerializeField]
		private GameObject _tokenSpotLight;

		// Token: 0x04003531 RID: 13617
		[SerializeField]
		private ProfileFrameView _frameView;

		// Token: 0x04003532 RID: 13618
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x04003533 RID: 13619
		[SerializeField]
		private SpriteRenderer _tokenSpriteRenderer;

		// Token: 0x04003534 RID: 13620
		private RewardModel _collectionReward;

		// Token: 0x04003535 RID: 13621
		private List<CurrencyView> _chestCurrencies;

		// Token: 0x04003536 RID: 13622
		private CurrencyView _tokenCurrencyView;

		// Token: 0x04003537 RID: 13623
		private GameObject _tokenModel;

		// Token: 0x04003538 RID: 13624
		private GameObject _tokenStaticModel;

		// Token: 0x04003539 RID: 13625
		private string _tokenId;

		// Token: 0x0400353A RID: 13626
		private Tween _tokenRotateSequence;

		// Token: 0x0400353B RID: 13627
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400353C RID: 13628
		private const string completed_localization_term = "CollectionCompleted";

		// Token: 0x0400353D RID: 13629
		private const string token_name_localization_term = "CollectionYouGotToken";

		// Token: 0x0400353E RID: 13630
		private const string tap_to_continue_localization_term = "TapToContinue";

		// Token: 0x0400353F RID: 13631
		private const string tap_to_open_localization_term = "TaptoOpen";
	}
}
