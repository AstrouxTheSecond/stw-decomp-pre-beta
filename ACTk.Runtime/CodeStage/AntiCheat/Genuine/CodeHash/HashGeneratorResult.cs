using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002E RID: 46
	[Token(Token = "0x2000022")]
	public class HashGeneratorResult
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000021")]
		[Obsolete]
		public string CodeHash
		{
			[Token(Token = "0x600033C")]
			[Address(RVA = "0x5AF300", Offset = "0x5AE700", VA = "0x105AF300")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000022")]
		public string SummaryHash
		{
			[Token(Token = "0x600033D")]
			[Address(RVA = "0x5AF300", Offset = "0x5AE700", VA = "0x105AF300")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000023")]
		public FileHash[] FileHashes
		{
			[Token(Token = "0x600033E")]
			[Address(RVA = "0x5AF2B0", Offset = "0x5AE6B0", VA = "0x105AF2B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000024")]
		public string ErrorMessage
		{
			[Token(Token = "0x600033F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000340")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000506C File Offset: 0x0000326C
		[Token(Token = "0x17000025")]
		public bool Success
		{
			[Token(Token = "0x6000341")]
			[Address(RVA = "0x910240", Offset = "0x90F640", VA = "0x10910240")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x910180", Offset = "0x90F580", VA = "0x10910180")]
		internal static HashGeneratorResult FromError(string errorMessage)
		{
			return null;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x910130", Offset = "0x90F530", VA = "0x10910130")]
		internal static HashGeneratorResult FromBuildHashes(BuildHashes buildHashes)
		{
			return null;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00005084 File Offset: 0x00003284
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x9101D0", Offset = "0x90F5D0", VA = "0x109101D0")]
		public bool HasFileHash(string hash)
		{
			return default(bool);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public HashGeneratorResult()
		{
		}

		// Token: 0x040000DB RID: 219
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A9")]
		[CompilerGenerated]
		private string <ErrorMessage>k__BackingField;

		// Token: 0x040000DC RID: 220
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AA")]
		private string summaryCodeHash;

		// Token: 0x040000DD RID: 221
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AB")]
		private BuildHashes buildHashes;
	}
}
