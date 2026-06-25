using System;
using System.Collections;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Messaging.IMethodReturnMessage" /> interface to create a message that acts as a method response on a remote object.</summary>
	// Token: 0x020004CE RID: 1230
	[Token(Token = "0x20004CE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Serializable]
	public class MethodResponse : IMethodReturnMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage
	{
		// Token: 0x060025E4 RID: 9700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025E4")]
		[Address(RVA = "0x5EBF30", Offset = "0x5EB330", VA = "0x105EBF30")]
		internal MethodResponse(Exception e, IMethodCallMessage msg)
		{
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025E5")]
		[Address(RVA = "0x5F6520", Offset = "0x5F5920", VA = "0x105F6520")]
		internal MethodResponse(object returnValue, object[] outArgs, LogicalCallContext callCtx, IMethodCallMessage msg)
		{
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025E6")]
		[Address(RVA = "0x5F6270", Offset = "0x5F5670", VA = "0x105F6270")]
		internal MethodResponse(IMethodCallMessage msg, CADMethodReturnMessage retmsg)
		{
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025E7")]
		[Address(RVA = "0x5F5F00", Offset = "0x5F5300", VA = "0x105F5F00")]
		internal MethodResponse(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025E8")]
		[Address(RVA = "0x5F5BD0", Offset = "0x5F4FD0", VA = "0x105F5BD0")]
		internal void InitMethodProperty(string key, object value)
		{
		}

		/// <summary>Gets the number of arguments passed to the method.</summary>
		/// <returns>A <see cref="T:System.Int32" /> that represents the number of arguments passed to a method.</returns>
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x00015120 File Offset: 0x00013320
		[Token(Token = "0x17000572")]
		public int ArgCount
		{
			[Token(Token = "0x60025E9")]
			[Address(RVA = "0x5F6590", Offset = "0x5F5990", VA = "0x105F6590", Slot = "7")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an array of arguments passed to the method.</summary>
		/// <returns>An array of type <see cref="T:System.Object" /> that represents the arguments passed to a method.</returns>
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000573")]
		public object[] Args
		{
			[Token(Token = "0x60025EA")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the exception thrown during the method call, or <see langword="null" /> if the method did not throw an exception.</summary>
		/// <returns>The <see cref="T:System.Exception" /> thrown during the method call, or <see langword="null" /> if the method did not throw an exception.</returns>
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000574")]
		public Exception Exception
		{
			[Token(Token = "0x60025EB")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> for the current method call.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> for the current method call.</returns>
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000575")]
		public LogicalCallContext LogicalCallContext
		{
			[Token(Token = "0x60025EC")]
			[Address(RVA = "0x5F65B0", Offset = "0x5F59B0", VA = "0x105F65B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Reflection.MethodBase" /> of the called method.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodBase" /> of the called method.</returns>
		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000576")]
		public MethodBase MethodBase
		{
			[Token(Token = "0x60025ED")]
			[Address(RVA = "0x5F6600", Offset = "0x5F5A00", VA = "0x105F6600", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the invoked method.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the name of the invoked method.</returns>
		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000577")]
		public string MethodName
		{
			[Token(Token = "0x60025EE")]
			[Address(RVA = "0x5F6720", Offset = "0x5F5B20", VA = "0x105F6720", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that contains the method signature.</summary>
		/// <returns>A <see cref="T:System.Object" /> that contains the method signature.</returns>
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060025EF RID: 9711 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000578")]
		public object MethodSignature
		{
			[Token(Token = "0x60025EF")]
			[Address(RVA = "0x5F6770", Offset = "0x5F5B70", VA = "0x105F6770", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an array of arguments in the method call that are marked as <see langword="ref" /> or <see langword="out" /> parameters.</summary>
		/// <returns>An array of type <see cref="T:System.Object" /> that represents the arguments in the method call that are marked as <see langword="ref" /> or <see langword="out" /> parameters.</returns>
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000579")]
		public object[] OutArgs
		{
			[Token(Token = "0x60025F0")]
			[Address(RVA = "0x5F67F0", Offset = "0x5F5BF0", VA = "0x105F67F0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</returns>
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700057A")]
		public virtual IDictionary Properties
		{
			[Token(Token = "0x60025F1")]
			[Address(RVA = "0x5EC040", Offset = "0x5EB440", VA = "0x105EC040", Slot = "22")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the return value of the method call.</summary>
		/// <returns>A <see cref="T:System.Object" /> that represents the return value of the method call.</returns>
		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700057B")]
		public object ReturnValue
		{
			[Token(Token = "0x60025F2")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the full type name of the remote object on which the method call is being made.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the full type name of the remote object on which the method call is being made.</returns>
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700057C")]
		public string TypeName
		{
			[Token(Token = "0x60025F3")]
			[Address(RVA = "0x5F6990", Offset = "0x5F5D90", VA = "0x105F6990", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) of the remote object on which the method call is being made.</summary>
		/// <returns>The URI of a remote object.</returns>
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025F5 RID: 9717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700057D")]
		public string Uri
		{
			[Token(Token = "0x60025F4")]
			[Address(RVA = "0x5F5EB0", Offset = "0x5F52B0", VA = "0x105F5EB0", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025F5")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025F7 RID: 9719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700057E")]
		string IInternalMessage.Uri
		{
			[Token(Token = "0x60025F6")]
			[Address(RVA = "0x5F5EB0", Offset = "0x5F52B0", VA = "0x105F5EB0", Slot = "20")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025F7")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430", Slot = "21")]
			set
			{
			}
		}

		/// <summary>Gets a method argument, as an object, at a specified index.</summary>
		/// <param name="argNum">The index of the requested argument.</param>
		/// <returns>The method argument as an object.</returns>
		// Token: 0x060025F8 RID: 9720 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025F8")]
		[Address(RVA = "0x5F5920", Offset = "0x5F4D20", VA = "0x105F5920", Slot = "15")]
		public object GetArg(int argNum)
		{
			return null;
		}

		/// <summary>The <see cref="M:System.Runtime.Remoting.Messaging.MethodResponse.GetObjectData(System.Runtime.Serialization.SerializationInfo,System.Runtime.Serialization.StreamingContext)" /> method is not implemented.</summary>
		/// <param name="info">Data for serializing or deserializing the remote object.</param>
		/// <param name="context">Context of a certain serialized stream.</param>
		// Token: 0x060025F9 RID: 9721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025F9")]
		[Address(RVA = "0x5F5950", Offset = "0x5F4D50", VA = "0x105F5950", Slot = "23")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700057F")]
		Identity IInternalMessage.TargetIdentity
		{
			[Token(Token = "0x60025FA")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "18")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025FB")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50", Slot = "19")]
			set
			{
			}
		}

		// Token: 0x04001615 RID: 5653
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001615")]
		private string _methodName;

		// Token: 0x04001616 RID: 5654
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001616")]
		private string _uri;

		// Token: 0x04001617 RID: 5655
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001617")]
		private string _typeName;

		// Token: 0x04001618 RID: 5656
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001618")]
		private MethodBase _methodBase;

		// Token: 0x04001619 RID: 5657
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001619")]
		private object _returnValue;

		// Token: 0x0400161A RID: 5658
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400161A")]
		private Exception _exception;

		// Token: 0x0400161B RID: 5659
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400161B")]
		private Type[] _methodSignature;

		// Token: 0x0400161C RID: 5660
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400161C")]
		private ArgInfo _inArgInfo;

		// Token: 0x0400161D RID: 5661
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400161D")]
		private object[] _args;

		// Token: 0x0400161E RID: 5662
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400161E")]
		private object[] _outArgs;

		// Token: 0x0400161F RID: 5663
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400161F")]
		private IMethodCallMessage _callMsg;

		// Token: 0x04001620 RID: 5664
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001620")]
		private LogicalCallContext _callContext;

		// Token: 0x04001621 RID: 5665
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001621")]
		private Identity _targetIdentity;

		/// <summary>Specifies an <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		// Token: 0x04001622 RID: 5666
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001622")]
		protected IDictionary ExternalProperties;

		/// <summary>Specifies an <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		// Token: 0x04001623 RID: 5667
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001623")]
		protected IDictionary InternalProperties;
	}
}
