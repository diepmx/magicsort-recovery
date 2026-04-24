using System;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Toolbar.Scripts
{
	// Token: 0x020006E1 RID: 1761
	public class ToolbarButton : Button
	{
		// Token: 0x0600372C RID: 14124 RVA: 0x000124D7 File Offset: 0x000106D7
		public void SetToolbarModel(string text = null, RewardModel rewardModel = null)
		{
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x000124D9 File Offset: 0x000106D9
		public void OverrideToolbarContext(ToolbarContext context)
		{
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x000124DB File Offset: 0x000106DB
		public void SetToolbarAssetColor(ToolbarAssetColor color)
		{
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000124DD File Offset: 0x000106DD
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000124DF File Offset: 0x000106DF
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000124E1 File Offset: 0x000106E1
		private void OnSelectSuccessHandler()
		{
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x000124E3 File Offset: 0x000106E3
		public void OpenToolbar()
		{
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x000124E5 File Offset: 0x000106E5
		public void ToggleToolbarInteraction(bool toggle)
		{
		}

		// Token: 0x04001F0B RID: 7947
		[SerializeField]
		private Transform _toolbarSpawnPivot;

		// Token: 0x04001F0C RID: 7948
		[SerializeField]
		private Transform _toolbarUpwardsSpawnPivot;

		// Token: 0x04001F0D RID: 7949
		[SerializeField]
		private bool _downwardsToolbar;

		// Token: 0x04001F0E RID: 7950
		[SerializeField]
		private ToolbarContext _toolbarContext;

		// Token: 0x04001F0F RID: 7951
		[SerializeField]
		private ToolbarAssetColor _toolbarAssetColor;

		// Token: 0x04001F10 RID: 7952
		[SerializeField]
		private bool _changeDirectionAccordingToPosition;

		// Token: 0x04001F11 RID: 7953
		private bool _canClickToolbar;

		// Token: 0x04001F12 RID: 7954
		private ToolbarModel _toolbarModel;
	}
}
