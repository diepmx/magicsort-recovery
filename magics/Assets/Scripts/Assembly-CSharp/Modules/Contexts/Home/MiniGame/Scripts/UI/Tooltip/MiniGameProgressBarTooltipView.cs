using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI.Tooltip
{
	// Token: 0x02000853 RID: 2131
	public class MiniGameProgressBarTooltipView : MonoBehaviour
	{
		// Token: 0x060044D1 RID: 17617 RVA: 0x00016A58 File Offset: 0x00014C58
		public void Initialize(MiniGameViewModel viewModel)
		{
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x00016A5A File Offset: 0x00014C5A
		public void Show()
		{
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x00016A5C File Offset: 0x00014C5C
		public void Hide()
		{
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x00016A5E File Offset: 0x00014C5E
		private void OnHideButtonSelectSuccess()
		{
		}

		// Token: 0x060044D5 RID: 17621 RVA: 0x00016A60 File Offset: 0x00014C60
		private void OnShowButtonSelectSuccess()
		{
		}

		// Token: 0x060044D6 RID: 17622 RVA: 0x00016A62 File Offset: 0x00014C62
		private void PlayAnimation()
		{
		}

		// Token: 0x060044D7 RID: 17623 RVA: 0x00016A64 File Offset: 0x00014C64
		public void UpdateViewModel(MiniGameViewModel viewModel)
		{
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x00016A66 File Offset: 0x00014C66
		public void Dispose()
		{
		}

		// Token: 0x04002753 RID: 10067
		[SerializeField]
		private Button _showButton;

		// Token: 0x04002754 RID: 10068
		[SerializeField]
		private Button _hideButton;

		// Token: 0x04002755 RID: 10069
		[SerializeField]
		private Transform _parent;

		// Token: 0x04002756 RID: 10070
		[SerializeField]
		private ToolbarConfig _toolbarConfig;

		// Token: 0x04002757 RID: 10071
		[SerializeField]
		private MiniGameTooltipSwipeController _swipeController;

		// Token: 0x04002758 RID: 10072
		private Tween _toolbarOpeningTween;
	}
}
