using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Provides several methods for using and publishing remoted objects in SOAP format.</summary>
	// Token: 0x0200046A RID: 1130
	[Token(Token = "0x200046A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SoapServices
	{
		/// <summary>Gets the default XML namespace prefix that should be used for XML encoding of a common language runtime class that has an assembly, but no native namespace.</summary>
		/// <returns>The default XML namespace prefix that should be used for XML encoding of a common language runtime class that has an assembly, but no native namespace.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D9")]
		public static string XmlNsForClrTypeWithAssembly
		{
			[Token(Token = "0x60023F5")]
			[Address(RVA = "0x6740D0", Offset = "0x6734D0", VA = "0x106740D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the XML namespace prefix that should be used for XML encoding of a common language runtime class that is part of the mscorlib.dll file.</summary>
		/// <returns>The XML namespace prefix that should be used for XML encoding of a common language runtime class that is part of the mscorlib.dll file.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060023F6 RID: 9206 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004DA")]
		public static string XmlNsForClrTypeWithNs
		{
			[Token(Token = "0x60023F6")]
			[Address(RVA = "0x674130", Offset = "0x673530", VA = "0x10674130")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the default XML namespace prefix that should be used for XML encoding of a common language runtime class that has both a common language runtime namespace and an assembly.</summary>
		/// <returns>The default XML namespace prefix that should be used for XML encoding of a common language runtime class that has both a common language runtime namespace and an assembly.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004DB")]
		public static string XmlNsForClrTypeWithNsAndAssembly
		{
			[Token(Token = "0x60023F7")]
			[Address(RVA = "0x674100", Offset = "0x673500", VA = "0x10674100")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the common language runtime type namespace name from the provided namespace and assembly names.</summary>
		/// <param name="typeNamespace">The namespace that is to be coded.</param>
		/// <param name="assemblyName">The name of the assembly that is to be coded.</param>
		/// <returns>The common language runtime type namespace name from the provided namespace and assembly names.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="assemblyName" /> and <paramref name="typeNamespace" /> parameters are both either <see langword="null" /> or empty.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023F8 RID: 9208 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023F8")]
		[Address(RVA = "0x673170", Offset = "0x672570", VA = "0x10673170")]
		public static string CodeXmlNamespaceForClrTypeNamespace(string typeNamespace, string assemblyName)
		{
			return null;
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023F9")]
		[Address(RVA = "0x673480", Offset = "0x672880", VA = "0x10673480")]
		private static string GetNameKey(string name, string namspace)
		{
			return null;
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023FA")]
		[Address(RVA = "0x673350", Offset = "0x672750", VA = "0x10673350")]
		private static string GetAssemblyName(MethodBase mb)
		{
			return null;
		}

		/// <summary>Returns XML element information that should be used when serializing the given type.</summary>
		/// <param name="type">The object <see cref="T:System.Type" /> for which the XML element and namespace names were requested.</param>
		/// <param name="xmlElement">When this method returns, contains a <see cref="T:System.String" /> that holds the XML element name of the specified object type. This parameter is passed uninitialized.</param>
		/// <param name="xmlNamespace">When this method returns, contains a <see cref="T:System.String" /> that holds the XML namespace name of the specified object type. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the requested values have been set flagged with <see cref="T:System.Runtime.Remoting.Metadata.SoapTypeAttribute" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023FB RID: 9211 RVA: 0x00014B50 File Offset: 0x00012D50
		[Token(Token = "0x60023FB")]
		[Address(RVA = "0x6734D0", Offset = "0x6728D0", VA = "0x106734D0")]
		public static bool GetXmlElementForInteropType(Type type, out string xmlElement, out string xmlNamespace)
		{
			return default(bool);
		}

		/// <summary>Retrieves the XML namespace used during remote calls of the method specified in the given <see cref="T:System.Reflection.MethodBase" />.</summary>
		/// <param name="mb">The <see cref="T:System.Reflection.MethodBase" /> of the method for which the XML namespace was requested.</param>
		/// <returns>The XML namespace used during remote calls of the specified method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023FC RID: 9212 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023FC")]
		[Address(RVA = "0x673580", Offset = "0x672980", VA = "0x10673580")]
		public static string GetXmlNamespaceForMethodCall(MethodBase mb)
		{
			return null;
		}

		/// <summary>Retrieves the XML namespace used during the generation of responses to the remote call to the method specified in the given <see cref="T:System.Reflection.MethodBase" />.</summary>
		/// <param name="mb">The <see cref="T:System.Reflection.MethodBase" /> of the method for which the XML namespace was requested.</param>
		/// <returns>The XML namespace used during the generation of responses to a remote method call.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023FD RID: 9213 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023FD")]
		[Address(RVA = "0x673620", Offset = "0x672A20", VA = "0x10673620")]
		public static string GetXmlNamespaceForMethodResponse(MethodBase mb)
		{
			return null;
		}

		/// <summary>Returns XML type information that should be used when serializing the given <see cref="T:System.Type" />.</summary>
		/// <param name="type">The object <see cref="T:System.Type" /> for which the XML element and namespace names were requested.</param>
		/// <param name="xmlType">The XML type of the specified object <see cref="T:System.Type" />.</param>
		/// <param name="xmlTypeNamespace">The XML type namespace of the specified object <see cref="T:System.Type" />.</param>
		/// <returns>
		///   <see langword="true" /> if the requested values have been set flagged with <see cref="T:System.Runtime.Remoting.Metadata.SoapTypeAttribute" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023FE RID: 9214 RVA: 0x00014B68 File Offset: 0x00012D68
		[Token(Token = "0x60023FE")]
		[Address(RVA = "0x6736C0", Offset = "0x672AC0", VA = "0x106736C0")]
		public static bool GetXmlTypeForInteropType(Type type, out string xmlType, out string xmlTypeNamespace)
		{
			return default(bool);
		}

		/// <summary>Preloads every <see cref="T:System.Type" /> found in the specified <see cref="T:System.Reflection.Assembly" /> from the information found in the <see cref="T:System.Runtime.Remoting.Metadata.SoapTypeAttribute" /> associated with each type.</summary>
		/// <param name="assembly">The <see cref="T:System.Reflection.Assembly" /> for each type of which to call <see cref="M:System.Runtime.Remoting.SoapServices.PreLoad(System.Type)" />.</param>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023FF RID: 9215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023FF")]
		[Address(RVA = "0x673760", Offset = "0x672B60", VA = "0x10673760")]
		public static void PreLoad(Assembly assembly)
		{
		}

		/// <summary>Preloads the given <see cref="T:System.Type" /> based on values set in a <see cref="T:System.Runtime.Remoting.Metadata.SoapTypeAttribute" /> on the type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to preload.</param>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x06002400 RID: 9216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002400")]
		[Address(RVA = "0x673810", Offset = "0x672C10", VA = "0x10673810")]
		public static void PreLoad(Type type)
		{
		}

		/// <summary>Associates the given XML element name and namespace with a run-time type that should be used for deserialization.</summary>
		/// <param name="xmlElement">The XML element name to use in deserialization.</param>
		/// <param name="xmlNamespace">The XML namespace to use in deserialization.</param>
		/// <param name="type">The run-time <see cref="T:System.Type" /> to use in deserialization.</param>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x06002401 RID: 9217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002401")]
		[Address(RVA = "0x673D20", Offset = "0x673120", VA = "0x10673D20")]
		public static void RegisterInteropXmlElement(string xmlElement, string xmlNamespace, Type type)
		{
		}

		/// <summary>Associates the given XML type name and namespace with the run-time type that should be used for deserialization.</summary>
		/// <param name="xmlType">The XML type to use in deserialization.</param>
		/// <param name="xmlTypeNamespace">The XML namespace to use in deserialization.</param>
		/// <param name="type">The run-time <see cref="T:System.Type" /> to use in deserialization.</param>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x06002402 RID: 9218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002402")]
		[Address(RVA = "0x673E90", Offset = "0x673290", VA = "0x10673E90")]
		public static void RegisterInteropXmlType(string xmlType, string xmlTypeNamespace, Type type)
		{
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002403")]
		[Address(RVA = "0x6732D0", Offset = "0x6726D0", VA = "0x106732D0")]
		private static string EncodeNs(string ns)
		{
			return null;
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002404")]
		[Address(RVA = "0x674000", Offset = "0x673400", VA = "0x10674000")]
		static SoapServices()
		{
		}

		// Token: 0x04001540 RID: 5440
		[Token(Token = "0x4001540")]
		private static Hashtable _xmlTypes;

		// Token: 0x04001541 RID: 5441
		[Token(Token = "0x4001541")]
		private static Hashtable _xmlElements;

		// Token: 0x04001542 RID: 5442
		[Token(Token = "0x4001542")]
		private static Hashtable _soapActions;

		// Token: 0x04001543 RID: 5443
		[Token(Token = "0x4001543")]
		private static Hashtable _soapActionsMethods;

		// Token: 0x04001544 RID: 5444
		[Token(Token = "0x4001544")]
		private static Hashtable _typeInfos;

		// Token: 0x0200046B RID: 1131
		[Token(Token = "0x200046B")]
		private class TypeInfo
		{
			// Token: 0x06002405 RID: 9221 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002405")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public TypeInfo()
			{
			}

			// Token: 0x04001545 RID: 5445
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001545")]
			public Hashtable Attributes;

			// Token: 0x04001546 RID: 5446
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001546")]
			public Hashtable Elements;
		}
	}
}
