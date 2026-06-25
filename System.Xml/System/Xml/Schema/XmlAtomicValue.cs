using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the typed value of a validated XML element or attribute. The <see cref="T:System.Xml.Schema.XmlAtomicValue" /> class cannot be inherited.</summary>
	// Token: 0x02000209 RID: 521
	[Token(Token = "0x2000209")]
	public sealed class XmlAtomicValue : XPathItem, ICloneable
	{
		// Token: 0x0600148C RID: 5260 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600148C")]
		[Address(RVA = "0x7595A0", Offset = "0x7589A0", VA = "0x107595A0")]
		internal XmlAtomicValue(XmlSchemaType xmlType, bool value)
		{
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600148D")]
		[Address(RVA = "0x759410", Offset = "0x758810", VA = "0x10759410")]
		internal XmlAtomicValue(XmlSchemaType xmlType, DateTime value)
		{
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600148E")]
		[Address(RVA = "0x759830", Offset = "0x758C30", VA = "0x10759830")]
		internal XmlAtomicValue(XmlSchemaType xmlType, double value)
		{
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600148F")]
		[Address(RVA = "0x759620", Offset = "0x758A20", VA = "0x10759620")]
		internal XmlAtomicValue(XmlSchemaType xmlType, int value)
		{
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001490")]
		[Address(RVA = "0x759520", Offset = "0x758920", VA = "0x10759520")]
		internal XmlAtomicValue(XmlSchemaType xmlType, long value)
		{
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001491")]
		[Address(RVA = "0x7598B0", Offset = "0x758CB0", VA = "0x107598B0")]
		internal XmlAtomicValue(XmlSchemaType xmlType, string value)
		{
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001492")]
		[Address(RVA = "0x7596A0", Offset = "0x758AA0", VA = "0x107596A0")]
		internal XmlAtomicValue(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver)
		{
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001493")]
		[Address(RVA = "0x759490", Offset = "0x758890", VA = "0x10759490")]
		internal XmlAtomicValue(XmlSchemaType xmlType, object value)
		{
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001494")]
		[Address(RVA = "0x759940", Offset = "0x758D40", VA = "0x10759940")]
		internal XmlAtomicValue(XmlSchemaType xmlType, object value, IXmlNamespaceResolver nsResolver)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlAtomicValue.Clone" />.</summary>
		/// <returns>Returns a copy of this <see cref="T:System.Xml.Schema.XmlAtomicValue" /> object.</returns>
		// Token: 0x06001495 RID: 5269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001495")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "15")]
		object ICloneable.Clone()
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaType" /> for the validated XML element or attribute.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaType" /> for the validated XML element or attribute.</returns>
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700057E")]
		public override XmlSchemaType XmlType
		{
			[Token(Token = "0x6001496")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the Microsoft .NET Framework type of the validated XML element or attribute.</summary>
		/// <returns>The .NET Framework type of the validated XML element or attribute. The default value is <see cref="T:System.String" />.</returns>
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700057F")]
		public override Type ValueType
		{
			[Token(Token = "0x6001497")]
			[Address(RVA = "0x75A1A0", Offset = "0x7595A0", VA = "0x1075A1A0", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the current validated XML element or attribute as a boxed object of the most appropriate Microsoft .NET Framework type according to its schema type.</summary>
		/// <returns>The current validated XML element or attribute as a boxed object of the most appropriate .NET Framework type.</returns>
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000580")]
		public override object TypedValue
		{
			[Token(Token = "0x6001498")]
			[Address(RVA = "0x759A80", Offset = "0x758E80", VA = "0x10759A80", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the validated XML element or attribute's value as a <see cref="T:System.Boolean" />.</summary>
		/// <returns>The validated XML element or attribute's value as a <see cref="T:System.Boolean" />.</returns>
		/// <exception cref="T:System.FormatException">The validated XML element or attribute's value is not in the correct format for the <see cref="T:System.Boolean" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Boolean" /> is not valid.</exception>
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x00009408 File Offset: 0x00007608
		[Token(Token = "0x17000581")]
		public override bool ValueAsBoolean
		{
			[Token(Token = "0x6001499")]
			[Address(RVA = "0x759C60", Offset = "0x759060", VA = "0x10759C60", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the validated XML element or attribute's value as a <see cref="T:System.DateTime" />.</summary>
		/// <returns>The validated XML element or attribute's value as a <see cref="T:System.DateTime" />.</returns>
		/// <exception cref="T:System.FormatException">The validated XML element or attribute's value is not in the correct format for the <see cref="T:System.DateTime" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.DateTime" /> is not valid.</exception>
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x00009420 File Offset: 0x00007620
		[Token(Token = "0x17000582")]
		public override DateTime ValueAsDateTime
		{
			[Token(Token = "0x600149A")]
			[Address(RVA = "0x759D70", Offset = "0x759170", VA = "0x10759D70", Slot = "9")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the validated XML element or attribute's value as a <see cref="T:System.Double" />.</summary>
		/// <returns>The validated XML element or attribute's value as a <see cref="T:System.Double" />.</returns>
		/// <exception cref="T:System.FormatException">The validated XML element or attribute's value is not in the correct format for the <see cref="T:System.Double" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Double" /> is not valid.</exception>
		/// <exception cref="T:System.OverflowException">The attempted cast resulted in an overflow.</exception>
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x00009438 File Offset: 0x00007638
		[Token(Token = "0x17000583")]
		public override double ValueAsDouble
		{
			[Token(Token = "0x600149B")]
			[Address(RVA = "0x759E80", Offset = "0x759280", VA = "0x10759E80", Slot = "10")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Gets the validated XML element or attribute's value as an <see cref="T:System.Int32" />.</summary>
		/// <returns>The validated XML element or attribute's value as an <see cref="T:System.Int32" />.</returns>
		/// <exception cref="T:System.FormatException">The validated XML element or attribute's value is not in the correct format for the <see cref="T:System.Int32" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Int32" /> is not valid.</exception>
		/// <exception cref="T:System.OverflowException">The attempted cast resulted in an overflow.</exception>
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x00009450 File Offset: 0x00007650
		[Token(Token = "0x17000584")]
		public override int ValueAsInt
		{
			[Token(Token = "0x600149C")]
			[Address(RVA = "0x759F80", Offset = "0x759380", VA = "0x10759F80", Slot = "11")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the validated XML element or attribute's value as an <see cref="T:System.Int64" />.</summary>
		/// <returns>The validated XML element or attribute's value as an <see cref="T:System.Int64" />.</returns>
		/// <exception cref="T:System.FormatException">The validated XML element or attribute's value is not in the correct format for the <see cref="T:System.Int64" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Int64" /> is not valid.</exception>
		/// <exception cref="T:System.OverflowException">The attempted cast resulted in an overflow.</exception>
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x00009468 File Offset: 0x00007668
		[Token(Token = "0x17000585")]
		public override long ValueAsLong
		{
			[Token(Token = "0x600149D")]
			[Address(RVA = "0x75A090", Offset = "0x759490", VA = "0x1075A090", Slot = "12")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Returns the validated XML element or attribute's value as the type specified using the <see cref="T:System.Xml.IXmlNamespaceResolver" /> object specified to resolve namespace prefixes.</summary>
		/// <param name="type">The type to return the validated XML element or attribute's value as.</param>
		/// <param name="nsResolver">The <see cref="T:System.Xml.IXmlNamespaceResolver" /> object used to resolve namespace prefixes.</param>
		/// <returns>The value of the validated XML element or attribute as the type requested.</returns>
		/// <exception cref="T:System.FormatException">The validated XML element or attribute's value is not in the correct format for the target type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast is not valid.</exception>
		/// <exception cref="T:System.OverflowException">The attempted cast resulted in an overflow.</exception>
		// Token: 0x0600149E RID: 5278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600149E")]
		[Address(RVA = "0x759250", Offset = "0x758650", VA = "0x10759250", Slot = "14")]
		public override object ValueAs(Type type, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		/// <summary>Gets the <see langword="string" /> value of the validated XML element or attribute.</summary>
		/// <returns>The <see langword="string" /> value of the validated XML element or attribute.</returns>
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000586")]
		public override string Value
		{
			[Token(Token = "0x600149F")]
			[Address(RVA = "0x75A1D0", Offset = "0x7595D0", VA = "0x1075A1D0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see langword="string" /> value of the validated XML element or attribute.</summary>
		/// <returns>The <see langword="string" /> value of the validated XML element or attribute.</returns>
		// Token: 0x060014A0 RID: 5280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014A0")]
		[Address(RVA = "0x37F3E0", Offset = "0x37E7E0", VA = "0x1037F3E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014A1")]
		[Address(RVA = "0x7591B0", Offset = "0x7585B0", VA = "0x107591B0")]
		private string GetPrefixFromQName(string value)
		{
			return null;
		}

		// Token: 0x04000B68 RID: 2920
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B68")]
		private XmlSchemaType xmlType;

		// Token: 0x04000B69 RID: 2921
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B69")]
		private object objVal;

		// Token: 0x04000B6A RID: 2922
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B6A")]
		private TypeCode clrType;

		// Token: 0x04000B6B RID: 2923
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B6B")]
		private XmlAtomicValue.Union unionVal;

		// Token: 0x04000B6C RID: 2924
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B6C")]
		private XmlAtomicValue.NamespacePrefixForQName nsPrefix;

		// Token: 0x0200020A RID: 522
		[Token(Token = "0x200020A")]
		[StructLayout(2)]
		private struct Union
		{
			// Token: 0x04000B6D RID: 2925
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B6D")]
			public bool boolVal;

			// Token: 0x04000B6E RID: 2926
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B6E")]
			public double dblVal;

			// Token: 0x04000B6F RID: 2927
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B6F")]
			public long i64Val;

			// Token: 0x04000B70 RID: 2928
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B70")]
			public int i32Val;

			// Token: 0x04000B71 RID: 2929
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B71")]
			public DateTime dtVal;
		}

		// Token: 0x0200020B RID: 523
		[Token(Token = "0x200020B")]
		private class NamespacePrefixForQName : IXmlNamespaceResolver
		{
			// Token: 0x060014A2 RID: 5282 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60014A2")]
			[Address(RVA = "0x458580", Offset = "0x457980", VA = "0x10458580")]
			public NamespacePrefixForQName(string prefix, string ns)
			{
			}

			// Token: 0x060014A3 RID: 5283 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60014A3")]
			[Address(RVA = "0x7527D0", Offset = "0x751BD0", VA = "0x107527D0", Slot = "5")]
			public string LookupNamespace(string prefix)
			{
				return null;
			}

			// Token: 0x060014A4 RID: 5284 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60014A4")]
			[Address(RVA = "0x752800", Offset = "0x751C00", VA = "0x10752800", Slot = "6")]
			public string LookupPrefix(string namespaceName)
			{
				return null;
			}

			// Token: 0x060014A5 RID: 5285 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60014A5")]
			[Address(RVA = "0x752760", Offset = "0x751B60", VA = "0x10752760", Slot = "4")]
			public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
			{
				return null;
			}

			// Token: 0x04000B72 RID: 2930
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B72")]
			public string prefix;

			// Token: 0x04000B73 RID: 2931
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B73")]
			public string ns;
		}
	}
}
