using System;
using System.Reflection;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000118 RID: 280
	[Token(Token = "0x2000118")]
	internal class TypeData
	{
		// Token: 0x06000CA1 RID: 3233 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA1")]
		[Address(RVA = "0x50DF10", Offset = "0x50D310", VA = "0x1050DF10")]
		public TypeData(Type type, string elementName, bool isPrimitive)
		{
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA2")]
		[Address(RVA = "0x50DAD0", Offset = "0x50CED0", VA = "0x1050DAD0")]
		public TypeData(Type type, string elementName, bool isPrimitive, TypeData mappedType, XmlSchemaPatternFacet facet)
		{
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA3")]
		[Address(RVA = "0x50C130", Offset = "0x50B530", VA = "0x1050C130")]
		private void LookupTypeConvertor()
		{
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x50BCC0", Offset = "0x50B0C0", VA = "0x1050BCC0")]
		internal void ConvertForAssignment(ref object value)
		{
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700034A")]
		public string TypeName
		{
			[Token(Token = "0x6000CA5")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700034B")]
		public string XmlType
		{
			[Token(Token = "0x6000CA6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700034C")]
		public Type Type
		{
			[Token(Token = "0x6000CA7")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700034D")]
		public string FullTypeName
		{
			[Token(Token = "0x6000CA8")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00006A50 File Offset: 0x00004C50
		[Token(Token = "0x1700034E")]
		public SchemaTypes SchemaType
		{
			[Token(Token = "0x6000CA9")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return SchemaTypes.NotSet;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00006A68 File Offset: 0x00004C68
		[Token(Token = "0x1700034F")]
		public bool IsListType
		{
			[Token(Token = "0x6000CAA")]
			[Address(RVA = "0x50DF60", Offset = "0x50D360", VA = "0x1050DF60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00006A80 File Offset: 0x00004C80
		[Token(Token = "0x17000350")]
		public bool IsComplexType
		{
			[Token(Token = "0x6000CAB")]
			[Address(RVA = "0x50DF30", Offset = "0x50D330", VA = "0x1050DF30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00006A98 File Offset: 0x00004C98
		[Token(Token = "0x17000351")]
		public bool IsValueType
		{
			[Token(Token = "0x6000CAC")]
			[Address(RVA = "0x50E0E0", Offset = "0x50D4E0", VA = "0x1050E0E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00006AB0 File Offset: 0x00004CB0
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000352")]
		public bool IsNullable
		{
			[Token(Token = "0x6000CAD")]
			[Address(RVA = "0x50DF70", Offset = "0x50D370", VA = "0x1050DF70")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000CAE")]
			[Address(RVA = "0x50E9B0", Offset = "0x50DDB0", VA = "0x1050E9B0")]
			set
			{
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000353")]
		public TypeData ListItemTypeData
		{
			[Token(Token = "0x6000CAF")]
			[Address(RVA = "0x50E180", Offset = "0x50D580", VA = "0x1050E180")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000354")]
		public Type ListItemType
		{
			[Token(Token = "0x6000CB0")]
			[Address(RVA = "0x50E230", Offset = "0x50D630", VA = "0x1050E230")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00006AC8 File Offset: 0x00004CC8
		[Token(Token = "0x17000355")]
		public bool IsXsdType
		{
			[Token(Token = "0x6000CB1")]
			[Address(RVA = "0x50E170", Offset = "0x50D570", VA = "0x1050E170")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[Token(Token = "0x17000356")]
		public bool HasPublicConstructor
		{
			[Token(Token = "0x6000CB2")]
			[Address(RVA = "0x4262E0", Offset = "0x4256E0", VA = "0x104262E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB3")]
		[Address(RVA = "0x50C000", Offset = "0x50B400", VA = "0x1050C000")]
		public static PropertyInfo GetIndexerProperty(Type collectionType)
		{
			return null;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB4")]
		[Address(RVA = "0x50BD80", Offset = "0x50B180", VA = "0x1050BD80")]
		private static InvalidOperationException CreateMissingAddMethodException(Type type, string inheritFrom, Type argumentType)
		{
			return null;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB5")]
		[Address(RVA = "0x50BE40", Offset = "0x50B240", VA = "0x1050BE40")]
		internal static Type GetGenericListItemType(Type type)
		{
			return null;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000CB6")]
		[Address(RVA = "0x50C1D0", Offset = "0x50B5D0", VA = "0x1050C1D0")]
		static TypeData()
		{
		}

		// Token: 0x040006A5 RID: 1701
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006A5")]
		private Type type;

		// Token: 0x040006A6 RID: 1702
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006A6")]
		private string elementName;

		// Token: 0x040006A7 RID: 1703
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006A7")]
		private SchemaTypes sType;

		// Token: 0x040006A8 RID: 1704
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006A8")]
		private Type listItemType;

		// Token: 0x040006A9 RID: 1705
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006A9")]
		private string typeName;

		// Token: 0x040006AA RID: 1706
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006AA")]
		private string fullTypeName;

		// Token: 0x040006AB RID: 1707
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006AB")]
		private TypeData listItemTypeData;

		// Token: 0x040006AC RID: 1708
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40006AC")]
		private TypeData mappedType;

		// Token: 0x040006AD RID: 1709
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006AD")]
		private XmlSchemaPatternFacet facet;

		// Token: 0x040006AE RID: 1710
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40006AE")]
		private MethodInfo typeConvertor;

		// Token: 0x040006AF RID: 1711
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40006AF")]
		private bool hasPublicConstructor;

		// Token: 0x040006B0 RID: 1712
		[FieldOffset(Offset = "0x31")]
		[Token(Token = "0x40006B0")]
		private bool nullableOverride;

		// Token: 0x040006B1 RID: 1713
		[Token(Token = "0x40006B1")]
		private static string[] keywords;
	}
}
