using System;
using Modules.Infrastructure.UI.Common.Scripts.Touch;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000333 RID: 819
	public interface IInputSystem : ITouchable
	{
		// Token: 0x06000F83 RID: 3971
		void Activate();

		// Token: 0x06000F84 RID: 3972
		void Deactivate();
	}
}
