using System;
using System.Collections.Generic;
using Modules.Contexts.Home.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A40 RID: 2624
	public class DuckFestivalLeaderboardFramesController : MonoBehaviour
	{
		// Token: 0x06005906 RID: 22790 RVA: 0x0001D225 File Offset: 0x0001B425
		public void Initialize(List<DuckFestivalLeaderboardViewModel> viewModels)
		{
		}

		// Token: 0x04003326 RID: 13094
		[SerializeField]
		private ProfileImageView _profile1;

		// Token: 0x04003327 RID: 13095
		[SerializeField]
		private ProfileImageView _profile2;

		// Token: 0x04003328 RID: 13096
		[SerializeField]
		private ProfileImageView _profile3;

		// Token: 0x04003329 RID: 13097
		[SerializeField]
		private TextMeshPro _name1;

		// Token: 0x0400332A RID: 13098
		[SerializeField]
		private TextMeshPro _name2;

		// Token: 0x0400332B RID: 13099
		[SerializeField]
		private TextMeshPro _name3;
	}
}
