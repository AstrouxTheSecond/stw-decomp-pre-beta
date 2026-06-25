using System;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Exposes static methods for creating, moving, and enumerating through directories and subdirectories. This class cannot be inherited.</summary>
	// Token: 0x02000273 RID: 627
	[Token(Token = "0x2000273")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Directory
	{
		/// <summary>Returns the names of files (including their paths) in the specified directory.</summary>
		/// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
		/// <returns>An array of the full names (including paths) for the files in the specified directory, or an empty array if no files are found.</returns>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> is a file name.  
		/// -or-  
		/// A network error has occurred.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is not found or is invalid (for example, it is on an unmapped drive).</exception>
		// Token: 0x06001617 RID: 5655 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001617")]
		[Address(RVA = "0x7E8600", Offset = "0x7E7A00", VA = "0x107E8600")]
		public static string[] GetFiles(string path)
		{
			return null;
		}

		/// <summary>Returns the names of files (including their paths) that match the specified search pattern in the specified directory, using a value to determine whether to search subdirectories.</summary>
		/// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
		/// <param name="searchPattern">The search string to match against the names of files in <paramref name="path" />.  This parameter can contain a combination of valid literal path and wildcard (* and ?) characters, but it doesn't support regular expressions.</param>
		/// <param name="searchOption">One of the enumeration values that specifies whether the search operation should include all subdirectories or only the current directory.</param>
		/// <returns>An array of the full names (including paths) for the files in the specified directory that match the specified search pattern and option, or an empty array if no files are found.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters with the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.  
		/// -or-  
		/// <paramref name="searchPattern" /> does not contain a valid pattern.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> or <paramref name="searchpattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="searchOption" /> is not a valid <see cref="T:System.IO.SearchOption" /> value.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is not found or is invalid (for example, it is on an unmapped drive).</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> is a file name.  
		/// -or-  
		/// A network error has occurred.</exception>
		// Token: 0x06001618 RID: 5656 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001618")]
		[Address(RVA = "0x7E8520", Offset = "0x7E7920", VA = "0x107E8520")]
		public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001619")]
		[Address(RVA = "0x7E8830", Offset = "0x7E7C30", VA = "0x107E8830")]
		private static string[] InternalGetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		/// <summary>Returns the names of subdirectories (including their paths) in the specified directory.</summary>
		/// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
		/// <returns>An array of the full names (including paths) of subdirectories in the specified path, or an empty array if no directories are found.</returns>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> is a file name.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
		// Token: 0x0600161A RID: 5658 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600161A")]
		[Address(RVA = "0x7E84A0", Offset = "0x7E78A0", VA = "0x107E84A0")]
		public static string[] GetDirectories(string path)
		{
			return null;
		}

		/// <summary>Returns the names of subdirectories (including their paths) that match the specified search pattern in the specified directory.</summary>
		/// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
		/// <param name="searchPattern">The search string to match against the names of subdirectories in <paramref name="path" />. This parameter can contain a combination of valid literal and wildcard characters, but it doesn't support regular expressions.</param>
		/// <returns>An array of the full names (including paths) of the subdirectories that match the search pattern in the specified directory, or an empty array if no directories are found.</returns>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using <see cref="M:System.IO.Path.GetInvalidPathChars" />.  
		/// -or-  
		/// <paramref name="searchPattern" /> doesn't contain a valid pattern.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> or <paramref name="searchPattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> is a file name.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
		// Token: 0x0600161B RID: 5659 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600161B")]
		[Address(RVA = "0x7E8410", Offset = "0x7E7810", VA = "0x107E8410")]
		public static string[] GetDirectories(string path, string searchPattern)
		{
			return null;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600161C")]
		[Address(RVA = "0x7E8720", Offset = "0x7E7B20", VA = "0x107E8720")]
		private static string[] InternalGetDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600161D")]
		[Address(RVA = "0x7E8740", Offset = "0x7E7B40", VA = "0x107E8740")]
		internal static string[] InternalGetFileDirectoryNames(string path, string userPathOriginal, string searchPattern, bool includeFiles, bool includeDirs, SearchOption searchOption, bool checkHost)
		{
			return null;
		}

		/// <summary>Creates all directories and subdirectories in the specified path unless they already exist.</summary>
		/// <param name="path">The directory to create.</param>
		/// <returns>An object that represents the directory at the specified path. This object is returned regardless of whether a directory at the specified path already exists.</returns>
		/// <exception cref="T:System.IO.IOException">The directory specified by <paramref name="path" /> is a file.  
		///  -or-  
		///  The network name is not known.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.  
		/// -or-  
		/// <paramref name="path" /> is prefixed with, or contains, only a colon character (:).</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> contains a colon character (:) that is not part of a drive label ("C:\").</exception>
		// Token: 0x0600161E RID: 5662 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600161E")]
		[Address(RVA = "0x7E7BA0", Offset = "0x7E6FA0", VA = "0x107E7BA0")]
		public static DirectoryInfo CreateDirectory(string path)
		{
			return null;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600161F")]
		[Address(RVA = "0x7E79C0", Offset = "0x7E6DC0", VA = "0x107E79C0")]
		private static DirectoryInfo CreateDirectoriesInternal(string path)
		{
			return null;
		}

		/// <summary>Deletes an empty directory from a specified path.</summary>
		/// <param name="path">The name of the empty directory to remove. This directory must be writable and empty.</param>
		/// <exception cref="T:System.IO.IOException">A file with the same name and location specified by <paramref name="path" /> exists.  
		///  -or-  
		///  The directory is the application's current working directory.  
		///  -or-  
		///  The directory specified by <paramref name="path" /> is not empty.  
		///  -or-  
		///  The directory is read-only or contains a read-only file.  
		///  -or-  
		///  The directory is being used by another process.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">
		///   <paramref name="path" /> does not exist or could not be found.  
		/// -or-  
		/// The specified path is invalid (for example, it is on an unmapped drive).</exception>
		// Token: 0x06001620 RID: 5664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001620")]
		[Address(RVA = "0x7E7D40", Offset = "0x7E7140", VA = "0x107E7D40")]
		public static void Delete(string path)
		{
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001621")]
		[Address(RVA = "0x7E8850", Offset = "0x7E7C50", VA = "0x107E8850")]
		private static void RecursiveDelete(string path)
		{
		}

		/// <summary>Deletes the specified directory and, if indicated, any subdirectories and files in the directory.</summary>
		/// <param name="path">The name of the directory to remove.</param>
		/// <param name="recursive">
		///   <see langword="true" /> to remove directories, subdirectories, and files in <paramref name="path" />; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.IO.IOException">A file with the same name and location specified by <paramref name="path" /> exists.  
		///  -or-  
		///  The directory specified by <paramref name="path" /> is read-only, or <paramref name="recursive" /> is <see langword="false" /> and <paramref name="path" /> is not an empty directory.  
		///  -or-  
		///  The directory is the application's current working directory.  
		///  -or-  
		///  The directory contains a read-only file.  
		///  -or-  
		///  The directory is being used by another process.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">
		///   <paramref name="path" /> does not exist or could not be found.  
		/// -or-  
		/// The specified path is invalid (for example, it is on an unmapped drive).</exception>
		// Token: 0x06001622 RID: 5666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001622")]
		[Address(RVA = "0x7E7FD0", Offset = "0x7E73D0", VA = "0x107E7FD0")]
		public static void Delete(string path, bool recursive)
		{
		}

		/// <summary>Determines whether the given path refers to an existing directory on disk.</summary>
		/// <param name="path">The path to test.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="path" /> refers to an existing directory; <see langword="false" /> if the directory does not exist or an error occurs when trying to determine if the specified directory exists.</returns>
		// Token: 0x06001623 RID: 5667 RVA: 0x0000F870 File Offset: 0x0000DA70
		[Token(Token = "0x6001623")]
		[Address(RVA = "0x7E8050", Offset = "0x7E7450", VA = "0x107E8050")]
		public static bool Exists(string path)
		{
			return default(bool);
		}

		/// <summary>Gets the current working directory of the application.</summary>
		/// <returns>A string that contains the absolute path of the current working directory, and does not end with a backslash (\).</returns>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.NotSupportedException">The operating system is Windows CE, which does not have current directory functionality.  
		///  This method is available in the .NET Compact Framework, but is not currently supported.</exception>
		// Token: 0x06001624 RID: 5668 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001624")]
		[Address(RVA = "0x7E8230", Offset = "0x7E7630", VA = "0x107E8230")]
		public static string GetCurrentDirectory()
		{
			return null;
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001625")]
		[Address(RVA = "0x7E8680", Offset = "0x7E7A80", VA = "0x107E8680")]
		internal static string InsecureGetCurrentDirectory()
		{
			return null;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001626")]
		[Address(RVA = "0x7E8250", Offset = "0x7E7650", VA = "0x107E8250")]
		internal static string GetDemandDir(string fullPath, bool thisDirOnly)
		{
			return null;
		}

		// Token: 0x02000274 RID: 628
		[Token(Token = "0x2000274")]
		internal sealed class SearchData
		{
			// Token: 0x06001627 RID: 5671 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001627")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			public SearchData(string fullPath, string userPath, SearchOption searchOption)
			{
			}

			// Token: 0x04000B9E RID: 2974
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B9E")]
			public readonly string fullPath;

			// Token: 0x04000B9F RID: 2975
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B9F")]
			public readonly string userPath;

			// Token: 0x04000BA0 RID: 2976
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000BA0")]
			public readonly SearchOption searchOption;
		}
	}
}
