using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000804 RID: 2052
	public class EndlessPortalLobbyButtonAnimationView : MonoBehaviour
	{
		// Token: 0x060041D7 RID: 16855 RVA: 0x00015B7C File Offset: 0x00013D7C
		private void Awake()
		{
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x00015B7E File Offset: 0x00013D7E
		private void OnEnable()
		{
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x00015B80 File Offset: 0x00013D80
		private void ResetCoinTransform()
		{
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x00015B82 File Offset: 0x00013D82
		private void ResetSaleTextTransform()
		{
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x00015B84 File Offset: 0x00013D84
		private void ResetPortalRotation()
		{
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x00015B86 File Offset: 0x00013D86
		private Tween PortalRotate()
		{
			return null;
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x00015B89 File Offset: 0x00013D89
		public void MainLoop()
		{
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x00015B8B File Offset: 0x00013D8B
		[Button]
		public Sequence CoinSpawnSequence()
		{
			return null;
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x00015B8E File Offset: 0x00013D8E
		private Tween CoinHideScaleOut(Transform target)
		{
			return null;
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x00015B91 File Offset: 0x00013D91
		private Tween CoinScaleIn(Transform target)
		{
			return null;
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x00015B94 File Offset: 0x00013D94
		private Tween CoinFadeIn(SpriteRenderer target)
		{
			return null;
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x00015B97 File Offset: 0x00013D97
		private Tween CoinFall(Transform target, int index)
		{
			return null;
		}

		// Token: 0x060041E3 RID: 16867 RVA: 0x00015B9A File Offset: 0x00013D9A
		private Tween CoinShrinkStart(Transform target)
		{
			return null;
		}

		// Token: 0x060041E4 RID: 16868 RVA: 0x00015B9D File Offset: 0x00013D9D
		private Tween CoinShrinkBack(Transform target)
		{
			return null;
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x00015BA0 File Offset: 0x00013DA0
		private Sequence SaleTextSequence()
		{
			return null;
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x00015BA3 File Offset: 0x00013DA3
		private Tween SampleSaleTextPosition()
		{
			return null;
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x00015BA6 File Offset: 0x00013DA6
		private Tween SampleSaleTextRotation()
		{
			return null;
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x00015BA9 File Offset: 0x00013DA9
		private Tween SamplePivotRotation(Transform target, float duration, AnimationCurve curve, float multiplier)
		{
			return null;
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x00015BAC File Offset: 0x00013DAC
		[Button]
		public Sequence CoinMoveIn()
		{
			return null;
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x00015BAF File Offset: 0x00013DAF
		[Button]
		public Sequence CoinMoveOut()
		{
			return null;
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x00015BB2 File Offset: 0x00013DB2
		private Tween RotateCoinOutwards(Transform target)
		{
			return null;
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x00015BB5 File Offset: 0x00013DB5
		private Tween RotateCoinInwards(Transform target)
		{
			return null;
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x00015BB8 File Offset: 0x00013DB8
		private Tween MoveCoinOutwards(Transform target, int index)
		{
			return null;
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x00015BBB File Offset: 0x00013DBB
		private Tween MoveCoinInwards(Transform target)
		{
			return null;
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x00015BBE File Offset: 0x00013DBE
		private Tween MoveCoinToInitialPosition(Transform target, int index)
		{
			return null;
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x00015BC1 File Offset: 0x00013DC1
		private void OnDisable()
		{
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x00015BC3 File Offset: 0x00013DC3
		private void OnDestroy()
		{
		}

		// Token: 0x04002585 RID: 9605
		[SerializeField]
		private List<Transform> _coinOutwardsPositions;

		// Token: 0x04002586 RID: 9606
		[SerializeField]
		private List<Transform> _coinTransforms;

		// Token: 0x04002587 RID: 9607
		[SerializeField]
		private List<SpriteRenderer> _coinSpriteRenderers;

		// Token: 0x04002588 RID: 9608
		[SerializeField]
		private EndlessPortalLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04002589 RID: 9609
		[SerializeField]
		private Transform _portalCenterPoint;

		// Token: 0x0400258A RID: 9610
		[SerializeField]
		private Transform _outerPortal;

		// Token: 0x0400258B RID: 9611
		[SerializeField]
		private Transform _innerPortal;

		// Token: 0x0400258C RID: 9612
		[SerializeField]
		private Transform _portalParent;

		// Token: 0x0400258D RID: 9613
		[SerializeField]
		private Transform _saleTextCenterTransform;

		// Token: 0x0400258E RID: 9614
		[SerializeField]
		private Transform _saleTextLeftPivot;

		// Token: 0x0400258F RID: 9615
		[SerializeField]
		private Transform _saleTextRightPivot;

		// Token: 0x04002590 RID: 9616
		private List<Vector3> _coinInitialLocalPositions;

		// Token: 0x04002591 RID: 9617
		private Vector3 _saleTextStartPosition;

		// Token: 0x04002592 RID: 9618
		private Sequence _spawnSequence;

		// Token: 0x04002593 RID: 9619
		private Sequence _hideSequence;

		// Token: 0x04002594 RID: 9620
		private Sequence _mainSequence;

		// Token: 0x04002595 RID: 9621
		private Tween _portalRotateTween;

		// Token: 0x04002596 RID: 9622
		private Sequence _moveInOutSequence;

		// Token: 0x04002597 RID: 9623
		private Sequence _moveOutSequence;
	}
}
