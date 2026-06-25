using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Enables access to objects across application domain boundaries in applications that support remoting.</summary>
	// Token: 0x02000177 RID: 375
	[Token(Token = "0x2000177")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	[StructLayout(0)]
	public abstract class MarshalByRefObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.MarshalByRefObject" /> class.</summary>
		// Token: 0x06000E68 RID: 3688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E68")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected MarshalByRefObject()
		{
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015A")]
		internal ServerIdentity ObjectIdentity
		{
			[Token(Token = "0x6000E69")]
			[Address(RVA = "0x8311B0", Offset = "0x8305B0", VA = "0x108311B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E6A")]
			[Address(RVA = "0x831200", Offset = "0x830600", VA = "0x10831200")]
			set
			{
			}
		}

		/// <summary>Creates an object that contains all the relevant information required to generate a proxy used to communicate with a remote object.</summary>
		/// <param name="requestedType">The <see cref="T:System.Type" /> of the object that the new <see cref="T:System.Runtime.Remoting.ObjRef" /> will reference.</param>
		/// <returns>Information required to generate a proxy.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">This instance is not a valid remoting object.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x06000E6B RID: 3691 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E6B")]
		[Address(RVA = "0x831110", Offset = "0x830510", VA = "0x10831110", Slot = "4")]
		public virtual ObjRef CreateObjRef(Type requestedType)
		{
			return null;
		}

		/// <summary>Obtains a lifetime service object to control the lifetime policy for this instance.</summary>
		/// <returns>An object of type <see cref="T:System.Runtime.Remoting.Lifetime.ILease" /> used to control the lifetime policy for this instance. This is the current lifetime service object for this instance if one exists; otherwise, a new lifetime service object initialized to the value of the <see cref="P:System.Runtime.Remoting.Lifetime.LifetimeServices.LeaseManagerPollTime" /> property.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x06000E6C RID: 3692 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E6C")]
		[Address(RVA = "0x831160", Offset = "0x830560", VA = "0x10831160", Slot = "5")]
		public virtual object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x0400060D RID: 1549
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400060D")]
		[NonSerialized]
		private object _identity;
	}
}
