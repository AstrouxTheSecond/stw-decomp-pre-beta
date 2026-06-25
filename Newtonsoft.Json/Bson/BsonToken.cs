using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000D4 RID: 212
	[Token(Token = "0x20000D4")]
	internal abstract class BsonToken
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060004E3 RID: 1251
		[Token(Token = "0x1700012D")]
		public abstract BsonType Type { [Token(Token = "0x60004E3")] [Address(Slot = "4")] get; }

		// Token: 0x1700012E RID: 302
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012E")]
		public BsonToken Parent
		{
			[Token(Token = "0x60004E4")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected BsonToken()
		{
		}

		// Token: 0x040002A5 RID: 677
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A5")]
		[CompilerGenerated]
		private BsonToken <Parent>k__BackingField;
	}
}
