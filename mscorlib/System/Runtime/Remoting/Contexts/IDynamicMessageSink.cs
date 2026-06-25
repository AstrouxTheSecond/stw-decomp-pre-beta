using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	/// <summary>Indicates that the implementing message sink will be provided by dynamically registered properties.</summary>
	// Token: 0x0200048D RID: 1165
	[Token(Token = "0x200048D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IDynamicMessageSink
	{
		/// <summary>Indicates that a call is returning.</summary>
		/// <param name="replyMsg">A reply message.</param>
		/// <param name="bCliSide">A value of <see langword="true" /> if the method is invoked on the client side and <see langword="false" /> if it is invoked on the server side.</param>
		/// <param name="bAsync">A value of <see langword="true" /> if this is an asynchronic call and <see langword="false" /> if it is a synchronic call.</param>
		// Token: 0x060024AA RID: 9386
		[Token(Token = "0x60024AA")]
		[Address(Slot = "0")]
		void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync);

		/// <summary>Indicates that a call is starting.</summary>
		/// <param name="reqMsg">A request message.</param>
		/// <param name="bCliSide">A value of <see langword="true" /> if the method is invoked on the client side and <see langword="false" /> if the method is on the server side.</param>
		/// <param name="bAsync">A value of <see langword="true" /> if this is an asynchronic call and <see langword="false" /> if it is a synchronic call.</param>
		// Token: 0x060024AB RID: 9387
		[Token(Token = "0x60024AB")]
		[Address(Slot = "1")]
		void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync);
	}
}
