using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when a call is made to the <see cref="M:System.Threading.Thread.Abort(System.Object)" /> method. This class cannot be inherited.</summary>
	// Token: 0x02000324 RID: 804
	[Token(Token = "0x2000324")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class ThreadAbortException : SystemException
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C5F")]
		[Address(RVA = "0x9D5670", Offset = "0x9D4A70", VA = "0x109D5670")]
		private ThreadAbortException()
		{
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C60")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		internal ThreadAbortException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
