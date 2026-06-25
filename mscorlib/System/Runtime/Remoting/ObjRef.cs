using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Stores all relevant information required to generate a proxy in order to communicate with a remote object.</summary>
	// Token: 0x0200045C RID: 1116
	[Token(Token = "0x200045C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ObjRef : IObjectReference, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.ObjRef" /> class with default values.</summary>
		// Token: 0x06002365 RID: 9061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002365")]
		[Address(RVA = "0x5F7D70", Offset = "0x5F7170", VA = "0x105F7D70")]
		public ObjRef()
		{
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002366")]
		[Address(RVA = "0x5F80F0", Offset = "0x5F74F0", VA = "0x105F80F0")]
		internal ObjRef(string uri, IChannelInfo cinfo)
		{
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002367")]
		[Address(RVA = "0x5F7950", Offset = "0x5F6D50", VA = "0x105F7950")]
		internal ObjRef DeserializeInTheCurrentDomain(int domainId, byte[] tInfo)
		{
			return null;
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002368")]
		[Address(RVA = "0x5F7BA0", Offset = "0x5F6FA0", VA = "0x105F7BA0")]
		internal byte[] SerializeType()
		{
			return null;
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002369")]
		[Address(RVA = "0x5F7CC0", Offset = "0x5F70C0", VA = "0x105F7CC0")]
		internal ObjRef(Type type, string url, object remoteChannelData)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.ObjRef" /> class from serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination of the exception.</param>
		// Token: 0x0600236A RID: 9066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600236A")]
		[Address(RVA = "0x5F7DC0", Offset = "0x5F71C0", VA = "0x105F7DC0")]
		protected ObjRef(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x00014AA8 File Offset: 0x00012CA8
		[Token(Token = "0x170004CB")]
		internal bool IsReferenceToWellKnow
		{
			[Token(Token = "0x600236B")]
			[Address(RVA = "0x5F8120", Offset = "0x5F7520", VA = "0x105F8120")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Runtime.Remoting.IChannelInfo" /> for the <see cref="T:System.Runtime.Remoting.ObjRef" />.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.IChannelInfo" /> interface for the <see cref="T:System.Runtime.Remoting.ObjRef" />.</returns>
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004CC")]
		public virtual IChannelInfo ChannelInfo
		{
			[Token(Token = "0x600236C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Runtime.Remoting.IEnvoyInfo" /> for the <see cref="T:System.Runtime.Remoting.ObjRef" />.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.IEnvoyInfo" /> interface for the <see cref="T:System.Runtime.Remoting.ObjRef" />.</returns>
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600236E RID: 9070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004CD")]
		public virtual IEnvoyInfo EnvoyInfo
		{
			[Token(Token = "0x600236D")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x600236E")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Runtime.Remoting.IRemotingTypeInfo" /> for the object that the <see cref="T:System.Runtime.Remoting.ObjRef" /> describes.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.IRemotingTypeInfo" /> for the object that the <see cref="T:System.Runtime.Remoting.ObjRef" /> describes.</returns>
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002370 RID: 9072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004CE")]
		public virtual IRemotingTypeInfo TypeInfo
		{
			[Token(Token = "0x600236F")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002370")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the URI of the specific object instance.</summary>
		/// <returns>The URI of the specific object instance.</returns>
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002372 RID: 9074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004CF")]
		public virtual string URI
		{
			[Token(Token = "0x6002371")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002372")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Populates a specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the current <see cref="T:System.Runtime.Remoting.ObjRef" /> instance.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="context">The contextual information about the source or destination of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have serialization formatter permission.</exception>
		// Token: 0x06002373 RID: 9075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002373")]
		[Address(RVA = "0x5F7A10", Offset = "0x5F6E10", VA = "0x105F7A10", Slot = "13")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a reference to the remote object that the <see cref="T:System.Runtime.Remoting.ObjRef" /> describes.</summary>
		/// <param name="context">The context where the current object resides.</param>
		/// <returns>A reference to the remote object that the <see cref="T:System.Runtime.Remoting.ObjRef" /> describes.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have serialization formatter permission.</exception>
		// Token: 0x06002374 RID: 9076 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002374")]
		[Address(RVA = "0x5F7B10", Offset = "0x5F6F10", VA = "0x105F7B10", Slot = "14")]
		public virtual object GetRealObject(StreamingContext context)
		{
			return null;
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002375")]
		[Address(RVA = "0x5F7C30", Offset = "0x5F7030", VA = "0x105F7C30")]
		internal void UpdateChannelInfo()
		{
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D0")]
		internal Type ServerType
		{
			[Token(Token = "0x6002376")]
			[Address(RVA = "0x5F8180", Offset = "0x5F7580", VA = "0x105F8180")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002377")]
		[Address(RVA = "0x5F7C80", Offset = "0x5F7080", VA = "0x105F7C80")]
		static ObjRef()
		{
		}

		// Token: 0x04001505 RID: 5381
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001505")]
		private IChannelInfo channel_info;

		// Token: 0x04001506 RID: 5382
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001506")]
		private string uri;

		// Token: 0x04001507 RID: 5383
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001507")]
		private IRemotingTypeInfo typeInfo;

		// Token: 0x04001508 RID: 5384
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001508")]
		private IEnvoyInfo envoyInfo;

		// Token: 0x04001509 RID: 5385
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001509")]
		private int flags;

		// Token: 0x0400150A RID: 5386
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400150A")]
		private Type _serverType;

		// Token: 0x0400150B RID: 5387
		[Token(Token = "0x400150B")]
		private static int MarshalledObjectRef;

		// Token: 0x0400150C RID: 5388
		[Token(Token = "0x400150C")]
		private static int WellKnowObjectRef;
	}
}
