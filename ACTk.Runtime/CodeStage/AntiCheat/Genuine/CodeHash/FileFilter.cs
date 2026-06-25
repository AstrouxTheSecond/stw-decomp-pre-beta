using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x2000020")]
	internal class FileFilter
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00005054 File Offset: 0x00003254
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x90FA70", Offset = "0x90EE70", VA = "0x1090FA70")]
		public bool MatchesPath(string filePath, [Optional] string root)
		{
			return default(bool);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x90FC10", Offset = "0x90F010", VA = "0x1090FC10", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public FileFilter()
		{
		}

		// Token: 0x040000D2 RID: 210
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A0")]
		public bool caseSensitive;

		// Token: 0x040000D3 RID: 211
		[Cpp2IlInjected.FieldOffset(Offset = "0x9")]
		[Token(Token = "0x40000A1")]
		public bool folderRecursive;

		// Token: 0x040000D4 RID: 212
		[Cpp2IlInjected.FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40000A2")]
		public bool exactFileNameMatch;

		// Token: 0x040000D5 RID: 213
		[Cpp2IlInjected.FieldOffset(Offset = "0xB")]
		[Token(Token = "0x40000A3")]
		public bool exactFolderMatch;

		// Token: 0x040000D6 RID: 214
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A4")]
		public string filterPath;

		// Token: 0x040000D7 RID: 215
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A5")]
		public string filterExtension;

		// Token: 0x040000D8 RID: 216
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000A6")]
		public string filterFileName;
	}
}
