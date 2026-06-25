using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000D9 RID: 217
	[Token(Token = "0x20000D9")]
	internal class BsonRegex : BsonToken
	{
		// Token: 0x17000132 RID: 306
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000132")]
		public BsonString Pattern
		{
			[Token(Token = "0x60004ED")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000133 RID: 307
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000133")]
		public BsonString Options
		{
			[Token(Token = "0x60004EE")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x298670", Offset = "0x297A70", VA = "0x10298670")]
		public BsonRegex(string pattern, string options)
		{
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x17000134")]
		public override BsonType Type
		{
			[Token(Token = "0x60004F0")]
			[Address(RVA = "0x298700", Offset = "0x297B00", VA = "0x10298700", Slot = "4")]
			get
			{
				return (BsonType)0;
			}
		}

		// Token: 0x040002AB RID: 683
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002AB")]
		[CompilerGenerated]
		private BsonString <Pattern>k__BackingField;

		// Token: 0x040002AC RID: 684
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002AC")]
		[CompilerGenerated]
		private BsonString <Options>k__BackingField;
	}
}
