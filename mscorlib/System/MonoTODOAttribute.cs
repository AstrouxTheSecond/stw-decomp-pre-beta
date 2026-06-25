using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	[AttributeUsage(AttributeTargets.All)]
	internal class MonoTODOAttribute : Attribute
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public MonoTODOAttribute()
		{
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public MonoTODOAttribute(string comment)
		{
		}

		// Token: 0x040001D2 RID: 466
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D2")]
		private string comment;
	}
}
