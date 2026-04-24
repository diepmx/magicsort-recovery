using System;
using Modules.Contexts.Application.Player.Scripts;
using UnityEngine;

namespace Modules.Contexts.Application.PlayIntegrity
{
	// Token: 0x02000B92 RID: 2962
	public class PlayIntegrityManager : MonoBehaviour
	{
		// Token: 0x06006548 RID: 25928 RVA: 0x00020D73 File Offset: 0x0001EF73
		public string GetToken()
		{
			return null;
		}

		// Token: 0x06006549 RID: 25929 RVA: 0x00020D76 File Offset: 0x0001EF76
		public string GetError()
		{
			return null;
		}

		// Token: 0x0600654A RID: 25930 RVA: 0x00020D79 File Offset: 0x0001EF79
		public void SetServices(PlayIntegrityRemoteService playIntegrityRemoteService, IPlayerService playerService)
		{
		}

		// Token: 0x0600654B RID: 25931 RVA: 0x00020D7B File Offset: 0x0001EF7B
		public void InitializeIntegrity()
		{
		}

		// Token: 0x0600654C RID: 25932 RVA: 0x00020D7D File Offset: 0x0001EF7D
		private static string GenerateNonce()
		{
			return null;
		}

		// Token: 0x0600654D RID: 25933 RVA: 0x00020D80 File Offset: 0x0001EF80
		private void HandleTokens(string token, string error)
		{
		}

		// Token: 0x04003B05 RID: 15109
		private bool _isStartedToInitialize;

		// Token: 0x04003B06 RID: 15110
		private string _token;

		// Token: 0x04003B07 RID: 15111
		private string _erorr;

		// Token: 0x04003B08 RID: 15112
		private string _noncePlain;

		// Token: 0x04003B09 RID: 15113
		private PlayIntegrityRemoteService _playIntegrityRemoteService;

		// Token: 0x04003B0A RID: 15114
		private IPlayerService _playerService;
	}
}
