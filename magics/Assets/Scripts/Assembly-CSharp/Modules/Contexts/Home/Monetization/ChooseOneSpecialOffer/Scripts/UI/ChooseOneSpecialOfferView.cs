using System;
using System.Collections.Generic;
using EasyButtons;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Inventory.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x02000834 RID: 2100
	public class ChooseOneSpecialOfferView : MonoBehaviour
	{
		// Token: 0x06004373 RID: 17267 RVA: 0x000163D7 File Offset: 0x000145D7
		public void Show(List<SegmentedChooseOneOfferPackage> segmentedChooseOneOfferPackage, List<IAPConfigModel> iapConfigModels)
		{
		}

		// Token: 0x06004374 RID: 17268 RVA: 0x000163D9 File Offset: 0x000145D9
		public void Hide()
		{
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x000163DB File Offset: 0x000145DB
		private void Awake()
		{
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x000163DD File Offset: 0x000145DD
		private void OnDestroy()
		{
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x000163DF File Offset: 0x000145DF
		private void OnIAPButtonClicked(ChooseOneSpecialOfferPackageType packageType)
		{
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x000163E1 File Offset: 0x000145E1
		public Sprite GetRewardSpriteForCurrencyType(CurrencyType currencyType, int amount)
		{
			return null;
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x000163E4 File Offset: 0x000145E4
		private void ShowRewards(List<SegmentedChooseOneOfferPackage> segmentedChooseOneOfferPackages)
		{
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x000163E6 File Offset: 0x000145E6
		public void SetScaleOfTargetTransforms(float scale)
		{
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x000163E8 File Offset: 0x000145E8
		[Button]
		public void PlayRewardRevealAnimation(int column)
		{
		}

		// Token: 0x04002653 RID: 9811
		[SerializeField]
		private List<IAPPriceView> _iapPriceViews;

		// Token: 0x04002654 RID: 9812
		[SerializeField]
		private List<ChooseOneSpecialOfferRewardView> _package1RewardViews;

		// Token: 0x04002655 RID: 9813
		[SerializeField]
		private List<ChooseOneSpecialOfferRewardView> _package2RewardViews;

		// Token: 0x04002656 RID: 9814
		[SerializeField]
		private List<ChooseOneSpecialOfferRewardView> _package3RewardViews;

		// Token: 0x04002657 RID: 9815
		[SerializeField]
		private List<Transform> _firstColumnTargets;

		// Token: 0x04002658 RID: 9816
		[SerializeField]
		private List<Transform> _secondColumnTargets;

		// Token: 0x04002659 RID: 9817
		[SerializeField]
		private List<Transform> _thirdColumnTargets;

		// Token: 0x0400265A RID: 9818
		[SerializeField]
		private List<ParticleSystem> _firstColumnParticles;

		// Token: 0x0400265B RID: 9819
		[SerializeField]
		private List<ParticleSystem> _secondColumnParticles;

		// Token: 0x0400265C RID: 9820
		[SerializeField]
		private List<ParticleSystem> _thirdColumnParticles;

		// Token: 0x0400265D RID: 9821
		[SerializeField]
		private TextMeshPro _offText;

		// Token: 0x0400265E RID: 9822
		[SerializeField]
		private ChooseOneSpecialOfferIAPButton _buyAllButton;

		// Token: 0x0400265F RID: 9823
		[SerializeField]
		private ChooseOneSpecialOfferIAPButton _package1Button;

		// Token: 0x04002660 RID: 9824
		[SerializeField]
		private ChooseOneSpecialOfferIAPButton _package2Button;

		// Token: 0x04002661 RID: 9825
		[SerializeField]
		private ChooseOneSpecialOfferIAPButton _package3Button;

		// Token: 0x04002662 RID: 9826
		[SerializeField]
		private Sprite _undoSprite;

		// Token: 0x04002663 RID: 9827
		[SerializeField]
		private Sprite _shuffleSprite;

		// Token: 0x04002664 RID: 9828
		[SerializeField]
		private Sprite _extraBottleSprite;

		// Token: 0x04002665 RID: 9829
		[SerializeField]
		private Sprite _lifeSprite;

		// Token: 0x04002666 RID: 9830
		[SerializeField]
		private Sprite _coinSprite1;

		// Token: 0x04002667 RID: 9831
		[SerializeField]
		private Sprite _coinSprite2;

		// Token: 0x04002668 RID: 9832
		[SerializeField]
		private float _scaleDuration;

		// Token: 0x04002669 RID: 9833
		[SerializeField]
		private AnimationCurve _scaleCurve;

		// Token: 0x0400266A RID: 9834
		[SerializeField]
		private float _startScale;

		// Token: 0x0400266B RID: 9835
		[SerializeField]
		private float _consecutiveDelay;

		// Token: 0x0400266C RID: 9836
		[SerializeField]
		private float _startDelay;

		// Token: 0x0400266D RID: 9837
		[SerializeField]
		private float _particleDelay;

		// Token: 0x0400266E RID: 9838
		private List<IAPConfigModel> _iapConfigModels;
	}
}
