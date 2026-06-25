using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when the <see cref="Overload:System.Threading.Semaphore.Release" /> method is called on a semaphore whose count is already at the maximum.</summary>
	// Token: 0x02000317 RID: 791
	[Token(Token = "0x2000317")]
	[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x1D100", Offset = "0x1C500")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x1D100", Offset = "0x1C500")]
	[Serializable]
	public class SemaphoreFullException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SemaphoreFullException" /> class with default values.</summary>
		// Token: 0x06001BFE RID: 7166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BFE")]
		[Address(RVA = "0x88A140", Offset = "0x889540", VA = "0x1088A140")]
		public SemaphoreFullException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SemaphoreFullException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.</param>
		// Token: 0x06001BFF RID: 7167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BFF")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected SemaphoreFullException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
