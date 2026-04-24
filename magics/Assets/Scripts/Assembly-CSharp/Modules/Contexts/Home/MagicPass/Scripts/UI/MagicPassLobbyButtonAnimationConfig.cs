using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000900 RID: 2304
	[CreateAssetMenu(fileName = "MagicPassLobbyButtonAnimationConfig", menuName = "Configs/MagicPassLobbyButtonAnimationConfig", order = 1)]
	public class MagicPassLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06004C53 RID: 19539 RVA: 0x00018EEC File Offset: 0x000170EC
		public float CircleProgressBarAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06004C54 RID: 19540 RVA: 0x00018EF3 File Offset: 0x000170F3
		public AnimationCurve CircleProgressBarAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06004C55 RID: 19541 RVA: 0x00018EF6 File Offset: 0x000170F6
		public float CircleProgressBarAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06004C56 RID: 19542 RVA: 0x00018EFD File Offset: 0x000170FD
		public float DelayBetweenKeys
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06004C57 RID: 19543 RVA: 0x00018F04 File Offset: 0x00017104
		// (set) Token: 0x06004C58 RID: 19544 RVA: 0x00018F0C File Offset: 0x0001710C
		public Vector3 PunchRotation { get; private set; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06004C59 RID: 19545 RVA: 0x00018F15 File Offset: 0x00017115
		// (set) Token: 0x06004C5A RID: 19546 RVA: 0x00018F1D File Offset: 0x0001711D
		public float PunchDelay { get; private set; }

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06004C5B RID: 19547 RVA: 0x00018F26 File Offset: 0x00017126
		// (set) Token: 0x06004C5C RID: 19548 RVA: 0x00018F2E File Offset: 0x0001712E
		public float PunchDuration { get; private set; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06004C5D RID: 19549 RVA: 0x00018F37 File Offset: 0x00017137
		// (set) Token: 0x06004C5E RID: 19550 RVA: 0x00018F3F File Offset: 0x0001713F
		public int PunchVibration { get; private set; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06004C5F RID: 19551 RVA: 0x00018F48 File Offset: 0x00017148
		// (set) Token: 0x06004C60 RID: 19552 RVA: 0x00018F50 File Offset: 0x00017150
		public float PunchElasticity { get; private set; }

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x00018F59 File Offset: 0x00017159
		// (set) Token: 0x06004C62 RID: 19554 RVA: 0x00018F61 File Offset: 0x00017161
		public AnimationCurve PunchCurve { get; private set; }

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06004C63 RID: 19555 RVA: 0x00018F6A File Offset: 0x0001716A
		// (set) Token: 0x06004C64 RID: 19556 RVA: 0x00018F72 File Offset: 0x00017172
		public Vector3 SitPosition { get; private set; }

		// Token: 0x04002BD2 RID: 11218
		[SerializeField]
		private float _circleProgressBarAnimationDuration;

		// Token: 0x04002BD3 RID: 11219
		[SerializeField]
		private AnimationCurve _circleProgressBarAnimationCurve;

		// Token: 0x04002BD4 RID: 11220
		[SerializeField]
		private float _circleProgressBarAnimationDelay;

		// Token: 0x04002BD5 RID: 11221
		[SerializeField]
		private float _delayBetweenKeys;

		// Token: 0x04002BDD RID: 11229
		public float CollectedKeyCountFadeInDuration;

		// Token: 0x04002BDE RID: 11230
		public float CollectedKeyCountFadeOutDuration;

		// Token: 0x04002BDF RID: 11231
		public float CollectedKeyCountDisableDuration;

		// Token: 0x04002BE0 RID: 11232
		public float CollectedKeyCountMoveAmount;

		// Token: 0x04002BE1 RID: 11233
		public AnimationCurve CollectedKeyCountMoveCurve;

		// Token: 0x04002BE2 RID: 11234
		public AnimationCurve CollectedKeyCountFadeOutCurve;
	}
}
