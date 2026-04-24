using System;

namespace Modules.Infrastructure.Persistence
{
	// Token: 0x020000F1 RID: 241
	public interface ISaveLoad<T>
	{
		// Token: 0x0600064A RID: 1610
		void Save(T data);

		// Token: 0x0600064B RID: 1611
		T Load();

		// Token: 0x0600064C RID: 1612
		string Serialize(T data);
	}
}
