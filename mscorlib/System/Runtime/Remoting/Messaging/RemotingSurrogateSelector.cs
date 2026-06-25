using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Selects the remoting surrogate that can be used to serialize an object that derives from a <see cref="T:System.MarshalByRefObject" />.</summary>
	// Token: 0x020004D5 RID: 1237
	[Token(Token = "0x20004D5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class RemotingSurrogateSelector : ISurrogateSelector
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Messaging.RemotingSurrogateSelector" /> class.</summary>
		// Token: 0x0600261F RID: 9759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600261F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public RemotingSurrogateSelector()
		{
		}

		/// <summary>Returns the appropriate surrogate for the given type in the given context.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> for which the surrogate is requested.</param>
		/// <param name="context">The source or destination of serialization.</param>
		/// <param name="ssout">When this method returns, contains an <see cref="T:System.Runtime.Serialization.ISurrogateSelector" /> that is appropriate for the specified object type. This parameter is passed uninitialized.</param>
		/// <returns>The appropriate surrogate for the given type in the given context.</returns>
		// Token: 0x06002620 RID: 9760 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002620")]
		[Address(RVA = "0x5FC910", Offset = "0x5FBD10", VA = "0x105FC910", Slot = "5")]
		public virtual ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout)
		{
			return null;
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002621")]
		[Address(RVA = "0x5FCAA0", Offset = "0x5FBEA0", VA = "0x105FCAA0")]
		static RemotingSurrogateSelector()
		{
		}

		// Token: 0x0400163A RID: 5690
		[Token(Token = "0x400163A")]
		private static Type s_cachedTypeObjRef;

		// Token: 0x0400163B RID: 5691
		[Token(Token = "0x400163B")]
		private static ObjRefSurrogate _objRefSurrogate;

		// Token: 0x0400163C RID: 5692
		[Token(Token = "0x400163C")]
		private static RemotingSurrogate _objRemotingSurrogate;

		// Token: 0x0400163D RID: 5693
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400163D")]
		private ISurrogateSelector _next;
	}
}
