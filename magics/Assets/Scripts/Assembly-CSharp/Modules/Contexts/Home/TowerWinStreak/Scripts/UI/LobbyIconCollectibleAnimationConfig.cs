using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000502 RID: 1282
	[CreateAssetMenu(fileName = "LobbyIconCollectibleAnimationConfig", menuName = "Configs/LobbyIconCollectibleAnimationConfig", order = 1)]
	public class LobbyIconCollectibleAnimationConfig : ScriptableObject
	{
		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x000291E4 File Offset: 0x000273E4
		public Vector3 InitialScale
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x0000CC29 File Offset: 0x0000AE29
		public float FadeInDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x0000CC30 File Offset: 0x0000AE30
		public float IdleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x000291FC File Offset: 0x000273FC
		public Vector3 JumpScale
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x0000CC37 File Offset: 0x0000AE37
		public float JumpScaleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x0000CC3E File Offset: 0x0000AE3E
		public float MoveDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x0000CC45 File Offset: 0x0000AE45
		public float LobbyIconScaleUpDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x00029214 File Offset: 0x00027414
		public Vector3 LobbyIconScaleAmount
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x0000CC4C File Offset: 0x0000AE4C
		public float LobbyIconScaleDownDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x0000CC53 File Offset: 0x0000AE53
		public AnimationCurve MoveAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x0002922C File Offset: 0x0002742C
		public Vector3 SpawnScale
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x0000CC56 File Offset: 0x0000AE56
		public float SpawnScaleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x0000CC5D File Offset: 0x0000AE5D
		public AnimationCurve SpawnScaleAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x0000CC60 File Offset: 0x0000AE60
		public AnimationCurve JumpScaleAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400142A RID: 5162
		[SerializeField]
		private Vector3 _initialScale;

		// Token: 0x0400142B RID: 5163
		[SerializeField]
		private Vector3 _spawnScale;

		// Token: 0x0400142C RID: 5164
		[SerializeField]
		private float _spawnScaleDuration;

		// Token: 0x0400142D RID: 5165
		[SerializeField]
		private AnimationCurve _spawnScaleAnimationCurve;

		// Token: 0x0400142E RID: 5166
		[SerializeField]
		private float _fadeInDuration;

		// Token: 0x0400142F RID: 5167
		[SerializeField]
		private float _idleDuration;

		// Token: 0x04001430 RID: 5168
		[SerializeField]
		private Vector3 _jumpScale;

		// Token: 0x04001431 RID: 5169
		[FormerlySerializedAs("_jumpDuration")]
		[SerializeField]
		private float _jumpScaleDuration;

		// Token: 0x04001432 RID: 5170
		[FormerlySerializedAs("_jumpAnimationCurve")]
		[SerializeField]
		private AnimationCurve _jumpScaleAnimationCurve;

		// Token: 0x04001433 RID: 5171
		[SerializeField]
		private float _moveDuration;

		// Token: 0x04001434 RID: 5172
		[SerializeField]
		private float _lobbyIconScaleUpDuration;

		// Token: 0x04001435 RID: 5173
		[SerializeField]
		private Vector3 _lobbyIconScaleAmount;

		// Token: 0x04001436 RID: 5174
		[SerializeField]
		private float _lobbyIconScaleDownDuration;

		// Token: 0x04001437 RID: 5175
		[SerializeField]
		private AnimationCurve _moveAnimationCurve;
	}
}
