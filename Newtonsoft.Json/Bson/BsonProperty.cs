using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000DA RID: 218
	[Token(Token = "0x20000DA")]
	internal class BsonProperty
	{
		// Token: 0x17000135 RID: 309
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000135")]
		public BsonString Name
		{
			[Token(Token = "0x60004F1")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000136 RID: 310
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000136")]
		public BsonToken Value
		{
			[Token(Token = "0x60004F2")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BsonProperty()
		{
		}

		// Token: 0x040002AD RID: 685
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002AD")]
		[CompilerGenerated]
		private BsonString <Name>k__BackingField;

		// Token: 0x040002AE RID: 686
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002AE")]
		[CompilerGenerated]
		private BsonToken <Value>k__BackingField;
	}
}
