using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000119 RID: 281
	[Token(Token = "0x2000119")]
	internal sealed class TypeMember
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CB7")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal TypeMember(Type type, string member)
		{
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00006AF8 File Offset: 0x00004CF8
		[Token(Token = "0x6000CB8")]
		[Address(RVA = "0x50EB40", Offset = "0x50DF40", VA = "0x1050EB40", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00006B10 File Offset: 0x00004D10
		[Token(Token = "0x6000CB9")]
		[Address(RVA = "0x50E9C0", Offset = "0x50DDC0", VA = "0x1050E9C0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00006B28 File Offset: 0x00004D28
		[Token(Token = "0x6000CBA")]
		[Address(RVA = "0x50EAB0", Offset = "0x50DEB0", VA = "0x1050EAB0")]
		public static bool Equals(TypeMember tm1, TypeMember tm2)
		{
			return default(bool);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBB")]
		[Address(RVA = "0x50EB90", Offset = "0x50DF90", VA = "0x1050EB90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040006B2 RID: 1714
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006B2")]
		private Type type;

		// Token: 0x040006B3 RID: 1715
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006B3")]
		private string member;
	}
}
