using System;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004DC RID: 1244
	public class LeaderboardElementNameView : MonoBehaviour
	{
		// Token: 0x060023FA RID: 9210 RVA: 0x0000C248 File Offset: 0x0000A448
		[Button]
		public void SetName(string nickName, bool isMe)
		{
		}

		// Token: 0x04001335 RID: 4917
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x04001336 RID: 4918
		[SerializeField]
		private int _maxNameLength;

		// Token: 0x04001337 RID: 4919
		[SerializeField]
		private string _truncationIndicator;
	}
}
