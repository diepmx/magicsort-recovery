using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Contexts.Home.UI.Chest.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB8 RID: 3000
	public class CurrencyView : BasicView
	{
		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x060067B5 RID: 26549 RVA: 0x00021994 File Offset: 0x0001FB94
		public TextMeshPro AmountText
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x060067B6 RID: 26550 RVA: 0x00021997 File Offset: 0x0001FB97
		public SpriteRenderer Checkmark
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x060067B7 RID: 26551 RVA: 0x0002199A File Offset: 0x0001FB9A
		// (set) Token: 0x060067B8 RID: 26552 RVA: 0x0002199D File Offset: 0x0001FB9D
		public override int Id
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x060067B9 RID: 26553 RVA: 0x0002199F File Offset: 0x0001FB9F
		public void Awake()
		{
		}

		// Token: 0x060067BA RID: 26554 RVA: 0x000219A1 File Offset: 0x0001FBA1
		public override void Initialize()
		{
		}

		// Token: 0x060067BB RID: 26555 RVA: 0x000219A3 File Offset: 0x0001FBA3
		public void SetAmountOrDurationWithSign(RewardModel rewardModel)
		{
		}

		// Token: 0x060067BC RID: 26556 RVA: 0x000219A5 File Offset: 0x0001FBA5
		public void SetAmountText(string text)
		{
		}

		// Token: 0x060067BD RID: 26557 RVA: 0x000219A7 File Offset: 0x0001FBA7
		public void SetAmount(int amount)
		{
		}

		// Token: 0x060067BE RID: 26558 RVA: 0x000219A9 File Offset: 0x0001FBA9
		public void SetDuration(TimeSpan timeSpan)
		{
		}

		// Token: 0x060067BF RID: 26559 RVA: 0x000219AB File Offset: 0x0001FBAB
		public void SetTarget(Transform transform)
		{
		}

		// Token: 0x060067C0 RID: 26560 RVA: 0x000219AD File Offset: 0x0001FBAD
		public int GetInitialSortingOrder()
		{
			return 0;
		}

		// Token: 0x060067C1 RID: 26561 RVA: 0x000219B0 File Offset: 0x0001FBB0
		private Tween PlayMoveToCurrencyDisplayerAnimation(int sortOrder, Vector3 spawnPoint, Action callback)
		{
			return null;
		}

		// Token: 0x060067C2 RID: 26562 RVA: 0x000219B3 File Offset: 0x0001FBB3
		public Tween PlayMoveToCurrencyDisplayerAnimationWithSpawnPosition(int sortOrder, Vector3 spawnPosition, Action callback)
		{
			return null;
		}

		// Token: 0x060067C3 RID: 26563 RVA: 0x000219B6 File Offset: 0x0001FBB6
		public Tween PlayMoveToCurrencyDisplayerAnimationWithDefaultSpawnPosition(int sortOrder, Action callback)
		{
			return null;
		}

		// Token: 0x060067C4 RID: 26564 RVA: 0x000219B9 File Offset: 0x0001FBB9
		private int TriangularWave(int index)
		{
			return 0;
		}

		// Token: 0x060067C5 RID: 26565 RVA: 0x000219BC File Offset: 0x0001FBBC
		public Sequence PlayRevealAnimationsWithNewCurrencyView(bool shouldParent = false, RewardModel rewardModel = null)
		{
			return null;
		}

		// Token: 0x060067C6 RID: 26566 RVA: 0x000219BF File Offset: 0x0001FBBF
		public Sequence FadeTextAndImage(float duration, float target)
		{
			return null;
		}

		// Token: 0x060067C7 RID: 26567 RVA: 0x000219C2 File Offset: 0x0001FBC2
		public Tween RevealSequence(CurrencyRevealAnimationConfig currencyRevealAnimationConfig)
		{
			return null;
		}

		// Token: 0x060067C8 RID: 26568 RVA: 0x000219C5 File Offset: 0x0001FBC5
		public void SetColor(Color color)
		{
		}

		// Token: 0x060067C9 RID: 26569 RVA: 0x000219C7 File Offset: 0x0001FBC7
		private void ResetColor()
		{
		}

		// Token: 0x060067CA RID: 26570 RVA: 0x000219C9 File Offset: 0x0001FBC9
		public Tween RewardMoveBezier(Vector3 targetPosition, Action callback)
		{
			return null;
		}

		// Token: 0x060067CB RID: 26571 RVA: 0x000219CC File Offset: 0x0001FBCC
		public Sequence RewardMoveSequenced(Vector3 targetPosition, Action callback)
		{
			return null;
		}

		// Token: 0x060067CC RID: 26572 RVA: 0x000219CF File Offset: 0x0001FBCF
		public Tween ScaleIn()
		{
			return null;
		}

		// Token: 0x060067CD RID: 26573 RVA: 0x000219D2 File Offset: 0x0001FBD2
		public Tween ScaleOut()
		{
			return null;
		}

		// Token: 0x060067CE RID: 26574 RVA: 0x000219D5 File Offset: 0x0001FBD5
		public Tween ScaleOutWithoutRecycle()
		{
			return null;
		}

		// Token: 0x060067CF RID: 26575 RVA: 0x000219D8 File Offset: 0x0001FBD8
		public Tween CoinMove(Vector3 targetPosition, Action callback)
		{
			return null;
		}

		// Token: 0x060067D0 RID: 26576 RVA: 0x000219DB File Offset: 0x0001FBDB
		public Tween CoinMoveTriangularWave(int sortOrder, Vector3 targetPosition, Action callback)
		{
			return null;
		}

		// Token: 0x060067D1 RID: 26577 RVA: 0x000219DE File Offset: 0x0001FBDE
		public Tween CoinScaleIn()
		{
			return null;
		}

		// Token: 0x060067D2 RID: 26578 RVA: 0x000219E1 File Offset: 0x0001FBE1
		public void PlayBulkRewardRevealParticle()
		{
		}

		// Token: 0x060067D3 RID: 26579 RVA: 0x000219E3 File Offset: 0x0001FBE3
		public void StopBulkRewardRevealParticle()
		{
		}

		// Token: 0x060067D4 RID: 26580 RVA: 0x000219E5 File Offset: 0x0001FBE5
		public Tween TextScaleOut()
		{
			return null;
		}

		// Token: 0x060067D5 RID: 26581 RVA: 0x000219E8 File Offset: 0x0001FBE8
		public void SetCheckMark(bool value)
		{
		}

		// Token: 0x060067D6 RID: 26582 RVA: 0x000219EA File Offset: 0x0001FBEA
		public void ResetTextScale()
		{
		}

		// Token: 0x060067D7 RID: 26583 RVA: 0x000219EC File Offset: 0x0001FBEC
		public void SetSortOrder(int order)
		{
		}

		// Token: 0x060067D8 RID: 26584 RVA: 0x000219EE File Offset: 0x0001FBEE
		public void OnDestroy()
		{
		}

		// Token: 0x060067D9 RID: 26585 RVA: 0x000219F0 File Offset: 0x0001FBF0
		public override void Recycle()
		{
		}

		// Token: 0x060067DA RID: 26586 RVA: 0x000219F2 File Offset: 0x0001FBF2
		public void SetPackType(int packId)
		{
		}

		// Token: 0x060067DB RID: 26587 RVA: 0x000219F4 File Offset: 0x0001FBF4
		public Tween PlayCardPackOpenSequence(OpenedCardPackData openedCardPack, List<Transform> layoutParent)
		{
			return null;
		}

		// Token: 0x060067DC RID: 26588 RVA: 0x000219F7 File Offset: 0x0001FBF7
		public Tween PlayCardPackClaimSequence(Transform duplicatedStarsMoveTransform)
		{
			return null;
		}

		// Token: 0x060067DD RID: 26589 RVA: 0x000219FA File Offset: 0x0001FBFA
		public Tween PlayInstantCardRevealAnimation()
		{
			return null;
		}

		// Token: 0x060067DE RID: 26590 RVA: 0x000219FD File Offset: 0x0001FBFD
		public bool IsTokenCurrency()
		{
			return false;
		}

		// Token: 0x060067DF RID: 26591 RVA: 0x00021A00 File Offset: 0x0001FC00
		public void SetTokenSprite(string tokenId)
		{
		}

		// Token: 0x060067E0 RID: 26592 RVA: 0x00021A02 File Offset: 0x0001FC02
		public GameObject InstantiateTokenModel(string tokenId, Vector3 positionOffset)
		{
			return null;
		}

		// Token: 0x060067E1 RID: 26593 RVA: 0x00021A05 File Offset: 0x0001FC05
		public GameObject InstantiateStaticTokenModel(string tokenId, Vector3 positionOffset)
		{
			return null;
		}

		// Token: 0x04003C5D RID: 15453
		[SerializeField]
		private CurrencyAnimationConfig _currencyAnimationConfig;

		// Token: 0x04003C5E RID: 15454
		[SerializeField]
		private CurrencyRevealAnimationConfig _currencyRevealAnimationConfig;

		// Token: 0x04003C5F RID: 15455
		[SerializeField]
		private BulkCurrencyAnimationConfig _bulkCurrencyAnimationConfig;

		// Token: 0x04003C60 RID: 15456
		[SerializeField]
		private TextMeshPro _amountText;

		// Token: 0x04003C61 RID: 15457
		[SerializeField]
		private Animator _animator;

		// Token: 0x04003C62 RID: 15458
		[SerializeField]
		private string _loopingAnimationKey;

		// Token: 0x04003C63 RID: 15459
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04003C64 RID: 15460
		[SerializeField]
		private List<SpriteRenderer> _otherSpriteRenderers;

		// Token: 0x04003C65 RID: 15461
		[SerializeField]
		private ParticleSystem _revealParticle;

		// Token: 0x04003C66 RID: 15462
		[SerializeField]
		private ParticleSystem _bulkRewardRevealParticle;

		// Token: 0x04003C67 RID: 15463
		[SerializeField]
		private SpriteRenderer _banner;

		// Token: 0x04003C68 RID: 15464
		[SerializeField]
		private RevealAnimationView _revealAnimationView;

		// Token: 0x04003C69 RID: 15465
		[SerializeField]
		private SpriteRenderer _checkMark;

		// Token: 0x04003C6A RID: 15466
		[Header("Token")]
		[SerializeField]
		private ProfileSpriteConfig _profileSpriteConfig;

		// Token: 0x04003C6B RID: 15467
		private GameObject _tokenModel;

		// Token: 0x04003C6C RID: 15468
		[SerializeField]
		[Header("Collection")]
		private CollectionCardPackVisualsConfig _packVisuals;

		// Token: 0x04003C6D RID: 15469
		[SerializeField]
		private CollectionPackOpeningAnimationHandler _packAnimationHandler;

		// Token: 0x04003C6E RID: 15470
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04003C6F RID: 15471
		[SerializeField]
		private TextMeshPro _cardCountText;

		// Token: 0x04003C70 RID: 15472
		[SerializeField]
		private Transform _cardCountIcon;

		// Token: 0x04003C71 RID: 15473
		[SerializeField]
		private Transform _newCardIcon;

		// Token: 0x04003C72 RID: 15474
		[SerializeField]
		private SpriteRenderer _cardCountBgSpriteRenderer;

		// Token: 0x04003C73 RID: 15475
		public int _id;

		// Token: 0x04003C74 RID: 15476
		private Transform _targetTransform;

		// Token: 0x04003C75 RID: 15477
		private int _initialSortingOrder;

		// Token: 0x04003C76 RID: 15478
		private Tween _scaleTween;
	}
}
