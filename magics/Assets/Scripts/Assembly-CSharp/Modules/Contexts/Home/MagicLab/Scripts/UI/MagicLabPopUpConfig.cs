using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000935 RID: 2357
	[CreateAssetMenu(fileName = "MagicLabPopUpConfig", menuName = "Configs/MagicLabPopUpConfig")]
	public class MagicLabPopUpConfig : ScriptableObject
	{
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06004E88 RID: 20104 RVA: 0x000199BA File Offset: 0x00017BBA
		public List<MagicLabTaskConfigsByType> MagicLabTaskIcons
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06004E89 RID: 20105 RVA: 0x000199BD File Offset: 0x00017BBD
		public float ProgressBarWidth
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06004E8A RID: 20106 RVA: 0x000199C4 File Offset: 0x00017BC4
		public Sprite ProgressBarFilledSprite
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06004E8B RID: 20107 RVA: 0x000199C7 File Offset: 0x00017BC7
		public Sprite ProgressBarNotFilledSprite
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06004E8C RID: 20108 RVA: 0x000199CA File Offset: 0x00017BCA
		public AnimationCurve CompletedTextScaleCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06004E8D RID: 20109 RVA: 0x000199CD File Offset: 0x00017BCD
		public float CompletedTextStartScale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06004E8E RID: 20110 RVA: 0x000199D4 File Offset: 0x00017BD4
		public float CompletedTextScaleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06004E8F RID: 20111 RVA: 0x000199DB File Offset: 0x00017BDB
		public float TaskColorChangeDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06004E90 RID: 20112 RVA: 0x000199E2 File Offset: 0x00017BE2
		// (set) Token: 0x06004E91 RID: 20113 RVA: 0x000199EA File Offset: 0x00017BEA
		public float ProgressBarMinFillRatio { get; private set; }

		// Token: 0x06004E92 RID: 20114 RVA: 0x000199F3 File Offset: 0x00017BF3
		public MagicLabTaskConfigsByType GetTaskConfigByType(MagicLabTaskType magicLabTaskType)
		{
			return null;
		}

		// Token: 0x04002D2F RID: 11567
		[SerializeField]
		private List<MagicLabTaskConfigsByType> _magicLabTaskIcons;

		// Token: 0x04002D30 RID: 11568
		[SerializeField]
		public float _progressBarWidth;

		// Token: 0x04002D31 RID: 11569
		[SerializeField]
		public Sprite _progressBarFilledSprite;

		// Token: 0x04002D32 RID: 11570
		[SerializeField]
		public Sprite _progressBarNotFilledSprite;

		// Token: 0x04002D33 RID: 11571
		[SerializeField]
		private AnimationCurve _completedTextScaleCurve;

		// Token: 0x04002D34 RID: 11572
		[SerializeField]
		private float _completedTextStartScale;

		// Token: 0x04002D35 RID: 11573
		[SerializeField]
		private float _completedTextScaleDuration;

		// Token: 0x04002D36 RID: 11574
		[SerializeField]
		private float _taskColorChangeDuration;

		// Token: 0x04002D38 RID: 11576
		[SerializeField]
		public Vector3Options StageTaskPopUpOptions;

		// Token: 0x04002D39 RID: 11577
		[SerializeField]
		public float SfxDelay;
	}
}
