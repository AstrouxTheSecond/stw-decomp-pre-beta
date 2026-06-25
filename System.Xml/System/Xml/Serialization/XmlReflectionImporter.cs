using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Generates mappings to XML schema element declarations, including literal XML Schema Definition (XSD) message parts in a Web Services Description Language (WSDL) document, for .NET Framework types or Web service method information. </summary>
	// Token: 0x02000131 RID: 305
	[Token(Token = "0x2000131")]
	public class XmlReflectionImporter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlReflectionImporter" /> class using the specified XML serialization overrides and default XML namespace. </summary>
		/// <param name="attributeOverrides">An object that overrides how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class serializes mapped types.</param>
		/// <param name="defaultNamespace">The default XML namespace to use for imported type mappings.</param>
		// Token: 0x06000D2B RID: 3371 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0x979610", Offset = "0x978A10", VA = "0x10979610")]
		public XmlReflectionImporter(XmlAttributeOverrides attributeOverrides, string defaultNamespace)
		{
		}

		/// <summary>Generates a mapping to an XML Schema element for a specified .NET Framework type. </summary>
		/// <param name="type">The .NET Framework type for which to generate a type mapping.</param>
		/// <returns>Internal .NET Framework mapping of a type to an XML Schema element.</returns>
		// Token: 0x06000D2C RID: 3372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2C")]
		[Address(RVA = "0x978D50", Offset = "0x978150", VA = "0x10978D50")]
		public XmlTypeMapping ImportTypeMapping(Type type)
		{
			return null;
		}

		/// <summary>Generates a mapping to an XML Schema element for a .NET Framework type, using the specified type and namespace. </summary>
		/// <param name="type">The .NET Framework type for which to generate a type mapping.</param>
		/// <param name="defaultNamespace">The default XML namespace to use.</param>
		/// <returns>Internal .NET Framework mapping of a type to an XML Schema element.</returns>
		// Token: 0x06000D2D RID: 3373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0x978D70", Offset = "0x978170", VA = "0x10978D70")]
		public XmlTypeMapping ImportTypeMapping(Type type, string defaultNamespace)
		{
			return null;
		}

		/// <summary>Generates a mapping to an XML Schema element for a .NET Framework type, using the specified type, attribute, and namespace. </summary>
		/// <param name="type">The .NET Framework type for which to generate a type mapping.</param>
		/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> attribute that is applied to the type.</param>
		/// <param name="defaultNamespace">The default XML namespace to use.</param>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlTypeMapping" /> that contains the internal .NET Framework mapping of a type to an XML Schema element.</returns>
		// Token: 0x06000D2E RID: 3374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0x978C10", Offset = "0x978010", VA = "0x10978C10")]
		public XmlTypeMapping ImportTypeMapping(Type type, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2F")]
		[Address(RVA = "0x9788A0", Offset = "0x977CA0", VA = "0x109788A0")]
		private XmlTypeMapping ImportTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D30")]
		[Address(RVA = "0x974520", Offset = "0x973920", VA = "0x10974520")]
		private XmlTypeMapping CreateTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultXmlType, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D31")]
		[Address(RVA = "0x976700", Offset = "0x975B00", VA = "0x10976700")]
		private XmlTypeMapping ImportClassMapping(Type type, XmlRootAttribute root, string defaultNamespace, bool isBaseType = false)
		{
			return null;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0x975870", Offset = "0x974C70", VA = "0x10975870")]
		private XmlTypeMapping ImportClassMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, bool isBaseType = false)
		{
			return null;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D33")]
		[Address(RVA = "0x9794D0", Offset = "0x9788D0", VA = "0x109794D0")]
		private void RegisterDerivedMap(XmlTypeMapping map, XmlTypeMapping derivedMap)
		{
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D34")]
		[Address(RVA = "0x975380", Offset = "0x974780", VA = "0x10975380")]
		private string GetTypeNamespace(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D35")]
		[Address(RVA = "0x978420", Offset = "0x977820", VA = "0x10978420")]
		private XmlTypeMapping ImportListMapping(Type type, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel)
		{
			return null;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D36")]
		[Address(RVA = "0x9779D0", Offset = "0x976DD0", VA = "0x109779D0")]
		private XmlTypeMapping ImportListMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel)
		{
			return null;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D37")]
		[Address(RVA = "0x978D90", Offset = "0x978190", VA = "0x10978D90")]
		private XmlTypeMapping ImportXmlNodeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0x978480", Offset = "0x977880", VA = "0x10978480")]
		private XmlTypeMapping ImportPrimitiveMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D39")]
		[Address(RVA = "0x9773A0", Offset = "0x9767A0", VA = "0x109773A0")]
		private XmlTypeMapping ImportEnumMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3A")]
		[Address(RVA = "0x979000", Offset = "0x978400", VA = "0x10979000")]
		private XmlTypeMapping ImportXmlSerializableMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D3B")]
		[Address(RVA = "0x9778E0", Offset = "0x976CE0", VA = "0x109778E0")]
		private void ImportIncludedTypes(Type type, string defaultNamespace)
		{
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3C")]
		[Address(RVA = "0x974A20", Offset = "0x973E20", VA = "0x10974A20")]
		private List<XmlReflectionMember> GetReflectionMembers(Type type)
		{
			return null;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3D")]
		[Address(RVA = "0x973BC0", Offset = "0x972FC0", VA = "0x10973BC0")]
		private XmlTypeMapMember CreateMapMember(Type declaringType, XmlReflectionMember rmember, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3E")]
		[Address(RVA = "0x976770", Offset = "0x975B70", VA = "0x10976770")]
		private XmlTypeMapElementInfoList ImportElementInfo(Type cls, string defaultName, string defaultNamespace, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts)
		{
			return null;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3F")]
		[Address(RVA = "0x975460", Offset = "0x974860", VA = "0x10975460")]
		private XmlTypeMapElementInfoList ImportAnyElementInfo(string defaultNamespace, XmlReflectionMember rmember, XmlTypeMapMemberElement member, XmlAttributes atts)
		{
			return null;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D40")]
		[Address(RVA = "0x9785D0", Offset = "0x9779D0", VA = "0x109785D0")]
		private void ImportTextElementInfo(XmlTypeMapElementInfoList list, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts, string defaultNamespace)
		{
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00006D80 File Offset: 0x00004F80
		[Token(Token = "0x6000D41")]
		[Address(RVA = "0x973B80", Offset = "0x972F80", VA = "0x10973B80")]
		private bool CanBeNull(TypeData type)
		{
			return default(bool);
		}

		/// <summary>Includes mappings for a type for later use when import methods are invoked. </summary>
		/// <param name="type">The .NET Framework type for which to save type mapping information.</param>
		// Token: 0x06000D42 RID: 3394 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D42")]
		[Address(RVA = "0x9791B0", Offset = "0x9785B0", VA = "0x109791B0")]
		public void IncludeType(Type type)
		{
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D43")]
		[Address(RVA = "0x9748E0", Offset = "0x973CE0", VA = "0x109748E0")]
		private object GetDefaultValue(TypeData typeData, object defaultValue)
		{
			return null;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000D44")]
		[Address(RVA = "0x9795D0", Offset = "0x9789D0", VA = "0x109795D0")]
		static XmlReflectionImporter()
		{
		}

		// Token: 0x040006F3 RID: 1779
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006F3")]
		private string initialDefaultNamespace;

		// Token: 0x040006F4 RID: 1780
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006F4")]
		private XmlAttributeOverrides attributeOverrides;

		// Token: 0x040006F5 RID: 1781
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F5")]
		private ArrayList includedTypes;

		// Token: 0x040006F6 RID: 1782
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006F6")]
		private ReflectionHelper helper;

		// Token: 0x040006F7 RID: 1783
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006F7")]
		private int arrayChoiceCount;

		// Token: 0x040006F8 RID: 1784
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006F8")]
		private ArrayList relatedMaps;

		// Token: 0x040006F9 RID: 1785
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006F9")]
		private bool allowPrivateTypes;

		// Token: 0x040006FA RID: 1786
		[Token(Token = "0x40006FA")]
		private static readonly string errSimple;

		// Token: 0x040006FB RID: 1787
		[Token(Token = "0x40006FB")]
		private static readonly string errSimple2;

		// Token: 0x02000132 RID: 306
		[Token(Token = "0x2000132")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000D45 RID: 3397 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000D45")]
			[Address(RVA = "0x9739A0", Offset = "0x972DA0", VA = "0x109739A0")]
			static <>c()
			{
			}

			// Token: 0x06000D46 RID: 3398 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D46")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000D47 RID: 3399 RVA: 0x00006D98 File Offset: 0x00004F98
			[Token(Token = "0x6000D47")]
			[Address(RVA = "0x9738D0", Offset = "0x972CD0", VA = "0x109738D0")]
			internal int <ImportClassMapping>b__28_0(XmlReflectionMember m1, XmlReflectionMember m2)
			{
				return 0;
			}

			// Token: 0x040006FC RID: 1788
			[Token(Token = "0x40006FC")]
			public static readonly XmlReflectionImporter.<>c <>9;

			// Token: 0x040006FD RID: 1789
			[Token(Token = "0x40006FD")]
			public static Comparison<XmlReflectionMember> <>9__28_0;
		}
	}
}
