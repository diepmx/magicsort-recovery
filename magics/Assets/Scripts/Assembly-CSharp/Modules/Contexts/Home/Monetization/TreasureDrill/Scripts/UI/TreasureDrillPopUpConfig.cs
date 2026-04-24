using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A6 RID: 1958
	[CreateAssetMenu(fileName = "TreasureDrillPopUpConfig", menuName = "Configs/TreasureDrillPopUpConfig")]
	public class TreasureDrillPopUpConfig : ScriptableObject
	{
		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06003E3D RID: 15933 RVA: 0x000147CF File Offset: 0x000129CF
		public List<TreasureDrillTaskConfigsByType> TreasureDrillTaskIcons
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06003E3E RID: 15934 RVA: 0x000147D2 File Offset: 0x000129D2
		public float ProgressBarWidth
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06003E3F RID: 15935 RVA: 0x000147D9 File Offset: 0x000129D9
		public Sprite ProgressBarFilledSprite
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06003E40 RID: 15936 RVA: 0x000147DC File Offset: 0x000129DC
		public Sprite ProgressBarNotFilledSprite
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06003E41 RID: 15937 RVA: 0x000147DF File Offset: 0x000129DF
		// (set) Token: 0x06003E42 RID: 15938 RVA: 0x000147E7 File Offset: 0x000129E7
		public float ProgressBarMinFillRatio { get; private set; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06003E43 RID: 15939 RVA: 0x000147F0 File Offset: 0x000129F0
		// (set) Token: 0x06003E44 RID: 15940 RVA: 0x000147F8 File Offset: 0x000129F8
		public Vector2 ProgressBarMinMaxFillValue { get; private set; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06003E45 RID: 15941 RVA: 0x00014801 File Offset: 0x00012A01
		// (set) Token: 0x06003E46 RID: 15942 RVA: 0x00014809 File Offset: 0x00012A09
		public float ProgressBarMaxFillValueForFullFill { get; private set; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06003E47 RID: 15943 RVA: 0x00014812 File Offset: 0x00012A12
		public float CompletedTextStartScale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06003E48 RID: 15944 RVA: 0x00014819 File Offset: 0x00012A19
		public float CompletedTextScaleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06003E49 RID: 15945 RVA: 0x00014820 File Offset: 0x00012A20
		public AnimationCurve CompletedTextScaleCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x00014823 File Offset: 0x00012A23
		public TreasureDrillTaskConfigsByType GetTaskConfigByType(TreasureDrillTaskType treasureDrillTaskType)
		{
			return null;
		}

		// Token: 0x04002383 RID: 9091
		[SerializeField]
		private List<TreasureDrillTaskConfigsByType> _treasureDrillTaskIcons;

		// Token: 0x04002384 RID: 9092
		[SerializeField]
		public float _progressBarWidth;

		// Token: 0x04002385 RID: 9093
		[SerializeField]
		public Sprite _progressBarFilledSprite;

		// Token: 0x04002386 RID: 9094
		[SerializeField]
		public Sprite _progressBarNotFilledSprite;

		// Token: 0x0400238A RID: 9098
		[SerializeField]
		private float _completedTextStartScale;

		// Token: 0x0400238B RID: 9099
		[SerializeField]
		private float _completedTextScaleDuration;

		// Token: 0x0400238C RID: 9100
		[SerializeField]
		private AnimationCurve _completedTextScaleCurve;
	}
}
