using System;
using EasyButtons;
using Modules.Contexts.Home.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000565 RID: 1381
	public class TeamTextChatMessageView : TeamMessageView
	{
		// Token: 0x060029B2 RID: 10674 RVA: 0x000293F4 File Offset: 0x000275F4
		public override Vector3 GetSizeByContent(TeamsChatMessageViewModel message)
		{
			return default(Vector3);
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x0000E086 File Offset: 0x0000C286
		public override void SetMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x0000E088 File Offset: 0x0000C288
		private static string FormatTime(TimeSpan timeSpan)
		{
			return null;
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x0000E08B File Offset: 0x0000C28B
		public override void Recycle()
		{
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x0000E08D File Offset: 0x0000C28D
		[Button]
		private void SetHeight(int lineCount)
		{
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x0000E08F File Offset: 0x0000C28F
		[Button]
		public void PlayIntroAnimation(bool setDelay = false)
		{
		}

		// Token: 0x0400166A RID: 5738
		[SerializeField]
		private TMP_Text _messageText;

		// Token: 0x0400166B RID: 5739
		[SerializeField]
		private TMP_Text _timeText;

		// Token: 0x0400166C RID: 5740
		[SerializeField]
		private UserProfileView _profileView;

		// Token: 0x0400166D RID: 5741
		[SerializeField]
		private float _baseHeight;

		// Token: 0x0400166E RID: 5742
		[SerializeField]
		private float _heightPerLine;

		// Token: 0x0400166F RID: 5743
		[SerializeField]
		private float _spacing;

		// Token: 0x04001670 RID: 5744
		[SerializeField]
		private RectTransform _contentHolder;

		// Token: 0x04001671 RID: 5745
		[SerializeField]
		private SpriteRenderer _messageBg;

		// Token: 0x04001672 RID: 5746
		[SerializeField]
		private RectTransform _messageRect;

		// Token: 0x04001673 RID: 5747
		[SerializeField]
		private TeamChatTextMessageViewAnimationConfig _animConfig;

		// Token: 0x04001674 RID: 5748
		private Vector3 _size;

		// Token: 0x04001675 RID: 5749
		private TeamsChatMessageViewModel _viewModel;
	}
}
