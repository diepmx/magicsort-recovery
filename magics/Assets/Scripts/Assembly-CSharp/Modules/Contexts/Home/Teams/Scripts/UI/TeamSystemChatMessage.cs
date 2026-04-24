using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000564 RID: 1380
	public class TeamSystemChatMessage : TeamMessageView
	{
		// Token: 0x060029B0 RID: 10672 RVA: 0x0000E07C File Offset: 0x0000C27C
		public override void SetMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x04001664 RID: 5732
		[SerializeField]
		private SpriteRenderer _messageBg;

		// Token: 0x04001665 RID: 5733
		[SerializeField]
		private TMP_Text _messageText;

		// Token: 0x04001666 RID: 5734
		[SerializeField]
		private Sprite _greenBg;

		// Token: 0x04001667 RID: 5735
		[SerializeField]
		private Sprite _blueBg;

		// Token: 0x04001668 RID: 5736
		[SerializeField]
		private Color _greenColor;

		// Token: 0x04001669 RID: 5737
		[SerializeField]
		private Color _blueColor;
	}
}
