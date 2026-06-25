using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Proxies
{
	/// <summary>Provides base functionality for proxies.</summary>
	// Token: 0x02000475 RID: 1141
	[Token(Token = "0x2000475")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public abstract class RealProxy
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" /> class with default values.</summary>
		// Token: 0x06002428 RID: 9256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002428")]
		[Address(RVA = "0x5F9B30", Offset = "0x5F8F30", VA = "0x105F9B30")]
		protected RealProxy()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" /> class that represents a remote object of the specified <see cref="T:System.Type" />.</summary>
		/// <param name="classToProxy">The <see cref="T:System.Type" /> of the remote object for which to create a proxy.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="classToProxy" /> is not an interface, and is not derived from <see cref="T:System.MarshalByRefObject" />.</exception>
		// Token: 0x06002429 RID: 9257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002429")]
		[Address(RVA = "0x5F9C70", Offset = "0x5F9070", VA = "0x105F9C70")]
		protected RealProxy(Type classToProxy)
		{
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600242A")]
		[Address(RVA = "0x5F9C30", Offset = "0x5F9030", VA = "0x105F9C30")]
		internal RealProxy(Type classToProxy, ClientIdentity identity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" /> class.</summary>
		/// <param name="classToProxy">The <see cref="T:System.Type" /> of the remote object for which to create a proxy.</param>
		/// <param name="stub">A stub to associate with the new proxy instance.</param>
		/// <param name="stubData">The stub data to set for the specified stub and the new proxy instance.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="classToProxy" /> is not an interface, and is not derived from <see cref="T:System.MarshalByRefObject" />.</exception>
		// Token: 0x0600242B RID: 9259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600242B")]
		[Address(RVA = "0x5F9B50", Offset = "0x5F8F50", VA = "0x105F9B50")]
		protected RealProxy(Type classToProxy, IntPtr stub, object stubData)
		{
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600242C")]
		[Address(RVA = "0x5F8BC0", Offset = "0x5F7FC0", VA = "0x105F8BC0")]
		private static Type InternalGetProxyType(object transparentProxy)
		{
			return null;
		}

		/// <summary>Returns the <see cref="T:System.Type" /> of the object that the current instance of <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" /> represents.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the object that the current instance of <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" /> represents.</returns>
		// Token: 0x0600242D RID: 9261 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600242D")]
		[Address(RVA = "0x5F8A30", Offset = "0x5F7E30", VA = "0x105F8A30")]
		public Type GetProxiedType()
		{
			return null;
		}

		/// <summary>Adds the transparent proxy of the object represented by the current instance of <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" /> to the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> into which the transparent proxy is serialized.</param>
		/// <param name="context">The source and destination of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> or <paramref name="context" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have SerializationFormatter permission.</exception>
		// Token: 0x0600242E RID: 9262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600242E")]
		[Address(RVA = "0x5F89C0", Offset = "0x5F7DC0", VA = "0x105F89C0", Slot = "4")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002430 RID: 9264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E7")]
		internal Identity ObjectIdentity
		{
			[Token(Token = "0x600242F")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002430")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		/// <summary>When overridden in a derived class, invokes the method that is specified in the provided <see cref="T:System.Runtime.Remoting.Messaging.IMessage" /> on the remote object that is represented by the current instance.</summary>
		/// <param name="msg">A <see cref="T:System.Runtime.Remoting.Messaging.IMessage" /> that contains a <see cref="T:System.Collections.IDictionary" /> of information about the method call.</param>
		/// <returns>The message returned by the invoked method, containing the return value and any <see langword="out" /> or <see langword="ref" /> parameters.</returns>
		// Token: 0x06002431 RID: 9265
		[Token(Token = "0x6002431")]
		[Address(Slot = "5")]
		public abstract IMessage Invoke(IMessage msg);

		// Token: 0x06002432 RID: 9266 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002432")]
		[Address(RVA = "0x5F8BF0", Offset = "0x5F7FF0", VA = "0x105F8BF0")]
		internal static object PrivateInvoke(RealProxy rp, IMessage msg, out Exception exc, out object[] out_args)
		{
			return null;
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002433")]
		[Address(RVA = "0x5F8BD0", Offset = "0x5F7FD0", VA = "0x105F8BD0", Slot = "6")]
		internal virtual object InternalGetTransparentProxy(string className)
		{
			return null;
		}

		/// <summary>Returns the transparent proxy for the current instance of <see cref="T:System.Runtime.Remoting.Proxies.RealProxy" />.</summary>
		/// <returns>The transparent proxy for the current proxy instance.</returns>
		// Token: 0x06002434 RID: 9268 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002434")]
		[Address(RVA = "0x5F8AC0", Offset = "0x5F7EC0", VA = "0x105F8AC0", Slot = "7")]
		public virtual object GetTransparentProxy()
		{
			return null;
		}

		/// <summary>Attaches the current proxy instance to the specified remote <see cref="T:System.MarshalByRefObject" />.</summary>
		/// <param name="s">The <see cref="T:System.MarshalByRefObject" /> that the current proxy instance represents.</param>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have UnmanagedCode permission.</exception>
		// Token: 0x06002435 RID: 9269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002435")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		protected void AttachServer(MarshalByRefObject s)
		{
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002436")]
		[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
		internal void SetTargetDomain(int domainId)
		{
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002437")]
		[Address(RVA = "0x5F88F0", Offset = "0x5F7CF0", VA = "0x105F88F0")]
		internal object GetAppDomainTarget()
		{
			return null;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002438")]
		[Address(RVA = "0x5F96D0", Offset = "0x5F8AD0", VA = "0x105F96D0")]
		private static object[] ProcessResponse(IMethodReturnMessage mrm, MonoMethodMessage call)
		{
			return null;
		}

		// Token: 0x04001559 RID: 5465
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001559")]
		private Type class_to_proxy;

		// Token: 0x0400155A RID: 5466
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400155A")]
		internal Context _targetContext;

		// Token: 0x0400155B RID: 5467
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400155B")]
		internal MarshalByRefObject _server;

		// Token: 0x0400155C RID: 5468
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400155C")]
		private int _targetDomainId;

		// Token: 0x0400155D RID: 5469
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400155D")]
		internal string _targetUri;

		// Token: 0x0400155E RID: 5470
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400155E")]
		internal Identity _objectIdentity;

		// Token: 0x0400155F RID: 5471
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400155F")]
		private object _objTP;

		// Token: 0x04001560 RID: 5472
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001560")]
		private object _stubData;
	}
}
