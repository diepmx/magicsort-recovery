using System;
using System.Threading.Tasks;

namespace Modules.Infrastructure.Persistence
{
	// Token: 0x020000F2 RID: 242
	public static class PersistentData
	{
		// Token: 0x0600064D RID: 1613 RVA: 0x000037E9 File Offset: 0x000019E9
		public static Task SaveAsync(string data, string directory, string fileName)
		{
			return null;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000037EC File Offset: 0x000019EC
		private static Task WriteToFileAsync(string filePath, string content)
		{
			return null;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000037EF File Offset: 0x000019EF
		public static void Save(string data, string directory, string fileName)
		{
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x000037F1 File Offset: 0x000019F1
		public static void Save(byte[] bytes, string directory, string fileName)
		{
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x000037F3 File Offset: 0x000019F3
		public static Task<string> TryLoadAsync(string directory, string fileName)
		{
			return null;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x000037F6 File Offset: 0x000019F6
		public static bool TryLoad(string directory, string fileName, out string data)
		{
			data = null;
			return false;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000037FC File Offset: 0x000019FC
		public static bool IsExist(string directory, string fileName)
		{
			return false;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000037FF File Offset: 0x000019FF
		public static bool IsInUse(string directory, string fileName)
		{
			return false;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00003802 File Offset: 0x00001A02
		public static void DeleteAll()
		{
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00003804 File Offset: 0x00001A04
		private static void RemoveFiles(string path)
		{
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00003806 File Offset: 0x00001A06
		private static void CreateDirectoryIfNotExists(string filePath)
		{
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00003808 File Offset: 0x00001A08
		private static void RemoveDirectories(string path)
		{
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0000380A File Offset: 0x00001A0A
		public static void Delete(string directory, string fileName)
		{
		}
	}
}
