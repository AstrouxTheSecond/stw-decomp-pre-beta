using System;
using System.Collections;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Messaging.IMethodCallMessage" /> interface to create a request message that acts as a method call on a remote object.</summary>
	// Token: 0x020004CA RID: 1226
	[Token(Token = "0x20004CA")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Serializable]
	public class MethodCall : IMethodCallMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage
	{
		// Token: 0x060025A9 RID: 9641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025A9")]
		[Address(RVA = "0x5EBD70", Offset = "0x5EB170", VA = "0x105EBD70")]
		internal MethodCall(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025AA")]
		[Address(RVA = "0x5F54A0", Offset = "0x5F48A0", VA = "0x105F54A0")]
		internal MethodCall(CADMethodCallMessage msg)
		{
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025AB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal MethodCall()
		{
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025AC")]
		[Address(RVA = "0x5F4750", Offset = "0x5F3B50", VA = "0x105F4750")]
		internal void CopyFrom(IMethodMessage call)
		{
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025AD")]
		[Address(RVA = "0x5F4BE0", Offset = "0x5F3FE0", VA = "0x105F4BE0", Slot = "19")]
		internal virtual void InitMethodProperty(string key, object value)
		{
		}

		/// <summary>The <see cref="M:System.Runtime.Remoting.Messaging.MethodCall.GetObjectData(System.Runtime.Serialization.SerializationInfo,System.Runtime.Serialization.StreamingContext)" /> method is not implemented.</summary>
		/// <param name="info">The data for serializing or deserializing the remote object.</param>
		/// <param name="context">The context of a certain serialized stream.</param>
		// Token: 0x060025AE RID: 9646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025AE")]
		[Address(RVA = "0x5F4880", Offset = "0x5F3C80", VA = "0x105F4880", Slot = "20")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the number of arguments passed to a method.</summary>
		/// <returns>A <see cref="T:System.Int32" /> that represents the number of arguments passed to a method.</returns>
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x00015060 File Offset: 0x00013260
		[Token(Token = "0x1700055A")]
		public int ArgCount
		{
			[Token(Token = "0x60025AF")]
			[Address(RVA = "0x5F5690", Offset = "0x5F4A90", VA = "0x105F5690", Slot = "4")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an array of arguments passed to a method.</summary>
		/// <returns>An array of type <see cref="T:System.Object" /> that represents the arguments passed to a method.</returns>
		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700055B")]
		public object[] Args
		{
			[Token(Token = "0x60025B0")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> for the current method call.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> for the current method call.</returns>
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700055C")]
		public LogicalCallContext LogicalCallContext
		{
			[Token(Token = "0x60025B1")]
			[Address(RVA = "0x5F56F0", Offset = "0x5F4AF0", VA = "0x105F56F0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Reflection.MethodBase" /> of the called method.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodBase" /> of the called method.</returns>
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700055D")]
		public MethodBase MethodBase
		{
			[Token(Token = "0x60025B2")]
			[Address(RVA = "0x5F5740", Offset = "0x5F4B40", VA = "0x105F5740", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the invoked method.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the name of the invoked method.</returns>
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700055E")]
		public string MethodName
		{
			[Token(Token = "0x60025B3")]
			[Address(RVA = "0x5F5770", Offset = "0x5F4B70", VA = "0x105F5770", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that contains the method signature.</summary>
		/// <returns>A <see cref="T:System.Object" /> that contains the method signature.</returns>
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060025B4 RID: 9652 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700055F")]
		public object MethodSignature
		{
			[Token(Token = "0x60025B4")]
			[Address(RVA = "0x5F57B0", Offset = "0x5F4BB0", VA = "0x105F57B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</returns>
		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000560")]
		public virtual IDictionary Properties
		{
			[Token(Token = "0x60025B5")]
			[Address(RVA = "0x5EBF00", Offset = "0x5EB300", VA = "0x105EBF00", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025B6")]
		[Address(RVA = "0x5F4B60", Offset = "0x5F3F60", VA = "0x105F4B60", Slot = "22")]
		internal virtual void InitDictionary()
		{
		}

		/// <summary>Gets the full type name of the remote object on which the method call is being made.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the full type name of the remote object on which the method call is being made.</returns>
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000561")]
		public string TypeName
		{
			[Token(Token = "0x60025B7")]
			[Address(RVA = "0x5F58D0", Offset = "0x5F4CD0", VA = "0x105F58D0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the Uniform Resource Identifier (URI) of the remote object on which the method call is being made.</summary>
		/// <returns>The URI of a remote object.</returns>
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025B9 RID: 9657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000562")]
		public string Uri
		{
			[Token(Token = "0x60025B8")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025B9")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000563")]
		string IInternalMessage.Uri
		{
			[Token(Token = "0x60025BA")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "17")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025BB")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "18")]
			set
			{
			}
		}

		/// <summary>Gets a method argument, as an object, at a specified index.</summary>
		/// <param name="argNum">The index of the requested argument.</param>
		/// <returns>The method argument as an object.</returns>
		// Token: 0x060025BC RID: 9660 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025BC")]
		[Address(RVA = "0x5F4850", Offset = "0x5F3C50", VA = "0x105F4850", Slot = "12")]
		public object GetArg(int argNum)
		{
			return null;
		}

		/// <summary>Initializes a <see cref="T:System.Runtime.Remoting.Messaging.MethodCall" />.</summary>
		// Token: 0x060025BD RID: 9661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025BD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "23")]
		public virtual void Init()
		{
		}

		/// <summary>Sets method information from previously initialized remoting message properties.</summary>
		// Token: 0x060025BE RID: 9662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025BE")]
		[Address(RVA = "0x5F4E90", Offset = "0x5F4290", VA = "0x105F4E90")]
		public void ResolveMethod()
		{
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025BF")]
		[Address(RVA = "0x5F4560", Offset = "0x5F3960", VA = "0x105F4560")]
		private Type CastTo(string clientType, Type serverType)
		{
			return null;
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60025C0")]
		[Address(RVA = "0x5F4AD0", Offset = "0x5F3ED0", VA = "0x105F4AD0")]
		private static string GetTypeNameFromAssemblyQualifiedName(string aqname)
		{
			return null;
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060025C2 RID: 9666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000564")]
		Identity IInternalMessage.TargetIdentity
		{
			[Token(Token = "0x60025C1")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "15")]
			get
			{
				return null;
			}
			[Token(Token = "0x60025C2")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160", Slot = "16")]
			set
			{
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000565")]
		private Type[] GenericArguments
		{
			[Token(Token = "0x60025C3")]
			[Address(RVA = "0x5F56B0", Offset = "0x5F4AB0", VA = "0x105F56B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04001602 RID: 5634
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001602")]
		private string _uri;

		// Token: 0x04001603 RID: 5635
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001603")]
		private string _typeName;

		// Token: 0x04001604 RID: 5636
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001604")]
		private string _methodName;

		// Token: 0x04001605 RID: 5637
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001605")]
		private object[] _args;

		// Token: 0x04001606 RID: 5638
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001606")]
		private Type[] _methodSignature;

		// Token: 0x04001607 RID: 5639
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001607")]
		private MethodBase _methodBase;

		// Token: 0x04001608 RID: 5640
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001608")]
		private LogicalCallContext _callContext;

		// Token: 0x04001609 RID: 5641
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001609")]
		private Identity _targetIdentity;

		// Token: 0x0400160A RID: 5642
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400160A")]
		private Type[] _genericArguments;

		/// <summary>An <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		// Token: 0x0400160B RID: 5643
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400160B")]
		protected IDictionary ExternalProperties;

		/// <summary>An <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		// Token: 0x0400160C RID: 5644
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400160C")]
		protected IDictionary InternalProperties;
	}
}
