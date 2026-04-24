using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB6 RID: 2998
	public class CurrencyRewardTarget : MonoBehaviour
	{
		// Token: 0x060067AF RID: 26543 RVA: 0x0002197C File Offset: 0x0001FB7C
		public void Awake()
		{
		}

		// Token: 0x060067B0 RID: 26544 RVA: 0x0002197E File Offset: 0x0001FB7E
		public void OnDestroy()
		{
		}

		// Token: 0x060067B1 RID: 26545 RVA: 0x00021980 File Offset: 0x0001FB80
		public void OnCurrencyArrived()
		{
		}

		// Token: 0x04003C51 RID: 15441
		[SerializeField]
		private ParticleSystem _onCurrencyArrivedParticleSystem;

		// Token: 0x04003C52 RID: 15442
		[SerializeField]
		private AnimationCurve _scaleAnimationCurve;

		// Token: 0x04003C53 RID: 15443
		[SerializeField]
		private float _scaleAmount;

		// Token: 0x04003C54 RID: 15444
		[SerializeField]
		private AnimationCurve _punchScaleCurve;

		// Token: 0x04003C55 RID: 15445
		[SerializeField]
		private Vector3 _punchScaleAmount;

		// Token: 0x04003C56 RID: 15446
		[SerializeField]
		private float _punchScaleDuration;

		// Token: 0x04003C57 RID: 15447
		[SerializeField]
		private int _scaleVibrato;

		// Token: 0x04003C58 RID: 15448
		public GameObject CurrencyImage;

		// Token: 0x04003C59 RID: 15449
		[SerializeField]
		private CurrencyType _currencyType;

		// Token: 0x04003C5A RID: 15450
		private Tween _punchScaleTween;

		// Token: 0x04003C5B RID: 15451
		[SerializeField]
		private CurrencyDisplayerController _currencyDisplayerController;
	}
}
