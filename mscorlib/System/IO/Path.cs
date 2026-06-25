using System;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Performs operations on <see cref="T:System.String" /> instances that contain file or directory path information. These operations are performed in a cross-platform manner.</summary>
	// Token: 0x020002AB RID: 683
	[Token(Token = "0x20002AB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Path
	{
		/// <summary>Changes the extension of a path string.</summary>
		/// <param name="path">The path information to modify. The path cannot contain any of the characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</param>
		/// <param name="extension">The new extension (with or without a leading period). Specify <see langword="null" /> to remove an existing extension from <paramref name="path" />.</param>
		/// <returns>The modified path information.  
		///  On Windows-based desktop platforms, if <paramref name="path" /> is <see langword="null" /> or an empty string (""), the path information is returned unmodified. If <paramref name="extension" /> is <see langword="null" />, the returned string contains the specified path with its extension removed. If <paramref name="path" /> has no extension, and <paramref name="extension" /> is not <see langword="null" />, the returned path string contains <paramref name="extension" /> appended to the end of <paramref name="path" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		// Token: 0x0600182F RID: 6191 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600182F")]
		[Address(RVA = "0x7F16B0", Offset = "0x7F0AB0", VA = "0x107F16B0")]
		public static string ChangeExtension(string path, string extension)
		{
			return null;
		}

		/// <summary>Combines two strings into a path.</summary>
		/// <param name="path1">The first path to combine.</param>
		/// <param name="path2">The second path to combine.</param>
		/// <returns>The combined paths. If one of the specified paths is a zero-length string, this method returns the other path. If <paramref name="path2" /> contains an absolute path, this method returns <paramref name="path2" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path1" /> or <paramref name="path2" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path1" /> or <paramref name="path2" /> is <see langword="null" />.</exception>
		// Token: 0x06001830 RID: 6192 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001830")]
		[Address(RVA = "0x7F1EA0", Offset = "0x7F12A0", VA = "0x107F1EA0")]
		public static string Combine(string path1, string path2)
		{
			return null;
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001831")]
		[Address(RVA = "0x7F1A70", Offset = "0x7F0E70", VA = "0x107F1A70")]
		internal static string CleanPath(string s)
		{
			return null;
		}

		/// <summary>Returns the directory information for the specified path string.</summary>
		/// <param name="path">The path of a file or directory.</param>
		/// <returns>Directory information for <paramref name="path" />, or <see langword="null" /> if <paramref name="path" /> denotes a root directory or is null. Returns <see cref="F:System.String.Empty" /> if <paramref name="path" /> does not contain directory information.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter contains invalid characters, is empty, or contains only white spaces.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.IO.IOException" />, instead.  
		///
		///
		///
		///
		///  The <paramref name="path" /> parameter is longer than the system-defined maximum length.</exception>
		// Token: 0x06001832 RID: 6194 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001832")]
		[Address(RVA = "0x7F2590", Offset = "0x7F1990", VA = "0x107F2590")]
		public static string GetDirectoryName(string path)
		{
			return null;
		}

		/// <summary>Returns the extension of the specified path string.</summary>
		/// <param name="path">The path string from which to get the extension.</param>
		/// <returns>The extension of the specified path (including the period "."), or <see langword="null" />, or <see cref="F:System.String.Empty" />. If <paramref name="path" /> is <see langword="null" />, <see cref="M:System.IO.Path.GetExtension(System.String)" /> returns <see langword="null" />. If <paramref name="path" /> does not have extension information, <see cref="M:System.IO.Path.GetExtension(System.String)" /> returns <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		// Token: 0x06001833 RID: 6195 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001833")]
		[Address(RVA = "0x7F28F0", Offset = "0x7F1CF0", VA = "0x107F28F0")]
		public static string GetExtension(string path)
		{
			return null;
		}

		/// <summary>Returns the file name and extension of the specified path string.</summary>
		/// <param name="path">The path string from which to obtain the file name and extension.</param>
		/// <returns>The characters after the last directory character in <paramref name="path" />. If the last character of <paramref name="path" /> is a directory or volume separator character, this method returns <see cref="F:System.String.Empty" />. If <paramref name="path" /> is <see langword="null" />, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		// Token: 0x06001834 RID: 6196 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001834")]
		[Address(RVA = "0x7F2A40", Offset = "0x7F1E40", VA = "0x107F2A40")]
		public static string GetFileName(string path)
		{
			return null;
		}

		/// <summary>Returns the file name of the specified path string without the extension.</summary>
		/// <param name="path">The path of the file.</param>
		/// <returns>The string returned by <see cref="M:System.IO.Path.GetFileName(System.String)" />, minus the last period (.) and all characters following it.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		// Token: 0x06001835 RID: 6197 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001835")]
		[Address(RVA = "0x7F29E0", Offset = "0x7F1DE0", VA = "0x107F29E0")]
		public static string GetFileNameWithoutExtension(string path)
		{
			return null;
		}

		/// <summary>Returns the absolute path for the specified path string.</summary>
		/// <param name="path">The file or directory for which to obtain absolute path information.</param>
		/// <returns>The fully qualified location of <paramref name="path" />, such as "C:\MyFile.txt".</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.  
		/// -or-  
		/// The system could not retrieve the absolute path.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permissions.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> contains a colon (":") that is not part of a volume identifier (for example, "c:\").</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		// Token: 0x06001836 RID: 6198 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001836")]
		[Address(RVA = "0x7F2D90", Offset = "0x7F2190", VA = "0x107F2D90")]
		public static string GetFullPath(string path)
		{
			return null;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001837")]
		[Address(RVA = "0x7F2B30", Offset = "0x7F1F30", VA = "0x107F2B30")]
		internal static string GetFullPathInternal(string path)
		{
			return null;
		}

		// Token: 0x06001838 RID: 6200
		[Token(Token = "0x6001838")]
		[Address(RVA = "0x7F2B80", Offset = "0x7F1F80", VA = "0x107F2B80")]
		private static extern int GetFullPathName(string path, int numBufferChars, StringBuilder buffer, ref IntPtr lpFilePartOrNull);

		// Token: 0x06001839 RID: 6201 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001839")]
		[Address(RVA = "0x7F2C20", Offset = "0x7F2020", VA = "0x107F2C20")]
		internal static string GetFullPathName(string path)
		{
			return null;
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600183A")]
		[Address(RVA = "0x7F4470", Offset = "0x7F3870", VA = "0x107F4470")]
		internal static string WindowsDriveAdjustment(string path)
		{
			return null;
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600183B")]
		[Address(RVA = "0x7F33C0", Offset = "0x7F27C0", VA = "0x107F33C0")]
		internal static string InsecureGetFullPath(string path)
		{
			return null;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x000104D0 File Offset: 0x0000E6D0
		[Token(Token = "0x600183C")]
		[Address(RVA = "0x7F3C80", Offset = "0x7F3080", VA = "0x107F3C80")]
		internal static bool IsDirectorySeparator(char c)
		{
			return default(bool);
		}

		/// <summary>Gets the root directory information of the specified path.</summary>
		/// <param name="path">The path from which to obtain root directory information.</param>
		/// <returns>The root directory of <paramref name="path" />, or <see langword="null" /> if <paramref name="path" /> is <see langword="null" />, or an empty string if <paramref name="path" /> does not contain root directory information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.  
		/// -or-  
		/// <see cref="F:System.String.Empty" /> was passed to <paramref name="path" />.</exception>
		// Token: 0x0600183D RID: 6205 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600183D")]
		[Address(RVA = "0x7F2E60", Offset = "0x7F2260", VA = "0x107F2E60")]
		public static string GetPathRoot(string path)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the specified path string contains a root.</summary>
		/// <param name="path">The path to test.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="path" /> contains a root; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		// Token: 0x0600183E RID: 6206 RVA: 0x000104E8 File Offset: 0x0000E6E8
		[Token(Token = "0x600183E")]
		[Address(RVA = "0x7F3D10", Offset = "0x7F3110", VA = "0x107F3D10")]
		public static bool IsPathRooted(string path)
		{
			return default(bool);
		}

		/// <summary>Gets an array containing the characters that are not allowed in path names.</summary>
		/// <returns>An array containing the characters that are not allowed in path names.</returns>
		// Token: 0x0600183F RID: 6207 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600183F")]
		[Address(RVA = "0x7F2DF0", Offset = "0x7F21F0", VA = "0x107F2DF0")]
		public static char[] GetInvalidPathChars()
		{
			return null;
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x00010500 File Offset: 0x0000E700
		[Token(Token = "0x6001840")]
		[Address(RVA = "0x7F4920", Offset = "0x7F3D20", VA = "0x107F4920")]
		private static int findExtension(string path)
		{
			return 0;
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001841")]
		[Address(RVA = "0x7F4710", Offset = "0x7F3B10", VA = "0x107F4710")]
		static Path()
		{
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001842")]
		[Address(RVA = "0x7F3290", Offset = "0x7F2690", VA = "0x107F3290")]
		private static string GetServerAndShare(string path)
		{
			return null;
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x00010518 File Offset: 0x0000E718
		[Token(Token = "0x6001843")]
		[Address(RVA = "0x7F3E90", Offset = "0x7F3290", VA = "0x107F3E90")]
		private static bool SameRoot(string root, string path)
		{
			return default(bool);
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001844")]
		[Address(RVA = "0x7F0FB0", Offset = "0x7F03B0", VA = "0x107F0FB0")]
		private static string CanonicalizePath(string path)
		{
			return null;
		}

		/// <summary>Combines an array of strings into a path.</summary>
		/// <param name="paths">An array of parts of the path.</param>
		/// <returns>The combined paths.</returns>
		/// <exception cref="T:System.ArgumentException">One of the strings in the array contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">One of the strings in the array is <see langword="null" />.</exception>
		// Token: 0x06001845 RID: 6213 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001845")]
		[Address(RVA = "0x7F22A0", Offset = "0x7F16A0", VA = "0x107F22A0")]
		public static string Combine(params string[] paths)
		{
			return null;
		}

		/// <summary>Combines three strings into a path.</summary>
		/// <param name="path1">The first path to combine.</param>
		/// <param name="path2">The second path to combine.</param>
		/// <param name="path3">The third path to combine.</param>
		/// <returns>The combined paths.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path1" />, <paramref name="path2" />, or <paramref name="path3" /> contains one or more of the invalid characters defined in <see cref="M:System.IO.Path.GetInvalidPathChars" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path1" />, <paramref name="path2" />, or <paramref name="path3" /> is <see langword="null" />.</exception>
		// Token: 0x06001846 RID: 6214 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001846")]
		[Address(RVA = "0x7F20F0", Offset = "0x7F14F0", VA = "0x107F20F0")]
		public static string Combine(string path1, string path2, string path3)
		{
			return null;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001847")]
		[Address(RVA = "0x7F4170", Offset = "0x7F3570", VA = "0x107F4170")]
		internal static void Validate(string path)
		{
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001848")]
		[Address(RVA = "0x7F4310", Offset = "0x7F3710", VA = "0x107F4310")]
		internal static void Validate(string path, string parameterName)
		{
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002E3")]
		internal static string DirectorySeparatorCharAsString
		{
			[Token(Token = "0x6001849")]
			[Address(RVA = "0x7F49A0", Offset = "0x7F3DA0", VA = "0x107F49A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002E4")]
		internal static char[] TrimEndChars
		{
			[Token(Token = "0x600184A")]
			[Address(RVA = "0x7F4A40", Offset = "0x7F3E40", VA = "0x107F4A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600184B")]
		[Address(RVA = "0x7F1940", Offset = "0x7F0D40", VA = "0x107F1940")]
		internal static void CheckSearchPattern(string searchPattern)
		{
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600184C")]
		[Address(RVA = "0x7F1850", Offset = "0x7F0C50", VA = "0x107F1850")]
		internal static void CheckInvalidPathChars(string path, bool checkAdditional = false)
		{
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600184D")]
		[Address(RVA = "0x7F3A50", Offset = "0x7F2E50", VA = "0x107F3A50")]
		internal static string InternalCombine(string path1, string path2)
		{
			return null;
		}

		/// <summary>Provides a platform-specific array of characters that cannot be specified in path string arguments passed to members of the <see cref="T:System.IO.Path" /> class.</summary>
		// Token: 0x04000C9B RID: 3227
		[Token(Token = "0x4000C9B")]
		[Obsolete]
		public static readonly char[] InvalidPathChars;

		/// <summary>Provides a platform-specific alternate character used to separate directory levels in a path string that reflects a hierarchical file system organization.</summary>
		// Token: 0x04000C9C RID: 3228
		[Token(Token = "0x4000C9C")]
		public static readonly char AltDirectorySeparatorChar;

		/// <summary>Provides a platform-specific character used to separate directory levels in a path string that reflects a hierarchical file system organization.</summary>
		// Token: 0x04000C9D RID: 3229
		[Token(Token = "0x4000C9D")]
		public static readonly char DirectorySeparatorChar;

		/// <summary>A platform-specific separator character used to separate path strings in environment variables.</summary>
		// Token: 0x04000C9E RID: 3230
		[Token(Token = "0x4000C9E")]
		public static readonly char PathSeparator;

		// Token: 0x04000C9F RID: 3231
		[Token(Token = "0x4000C9F")]
		internal static readonly string DirectorySeparatorStr;

		/// <summary>Provides a platform-specific volume separator character.</summary>
		// Token: 0x04000CA0 RID: 3232
		[Token(Token = "0x4000CA0")]
		public static readonly char VolumeSeparatorChar;

		// Token: 0x04000CA1 RID: 3233
		[Token(Token = "0x4000CA1")]
		internal static readonly char[] PathSeparatorChars;

		// Token: 0x04000CA2 RID: 3234
		[Token(Token = "0x4000CA2")]
		private static readonly bool dirEqualsVolume;

		// Token: 0x04000CA3 RID: 3235
		[Token(Token = "0x4000CA3")]
		internal static readonly char[] trimEndCharsWindows;

		// Token: 0x04000CA4 RID: 3236
		[Token(Token = "0x4000CA4")]
		internal static readonly char[] trimEndCharsUnix;
	}
}
