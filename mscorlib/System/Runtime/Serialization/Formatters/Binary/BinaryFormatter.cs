using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	/// <summary>Serializes and deserializes an object, or an entire graph of connected objects, in binary format.</summary>
	// Token: 0x0200043C RID: 1084
	[Token(Token = "0x200043C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class BinaryFormatter
	{
		/// <summary>Gets or sets the behavior of the deserializer with regards to finding and loading assemblies.</summary>
		/// <returns>One of the <see cref="T:System.Runtime.Serialization.Formatters.FormatterAssemblyStyle" /> values that specifies the deserializer behavior.</returns>
		// Token: 0x170004A9 RID: 1193
		// (set) Token: 0x0600223B RID: 8763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004A9")]
		public FormatterAssemblyStyle AssemblyFormat
		{
			[Token(Token = "0x600223B")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Runtime.Serialization.ISurrogateSelector" /> that controls type substitution during serialization and deserialization.</summary>
		/// <returns>The surrogate selector to use with this formatter.</returns>
		// Token: 0x170004AA RID: 1194
		// (set) Token: 0x0600223C RID: 8764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004AA")]
		public ISurrogateSelector SurrogateSelector
		{
			[Token(Token = "0x600223C")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "4")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter" /> class with default values.</summary>
		// Token: 0x0600223D RID: 8765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600223D")]
		[Address(RVA = "0x65F6E0", Offset = "0x65EAE0", VA = "0x1065F6E0")]
		public BinaryFormatter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter" /> class with a given surrogate selector and streaming context.</summary>
		/// <param name="selector">The <see cref="T:System.Runtime.Serialization.ISurrogateSelector" /> to use. Can be <see langword="null" />.</param>
		/// <param name="context">The source and destination for the serialized data.</param>
		// Token: 0x0600223E RID: 8766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600223E")]
		[Address(RVA = "0x65F6A0", Offset = "0x65EAA0", VA = "0x1065F6A0")]
		public BinaryFormatter(ISurrogateSelector selector, StreamingContext context)
		{
		}

		/// <summary>Deserializes the specified stream into an object graph.</summary>
		/// <param name="serializationStream">The stream from which to deserialize the object graph.</param>
		/// <returns>The top (root) of the object graph.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="serializationStream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <paramref name="serializationStream" /> supports seeking, but its length is 0.  
		///  -or-  
		///  The target type is a <see cref="T:System.Decimal" />, but the value is out of range of the <see cref="T:System.Decimal" /> type.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x0600223F RID: 8767 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600223F")]
		[Address(RVA = "0x65EFF0", Offset = "0x65E3F0", VA = "0x1065EFF0", Slot = "5")]
		public object Deserialize(Stream serializationStream)
		{
			return null;
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002240")]
		[Address(RVA = "0x65F010", Offset = "0x65E410", VA = "0x1065F010")]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck)
		{
			return null;
		}

		/// <summary>Deserializes the specified stream into an object graph. The provided <see cref="T:System.Runtime.Remoting.Messaging.HeaderHandler" /> handles any headers in that stream.</summary>
		/// <param name="serializationStream">The stream from which to deserialize the object graph.</param>
		/// <param name="handler">The <see cref="T:System.Runtime.Remoting.Messaging.HeaderHandler" /> that handles any headers in the <paramref name="serializationStream" />. Can be <see langword="null" />.</param>
		/// <returns>The deserialized object or the top object (root) of the object graph.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="serializationStream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <paramref name="serializationStream" /> supports seeking, but its length is 0.  
		///  -or-  
		///  The target type is a <see cref="T:System.Decimal" />, but the value is out of range of the <see cref="T:System.Decimal" /> type.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x06002241 RID: 8769 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002241")]
		[Address(RVA = "0x65F220", Offset = "0x65E620", VA = "0x1065F220", Slot = "6")]
		public object Deserialize(Stream serializationStream, HeaderHandler handler)
		{
			return null;
		}

		/// <summary>Serializes the object, or graph of objects with the specified top (root), to the given stream.</summary>
		/// <param name="serializationStream">The stream to which the graph is to be serialized.</param>
		/// <param name="graph">The object at the root of the graph to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="serializationStream" /> is <see langword="null" />.  
		///  -or-  
		///  The <paramref name="graph" /> is null.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An error has occurred during serialization, such as if an object in the <paramref name="graph" /> parameter is not marked as serializable.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x06002242 RID: 8770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002242")]
		[Address(RVA = "0x65F630", Offset = "0x65EA30", VA = "0x1065F630", Slot = "7")]
		public void Serialize(Stream serializationStream, object graph)
		{
		}

		/// <summary>Serializes the object, or graph of objects with the specified top (root), to the given stream attaching the provided headers.</summary>
		/// <param name="serializationStream">The stream to which the object is to be serialized.</param>
		/// <param name="graph">The object at the root of the graph to serialize.</param>
		/// <param name="headers">Remoting headers to include in the serialization. Can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="serializationStream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An error has occurred during serialization, such as if an object in the <paramref name="graph" /> parameter is not marked as serializable.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x06002243 RID: 8771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002243")]
		[Address(RVA = "0x65F440", Offset = "0x65E840", VA = "0x1065F440", Slot = "8")]
		public void Serialize(Stream serializationStream, object graph, Header[] headers)
		{
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002244")]
		[Address(RVA = "0x65F460", Offset = "0x65E860", VA = "0x1065F460")]
		internal void Serialize(Stream serializationStream, object graph, Header[] headers, bool fCheck)
		{
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002245")]
		[Address(RVA = "0x65F240", Offset = "0x65E640", VA = "0x1065F240")]
		internal static TypeInformation GetTypeInformation(Type type)
		{
			return null;
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002246")]
		[Address(RVA = "0x65F650", Offset = "0x65EA50", VA = "0x1065F650")]
		static BinaryFormatter()
		{
		}

		// Token: 0x04001407 RID: 5127
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001407")]
		internal ISurrogateSelector m_surrogates;

		// Token: 0x04001408 RID: 5128
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001408")]
		internal StreamingContext m_context;

		// Token: 0x04001409 RID: 5129
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001409")]
		internal SerializationBinder m_binder;

		// Token: 0x0400140A RID: 5130
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400140A")]
		internal FormatterTypeStyle m_typeFormat;

		// Token: 0x0400140B RID: 5131
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400140B")]
		internal FormatterAssemblyStyle m_assemblyFormat;

		// Token: 0x0400140C RID: 5132
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400140C")]
		internal TypeFilterLevel m_securityLevel;

		// Token: 0x0400140D RID: 5133
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400140D")]
		internal object[] m_crossAppDomainArray;

		// Token: 0x0400140E RID: 5134
		[Token(Token = "0x400140E")]
		private static Dictionary<Type, TypeInformation> typeNameCache;
	}
}
