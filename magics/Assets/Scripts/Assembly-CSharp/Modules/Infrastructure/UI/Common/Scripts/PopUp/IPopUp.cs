using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.PopUp
{
	// Token: 0x0200018D RID: 397
	public interface IPopUp
	{
		// Token: 0x060009AE RID: 2478
		void Show(PopUpArguments popUpArguments);

		// Token: 0x060009AF RID: 2479
		Task ShowAsync(PopUpArguments popUpArguments);

		// Token: 0x060009B0 RID: 2480
		Task Hide();

		// Token: 0x060009B1 RID: 2481
		GameObject GetGameObject();
	}
}
