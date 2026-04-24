using System;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards
{
	// Token: 0x02000A34 RID: 2612
	public class DuckFestivalRewardsSwipeController : MonoBehaviour
	{
		// Token: 0x06005896 RID: 22678 RVA: 0x0001D06C File Offset: 0x0001B26C
		public void Initialize()
		{
		}

		// Token: 0x06005897 RID: 22679 RVA: 0x0001D06E File Offset: 0x0001B26E
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x06005898 RID: 22680 RVA: 0x0001D070 File Offset: 0x0001B270
		[Button]
		public void MoveToTween(int index, float duration)
		{
		}

		// Token: 0x06005899 RID: 22681 RVA: 0x0001D072 File Offset: 0x0001B272
		public void Dispose()
		{
		}

		// Token: 0x040032CA RID: 13002
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040032CB RID: 13003
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040032CC RID: 13004
		[SerializeField]
		private DuckFestivalRewardsViewAdapter _viewAdapter;

		// Token: 0x040032CD RID: 13005
		private Vector3 _userViewWorldPosition;
	}
}
