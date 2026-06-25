using System;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Provides attributes for files and directories.</summary>
	// Token: 0x0200029F RID: 671
	[Token(Token = "0x200029F")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum FileAttributes
	{
		/// <summary>The file is a candidate for backup or removal.</summary>
		// Token: 0x04000C33 RID: 3123
		[Token(Token = "0x4000C33")]
		Archive = 32,
		/// <summary>The file is compressed.</summary>
		// Token: 0x04000C34 RID: 3124
		[Token(Token = "0x4000C34")]
		Compressed = 2048,
		/// <summary>Reserved for future use.</summary>
		// Token: 0x04000C35 RID: 3125
		[Token(Token = "0x4000C35")]
		Device = 64,
		/// <summary>The file is a directory.</summary>
		// Token: 0x04000C36 RID: 3126
		[Token(Token = "0x4000C36")]
		Directory = 16,
		/// <summary>The file or directory is encrypted. For a file, this means that all data in the file is encrypted. For a directory, this means that encryption is the default for newly created files and directories.</summary>
		// Token: 0x04000C37 RID: 3127
		[Token(Token = "0x4000C37")]
		Encrypted = 16384,
		/// <summary>The file is hidden, and thus is not included in an ordinary directory listing.</summary>
		// Token: 0x04000C38 RID: 3128
		[Token(Token = "0x4000C38")]
		Hidden = 2,
		/// <summary>The file is a standard file that has no special attributes. This attribute is valid only if it is used alone.</summary>
		// Token: 0x04000C39 RID: 3129
		[Token(Token = "0x4000C39")]
		Normal = 128,
		/// <summary>The file will not be indexed by the operating system's content indexing service.</summary>
		// Token: 0x04000C3A RID: 3130
		[Token(Token = "0x4000C3A")]
		NotContentIndexed = 8192,
		/// <summary>The file is offline. The data of the file is not immediately available.</summary>
		// Token: 0x04000C3B RID: 3131
		[Token(Token = "0x4000C3B")]
		Offline = 4096,
		/// <summary>The file is read-only.</summary>
		// Token: 0x04000C3C RID: 3132
		[Token(Token = "0x4000C3C")]
		ReadOnly = 1,
		/// <summary>The file contains a reparse point, which is a block of user-defined data associated with a file or a directory.</summary>
		// Token: 0x04000C3D RID: 3133
		[Token(Token = "0x4000C3D")]
		ReparsePoint = 1024,
		/// <summary>The file is a sparse file. Sparse files are typically large files whose data consists of mostly zeros.</summary>
		// Token: 0x04000C3E RID: 3134
		[Token(Token = "0x4000C3E")]
		SparseFile = 512,
		/// <summary>The file is a system file. That is, the file is part of the operating system or is used exclusively by the operating system.</summary>
		// Token: 0x04000C3F RID: 3135
		[Token(Token = "0x4000C3F")]
		System = 4,
		/// <summary>The file is temporary. A temporary file contains data that is needed while an application is executing but is not needed after the application is finished. File systems try to keep all the data in memory for quicker access rather than flushing the data back to mass storage. A temporary file should be deleted by the application as soon as it is no longer needed.</summary>
		// Token: 0x04000C40 RID: 3136
		[Token(Token = "0x4000C40")]
		Temporary = 256,
		/// <summary>The file or directory includes data integrity support. When this value is applied to a file, all data streams in the file have integrity support. When this value is applied to a directory, all new files and subdirectories within that directory, by default, include integrity support.</summary>
		// Token: 0x04000C41 RID: 3137
		[Token(Token = "0x4000C41")]
		IntegrityStream = 32768,
		/// <summary>The file or directory is excluded from the data integrity scan. When this value is applied to a directory, by default, all new files and subdirectories within that directory are excluded from data integrity.</summary>
		// Token: 0x04000C42 RID: 3138
		[Token(Token = "0x4000C42")]
		NoScrubData = 131072
	}
}
