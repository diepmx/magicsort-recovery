using System;
using System.IO;
using UnityEngine;

namespace SimpleFileBrowser
{
	public static class FileBrowserHelpers
	{
		private static AndroidJavaClass m_ajc;

		private static AndroidJavaObject m_context;

		private static string m_temporaryFilePath;

		private static bool? m_shouldUseSAF;

		public static AndroidJavaClass AJC => null;

		public static AndroidJavaObject Context => null;

		private static string TemporaryFilePath => null;

		public static bool ShouldUseSAF => false;

		public static bool ShouldUseSAFForPath(string path)
		{
			return false;
		}

		public static bool FileExists(string path)
		{
			return false;
		}

		public static bool DirectoryExists(string path)
		{
			return false;
		}

		public static bool IsDirectory(string path)
		{
			return false;
		}

		public static bool IsPathDescendantOfAnother(string path, string parentFolderPath)
		{
			return false;
		}

		public static string GetDirectoryName(string path)
		{
			return null;
		}

		public static FileSystemEntry[] GetEntriesInDirectory(string path, bool extractOnlyLastSuffixFromExtensions)
		{
			return null;
		}

		public static string CreateFileInDirectory(string directoryPath, string filename)
		{
			return null;
		}

		public static string CreateFolderInDirectory(string directoryPath, string folderName)
		{
			return null;
		}

		public static void WriteBytesToFile(string targetPath, byte[] bytes)
		{
		}

		public static void WriteTextToFile(string targetPath, string text)
		{
		}

		public static void AppendBytesToFile(string targetPath, byte[] bytes)
		{
		}

		public static void AppendTextToFile(string targetPath, string text)
		{
		}

		private static void AppendFileToFile(string targetPath, string sourceFileToAppend)
		{
		}

		public static byte[] ReadBytesFromFile(string sourcePath)
		{
			return null;
		}

		public static string ReadTextFromFile(string sourcePath)
		{
			return null;
		}

		public static void CopyFile(string sourcePath, string destinationPath)
		{
		}

		public static void CopyDirectory(string sourcePath, string destinationPath)
		{
		}

		private static void CopyDirectoryRecursively(DirectoryInfo sourceDirectory, string destinationPath)
		{
		}

		public static void MoveFile(string sourcePath, string destinationPath)
		{
		}

		public static void MoveDirectory(string sourcePath, string destinationPath)
		{
		}

		public static string RenameFile(string path, string newName)
		{
			return null;
		}

		public static string RenameDirectory(string path, string newName)
		{
			return null;
		}

		public static void DeleteFile(string path)
		{
		}

		public static void DeleteDirectory(string path)
		{
		}

		public static string GetFilename(string path)
		{
			return null;
		}

		public static long GetFilesize(string path)
		{
			return 0L;
		}

		public static DateTime GetLastModifiedDate(string path)
		{
			return default(DateTime);
		}
	}
}
