using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.UI.Common.Scripts.PopUp
{
	// Token: 0x0200018E RID: 398
	public interface IPopUpService : IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x060009B2 RID: 2482
		Task OpenPopupAsync(PopUpArguments popUpArguments);

		// Token: 0x060009B3 RID: 2483
		Task ClosePopUpAsync();

		// Token: 0x060009B4 RID: 2484
		Task ClosePopupByNameAsync(string closePopupName);

		// Token: 0x060009B5 RID: 2485
		bool IsPopUpOpen(string popUpName);

		// Token: 0x060009B6 RID: 2486
		T GetPopUp<T>();

		// Token: 0x060009B7 RID: 2487
		void PreloadPopUps();
	}
}
