using System;
using System.Collections;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Activation.IConstructionCallMessage" /> interface to create a request message that constitutes a constructor call on a remote object.</summary>
	// Token: 0x020004BC RID: 1212
	[Token(Token = "0x20004BC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Serializable]
	public class ConstructionCall : MethodCall, IConstructionCallMessage, IMessage, IMethodCallMessage, IMethodMessage
	{
		// Token: 0x0600256A RID: 9578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600256A")]
		[Address(RVA = "0x5EBD30", Offset = "0x5EB130", VA = "0x105EBD30")]
		internal ConstructionCall(Type type)
		{
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600256B")]
		[Address(RVA = "0x5EBD70", Offset = "0x5EB170", VA = "0x105EBD70")]
		internal ConstructionCall(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600256C")]
		[Address(RVA = "0x5EBAC0", Offset = "0x5EAEC0", VA = "0x105EBAC0", Slot = "22")]
		internal override void InitDictionary()
		{
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x00015030 File Offset: 0x00013230
		// (set) Token: 0x0600256E RID: 9582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700053A")]
		internal bool IsContextOk
		{
			[Token(Token = "0x600256D")]
			[Address(RVA = "0x39EAF0", Offset = "0x39DEF0", VA = "0x1039EAF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600256E")]
			[Address(RVA = "0x39EB30", Offset = "0x39DF30", VA = "0x1039EB30")]
			set
			{
			}
		}

		/// <summary>Gets the type of the remote object to activate.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the remote object to activate.</returns>
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x0600256F RID: 9583 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700053B")]
		public Type ActivationType
		{
			[Token(Token = "0x600256F")]
			[Address(RVA = "0x5EBE00", Offset = "0x5EB200", VA = "0x105EBE00", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the full type name of the remote object to activate.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the full type name of the remote object to activate.</returns>
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06002570 RID: 9584 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700053C")]
		public string ActivationTypeName
		{
			[Token(Token = "0x6002570")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0", Slot = "25")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the activator that activates the remote object.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.Activation.IActivator" /> that activates the remote object.</returns>
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06002571 RID: 9585 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002572 RID: 9586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700053D")]
		public IActivator Activator
		{
			[Token(Token = "0x6002571")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980", Slot = "26")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002572")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0", Slot = "27")]
			set
			{
			}
		}

		/// <summary>Gets the call site activation attributes for the remote object.</summary>
		/// <returns>An array of type <see cref="T:System.Object" /> containing the call site activation attributes for the remote object.</returns>
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06002573 RID: 9587 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700053E")]
		public object[] CallSiteActivationAttributes
		{
			[Token(Token = "0x6002573")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "28")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002574")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		internal void SetActivationAttributes(object[] attributes)
		{
		}

		/// <summary>Gets a list of properties that define the context in which the remote object is to be created.</summary>
		/// <returns>A <see cref="T:System.Collections.IList" /> that contains a list of properties that define the context in which the remote object is to be created.</returns>
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06002575 RID: 9589 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700053F")]
		public IList ContextProperties
		{
			[Token(Token = "0x6002575")]
			[Address(RVA = "0x5EBEB0", Offset = "0x5EB2B0", VA = "0x105EBEB0", Slot = "29")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002576")]
		[Address(RVA = "0x5EBB80", Offset = "0x5EAF80", VA = "0x105EBB80", Slot = "19")]
		internal override void InitMethodProperty(string key, object value)
		{
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002577")]
		[Address(RVA = "0x5EB9F0", Offset = "0x5EADF0", VA = "0x105EB9F0", Slot = "20")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> interface that represents a collection of the remoting message's properties.</returns>
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06002578 RID: 9592 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000540")]
		public override IDictionary Properties
		{
			[Token(Token = "0x6002578")]
			[Address(RVA = "0x5EBF00", Offset = "0x5EB300", VA = "0x105EBF00", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06002579 RID: 9593 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600257A RID: 9594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000541")]
		internal RemotingProxy SourceProxy
		{
			[Token(Token = "0x6002579")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
			[Token(Token = "0x600257A")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			set
			{
			}
		}

		// Token: 0x040015F4 RID: 5620
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40015F4")]
		private IActivator _activator;

		// Token: 0x040015F5 RID: 5621
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40015F5")]
		private object[] _activationAttributes;

		// Token: 0x040015F6 RID: 5622
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40015F6")]
		private IList _contextProperties;

		// Token: 0x040015F7 RID: 5623
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40015F7")]
		private Type _activationType;

		// Token: 0x040015F8 RID: 5624
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40015F8")]
		private string _activationTypeName;

		// Token: 0x040015F9 RID: 5625
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40015F9")]
		private bool _isContextOk;

		// Token: 0x040015FA RID: 5626
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40015FA")]
		[NonSerialized]
		private RemotingProxy _sourceProxy;
	}
}
