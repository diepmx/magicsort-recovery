using System.IO;

namespace SimpleFileBrowser
{
	public struct FileSystemEntry
	{
		public readonly string Path;

		public readonly string Name;

		public readonly string Extension;

		public readonly FileAttributes Attributes;

		public bool IsDirectory => false;

		public FileSystemEntry(string path, string name, string extension, bool isDirectory)
		{
			Path = null;
			Name = null;
			Extension = null;
			Attributes = default(FileAttributes);
		}

		public FileSystemEntry(FileSystemInfo fileInfo, string extension)
		{
			Path = null;
			Name = null;
			Extension = null;
			Attributes = default(FileAttributes);
		}
	}
}
