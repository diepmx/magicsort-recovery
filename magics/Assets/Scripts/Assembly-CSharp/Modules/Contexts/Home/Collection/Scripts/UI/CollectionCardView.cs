using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A90 RID: 2704
	public class CollectionCardView : BasicView
	{
		// Token: 0x06005BD3 RID: 23507 RVA: 0x0001DFA3 File Offset: 0x0001C1A3
		public void Initialize(CollectionCardData cardData, Sprite cardIcon)
		{
		}

		// Token: 0x06005BD4 RID: 23508 RVA: 0x0001DFA5 File Offset: 0x0001C1A5
		private void InitializeLockedView(CollectionCardData cardData)
		{
		}

		// Token: 0x06005BD5 RID: 23509 RVA: 0x0001DFA7 File Offset: 0x0001C1A7
		private void InitializeUnlockedView(CollectionCardData cardData, Sprite cardIcon)
		{
		}

		// Token: 0x06005BD6 RID: 23510 RVA: 0x0001DFA9 File Offset: 0x0001C1A9
		public void SetLockedViewActive(bool isActive)
		{
		}

		// Token: 0x06005BD7 RID: 23511 RVA: 0x0001DFAB File Offset: 0x0001C1AB
		public void SetUnlockedViewActive(bool isActive)
		{
		}

		// Token: 0x06005BD8 RID: 23512 RVA: 0x0001DFAD File Offset: 0x0001C1AD
		public bool IsLocked()
		{
			return false;
		}

		// Token: 0x06005BD9 RID: 23513 RVA: 0x0001DFB0 File Offset: 0x0001C1B0
		public bool IsNew()
		{
			return false;
		}

		// Token: 0x06005BDA RID: 23514 RVA: 0x0001DFB3 File Offset: 0x0001C1B3
		public void SetExtraCardCountActive(bool isActive)
		{
		}

		// Token: 0x06005BDB RID: 23515 RVA: 0x0001DFB5 File Offset: 0x0001C1B5
		public void PlaySpawnStarClaimParticle()
		{
		}

		// Token: 0x06005BDC RID: 23516 RVA: 0x0001DFB7 File Offset: 0x0001C1B7
		public void StopSpawnStarClaimParticle()
		{
		}

		// Token: 0x06005BDD RID: 23517 RVA: 0x0001DFB9 File Offset: 0x0001C1B9
		public void PlayClaimParticle()
		{
		}

		// Token: 0x06005BDE RID: 23518 RVA: 0x0001DFBB File Offset: 0x0001C1BB
		public void StopClaimParticle()
		{
		}

		// Token: 0x06005BDF RID: 23519 RVA: 0x0001DFBD File Offset: 0x0001C1BD
		public CollectionCardData GetCardData()
		{
			return null;
		}

		// Token: 0x06005BE0 RID: 23520 RVA: 0x0001DFC0 File Offset: 0x0001C1C0
		public Button GetButton()
		{
			return null;
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06005BE1 RID: 23521 RVA: 0x0001DFC3 File Offset: 0x0001C1C3
		// (set) Token: 0x06005BE2 RID: 23522 RVA: 0x0001DFCB File Offset: 0x0001C1CB
		public override int Id { get; set; }

		// Token: 0x06005BE3 RID: 23523 RVA: 0x0001DFD4 File Offset: 0x0001C1D4
		public override void Initialize()
		{
		}

		// Token: 0x06005BE4 RID: 23524 RVA: 0x0001DFD6 File Offset: 0x0001C1D6
		public override void Recycle()
		{
		}

		// Token: 0x04003500 RID: 13568
		[SerializeField]
		private CollectionThemeVisualsConfig _visualsConfig;

		// Token: 0x04003501 RID: 13569
		[Header("Locked View")]
		[SerializeField]
		private Transform _lockedViewParent;

		// Token: 0x04003502 RID: 13570
		[SerializeField]
		private TextMeshPro _lockedCardNameText;

		// Token: 0x04003503 RID: 13571
		[SerializeField]
		private Transform[] _lockedStars;

		// Token: 0x04003504 RID: 13572
		[SerializeField]
		private Transform _lockedNormalFrame;

		// Token: 0x04003505 RID: 13573
		[SerializeField]
		private Transform _lockedGoldFrame;

		// Token: 0x04003506 RID: 13574
		[Header("Unlocked View")]
		[SerializeField]
		private Transform _unlockedViewParent;

		// Token: 0x04003507 RID: 13575
		[SerializeField]
		private TextMeshPro _unlockedCardNameText;

		// Token: 0x04003508 RID: 13576
		[SerializeField]
		private Transform _unlockedNormalFrame;

		// Token: 0x04003509 RID: 13577
		[SerializeField]
		private Transform _unlockedGoldFrame;

		// Token: 0x0400350A RID: 13578
		[SerializeField]
		private Transform[] _unlockedStars;

		// Token: 0x0400350B RID: 13579
		[SerializeField]
		private Transform _newCardBadge;

		// Token: 0x0400350C RID: 13580
		[SerializeField]
		private TextMeshPro _extraCardCountText;

		// Token: 0x0400350D RID: 13581
		[SerializeField]
		private SpriteRenderer _extraCardCountRenderer;

		// Token: 0x0400350E RID: 13582
		[SerializeField]
		private SpriteRenderer _cardIconRenderer;

		// Token: 0x0400350F RID: 13583
		[SerializeField]
		private SpriteRenderer _cardNameBackgroundRenderer;

		// Token: 0x04003510 RID: 13584
		[SerializeField]
		private Button _button;

		// Token: 0x04003511 RID: 13585
		[SerializeField]
		[Header("Pack Open Animation")]
		private ParticleSystem _cardClaimParticle;

		// Token: 0x04003512 RID: 13586
		[SerializeField]
		private ParticleSystem _spawnStarParticle;

		// Token: 0x04003513 RID: 13587
		private CollectionCardData _cardData;

		// Token: 0x04003514 RID: 13588
		private bool _isLocked;

		// Token: 0x04003515 RID: 13589
		private bool _isNew;

		// Token: 0x04003516 RID: 13590
		private CollectionService _service;
	}
}
