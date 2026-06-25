using System;
using System.ComponentModel;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	internal class XMLSchema
	{
		// Token: 0x06000729 RID: 1833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000729")]
		[Address(RVA = "0x258AE0", Offset = "0x257EE0", VA = "0x10258AE0")]
		internal static TypeConverter GetConverter(Type type)
		{
			return null;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600072A")]
		[Address(RVA = "0x258B30", Offset = "0x257F30", VA = "0x10258B30")]
		internal static void SetProperties(object instance, XmlAttributeCollection attrs)
		{
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00004664 File Offset: 0x00002864
		[Token(Token = "0x600072B")]
		[Address(RVA = "0x258890", Offset = "0x257C90", VA = "0x10258890")]
		internal static bool FEqualIdentity(XmlNode node, string name, string ns)
		{
			return default(bool);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0000467C File Offset: 0x0000287C
		[Token(Token = "0x600072C")]
		[Address(RVA = "0x258A00", Offset = "0x257E00", VA = "0x10258A00")]
		internal static bool GetBooleanAttribute(XmlElement element, string attrName, string attrNS, bool defVal)
		{
			return default(bool);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x2588F0", Offset = "0x257CF0", VA = "0x102588F0")]
		internal static string GenUniqueColumnName(string proposedName, DataTable table)
		{
			return null;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XMLSchema()
		{
		}
	}
}
