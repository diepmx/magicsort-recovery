using System;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BF3 RID: 3059
	public interface IEventSender
	{
		// Token: 0x06006B3B RID: 27451
		void SendEvent(Event eventToSend);

		// Token: 0x06006B3C RID: 27452
		void SendEventWithoutExtraParameter(Event eventToSend);
	}
}
