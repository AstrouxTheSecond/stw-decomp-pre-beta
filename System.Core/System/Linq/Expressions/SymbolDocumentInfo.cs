using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Stores information necessary to emit debugging symbol information for a source file, in particular the file name and unique language identifier.</summary>
	// Token: 0x020000BB RID: 187
	[Token(Token = "0x20000BB")]
	public class SymbolDocumentInfo
	{
		/// <summary>The source file name.</summary>
		/// <returns>The string representing the source file name.</returns>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000124")]
		public string FileName
		{
			[Token(Token = "0x6000551")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000552")]
		[Address(RVA = "0xFE4920", Offset = "0xFE3D20", VA = "0x10FE4920")]
		static SymbolDocumentInfo()
		{
		}

		// Token: 0x040001A7 RID: 423
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A7")]
		[CompilerGenerated]
		private readonly string <FileName>k__BackingField;

		// Token: 0x040001A8 RID: 424
		[Token(Token = "0x40001A8")]
		internal static readonly Guid DocumentType_Text;
	}
}
