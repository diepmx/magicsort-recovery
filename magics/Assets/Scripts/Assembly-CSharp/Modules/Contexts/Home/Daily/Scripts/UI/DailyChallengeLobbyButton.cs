using System;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B2A RID: 2858
	public class DailyChallengeLobbyButton : MonoBehaviour
	{
		// Token: 0x060062AB RID: 25259 RVA: 0x00020304 File Offset: 0x0001E504
		private void Awake()
		{
		}

		// Token: 0x060062AC RID: 25260 RVA: 0x00020306 File Offset: 0x0001E506
		private void OnDestroy()
		{
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x00020308 File Offset: 0x0001E508
		private void OnButtonSelected()
		{
		}

		// Token: 0x060062AE RID: 25262 RVA: 0x0002030A File Offset: 0x0001E50A
		private void SwipeToPage(PageType pageType)
		{
		}

		// Token: 0x060062AF RID: 25263 RVA: 0x0002030C File Offset: 0x0001E50C
		private void UpdateView()
		{
		}

		// Token: 0x040038E6 RID: 14566
		[SerializeField]
		private Button _button;

		// Token: 0x040038E7 RID: 14567
		[SerializeField]
		private GameObject _container;

		// Token: 0x040038E8 RID: 14568
		[SerializeField]
		private TMP_Text _totalProgressText;

		// Token: 0x040038E9 RID: 14569
		private DailyService _dailyService;
	}
}
