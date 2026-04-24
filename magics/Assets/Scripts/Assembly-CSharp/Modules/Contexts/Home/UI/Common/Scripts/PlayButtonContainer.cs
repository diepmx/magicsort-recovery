using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Difficulty;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000703 RID: 1795
	public class PlayButtonContainer : MonoBehaviour
	{
		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06003898 RID: 14488 RVA: 0x00012CAE File Offset: 0x00010EAE
		private PlayButtonAnimationConfig Anim
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x00012CB1 File Offset: 0x00010EB1
		public void Awake()
		{
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00012CB3 File Offset: 0x00010EB3
		private void OnEnable()
		{
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x00012CB5 File Offset: 0x00010EB5
		private void ConfigureViewVisibilityBasedOnDifficulty(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x00012CB7 File Offset: 0x00010EB7
		private void ActivateHard(bool isJourneyActive)
		{
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00012CB9 File Offset: 0x00010EB9
		private void ActivateSuperHard(bool isJourneyActive)
		{
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x00012CBB File Offset: 0x00010EBB
		private void ActivateRegular(bool isJourneyActive)
		{
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00012CBD File Offset: 0x00010EBD
		private void EnterLevel()
		{
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00012CBF File Offset: 0x00010EBF
		private void SetMagicBottleView()
		{
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x00012CC1 File Offset: 0x00010EC1
		public void SetChampionsLeagueCrownView()
		{
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x00012CC3 File Offset: 0x00010EC3
		public void PlayMagicBottle()
		{
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00012CC5 File Offset: 0x00010EC5
		public void StopMagicBottleParticle()
		{
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x00012CC7 File Offset: 0x00010EC7
		public void ToggleMagicBottleSprite(bool toggle)
		{
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x00029AE4 File Offset: 0x00027CE4
		public Vector3 GetMagicBottleSpritePosition()
		{
			return default(Vector3);
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x00012CC9 File Offset: 0x00010EC9
		public void OnDestroy()
		{
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00012CCB File Offset: 0x00010ECB
		public Sequence PlayLevelTextChangeAnimations(int level, LevelDifficultyType levelDifficulty, bool shouldPlayCrownAnimation)
		{
			return null;
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x00012CCE File Offset: 0x00010ECE
		public Sequence PlayCrownAnimation()
		{
			return null;
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00012CD1 File Offset: 0x00010ED1
		private void SetButton(int level, LevelDifficultyType levelDifficulty)
		{
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00012CD3 File Offset: 0x00010ED3
		public void Prepare(int level, LevelDifficultyType levelDifficulty)
		{
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x00012CD5 File Offset: 0x00010ED5
		private void SetNewText(int level)
		{
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x00012CD7 File Offset: 0x00010ED7
		public void DisableCrownStaticView()
		{
		}

		// Token: 0x04002008 RID: 8200
		[SerializeField]
		private PlayButton _button;

		// Token: 0x04002009 RID: 8201
		[SerializeField]
		private PlayButtonAnimationConfig _animationConfig;

		// Token: 0x0400200A RID: 8202
		[SerializeField]
		private DifficultySpriteConfig _difficultySpriteConfig;

		// Token: 0x0400200B RID: 8203
		[SerializeField]
		private Transform _buttonContainer;

		// Token: 0x0400200C RID: 8204
		[SerializeField]
		private SpriteRenderer _backgroundSpriteRenderer;

		// Token: 0x0400200D RID: 8205
		[SerializeField]
		private SpriteRenderer _backgroundSpriteRenderer2;

		// Token: 0x0400200E RID: 8206
		[SerializeField]
		private SpriteRenderer _frameSpriteRenderer;

		// Token: 0x0400200F RID: 8207
		[SerializeField]
		private SpriteRenderer _frameSpriteRenderer2;

		// Token: 0x04002010 RID: 8208
		[SerializeField]
		private GameObject _tag;

		// Token: 0x04002011 RID: 8209
		[SerializeField]
		private SpriteRenderer _tagRenderer;

		// Token: 0x04002012 RID: 8210
		[SerializeField]
		private Transform _tagPivot;

		// Token: 0x04002013 RID: 8211
		[SerializeField]
		private GameObject _hardLabelArea;

		// Token: 0x04002014 RID: 8212
		[SerializeField]
		private GameObject _superHardLabelArea;

		// Token: 0x04002015 RID: 8213
		[SerializeField]
		private TextMeshPro _text;

		// Token: 0x04002016 RID: 8214
		[SerializeField]
		private TextMeshPro _newText;

		// Token: 0x04002017 RID: 8215
		[SerializeField]
		private SpriteRenderer _magicBottleSprite;

		// Token: 0x04002018 RID: 8216
		[SerializeField]
		private ParticleSystem _magicBottleParticleSystem;

		// Token: 0x04002019 RID: 8217
		[SerializeField]
		private ParticleSystem _magicBottleLoopedParticleSystem;

		// Token: 0x0400201A RID: 8218
		[SerializeField]
		private ParticleSystem _hitParticles;

		// Token: 0x0400201B RID: 8219
		[SerializeField]
		private ParticleSystem _loadParticles;

		// Token: 0x0400201C RID: 8220
		[SerializeField]
		private ParticleSystem _tagHitParticles;

		// Token: 0x0400201D RID: 8221
		[SerializeField]
		private ParticleSystem _tagMetalHitParticles;

		// Token: 0x0400201E RID: 8222
		[SerializeField]
		private Animation _championsLeagueCrownAnimation;

		// Token: 0x0400201F RID: 8223
		[SerializeField]
		private GameObject _championsLeagueAnimationRoot;

		// Token: 0x04002020 RID: 8224
		[SerializeField]
		private ParticleSystem _championsLeagueCrownParticle;

		// Token: 0x04002021 RID: 8225
		[SerializeField]
		private ParticleSystem _championsLeagueCrownPlayButtonParticle;

		// Token: 0x04002022 RID: 8226
		[SerializeField]
		private Transform _championsLeagueCrownScaleTemp;

		// Token: 0x04002023 RID: 8227
		[SerializeField]
		private GameObject _championsLeagueCrownStaticGameObject;

		// Token: 0x04002024 RID: 8228
		private float _initialPosition;

		// Token: 0x04002025 RID: 8229
		private bool _isPlaying;

		// Token: 0x04002026 RID: 8230
		public static int inc;
	}
}
