using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Persistence
{
	// Token: 0x020000F4 RID: 244
	public class SaveLoad<T> : ISaveLoad<T> where T : new()
	{
		// Token: 0x0600065E RID: 1630 RVA: 0x0000381D File Offset: 0x00001A1D
		public SaveLoad(string modelName)
		{
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00003825 File Offset: 0x00001A25
		public string Serialize(T data)
		{
			return null;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00003828 File Offset: 0x00001A28
		public void Save(T data)
		{
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00027A6C File Offset: 0x00025C6C
		public T Load()
		{
			return default(T);
		}

		// Token: 0x04000361 RID: 865
		private string _modelName;

		// Token: 0x04000362 RID: 866
		private readonly JsonSerializerSettings _jsonSerializerSettings;
	}
}
