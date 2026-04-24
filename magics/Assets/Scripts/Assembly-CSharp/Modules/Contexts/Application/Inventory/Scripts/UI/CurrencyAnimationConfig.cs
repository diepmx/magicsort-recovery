using System;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB2 RID: 2994
	[CreateAssetMenu(fileName = "CurrencyAnimationConfig", menuName = "Configs/CurrencyAnimationConfig")]
	public class CurrencyAnimationConfig : ScriptableObject
	{
		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06006771 RID: 26481 RVA: 0x0002184C File Offset: 0x0001FA4C
		public float TotalAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06006772 RID: 26482 RVA: 0x0002AB7C File Offset: 0x00028D7C
		public Vector3 APoint
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06006773 RID: 26483 RVA: 0x0002AB94 File Offset: 0x00028D94
		public Vector3 BPoint
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06006774 RID: 26484 RVA: 0x0002ABAC File Offset: 0x00028DAC
		public Vector3 CPoint
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06006775 RID: 26485 RVA: 0x0002ABC4 File Offset: 0x00028DC4
		public Vector3 DPoint
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06006776 RID: 26486 RVA: 0x0002ABDC File Offset: 0x00028DDC
		public Vector3 MiddleOffset
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06006777 RID: 26487 RVA: 0x00021853 File Offset: 0x0001FA53
		public AnimationCurve AnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x06006778 RID: 26488 RVA: 0x0002ABF4 File Offset: 0x00028DF4
		public Vector3 SpawnPoint
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x06006779 RID: 26489 RVA: 0x0002AC0C File Offset: 0x00028E0C
		public Vector2 RandomSpawnDistance
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600677A RID: 26490 RVA: 0x0002AC24 File Offset: 0x00028E24
		public MaxMin FlipAnimationSpeed
		{
			get
			{
				return default(MaxMin);
			}
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x0600677B RID: 26491 RVA: 0x00021856 File Offset: 0x0001FA56
		public float GetRandomDelayBetweenRewards
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x0600677C RID: 26492 RVA: 0x0002185D File Offset: 0x0001FA5D
		public float FadeDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x0600677D RID: 26493 RVA: 0x00021864 File Offset: 0x0001FA64
		public float SpawnScaleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x0600677E RID: 26494 RVA: 0x0002186B File Offset: 0x0001FA6B
		public bool UseTriangularWaveForSpawn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x0600677F RID: 26495 RVA: 0x0002186E File Offset: 0x0001FA6E
		public AnimationCurve SpawnScaleAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06006780 RID: 26496 RVA: 0x00021871 File Offset: 0x0001FA71
		public int Seed
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x06006781 RID: 26497 RVA: 0x00021874 File Offset: 0x0001FA74
		public int RequiredAmoutForEachCoin
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06006782 RID: 26498 RVA: 0x00021877 File Offset: 0x0001FA77
		public int MinCoinCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06006783 RID: 26499 RVA: 0x0002187A File Offset: 0x0001FA7A
		public int MaxCoinCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04003C26 RID: 15398
		[SerializeField]
		private float _totalAnimationDuration;

		// Token: 0x04003C27 RID: 15399
		[SerializeField]
		private Vector3 _APoint;

		// Token: 0x04003C28 RID: 15400
		[SerializeField]
		private Vector3 _BPoint;

		// Token: 0x04003C29 RID: 15401
		[SerializeField]
		private Vector3 _CPoint;

		// Token: 0x04003C2A RID: 15402
		[SerializeField]
		private Vector3 _DPoint;

		// Token: 0x04003C2B RID: 15403
		[SerializeField]
		private Vector3 _middleOffset;

		// Token: 0x04003C2C RID: 15404
		[SerializeField]
		private AnimationCurve _animationCurve;

		// Token: 0x04003C2D RID: 15405
		[SerializeField]
		private Vector3 _spawnPoint;

		// Token: 0x04003C2E RID: 15406
		[SerializeField]
		private Vector2 _randomSpawnDistance;

		// Token: 0x04003C2F RID: 15407
		[SerializeField]
		private bool _useTriangularWaveForSpawn;

		// Token: 0x04003C30 RID: 15408
		[SerializeField]
		private MaxMin _flipAnimationSpeed;

		// Token: 0x04003C31 RID: 15409
		[SerializeField]
		private MaxMin _delayBetweenRewards;

		// Token: 0x04003C32 RID: 15410
		[SerializeField]
		private float _fadeDuration;

		// Token: 0x04003C33 RID: 15411
		[SerializeField]
		private float _spawnScaleDuration;

		// Token: 0x04003C34 RID: 15412
		[SerializeField]
		private AnimationCurve _spawnScaleAnimationCurve;

		// Token: 0x04003C35 RID: 15413
		[SerializeField]
		private int _seed;

		// Token: 0x04003C36 RID: 15414
		[SerializeField]
		private int _requiredAmoutForEachCoin;

		// Token: 0x04003C37 RID: 15415
		[SerializeField]
		private int _minCoinCount;

		// Token: 0x04003C38 RID: 15416
		[SerializeField]
		private int _maxCoinCount;
	}
}
