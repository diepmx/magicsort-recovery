using System;
using Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200055A RID: 1370
	public class TeamChatInputController : MonoBehaviour
	{
		// Token: 0x06002960 RID: 10592 RVA: 0x0000DF8E File Offset: 0x0000C18E
		public void Initialize()
		{
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x0000DF90 File Offset: 0x0000C190
		public void Dispose()
		{
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x0000DF92 File Offset: 0x0000C192
		private void RegisterToKeyboardService()
		{
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x0000DF94 File Offset: 0x0000C194
		private void UnregisterFromKeyboardService()
		{
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x0000DF96 File Offset: 0x0000C196
		private void OnInputChanged(string inputText)
		{
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x0000DF98 File Offset: 0x0000C198
		private void OnInputSubmitted(string inputText)
		{
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x0000DF9A File Offset: 0x0000C19A
		private void OnInputCanceled(string lastInput)
		{
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x0000DF9C File Offset: 0x0000C19C
		public void Activate()
		{
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0000DF9E File Offset: 0x0000C19E
		private void SendMessage()
		{
		}

		// Token: 0x04001628 RID: 5672
		[SerializeField]
		private TMP_SpriteAsset _emojiAsset;

		// Token: 0x04001629 RID: 5673
		[SerializeField]
		private TMP_FontAsset[] _fontAsset;

		// Token: 0x0400162A RID: 5674
		private string _message;

		// Token: 0x0400162B RID: 5675
		private TeamsService _teamsService;

		// Token: 0x0400162C RID: 5676
		private TeamChatService _chatService;

		// Token: 0x0400162D RID: 5677
		private KeyboardService _keyboardService;
	}
}
