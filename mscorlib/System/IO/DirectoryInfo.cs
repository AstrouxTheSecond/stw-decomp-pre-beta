using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Exposes instance methods for creating, moving, and enumerating through directories and subdirectories. This class cannot be inherited.</summary>
	// Token: 0x0200029C RID: 668
	[Token(Token = "0x200029C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class DirectoryInfo : FileSystemInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.DirectoryInfo" /> class on the specified path.</summary>
		/// <param name="path">A string specifying the path on which to create the <see langword="DirectoryInfo" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> contains invalid characters such as ", &lt;, &gt;, or |.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		// Token: 0x060017AF RID: 6063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017AF")]
		[Address(RVA = "0x7E7440", Offset = "0x7E6840", VA = "0x107E7440")]
		public DirectoryInfo(string path)
		{
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017B0")]
		[Address(RVA = "0x7E7580", Offset = "0x7E6980", VA = "0x107E7580")]
		internal DirectoryInfo(string path, bool simpleOriginalPath)
		{
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017B1")]
		[Address(RVA = "0x7E7460", Offset = "0x7E6860", VA = "0x107E7460")]
		private DirectoryInfo(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017B2")]
		[Address(RVA = "0x7E7200", Offset = "0x7E6600", VA = "0x107E7200")]
		private void Initialize()
		{
		}

		/// <summary>Gets a value indicating whether the directory exists.</summary>
		/// <returns>
		///   <see langword="true" /> if the directory exists; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x0000FF60 File Offset: 0x0000E160
		[Token(Token = "0x170002CE")]
		public override bool Exists
		{
			[Token(Token = "0x60017B3")]
			[Address(RVA = "0x7E77B0", Offset = "0x7E6BB0", VA = "0x107E77B0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the name of this <see cref="T:System.IO.DirectoryInfo" /> instance.</summary>
		/// <returns>The directory name.</returns>
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060017B4 RID: 6068 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002CF")]
		public override string Name
		{
			[Token(Token = "0x60017B4")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the parent directory of a specified subdirectory.</summary>
		/// <returns>The parent directory, or <see langword="null" /> if the path is null or if the file path denotes a root (such as "\", "C:", or * "\\server\share").</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002D0")]
		public DirectoryInfo Parent
		{
			[Token(Token = "0x60017B5")]
			[Address(RVA = "0x7E78C0", Offset = "0x7E6CC0", VA = "0x107E78C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a directory.</summary>
		/// <exception cref="T:System.IO.IOException">The directory cannot be created.</exception>
		// Token: 0x060017B6 RID: 6070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017B6")]
		[Address(RVA = "0x7E7000", Offset = "0x7E6400", VA = "0x107E7000")]
		public void Create()
		{
		}

		/// <summary>Returns the subdirectories of the current directory.</summary>
		/// <returns>An array of <see cref="T:System.IO.DirectoryInfo" /> objects.</returns>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The path encapsulated in the <see cref="T:System.IO.DirectoryInfo" /> object is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		// Token: 0x060017B7 RID: 6071 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017B7")]
		[Address(RVA = "0x7E7020", Offset = "0x7E6420", VA = "0x107E7020")]
		public DirectoryInfo[] GetDirectories()
		{
			return null;
		}

		/// <summary>Returns an array of directories in the current <see cref="T:System.IO.DirectoryInfo" /> matching the given search criteria.</summary>
		/// <param name="searchPattern">The search string to match against the names of directories.  This parameter can contain a combination of valid literal path and wildcard (* and ?) characters, but it doesn't support regular expressions.</param>
		/// <returns>An array of type <see langword="DirectoryInfo" /> matching <paramref name="searchPattern" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="searchPattern" /> contains one or more invalid characters defined by the <see cref="M:System.IO.Path.GetInvalidPathChars" /> method.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="searchPattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The path encapsulated in the <see langword="DirectoryInfo" /> object is invalid (for example, it is on an unmapped drive).</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The caller does not have the required permission.</exception>
		// Token: 0x060017B8 RID: 6072 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017B8")]
		[Address(RVA = "0x7E7060", Offset = "0x7E6460", VA = "0x107E7060")]
		public DirectoryInfo[] GetDirectories(string searchPattern)
		{
			return null;
		}

		/// <summary>Returns the original path that was passed by the user.</summary>
		/// <returns>The original path that was passed by the user.</returns>
		// Token: 0x060017B9 RID: 6073 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017B9")]
		[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017BA")]
		[Address(RVA = "0x7E6EF0", Offset = "0x7E62F0", VA = "0x107E6EF0")]
		internal void CheckPath(string path)
		{
		}

		// Token: 0x04000C2C RID: 3116
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C2C")]
		private string current;

		// Token: 0x04000C2D RID: 3117
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000C2D")]
		private string parent;
	}
}
