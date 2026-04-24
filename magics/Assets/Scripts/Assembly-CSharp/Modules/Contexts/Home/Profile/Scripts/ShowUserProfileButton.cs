using System;
using Modules.Contexts.Home.Profile.Commands;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000747 RID: 1863
	public class ShowUserProfileButton : MonoBehaviour
	{
		// Token: 0x06003A6E RID: 14958 RVA: 0x000133F6 File Offset: 0x000115F6
		public void Initialize(string publicId)
		{
		}

		// Token: 0x06003A6F RID: 14959 RVA: 0x000133F8 File Offset: 0x000115F8
		public void Dispose()
		{
		}

		// Token: 0x06003A70 RID: 14960 RVA: 0x000133FA File Offset: 0x000115FA
		private void OnDestroy()
		{
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x000133FC File Offset: 0x000115FC
		private void OnButtonSelected()
		{
		}

		// Token: 0x04002186 RID: 8582
		[SerializeField]
		private Button _button;

		// Token: 0x04002187 RID: 8583
		[SerializeField]
		private bool _canAddFriend;

		// Token: 0x04002188 RID: 8584
		[SerializeField]
		private ShowProfileCommandSource _commandSource;

		// Token: 0x04002189 RID: 8585
		private string _publicId;
	}
}
