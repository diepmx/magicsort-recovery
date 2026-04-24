using System;
using UnityEngine;

namespace Tests
{
	// Token: 0x02000037 RID: 55
	[CreateAssetMenu(fileName = "EclipseAnimationConfig", menuName = "Configs/EclipseAnimationConfig")]
	public class EclipseAnimationConfig : ScriptableObject
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002457 File Offset: 0x00000657
		public float Speed
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000245E File Offset: 0x0000065E
		public float AboveWaveLength
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00002465 File Offset: 0x00000665
		public float AboveWaveHeightStart
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000246C File Offset: 0x0000066C
		public float AboveWaveHeightEnd
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00002473 File Offset: 0x00000673
		public float AboveWaveDirectionX
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000247A File Offset: 0x0000067A
		public float AboveWaveDirectionY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002481 File Offset: 0x00000681
		public float BelowWaveLength
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00002488 File Offset: 0x00000688
		public float BelowWaveHeightStart
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000248F File Offset: 0x0000068F
		public float BelowWaveHeightEnd
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00002496 File Offset: 0x00000696
		public float BelowWaveDirectionX
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000249D File Offset: 0x0000069D
		public float BelowWaveDirectionY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000024A4 File Offset: 0x000006A4
		public float TransitionEndDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000024AB File Offset: 0x000006AB
		public float TransitionEndDurationDecreased
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000024B2 File Offset: 0x000006B2
		public float TransitionStartDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000024B9 File Offset: 0x000006B9
		public float BelowWaveCustomTime
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000110 RID: 272 RVA: 0x000024C0 File Offset: 0x000006C0
		public float BelowAditionalWaveHeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000024C7 File Offset: 0x000006C7
		public float CustomFirstHalfDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000024CE File Offset: 0x000006CE
		public float CustomSecondHalfDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0400011E RID: 286
		[SerializeField]
		private float _speed;

		// Token: 0x0400011F RID: 287
		[SerializeField]
		private float _transitionStartDuration;

		// Token: 0x04000120 RID: 288
		[SerializeField]
		private float _transitionEndEndDuration;

		// Token: 0x04000121 RID: 289
		[SerializeField]
		private float _transitionEndDurationDecreased;

		// Token: 0x04000122 RID: 290
		[SerializeField]
		private float _aboveWaveLength;

		// Token: 0x04000123 RID: 291
		[SerializeField]
		private float _aboveWaveHeightStart;

		// Token: 0x04000124 RID: 292
		[SerializeField]
		private float _aboveWaveHeightEnd;

		// Token: 0x04000125 RID: 293
		[SerializeField]
		private float _aboveWaveDirectionX;

		// Token: 0x04000126 RID: 294
		[SerializeField]
		private float _aboveWaveDirectionY;

		// Token: 0x04000127 RID: 295
		[SerializeField]
		private float _belowWaveLength;

		// Token: 0x04000128 RID: 296
		[SerializeField]
		private float _belowWaveHeightStart;

		// Token: 0x04000129 RID: 297
		[SerializeField]
		private float _belowWaveHeightEnd;

		// Token: 0x0400012A RID: 298
		[SerializeField]
		private float _belowWaveDirectionX;

		// Token: 0x0400012B RID: 299
		[SerializeField]
		private float _belowWaveDirectionY;

		// Token: 0x0400012C RID: 300
		[SerializeField]
		private float _belowWaveCustomTime;

		// Token: 0x0400012D RID: 301
		[SerializeField]
		private float _belowAditionalWaveHeight;

		// Token: 0x0400012E RID: 302
		[SerializeField]
		private float _customFirstHalfDuration;

		// Token: 0x0400012F RID: 303
		[SerializeField]
		private float _customSecondHalfDuration;
	}
}
