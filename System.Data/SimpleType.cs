using System;
using System.Collections;
using System.Data.Common;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000083 RID: 131
	[Token(Token = "0x2000083")]
	[Serializable]
	internal sealed class SimpleType : ISerializable
	{
		// Token: 0x060006DA RID: 1754 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006DA")]
		[Address(RVA = "0x4D8780", Offset = "0x4D7B80", VA = "0x104D8780")]
		internal SimpleType(string baseType)
		{
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006DB")]
		[Address(RVA = "0x4D8840", Offset = "0x4D7C40", VA = "0x104D8840")]
		internal SimpleType(XmlSchemaSimpleType node)
		{
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006DC")]
		[Address(RVA = "0x4D8300", Offset = "0x4D7700", VA = "0x104D8300", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006DD")]
		[Address(RVA = "0x4D7C80", Offset = "0x4D7080", VA = "0x104D7C80")]
		internal void LoadTypeValues(XmlSchemaSimpleType node)
		{
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x000044E4 File Offset: 0x000026E4
		[Token(Token = "0x60006DE")]
		[Address(RVA = "0x4D7B80", Offset = "0x4D6F80", VA = "0x104D7B80")]
		internal bool IsPlainString()
		{
			return default(bool);
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000100")]
		internal string BaseType
		{
			[Token(Token = "0x60006DF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000101")]
		internal XmlQualifiedName XmlBaseType
		{
			[Token(Token = "0x60006E0")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000102")]
		internal string Name
		{
			[Token(Token = "0x60006E1")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000103")]
		internal string Namespace
		{
			[Token(Token = "0x60006E2")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000044FC File Offset: 0x000026FC
		[Token(Token = "0x17000104")]
		internal int Length
		{
			[Token(Token = "0x60006E3")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00004514 File Offset: 0x00002714
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000105")]
		internal int MaxLength
		{
			[Token(Token = "0x60006E4")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60006E5")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000106")]
		internal SimpleType BaseSimpleType
		{
			[Token(Token = "0x60006E6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000107")]
		public string SimpleTypeQualifiedName
		{
			[Token(Token = "0x60006E7")]
			[Address(RVA = "0x4D8980", Offset = "0x4D7D80", VA = "0x104D8980")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0x4D82A0", Offset = "0x4D76A0", VA = "0x104D82A0")]
		internal string QualifiedName(string name)
		{
			return null;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E9")]
		[Address(RVA = "0x4D8350", Offset = "0x4D7750", VA = "0x104D8350")]
		internal XmlNode ToNode(XmlDocument dc, Hashtable prefixes, bool inRemoting)
		{
			return null;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EA")]
		[Address(RVA = "0x4D7970", Offset = "0x4D6D70", VA = "0x104D7970")]
		internal static SimpleType CreateEnumeratedType(string values)
		{
			return null;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EB")]
		[Address(RVA = "0x4D7920", Offset = "0x4D6D20", VA = "0x104D7920")]
		internal static SimpleType CreateByteArrayType(string encoding)
		{
			return null;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0x4D79D0", Offset = "0x4D6DD0", VA = "0x104D79D0")]
		internal static SimpleType CreateLimitedStringType(int length)
		{
			return null;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x4D7A30", Offset = "0x4D6E30", VA = "0x104D7A30")]
		internal static SimpleType CreateSimpleType(StorageType typeCode, Type type)
		{
			return null;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0x4D7AD0", Offset = "0x4D6ED0", VA = "0x104D7AD0")]
		internal string HasConflictingDefinition(SimpleType otherSimpleType)
		{
			return null;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0000452C File Offset: 0x0000272C
		[Token(Token = "0x60006EF")]
		[Address(RVA = "0x4D7850", Offset = "0x4D6C50", VA = "0x104D7850")]
		internal bool CanHaveMaxLength()
		{
			return default(bool);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0x4D78B0", Offset = "0x4D6CB0", VA = "0x104D78B0")]
		internal void ConvertToAnnonymousSimpleType()
		{
		}

		// Token: 0x0400029B RID: 667
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400029B")]
		private string _baseType;

		// Token: 0x0400029C RID: 668
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400029C")]
		private SimpleType _baseSimpleType;

		// Token: 0x0400029D RID: 669
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400029D")]
		private XmlQualifiedName _xmlBaseType;

		// Token: 0x0400029E RID: 670
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400029E")]
		private string _name;

		// Token: 0x0400029F RID: 671
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400029F")]
		private int _length;

		// Token: 0x040002A0 RID: 672
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002A0")]
		private int _minLength;

		// Token: 0x040002A1 RID: 673
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002A1")]
		private int _maxLength;

		// Token: 0x040002A2 RID: 674
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002A2")]
		private string _pattern;

		// Token: 0x040002A3 RID: 675
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002A3")]
		private string _ns;

		// Token: 0x040002A4 RID: 676
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002A4")]
		private string _maxExclusive;

		// Token: 0x040002A5 RID: 677
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002A5")]
		private string _maxInclusive;

		// Token: 0x040002A6 RID: 678
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002A6")]
		private string _minExclusive;

		// Token: 0x040002A7 RID: 679
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002A7")]
		private string _minInclusive;

		// Token: 0x040002A8 RID: 680
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002A8")]
		internal string _enumeration;
	}
}
