using System;
using System.Collections;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Provides several methods for using and publishing remoted objects and proxies. This class cannot be inherited.</summary>
	// Token: 0x02000463 RID: 1123
	[Token(Token = "0x2000463")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class RemotingServices
	{
		// Token: 0x060023AE RID: 9134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023AE")]
		[Address(RVA = "0x672670", Offset = "0x671A70", VA = "0x10672670")]
		static RemotingServices()
		{
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023AF")]
		[Address(RVA = "0x671690", Offset = "0x670A90", VA = "0x10671690")]
		internal static object InternalExecute(MethodBase method, object obj, object[] parameters, out object[] out_args)
		{
			return null;
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B0")]
		[Address(RVA = "0x671050", Offset = "0x670450", VA = "0x10671050")]
		internal static MethodBase GetVirtualMethod(Type type, MethodBase method)
		{
			return null;
		}

		/// <summary>Returns a Boolean value that indicates whether the given object is a transparent proxy or a real object.</summary>
		/// <param name="proxy">The reference to the object to check.</param>
		/// <returns>A Boolean value that indicates whether the object specified in the <paramref name="proxy" /> parameter is a transparent proxy or a real object.</returns>
		// Token: 0x060023B1 RID: 9137 RVA: 0x00014B08 File Offset: 0x00012D08
		[Token(Token = "0x60023B1")]
		[Address(RVA = "0x671730", Offset = "0x670B30", VA = "0x10671730")]
		public static bool IsTransparentProxy(object proxy)
		{
			return default(bool);
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B2")]
		[Address(RVA = "0x671070", Offset = "0x670470", VA = "0x10671070")]
		internal static IMethodReturnMessage InternalExecuteMessage(MarshalByRefObject target, IMethodCallMessage reqMsg)
		{
			return null;
		}

		/// <summary>Creates a proxy for a well-known object, given the <see cref="T:System.Type" /> and URL.</summary>
		/// <param name="classToProxy">The <see cref="T:System.Type" /> of a well-known object on the server end to which you want to connect.</param>
		/// <param name="url">The URL of the server class.</param>
		/// <returns>A proxy to the remote object that points to an endpoint served by the specified well-known object.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060023B3 RID: 9139 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B3")]
		[Address(RVA = "0x66F240", Offset = "0x66E640", VA = "0x1066F240")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object Connect(Type classToProxy, string url)
		{
			return null;
		}

		/// <summary>Creates a proxy for a well-known object, given the <see cref="T:System.Type" />, URL, and channel-specific data.</summary>
		/// <param name="classToProxy">The <see cref="T:System.Type" /> of the well-known object to which you want to connect.</param>
		/// <param name="url">The URL of the well-known object.</param>
		/// <param name="data">Channel specific data. Can be <see langword="null" />.</param>
		/// <returns>A proxy that points to an endpoint that is served by the requested well-known object.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060023B4 RID: 9140 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B4")]
		[Address(RVA = "0x66F2B0", Offset = "0x66E6B0", VA = "0x1066F2B0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object Connect(Type classToProxy, string url, object data)
		{
			return null;
		}

		/// <summary>Returns the <see cref="T:System.Type" /> of the object with the specified URI.</summary>
		/// <param name="URI">The URI of the object whose <see cref="T:System.Type" /> is requested.</param>
		/// <returns>The <see cref="T:System.Type" /> of the object with the specified URI.</returns>
		/// <exception cref="T:System.Security.SecurityException">Either the immediate caller does not have infrastructure permission, or at least one of the callers higher in the callstack does not have permission to retrieve the type information of non-public members.</exception>
		// Token: 0x060023B5 RID: 9141 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B5")]
		[Address(RVA = "0x670FC0", Offset = "0x6703C0", VA = "0x10670FC0")]
		public static Type GetServerTypeForUri(string URI)
		{
			return null;
		}

		/// <summary>Takes a <see cref="T:System.Runtime.Remoting.ObjRef" /> and creates a proxy object out of it.</summary>
		/// <param name="objectRef">The <see cref="T:System.Runtime.Remoting.ObjRef" /> that represents the remote object for which the proxy is being created.</param>
		/// <returns>A proxy to the object that the given <see cref="T:System.Runtime.Remoting.ObjRef" /> represents.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Runtime.Remoting.ObjRef" /> instance specified in the <paramref name="objectRef" /> parameter is not well-formed.</exception>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060023B6 RID: 9142 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B6")]
		[Address(RVA = "0x672200", Offset = "0x671600", VA = "0x10672200")]
		public static object Unmarshal(ObjRef objectRef)
		{
			return null;
		}

		/// <summary>Takes a <see cref="T:System.Runtime.Remoting.ObjRef" /> and creates a proxy object out of it, refining it to the type on the server.</summary>
		/// <param name="objectRef">The <see cref="T:System.Runtime.Remoting.ObjRef" /> that represents the remote object for which the proxy is being created.</param>
		/// <param name="fRefine">
		///   <see langword="true" /> to refine the proxy to the type on the server; otherwise, <see langword="false" />.</param>
		/// <returns>A proxy to the object that the given <see cref="T:System.Runtime.Remoting.ObjRef" /> represents.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Runtime.Remoting.ObjRef" /> instance specified in the <paramref name="objectRef" /> parameter is not well-formed.</exception>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060023B7 RID: 9143 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B7")]
		[Address(RVA = "0x672250", Offset = "0x671650", VA = "0x10672250")]
		public static object Unmarshal(ObjRef objectRef, bool fRefine)
		{
			return null;
		}

		/// <summary>Takes a <see cref="T:System.MarshalByRefObject" />, registers it with the remoting infrastructure, and converts it into an instance of the <see cref="T:System.Runtime.Remoting.ObjRef" /> class.</summary>
		/// <param name="Obj">The object to convert.</param>
		/// <returns>An instance of the <see cref="T:System.Runtime.Remoting.ObjRef" /> class that represents the object specified in the <paramref name="Obj" /> parameter.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">The <paramref name="Obj" /> parameter is an object proxy.</exception>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060023B8 RID: 9144 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B8")]
		[Address(RVA = "0x6717D0", Offset = "0x670BD0", VA = "0x106717D0")]
		public static ObjRef Marshal(MarshalByRefObject Obj)
		{
			return null;
		}

		/// <summary>Takes a <see cref="T:System.MarshalByRefObject" /> and converts it into an instance of the <see cref="T:System.Runtime.Remoting.ObjRef" /> class with the specified URI, and the provided <see cref="T:System.Type" />.</summary>
		/// <param name="Obj">The object to convert into a <see cref="T:System.Runtime.Remoting.ObjRef" />.</param>
		/// <param name="ObjURI">The URI the object specified in the <paramref name="Obj" /> parameter is marshaled with. Can be <see langword="null" />.</param>
		/// <param name="RequestedType">The <see cref="T:System.Type" /><paramref name="Obj" /> is marshaled as. Can be <see langword="null" />.</param>
		/// <returns>An instance of the <see cref="T:System.Runtime.Remoting.ObjRef" /> class that represents the object specified in the <paramref name="Obj" /> parameter.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">
		///   <paramref name="Obj" /> is a proxy of a remote object, and the <paramref name="ObjUri" /> parameter is not <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060023B9 RID: 9145 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023B9")]
		[Address(RVA = "0x671780", Offset = "0x670B80", VA = "0x10671780")]
		public static ObjRef Marshal(MarshalByRefObject Obj, string ObjURI, Type RequestedType)
		{
			return null;
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023BA")]
		[Address(RVA = "0x671820", Offset = "0x670C20", VA = "0x10671820")]
		private static string NewUri()
		{
			return null;
		}

		/// <summary>Returns the real proxy backing the specified transparent proxy.</summary>
		/// <param name="proxy">A transparent proxy.</param>
		/// <returns>The real proxy instance backing the transparent proxy.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023BB RID: 9147 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023BB")]
		[Address(RVA = "0x670F00", Offset = "0x670300", VA = "0x10670F00")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static RealProxy GetRealProxy(object proxy)
		{
			return null;
		}

		/// <summary>Returns the method base from the given <see cref="T:System.Runtime.Remoting.Messaging.IMethodMessage" />.</summary>
		/// <param name="msg">The method message to extract the method base from.</param>
		/// <returns>The method base extracted from the <paramref name="msg" /> parameter.</returns>
		/// <exception cref="T:System.Security.SecurityException">Either the immediate caller does not have infrastructure permission, or at least one of the callers higher in the callstack does not have permission to retrieve the type information of non-public members.</exception>
		// Token: 0x060023BC RID: 9148 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023BC")]
		[Address(RVA = "0x670550", Offset = "0x66F950", VA = "0x10670550")]
		public static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg)
		{
			return null;
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023BD")]
		[Address(RVA = "0x670710", Offset = "0x66FB10", VA = "0x10670710")]
		internal static MethodBase GetMethodBaseFromName(Type type, string methodName, Type[] signature)
		{
			return null;
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023BE")]
		[Address(RVA = "0x66FD10", Offset = "0x66F110", VA = "0x1066FD10")]
		private static MethodBase FindInterfaceMethod(Type type, string methodName, Type[] signature)
		{
			return null;
		}

		/// <summary>Serializes the specified marshal by reference object into the provided <see cref="T:System.Runtime.Serialization.SerializationInfo" />.</summary>
		/// <param name="obj">The object to serialize.</param>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> into which the object is serialized.</param>
		/// <param name="context">The source and destination of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> or <paramref name="info" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023BF RID: 9151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023BF")]
		[Address(RVA = "0x670920", Offset = "0x66FD20", VA = "0x10670920")]
		public static void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a Boolean value that indicates whether the client that called the method specified in the given message is waiting for the server to finish processing the method before continuing execution.</summary>
		/// <param name="method">The method in question.</param>
		/// <returns>
		///   <see langword="true" /> if the method is one way; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060023C0 RID: 9152 RVA: 0x00014B20 File Offset: 0x00012D20
		[Token(Token = "0x60023C0")]
		[Address(RVA = "0x6716B0", Offset = "0x670AB0", VA = "0x106716B0")]
		public static bool IsOneWay(MethodBase method)
		{
			return default(bool);
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C1")]
		[Address(RVA = "0x66F4F0", Offset = "0x66E8F0", VA = "0x1066F4F0")]
		internal static object CreateClientProxy(ActivatedClientTypeEntry entry, object[] activationAttributes)
		{
			return null;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C2")]
		[Address(RVA = "0x66F640", Offset = "0x66EA40", VA = "0x1066F640")]
		internal static object CreateClientProxy(Type objectType, string url, object[] activationAttributes)
		{
			return null;
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C3")]
		[Address(RVA = "0x66F720", Offset = "0x66EB20", VA = "0x1066F720")]
		internal static object CreateClientProxy(WellKnownClientTypeEntry entry)
		{
			return null;
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C4")]
		[Address(RVA = "0x66F3B0", Offset = "0x66E7B0", VA = "0x1066F3B0")]
		internal static object CreateClientProxyForContextBound(Type type, object[] activationAttributes)
		{
			return null;
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C5")]
		[Address(RVA = "0x66FF00", Offset = "0x66F300", VA = "0x1066FF00")]
		internal static Identity GetIdentityForUri(string uri)
		{
			return null;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C6")]
		[Address(RVA = "0x671E50", Offset = "0x671250", VA = "0x10671E50")]
		private static string RemoveAppNameFromUri(string uri)
		{
			return null;
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C7")]
		[Address(RVA = "0x6709B0", Offset = "0x66FDB0", VA = "0x106709B0")]
		internal static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out object clientProxy)
		{
			return null;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C8")]
		[Address(RVA = "0x66FE30", Offset = "0x66F230", VA = "0x1066FE30")]
		private static IMessageSink GetClientChannelSinkChain(string url, object channelData, out string objectUri)
		{
			return null;
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023C9")]
		[Address(RVA = "0x66F7F0", Offset = "0x66EBF0", VA = "0x1066F7F0")]
		internal static ClientActivatedIdentity CreateContextBoundObjectIdentity(Type objectType)
		{
			return null;
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023CA")]
		[Address(RVA = "0x66F330", Offset = "0x66E730", VA = "0x1066F330")]
		internal static ClientActivatedIdentity CreateClientActivatedServerIdentity(MarshalByRefObject realObject, Type objectType, string objectUri)
		{
			return null;
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023CB")]
		[Address(RVA = "0x66F8B0", Offset = "0x66ECB0", VA = "0x1066F8B0")]
		internal static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode)
		{
			return null;
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023CC")]
		[Address(RVA = "0x671C60", Offset = "0x671060", VA = "0x10671C60")]
		private static void RegisterServerIdentity(ServerIdentity identity)
		{
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023CD")]
		[Address(RVA = "0x670E20", Offset = "0x670220", VA = "0x10670E20")]
		internal static object GetProxyForRemoteObject(ObjRef objref, Type classToProxy)
		{
			return null;
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023CE")]
		[Address(RVA = "0x670F50", Offset = "0x670350", VA = "0x10670F50")]
		internal static object GetRemoteObject(ObjRef objRef, Type proxyType)
		{
			return null;
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023CF")]
		[Address(RVA = "0x671F30", Offset = "0x671330", VA = "0x10671F30")]
		internal static byte[] SerializeCallData(object obj)
		{
			return null;
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023D0")]
		[Address(RVA = "0x66F980", Offset = "0x66ED80", VA = "0x1066F980")]
		internal static object DeserializeCallData(byte[] array)
		{
			return null;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023D1")]
		[Address(RVA = "0x672060", Offset = "0x671460", VA = "0x10672060")]
		internal static byte[] SerializeExceptionData(Exception ex)
		{
			return null;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023D2")]
		[Address(RVA = "0x671C10", Offset = "0x671010", VA = "0x10671C10")]
		private static void RegisterInternalChannels()
		{
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023D3")]
		[Address(RVA = "0x66FAE0", Offset = "0x66EEE0", VA = "0x1066FAE0")]
		internal static void DisposeIdentity(Identity ident)
		{
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023D4")]
		[Address(RVA = "0x670260", Offset = "0x66F660", VA = "0x10670260")]
		internal static Identity GetMessageTargetIdentity(IMessage msg)
		{
			return null;
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023D5")]
		[Address(RVA = "0x672110", Offset = "0x671510", VA = "0x10672110")]
		internal static void SetMessageTargetIdentity(IMessage msg, Identity ident)
		{
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00014B38 File Offset: 0x00012D38
		[Token(Token = "0x60023D6")]
		[Address(RVA = "0x672510", Offset = "0x671910", VA = "0x10672510")]
		internal static bool UpdateOutArgObject(ParameterInfo pi, object local, object remote)
		{
			return default(bool);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023D7")]
		[Address(RVA = "0x6708C0", Offset = "0x66FCC0", VA = "0x106708C0")]
		private static string GetNormalizedUri(string uri)
		{
			return null;
		}

		// Token: 0x0400152E RID: 5422
		[Token(Token = "0x400152E")]
		private static Hashtable uri_hash;

		// Token: 0x0400152F RID: 5423
		[Token(Token = "0x400152F")]
		private static BinaryFormatter _serializationFormatter;

		// Token: 0x04001530 RID: 5424
		[Token(Token = "0x4001530")]
		private static BinaryFormatter _deserializationFormatter;

		// Token: 0x04001531 RID: 5425
		[Token(Token = "0x4001531")]
		private static string app_id;

		// Token: 0x04001532 RID: 5426
		[Token(Token = "0x4001532")]
		private static readonly object app_id_lock;

		// Token: 0x04001533 RID: 5427
		[Token(Token = "0x4001533")]
		private static int next_id;

		// Token: 0x04001534 RID: 5428
		[Token(Token = "0x4001534")]
		private static readonly MethodInfo FieldSetterMethod;

		// Token: 0x04001535 RID: 5429
		[Token(Token = "0x4001535")]
		private static readonly MethodInfo FieldGetterMethod;

		// Token: 0x02000464 RID: 1124
		[Token(Token = "0x2000464")]
		[Serializable]
		private class CACD
		{
			// Token: 0x060023D8 RID: 9176 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60023D8")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public CACD()
			{
			}

			// Token: 0x04001536 RID: 5430
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001536")]
			public object d;

			// Token: 0x04001537 RID: 5431
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001537")]
			public object c;
		}
	}
}
