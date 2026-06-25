using System;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Specifies whether to search the current directory, or the current directory and all subdirectories.</summary>
	// Token: 0x020002AC RID: 684
	[Token(Token = "0x20002AC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum SearchOption
	{
		/// <summary>Includes only the current directory in a search operation.</summary>
		// Token: 0x04000CA6 RID: 3238
		[Token(Token = "0x4000CA6")]
		TopDirectoryOnly,
		/// <summary>Includes the current directory and all its subdirectories in a search operation. This option includes reparse points such as mounted drives and symbolic links in the search.</summary>
		// Token: 0x04000CA7 RID: 3239
		[Token(Token = "0x4000CA7")]
		AllDirectories
	}
}
