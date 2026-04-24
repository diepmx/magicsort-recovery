using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000939 RID: 2361
	public class MagicLabTaskView : MonoBehaviour
	{
		// Token: 0x06004EA6 RID: 20134 RVA: 0x00019A39 File Offset: 0x00017C39
		public void Initialize(MagicLabTaskViewModel magicLabTaskViewModel)
		{
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x00019A3B File Offset: 0x00017C3B
		public void PreStageCompleteAnimation()
		{
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x00019A3D File Offset: 0x00017C3D
		public void PreTaskCompleteAnimation()
		{
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x00019A3F File Offset: 0x00017C3F
		[Button]
		public Sequence PlayTaskCompleteAnimation()
		{
			return null;
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x00019A42 File Offset: 0x00017C42
		public void CloseCap()
		{
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x00019A44 File Offset: 0x00017C44
		public void PlayBottlePour(int index)
		{
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x00019A46 File Offset: 0x00017C46
		public void PreGreenTickAnimation()
		{
		}

		// Token: 0x06004EAD RID: 20141 RVA: 0x00019A48 File Offset: 0x00017C48
		public Tween PlayGreenTick()
		{
			return null;
		}

		// Token: 0x06004EAE RID: 20142 RVA: 0x00019A4B File Offset: 0x00017C4B
		public void ShowInfoTextOnCompletedTask()
		{
		}

		// Token: 0x06004EAF RID: 20143 RVA: 0x00019A4D File Offset: 0x00017C4D
		public void Dispose()
		{
		}

		// Token: 0x06004EB0 RID: 20144 RVA: 0x00019A4F File Offset: 0x00017C4F
		public void ResetBottle()
		{
		}

		// Token: 0x04002D4B RID: 11595
		private MagicLabTaskType _magicLabTaskType;

		// Token: 0x04002D4C RID: 11596
		[SerializeField]
		private TextMeshPro _taskInformationText;

		// Token: 0x04002D4D RID: 11597
		[SerializeField]
		private TextMeshPro _taskInformationTextCompleted;

		// Token: 0x04002D4E RID: 11598
		[SerializeField]
		private TextMeshPro _completedHeaderText;

		// Token: 0x04002D4F RID: 11599
		[SerializeField]
		private MagicLabProgressBar _magicLabProgressBar;

		// Token: 0x04002D50 RID: 11600
		[SerializeField]
		private SpriteRenderer _taskSpriteRenderer;

		// Token: 0x04002D51 RID: 11601
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04002D52 RID: 11602
		[SerializeField]
		private Button _infoTextButton;

		// Token: 0x04002D53 RID: 11603
		[SerializeField]
		private MagicLabPopUpConfig _magicLabPopUpConfig;

		// Token: 0x04002D54 RID: 11604
		[SerializeField]
		private MagicLabBottleView _magicLabBottleView;

		// Token: 0x04002D55 RID: 11605
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04002D56 RID: 11606
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x04002D57 RID: 11607
		[SerializeField]
		private SpriteRenderer _rightBackground;

		// Token: 0x04002D58 RID: 11608
		[SerializeField]
		private SpriteRenderer _greenTick;

		// Token: 0x04002D59 RID: 11609
		private bool _isStageOfTaskComplete;

		// Token: 0x04002D5A RID: 11610
		private bool _infoTextVisible;
	}
}
