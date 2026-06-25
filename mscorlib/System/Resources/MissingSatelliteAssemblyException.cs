using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>The exception that is thrown when the satellite assembly for the resources of the default culture is missing.</summary>
	// Token: 0x020001EB RID: 491
	[Token(Token = "0x20001EB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class MissingSatelliteAssemblyException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.MissingSatelliteAssemblyException" /> class with default properties.</summary>
		// Token: 0x06001236 RID: 4662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001236")]
		[Address(RVA = "0x6959F0", Offset = "0x694DF0", VA = "0x106959F0")]
		public MissingSatelliteAssemblyException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.MissingSatelliteAssemblyException" /> class with a specified error message and the name of a neutral culture.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="cultureName">The name of the neutral culture.</param>
		// Token: 0x06001237 RID: 4663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001237")]
		[Address(RVA = "0x695A40", Offset = "0x694E40", VA = "0x10695A40")]
		public MissingSatelliteAssemblyException(string message, string cultureName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.MissingSatelliteAssemblyException" /> class from serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination of the exception.</param>
		// Token: 0x06001238 RID: 4664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001238")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected MissingSatelliteAssemblyException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000988 RID: 2440
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000988")]
		private string _cultureName;
	}
}
