using System;
using System.Collections;
using System.Runtime.Remoting.Metadata;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Defines utility methods for use by the .NET Framework remoting infrastructure.</summary>
	// Token: 0x0200045B RID: 1115
	[Token(Token = "0x200045B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class InternalRemotingServices
	{
		/// <summary>Gets an appropriate SOAP-related attribute for the specified class member or method parameter.</summary>
		/// <param name="reflectionObject">A class member or method parameter.</param>
		/// <returns>The SOAP-related attribute for the specified class member or method parameter.</returns>
		// Token: 0x06002363 RID: 9059 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002363")]
		[Address(RVA = "0x5F04C0", Offset = "0x5EF8C0", VA = "0x105F04C0")]
		public static SoapAttribute GetCachedSoapAttribute(object reflectionObject)
		{
			return null;
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002364")]
		[Address(RVA = "0x5F08B0", Offset = "0x5EFCB0", VA = "0x105F08B0")]
		static InternalRemotingServices()
		{
		}

		// Token: 0x04001504 RID: 5380
		[Token(Token = "0x4001504")]
		private static Hashtable _soapAttributes;
	}
}
