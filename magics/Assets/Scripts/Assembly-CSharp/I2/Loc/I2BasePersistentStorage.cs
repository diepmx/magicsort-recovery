using System;

namespace I2.Loc
{
	// Token: 0x02000C34 RID: 3124
	public abstract class I2BasePersistentStorage
	{
		// Token: 0x06006DF5 RID: 28149 RVA: 0x0002351A File Offset: 0x0002171A
		public virtual void SetSetting_String(string key, string value)
		{
		}

		// Token: 0x06006DF6 RID: 28150 RVA: 0x0002351C File Offset: 0x0002171C
		public virtual string GetSetting_String(string key, string defaultValue)
		{
			return null;
		}

		// Token: 0x06006DF7 RID: 28151 RVA: 0x0002351F File Offset: 0x0002171F
		public virtual void DeleteSetting(string key)
		{
		}

		// Token: 0x06006DF8 RID: 28152 RVA: 0x00023521 File Offset: 0x00021721
		public virtual void ForceSaveSettings()
		{
		}

		// Token: 0x06006DF9 RID: 28153 RVA: 0x00023523 File Offset: 0x00021723
		public virtual bool HasSetting(string key)
		{
			return false;
		}

		// Token: 0x06006DFA RID: 28154 RVA: 0x00023526 File Offset: 0x00021726
		public virtual bool CanAccessFiles()
		{
			return false;
		}

		// Token: 0x06006DFB RID: 28155 RVA: 0x00023529 File Offset: 0x00021729
		private string UpdateFilename(PersistentStorage.eFileType fileType, string fileName)
		{
			return null;
		}

		// Token: 0x06006DFC RID: 28156 RVA: 0x0002352C File Offset: 0x0002172C
		public virtual bool SaveFile(PersistentStorage.eFileType fileType, string fileName, string data, bool logExceptions = true)
		{
			return false;
		}

		// Token: 0x06006DFD RID: 28157 RVA: 0x0002352F File Offset: 0x0002172F
		public virtual string LoadFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			return null;
		}

		// Token: 0x06006DFE RID: 28158 RVA: 0x00023532 File Offset: 0x00021732
		public virtual bool DeleteFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			return false;
		}

		// Token: 0x06006DFF RID: 28159 RVA: 0x00023535 File Offset: 0x00021735
		public virtual bool HasFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			return false;
		}
	}
}
