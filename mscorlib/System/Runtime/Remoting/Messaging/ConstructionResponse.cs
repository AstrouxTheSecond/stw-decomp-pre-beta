using System;
using System.Collections;
using System.Runtime.Remoting.Activation;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Activation.IConstructionReturnMessage" /> interface to create a message that responds to a call to instantiate a remote object.</summary>
	// Token: 0x020004BE RID: 1214
	[Token(Token = "0x20004BE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Serializable]
	public class ConstructionResponse : MethodResponse, IConstructionReturnMessage, IMethodReturnMessage, IMethodMessage, IMessage
	{
		// Token: 0x0600257F RID: 9599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600257F")]
		[Address(RVA = "0x5EBFD0", Offset = "0x5EB3D0", VA = "0x105EBFD0")]
		internal ConstructionResponse(object resultObject, LogicalCallContext callCtx, IMethodCallMessage msg)
		{
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002580")]
		[Address(RVA = "0x5EBF30", Offset = "0x5EB330", VA = "0x105EBF30")]
		internal ConstructionResponse(Exception e, IMethodCallMessage msg)
		{
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002581")]
		[Address(RVA = "0x5EBFB0", Offset = "0x5EB3B0", VA = "0x105EBFB0")]
		internal ConstructionResponse(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</returns>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000542")]
		public override IDictionary Properties
		{
			[Token(Token = "0x6002582")]
			[Address(RVA = "0x5EC040", Offset = "0x5EB440", VA = "0x105EC040", Slot = "22")]
			get
			{
				return null;
			}
		}
	}
}
