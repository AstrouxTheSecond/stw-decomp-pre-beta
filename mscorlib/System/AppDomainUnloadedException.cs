using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when an attempt is made to access an unloaded application domain.</summary>
	// Token: 0x020000A9 RID: 169
	[Token(Token = "0x20000A9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class AppDomainUnloadedException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AppDomainUnloadedException" /> class.</summary>
		// Token: 0x0600047B RID: 1147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047B")]
		[Address(RVA = "0x989AA0", Offset = "0x988EA0", VA = "0x10989AA0")]
		public AppDomainUnloadedException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AppDomainUnloadedException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x0600047C RID: 1148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047C")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected AppDomainUnloadedException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
