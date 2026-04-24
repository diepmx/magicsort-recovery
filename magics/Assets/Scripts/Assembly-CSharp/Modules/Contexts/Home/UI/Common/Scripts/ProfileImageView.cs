using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000704 RID: 1796
	public class ProfileImageView : MonoBehaviour
	{
		// Token: 0x060038AF RID: 14511 RVA: 0x00012CE3 File Offset: 0x00010EE3
		private void OnEnable()
		{
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x00012CE5 File Offset: 0x00010EE5
		private void OnDisable()
		{
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00012CE7 File Offset: 0x00010EE7
		private void OnProfileImageChanged(string userId, string pictureId)
		{
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x00012CE9 File Offset: 0x00010EE9
		public void ShowOthersProfileImage(string userId, string pictureId)
		{
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x00012CEB File Offset: 0x00010EEB
		public void ShowOwnProfileImage()
		{
		}

		// Token: 0x04002027 RID: 8231
		[SerializeField]
		private SpriteRenderer SpriteRenderer;

		// Token: 0x04002028 RID: 8232
		[SerializeField]
		private string _userId;

		// Token: 0x04002029 RID: 8233
		[SerializeField]
		private string _pictureId;

		// Token: 0x0400202A RID: 8234
		[SerializeField]
		private bool _isMe;
	}
}
