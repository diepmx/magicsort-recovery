using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Persistence
{
	// Token: 0x020000EF RID: 239
	public class AsyncThreadedSaveLoad<T> : ISaveLoad<T> where T : new()
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x000037D8 File Offset: 0x000019D8
		public AsyncThreadedSaveLoad(string modelName)
		{
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000037E0 File Offset: 0x000019E0
		public void Save(T data)
		{
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x000037E2 File Offset: 0x000019E2
		private void CreateDirectoryIfNotExists()
		{
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00027A54 File Offset: 0x00025C54
		T ISaveLoad<T>.Load()
		{
			return default(T);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000037E4 File Offset: 0x000019E4
		public string Serialize(T data)
		{
			return null;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000037E7 File Offset: 0x000019E7
		private void WriteDataToFile(string data)
		{
		}

		// Token: 0x0400035B RID: 859
		private readonly string _modelName;

		// Token: 0x0400035C RID: 860
		private readonly JsonSerializerSettings _jsonSerializerSettings;

		// Token: 0x0400035D RID: 861
		private const string SaveFolder = "SaveData";

		// Token: 0x0400035E RID: 862
		private readonly string _filePath;

		// Token: 0x0400035F RID: 863
		private readonly string _tempFilePath;

		// Token: 0x04000360 RID: 864
		private readonly object _fileLock;
	}
}
