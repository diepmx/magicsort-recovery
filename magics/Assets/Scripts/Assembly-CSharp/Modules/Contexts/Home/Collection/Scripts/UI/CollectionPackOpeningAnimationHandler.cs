using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A97 RID: 2711
	public class CollectionPackOpeningAnimationHandler : MonoBehaviour
	{
		// Token: 0x06005C23 RID: 23587 RVA: 0x0001E08D File Offset: 0x0001C28D
		private void Awake()
		{
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x0001E08F File Offset: 0x0001C28F
		public Tween PlayCardPackOpenSequence(OpenedCardPackData openedCardPack, List<Transform> layoutParent)
		{
			return null;
		}

		// Token: 0x06005C25 RID: 23589 RVA: 0x0001E092 File Offset: 0x0001C292
		public Tween OpenPackInstantly()
		{
			return null;
		}

		// Token: 0x06005C26 RID: 23590 RVA: 0x0001E095 File Offset: 0x0001C295
		public Tween PlayCardPackClaimSequence(Transform duplicatedStarsMoveTransform)
		{
			return null;
		}

		// Token: 0x06005C27 RID: 23591 RVA: 0x0001E098 File Offset: 0x0001C298
		private void CreateCardViews(OpenedCardPackData openedCardPack)
		{
		}

		// Token: 0x06005C28 RID: 23592 RVA: 0x0001E09A File Offset: 0x0001C29A
		private void UpdatePackSprites(OpenedCardPackData openedCardPack)
		{
		}

		// Token: 0x06005C29 RID: 23593 RVA: 0x0001E09C File Offset: 0x0001C29C
		private Tween MoveCardsToLayout(List<Transform> targetLayoutParent)
		{
			return null;
		}

		// Token: 0x06005C2A RID: 23594 RVA: 0x0001E09F File Offset: 0x0001C29F
		private Tween ScaleOutDuplicatedCards(Transform duplicatedStarsMoveTransform)
		{
			return null;
		}

		// Token: 0x06005C2B RID: 23595 RVA: 0x0001E0A2 File Offset: 0x0001C2A2
		private void CreateDuplicatedCarStarView(CollectionCardView cardView)
		{
		}

		// Token: 0x06005C2C RID: 23596 RVA: 0x0001E0A4 File Offset: 0x0001C2A4
		public void Dispose()
		{
		}

		// Token: 0x04003569 RID: 13673
		[SerializeField]
		private CollectionAnimationConfig _animationConfig;

		// Token: 0x0400356A RID: 13674
		[SerializeField]
		private CollectionCardViewFactory _collectionCardViewFactory;

		// Token: 0x0400356B RID: 13675
		[SerializeField]
		private CollectionCardPackVisualsConfig _collectionCardPackVisualsConfig;

		// Token: 0x0400356C RID: 13676
		[SerializeField]
		private SpriteRenderer _packIconSpriteRenderer;

		// Token: 0x0400356D RID: 13677
		[SerializeField]
		private SpriteRenderer _packBaseSpriteRenderer;

		// Token: 0x0400356E RID: 13678
		[SerializeField]
		private SpriteRenderer _packBaseBackSpriteRenderer;

		// Token: 0x0400356F RID: 13679
		[SerializeField]
		private SpriteRenderer _packCapSpriteRenderer;

		// Token: 0x04003570 RID: 13680
		[SerializeField]
		private SpriteRenderer _packShadowSpriteRenderer;

		// Token: 0x04003571 RID: 13681
		[SerializeField]
		private Transform _packVisualsContainer;

		// Token: 0x04003572 RID: 13682
		[SerializeField]
		private Transform _packCardsSpawnParent;

		// Token: 0x04003573 RID: 13683
		[SerializeField]
		private CollectionCardStarView _starViewPrefab;

		// Token: 0x04003574 RID: 13684
		private List<CollectionCardView> _cardViews;

		// Token: 0x04003575 RID: 13685
		private List<CollectionCardStarView> _starViews;

		// Token: 0x04003576 RID: 13686
		private Vector3 _packCapDefaultPosition;

		// Token: 0x04003577 RID: 13687
		private Vector3 _packBaseDefaultPosition;

		// Token: 0x04003578 RID: 13688
		private Vector3 _cardsSpawnParentDefaultPosition;

		// Token: 0x04003579 RID: 13689
		private Vector3 _cardsSpawnParentDefaultScale;
	}
}
