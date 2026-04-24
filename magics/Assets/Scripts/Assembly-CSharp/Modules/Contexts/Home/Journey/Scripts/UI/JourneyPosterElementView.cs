using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x0200096D RID: 2413
	public class JourneyPosterElementView : JourneyElementView
	{
		// Token: 0x0600504F RID: 20559 RVA: 0x0001A289 File Offset: 0x00018489
		public override void Initialize()
		{
		}

		// Token: 0x06005050 RID: 20560 RVA: 0x0001A28B File Offset: 0x0001848B
		private void SaveInitialValues()
		{
		}

		// Token: 0x06005051 RID: 20561 RVA: 0x0001A28D File Offset: 0x0001848D
		[Button]
		private void ResetToInitialValues()
		{
		}

		// Token: 0x06005052 RID: 20562 RVA: 0x0001A28F File Offset: 0x0001848F
		public override void SetModel(IJourneyItemViewModel journeyItemViewModel)
		{
		}

		// Token: 0x06005053 RID: 20563 RVA: 0x0001A291 File Offset: 0x00018491
		private void SetModelInternal(PosterViewModel posterViewModel)
		{
		}

		// Token: 0x06005054 RID: 20564 RVA: 0x0001A293 File Offset: 0x00018493
		private void SetPoster(string id)
		{
		}

		// Token: 0x06005055 RID: 20565 RVA: 0x0001A295 File Offset: 0x00018495
		private void SetPosterSprite(GameObject poster)
		{
		}

		// Token: 0x06005056 RID: 20566 RVA: 0x0001A297 File Offset: 0x00018497
		[Button]
		public Tween PlayClaimAnimations()
		{
			return null;
		}

		// Token: 0x06005057 RID: 20567 RVA: 0x0001A29A File Offset: 0x0001849A
		private void DisableSelectControls()
		{
		}

		// Token: 0x06005058 RID: 20568 RVA: 0x0001A29C File Offset: 0x0001849C
		private void OnSelectPressed()
		{
		}

		// Token: 0x06005059 RID: 20569 RVA: 0x0001A29E File Offset: 0x0001849E
		private void LeaguePosterSelectionUpdated(bool selected)
		{
		}

		// Token: 0x0600505A RID: 20570 RVA: 0x0001A2A0 File Offset: 0x000184A0
		private void SetSelectedState()
		{
		}

		// Token: 0x0600505B RID: 20571 RVA: 0x0001A2A2 File Offset: 0x000184A2
		private void SetSelectableState()
		{
		}

		// Token: 0x0600505C RID: 20572 RVA: 0x0001A2A4 File Offset: 0x000184A4
		private string GetLevelRangeString(int startLevel, int levelRange)
		{
			return null;
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x0001A2A7 File Offset: 0x000184A7
		public void SetLocked()
		{
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x0001A2A9 File Offset: 0x000184A9
		private void SetUnlocked()
		{
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x0001A2AB File Offset: 0x000184AB
		public override void Recycle()
		{
		}

		// Token: 0x06005060 RID: 20576 RVA: 0x0001A2AD File Offset: 0x000184AD
		private void OnDestroy()
		{
		}

		// Token: 0x06005061 RID: 20577 RVA: 0x0001A2AF File Offset: 0x000184AF
		private void TryRecyclePoster()
		{
		}

		// Token: 0x06005062 RID: 20578 RVA: 0x0001A2B1 File Offset: 0x000184B1
		private string AsThumbnailId(string id)
		{
			return null;
		}

		// Token: 0x04002E28 RID: 11816
		[SerializeField]
		private TextMeshPro _titleText;

		// Token: 0x04002E29 RID: 11817
		[SerializeField]
		private TextMeshPro _levelText;

		// Token: 0x04002E2A RID: 11818
		[SerializeField]
		private SpriteRenderer _shadingBackgroundSpriteRenderer;

		// Token: 0x04002E2B RID: 11819
		[SerializeField]
		private Button _selectButton;

		// Token: 0x04002E2C RID: 11820
		[SerializeField]
		private SpriteRenderer _selectedSpriteRenderer;

		// Token: 0x04002E2D RID: 11821
		[SerializeField]
		private GameObject _posterParent;

		// Token: 0x04002E2E RID: 11822
		[SerializeField]
		private GameObject _lockParent;

		// Token: 0x04002E2F RID: 11823
		[SerializeField]
		private SpriteRenderer _lockTop;

		// Token: 0x04002E30 RID: 11824
		[SerializeField]
		private SpriteRenderer _lockBottom;

		// Token: 0x04002E31 RID: 11825
		[SerializeField]
		private ShakeableTransform _shakeableTransform;

		// Token: 0x04002E32 RID: 11826
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04002E33 RID: 11827
		private string _posterId;

		// Token: 0x04002E34 RID: 11828
		private GameObject _posterGameObject;

		// Token: 0x04002E35 RID: 11829
		private ChampionsLeagueService _championsLeagueService;

		// Token: 0x04002E36 RID: 11830
		private float _initialTrauma;

		// Token: 0x04002E37 RID: 11831
		private Vector3 _initialLockParentScale;

		// Token: 0x04002E38 RID: 11832
		private Vector3 _initialLockTopRotation;

		// Token: 0x04002E39 RID: 11833
		private Vector3 _initialLockTopPosition;

		// Token: 0x04002E3A RID: 11834
		private Vector3 _initialLockParentPosition;

		// Token: 0x04002E3B RID: 11835
		private Color _initialLockTopColor;

		// Token: 0x04002E3C RID: 11836
		private Color _initialLockBottomColor;

		// Token: 0x04002E3D RID: 11837
		private Color _initialShadingBackgroundSpriteRendererColor;

		// Token: 0x04002E3E RID: 11838
		[SerializeField]
		[Header("Lock First Scale")]
		private Vector3 _lockFirstScale;

		// Token: 0x04002E3F RID: 11839
		[SerializeField]
		private float _lockFirstScaleDuration;

		// Token: 0x04002E40 RID: 11840
		[SerializeField]
		private Ease _lockFirstScaleEase;

		// Token: 0x04002E41 RID: 11841
		[SerializeField]
		[Header("Lock Top Position")]
		private Vector3 _lockTopPosition;

		// Token: 0x04002E42 RID: 11842
		[SerializeField]
		private float _lockTopPositionDuration;

		// Token: 0x04002E43 RID: 11843
		[SerializeField]
		private Ease _lockTopPositionEase;

		// Token: 0x04002E44 RID: 11844
		[SerializeField]
		[Header("Lock Top Rotation")]
		private Vector3 _lockTopRotation;

		// Token: 0x04002E45 RID: 11845
		[SerializeField]
		private float _lockTopRotationDuration;

		// Token: 0x04002E46 RID: 11846
		[SerializeField]
		private Ease _lockTopRotationEase;

		// Token: 0x04002E47 RID: 11847
		[SerializeField]
		[Header("Lock Scale Punch")]
		private Ease _lockScalePunchEase;

		// Token: 0x04002E48 RID: 11848
		[SerializeField]
		private float _lockScalePunchDuration;

		// Token: 0x04002E49 RID: 11849
		[SerializeField]
		private Vector3 _lockScalePunchStrength;

		// Token: 0x04002E4A RID: 11850
		[SerializeField]
		[Header("Lock Fade")]
		private float _lockFadeDuration;

		// Token: 0x04002E4B RID: 11851
		[SerializeField]
		private Ease _lockFadeEase;

		// Token: 0x04002E4C RID: 11852
		[SerializeField]
		private float _lockFadeDelay;

		// Token: 0x04002E4D RID: 11853
		[SerializeField]
		[Header("Background Shading Fade")]
		private float _backgroundShadingFadeDuration;

		// Token: 0x04002E4E RID: 11854
		[SerializeField]
		private Ease _backgroundShadingFadeEase;

		// Token: 0x04002E4F RID: 11855
		[SerializeField]
		[Header("Particle System")]
		private float _particleSystemDelayAfterMainAnimation;
	}
}
