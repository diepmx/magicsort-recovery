using System;
using System.Threading.Tasks;

namespace Modules.Infrastructure.Persistence
{
	// Token: 0x020000F0 RID: 240
	public interface IAsyncSaveLoad<T>
	{
		// Token: 0x06000648 RID: 1608
		void Save(T data);

		// Token: 0x06000649 RID: 1609
		Task<T> Load();
	}
}
