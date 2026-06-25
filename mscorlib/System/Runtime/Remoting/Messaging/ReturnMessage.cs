using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Holds a message returned in response to a method call on a remote object.</summary>
	// Token: 0x020004D6 RID: 1238
	[Token(Token = "0x20004D6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class ReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage, IInternalMessage
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" /> class with all the information returning to the caller after the method call.</summary>
		/// <param name="ret">The object returned by the invoked method from which the current <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" /> instance originated.</param>
		/// <param name="outArgs">The objects returned from the invoked method as <see langword="out" /> parameters.</param>
		/// <param name="outArgsCount">The number of <see langword="out" /> parameters returned from the invoked method.</param>
		/// <param name="callCtx">The <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> of the method call.</param>
		/// <param name="mcm">The original method call to the invoked method.</param>
		// Token: 0x06002622 RID: 9762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002622")]
		[Address(RVA = "0x5FD0A0", Offset = "0x5FC4A0", VA = "0x105FD0A0")]
		public ReturnMessage(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" /> class.</summary>
		/// <param name="e">The exception that was thrown during execution of the remotely called method.</param>
		/// <param name="mcm">An <see cref="T:System.Runtime.Remoting.Messaging.IMethodCallMessage" /> with which to create an instance of the <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" /> class.</param>
		// Token: 0x06002623 RID: 9763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002623")]
		[Address(RVA = "0x5FD020", Offset = "0x5FC420", VA = "0x105FD020")]
		public ReturnMessage(Exception e, IMethodCallMessage mcm)
		{
		}

		/// <summary>Gets the number of arguments of the called method.</summary>
		/// <returns>The number of arguments of the called method.</returns>
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06002624 RID: 9764 RVA: 0x00015198 File Offset: 0x00013398
		[Token(Token = "0x17000590")]
		public int ArgCount
		{
			[Token(Token = "0x6002624")]
			[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100", Slot = "7")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a specified argument passed to the method called on the remote object.</summary>
		/// <returns>An argument passed to the method called on the remote object.</returns>
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000591")]
		public object[] Args
		{
			[Token(Token = "0x6002625")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> of the called method.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> of the called method.</returns>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000592")]
		public LogicalCallContext LogicalCallContext
		{
			[Token(Token = "0x6002626")]
			[Address(RVA = "0x5FD130", Offset = "0x5FC530", VA = "0x105FD130", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Reflection.MethodBase" /> of the called method.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodBase" /> of the called method.</returns>
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06002627 RID: 9767 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000593")]
		public MethodBase MethodBase
		{
			[Token(Token = "0x6002627")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the called method.</summary>
		/// <returns>The name of the method that the current <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" /> originated from.</returns>
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000594")]
		public string MethodName
		{
			[Token(Token = "0x6002628")]
			[Address(RVA = "0x5FD180", Offset = "0x5FC580", VA = "0x105FD180", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an array of <see cref="T:System.Type" /> objects containing the method signature.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects containing the method signature.</returns>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06002629 RID: 9769 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000595")]
		public object MethodSignature
		{
			[Token(Token = "0x6002629")]
			[Address(RVA = "0x5FD1D0", Offset = "0x5FC5D0", VA = "0x105FD1D0", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> of properties contained in the current <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> of properties contained in the current <see cref="T:System.Runtime.Remoting.Messaging.ReturnMessage" />.</returns>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000596")]
		public virtual IDictionary Properties
		{
			[Token(Token = "0x600262A")]
			[Address(RVA = "0x5FD370", Offset = "0x5FC770", VA = "0x105FD370", Slot = "21")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the type on which the remote method was called.</summary>
		/// <returns>The type name of the remote object on which the remote method was called.</returns>
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000597")]
		public string TypeName
		{
			[Token(Token = "0x600262B")]
			[Address(RVA = "0x5FD3C0", Offset = "0x5FC7C0", VA = "0x105FD3C0", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the URI of the remote object on which the remote method was called.</summary>
		/// <returns>The URI of the remote object on which the remote method was called.</returns>
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600262C RID: 9772 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600262D RID: 9773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000598")]
		public string Uri
		{
			[Token(Token = "0x600262C")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x600262D")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600262F RID: 9775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000599")]
		string IInternalMessage.Uri
		{
			[Token(Token = "0x600262E")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x600262F")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350", Slot = "20")]
			set
			{
			}
		}

		/// <summary>Returns a specified argument passed to the remote method during the method call.</summary>
		/// <param name="argNum">The zero-based index of the requested argument.</param>
		/// <returns>An argument passed to the remote method during the method call.</returns>
		// Token: 0x06002630 RID: 9776 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002630")]
		[Address(RVA = "0x458930", Offset = "0x457D30", VA = "0x10458930", Slot = "15")]
		public object GetArg(int argNum)
		{
			return null;
		}

		/// <summary>Gets the exception that was thrown during the remote method call.</summary>
		/// <returns>The exception thrown during the method call, or <see langword="null" /> if an exception did not occur during the call.</returns>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700059A")]
		public Exception Exception
		{
			[Token(Token = "0x6002631")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a specified object passed as an <see langword="out" /> or <see langword="ref" /> parameter to the called method.</summary>
		/// <returns>An object passed as an <see langword="out" /> or <see langword="ref" /> parameter to the called method.</returns>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700059B")]
		public object[] OutArgs
		{
			[Token(Token = "0x6002632")]
			[Address(RVA = "0x5FD2F0", Offset = "0x5FC6F0", VA = "0x105FD2F0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the object returned by the called method.</summary>
		/// <returns>The object returned by the called method.</returns>
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700059C")]
		public virtual object ReturnValue
		{
			[Token(Token = "0x6002633")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "22")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06002634 RID: 9780 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002635 RID: 9781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700059D")]
		Identity IInternalMessage.TargetIdentity
		{
			[Token(Token = "0x6002634")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980", Slot = "17")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002635")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0", Slot = "18")]
			set
			{
			}
		}

		// Token: 0x0400163E RID: 5694
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400163E")]
		private object[] _outArgs;

		// Token: 0x0400163F RID: 5695
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400163F")]
		private object[] _args;

		// Token: 0x04001640 RID: 5696
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001640")]
		private LogicalCallContext _callCtx;

		// Token: 0x04001641 RID: 5697
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001641")]
		private object _returnValue;

		// Token: 0x04001642 RID: 5698
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001642")]
		private string _uri;

		// Token: 0x04001643 RID: 5699
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001643")]
		private Exception _exception;

		// Token: 0x04001644 RID: 5700
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001644")]
		private MethodBase _methodBase;

		// Token: 0x04001645 RID: 5701
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001645")]
		private string _methodName;

		// Token: 0x04001646 RID: 5702
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001646")]
		private Type[] _methodSignature;

		// Token: 0x04001647 RID: 5703
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001647")]
		private string _typeName;

		// Token: 0x04001648 RID: 5704
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001648")]
		private MethodReturnDictionary _properties;

		// Token: 0x04001649 RID: 5705
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001649")]
		private Identity _targetIdentity;

		// Token: 0x0400164A RID: 5706
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400164A")]
		private ArgInfo _inArgInfo;
	}
}
