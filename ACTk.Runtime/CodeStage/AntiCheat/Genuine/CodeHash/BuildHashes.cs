using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000028 RID: 40
	[Token(Token = "0x200001E")]
	public class BuildHashes
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public string BuildPath
		{
			[Token(Token = "0x600031E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001B")]
		public FileHash[] FileHashes
		{
			[Token(Token = "0x600031F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001C")]
		public string SummaryHash
		{
			[Token(Token = "0x6000320")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000321")]
		[Address(RVA = "0x90F000", Offset = "0x90E400", VA = "0x1090F000")]
		internal BuildHashes(string buildPath, List<FileHash> fileHashes, SHA1Wrapper sha1)
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000322")]
		[Address(RVA = "0x90EFC0", Offset = "0x90E3C0", VA = "0x1090EFC0")]
		internal BuildHashes(string buildPath, FileHash[] fileHashes, string summaryHash)
		{
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00004FDC File Offset: 0x000031DC
		[Token(Token = "0x6000323")]
		[Address(RVA = "0x90EC00", Offset = "0x90E000", VA = "0x1090EC00")]
		public bool HasFileHash(string hash)
		{
			return default(bool);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000324")]
		[Address(RVA = "0x90EC70", Offset = "0x90E070", VA = "0x1090EC70")]
		public void PrintToConsole()
		{
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000325")]
		[Address(RVA = "0x90EA70", Offset = "0x90DE70", VA = "0x1090EA70")]
		private string CalculateSummaryCodeHash(List<FileHash> fileHashes, SHA1Wrapper sha1)
		{
			return null;
		}

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000099")]
		[CompilerGenerated]
		private readonly string <BuildPath>k__BackingField;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400009A")]
		[CompilerGenerated]
		private readonly FileHash[] <FileHashes>k__BackingField;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009B")]
		[CompilerGenerated]
		private readonly string <SummaryHash>k__BackingField;

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x200003F")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600033C RID: 828 RVA: 0x0000212A File Offset: 0x0000032A
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000416")]
			[Address(RVA = "0x91BDA0", Offset = "0x91B1A0", VA = "0x1091BDA0")]
			static <>c()
			{
			}

			// Token: 0x0600033D RID: 829 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000417")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600033E RID: 830 RVA: 0x00004FF4 File Offset: 0x000031F4
			[Token(Token = "0x6000418")]
			[Address(RVA = "0x91BD70", Offset = "0x91B170", VA = "0x1091BD70")]
			internal int <.ctor>b__9_0(FileHash x, FileHash y)
			{
				return 0;
			}

			// Token: 0x040000C9 RID: 201
			[Token(Token = "0x4000163")]
			public static readonly BuildHashes.<>c <>9;

			// Token: 0x040000CA RID: 202
			[Token(Token = "0x4000164")]
			public static Comparison<FileHash> <>9__9_0;
		}
	}
}
