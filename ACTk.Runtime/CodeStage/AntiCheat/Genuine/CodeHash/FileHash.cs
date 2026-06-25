using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x2000021")]
	public class FileHash
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public string Path
		{
			[Token(Token = "0x6000339")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public string Hash
		{
			[Token(Token = "0x600033A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal FileHash(string path, string hash)
		{
		}

		// Token: 0x040000D9 RID: 217
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A7")]
		[CompilerGenerated]
		private readonly string <Path>k__BackingField;

		// Token: 0x040000DA RID: 218
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A8")]
		[CompilerGenerated]
		private readonly string <Hash>k__BackingField;
	}
}
