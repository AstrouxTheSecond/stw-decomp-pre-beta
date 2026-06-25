using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000125 RID: 293
	[Token(Token = "0x2000125")]
	internal class XmlCustomFormatter
	{
		// Token: 0x06000D02 RID: 3330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D02")]
		[Address(RVA = "0x513860", Offset = "0x512C60", VA = "0x10513860")]
		internal static string FromEnum(long value, string[] values, long[] ids, string typeName)
		{
			return null;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x513B60", Offset = "0x512F60", VA = "0x10513B60")]
		internal static string FromXmlName(string name)
		{
			return null;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D04")]
		[Address(RVA = "0x513B10", Offset = "0x512F10", VA = "0x10513B10")]
		internal static string FromXmlNCName(string ncName)
		{
			return null;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x5144E0", Offset = "0x5138E0", VA = "0x105144E0")]
		internal static string ToXmlString(TypeData type, object value)
		{
			return null;
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x513BC0", Offset = "0x512FC0", VA = "0x10513BC0")]
		internal static object FromXmlString(TypeData type, string value)
		{
			return null;
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000D07")]
		[Address(RVA = "0x514F10", Offset = "0x514310", VA = "0x10514F10")]
		static XmlCustomFormatter()
		{
		}

		// Token: 0x040006DD RID: 1757
		[Token(Token = "0x40006DD")]
		private static string[] allTimeFormats;
	}
}
