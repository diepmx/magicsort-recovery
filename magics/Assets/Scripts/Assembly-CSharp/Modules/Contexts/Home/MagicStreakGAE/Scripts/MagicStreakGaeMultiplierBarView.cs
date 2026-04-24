using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008CE RID: 2254
	public class MagicStreakGaeMultiplierBarView : MonoBehaviour
	{
		// Token: 0x06004A22 RID: 18978 RVA: 0x000184E3 File Offset: 0x000166E3
		public void SetViewModel(int multiplierIndex, int multiplierCount, List<int> multiplierCounts, bool isAllClaimedAndNoAnimation)
		{
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x000184E5 File Offset: 0x000166E5
		private Tween PlayShowMultiplierBar()
		{
			return null;
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x000184E8 File Offset: 0x000166E8
		private Tween PlayHideMultiplierBar()
		{
			return null;
		}

		// Token: 0x06004A25 RID: 18981 RVA: 0x000184EB File Offset: 0x000166EB
		private Tween PlayMoveMultiplierToIndex(int index)
		{
			return null;
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x000184EE File Offset: 0x000166EE
		private Tween CheckTextPositionForView(float slideDuration)
		{
			return null;
		}

		// Token: 0x06004A27 RID: 18983 RVA: 0x000184F1 File Offset: 0x000166F1
		[Button]
		public Sequence PlayMultiplierChange(int multiplierIndex, int multiplierValue, bool isAllClaimed)
		{
			return null;
		}

		// Token: 0x06004A28 RID: 18984 RVA: 0x000184F4 File Offset: 0x000166F4
		public void HideTagOnProgressbar()
		{
		}

		// Token: 0x04002A8C RID: 10892
		[SerializeField]
		private MagicStreakGaeMultiplierBarAnimationConfig _animationConfig;

		// Token: 0x04002A8D RID: 10893
		[SerializeField]
		private Transform _multiplierEndPosition;

		// Token: 0x04002A8E RID: 10894
		[SerializeField]
		private Transform _multiplierStartPosition;

		// Token: 0x04002A8F RID: 10895
		[SerializeField]
		private Transform _sliderPivot;

		// Token: 0x04002A90 RID: 10896
		[SerializeField]
		private Transform _multiplierPanelPivot;

		// Token: 0x04002A91 RID: 10897
		[SerializeField]
		private Transform _tagTransform;

		// Token: 0x04002A92 RID: 10898
		[SerializeField]
		private TextMeshPro _tagMultiplierText;

		// Token: 0x04002A93 RID: 10899
		[SerializeField]
		private ParticleSystem _multiplierParticle;

		// Token: 0x04002A94 RID: 10900
		[SerializeField]
		private ParticleSystem _tagLastMultiplierParticle;

		// Token: 0x04002A95 RID: 10901
		[SerializeField]
		private ParticleSystem _tagMultiplierChangeParticle;

		// Token: 0x04002A96 RID: 10902
		[SerializeField]
		private List<TextMeshPro> _multiplierTexts;

		// Token: 0x04002A97 RID: 10903
		[SerializeField]
		private List<TextMeshPro> _goldMultiplierTexts;

		// Token: 0x04002A98 RID: 10904
		[SerializeField]
		private List<Transform> _multiplierTargetPositions;

		// Token: 0x04002A99 RID: 10905
		[SerializeField]
		private Animator _tagAnimator;

		// Token: 0x04002A9A RID: 10906
		private Sequence _multiplierChangeSequence;

		// Token: 0x04002A9B RID: 10907
		private Sequence _multiplierToggleSequence;
	}
}
