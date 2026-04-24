using System;
using DG.Tweening;
using Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x0200082D RID: 2093
	public class ChooseOneSpecialOfferLobbyButtonAnimationView : MonoBehaviour
	{
		// Token: 0x0600434F RID: 17231 RVA: 0x00016349 File Offset: 0x00014549
		private void Awake()
		{
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x0001634B File Offset: 0x0001454B
		private void OnEnable()
		{
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x0001634D File Offset: 0x0001454D
		private void MainLoop()
		{
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x0001634F File Offset: 0x0001454F
		private Tween IconScale()
		{
			return null;
		}

		// Token: 0x06004353 RID: 17235 RVA: 0x00016352 File Offset: 0x00014552
		private Sequence SaleTextSequence()
		{
			return null;
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x00016355 File Offset: 0x00014555
		private Tween SampleSaleTextRotation()
		{
			return null;
		}

		// Token: 0x06004355 RID: 17237 RVA: 0x00016358 File Offset: 0x00014558
		private Tween SamplePivotRotation(Transform target, float duration, AnimationCurve curve, float multiplier)
		{
			return null;
		}

		// Token: 0x06004356 RID: 17238 RVA: 0x0001635B File Offset: 0x0001455B
		private Tween SampleSaleTextPosition()
		{
			return null;
		}

		// Token: 0x06004357 RID: 17239 RVA: 0x0001635E File Offset: 0x0001455E
		private void ResetSaleTextTransform()
		{
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x00016360 File Offset: 0x00014560
		private void OnDestroy()
		{
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x00016362 File Offset: 0x00014562
		private void OnDisable()
		{
		}

		// Token: 0x0400263B RID: 9787
		[SerializeField]
		private Transform _saleTextCenterTransform;

		// Token: 0x0400263C RID: 9788
		[SerializeField]
		private Transform _saleTextLeftPivot;

		// Token: 0x0400263D RID: 9789
		[SerializeField]
		private Transform _saleTextRightPivot;

		// Token: 0x0400263E RID: 9790
		[SerializeField]
		private SpecialOfferLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x0400263F RID: 9791
		[SerializeField]
		private Transform _mainIconTransform;

		// Token: 0x04002640 RID: 9792
		private Vector3 _saleTextStartPosition;

		// Token: 0x04002641 RID: 9793
		private Sequence _mainSequence;
	}
}
