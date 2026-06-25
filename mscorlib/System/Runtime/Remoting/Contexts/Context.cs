using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	/// <summary>Defines an environment for the objects that are resident inside it and for which a policy can be enforced.</summary>
	// Token: 0x0200047F RID: 1151
	[Token(Token = "0x200047F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public class Context
	{
		// Token: 0x06002469 RID: 9321 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002469")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		private static void RegisterContext(Context ctx)
		{
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600246A")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		private static void ReleaseContext(Context ctx)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Contexts.Context" /> class.</summary>
		// Token: 0x0600246B RID: 9323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600246B")]
		[Address(RVA = "0x5EDF50", Offset = "0x5ED350", VA = "0x105EDF50")]
		public Context()
		{
		}

		/// <summary>Cleans up the backing objects for the nondefault contexts.</summary>
		// Token: 0x0600246C RID: 9324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600246C")]
		[Address(RVA = "0x5ECD80", Offset = "0x5EC180", VA = "0x105ECD80", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Gets the default context for the current application domain.</summary>
		/// <returns>The default context for the <see cref="T:System.AppDomain" /> namespace.</returns>
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004F3")]
		public static Context DefaultContext
		{
			[Token(Token = "0x600246D")]
			[Address(RVA = "0x5EE030", Offset = "0x5ED430", VA = "0x105EE030")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the context ID for the current context.</summary>
		/// <returns>The context ID for the current context.</returns>
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x00014CB8 File Offset: 0x00012EB8
		[Token(Token = "0x170004F4")]
		public virtual int ContextID
		{
			[Token(Token = "0x600246E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the array of the current context properties.</summary>
		/// <returns>The current context properties array; otherwise, <see langword="null" /> if the context does not have any properties attributed to it.</returns>
		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004F5")]
		public virtual IContextProperty[] ContextProperties
		{
			[Token(Token = "0x600246F")]
			[Address(RVA = "0x5EDFE0", Offset = "0x5ED3E0", VA = "0x105EDFE0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x00014CD0 File Offset: 0x00012ED0
		[Token(Token = "0x170004F6")]
		internal bool IsDefaultContext
		{
			[Token(Token = "0x6002470")]
			[Address(RVA = "0x5EE1E0", Offset = "0x5ED5E0", VA = "0x105EE1E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x00014CE8 File Offset: 0x00012EE8
		[Token(Token = "0x170004F7")]
		internal bool NeedsContextSink
		{
			[Token(Token = "0x6002471")]
			[Address(RVA = "0x5EE360", Offset = "0x5ED760", VA = "0x105EE360")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Registers a dynamic property implementing the <see cref="T:System.Runtime.Remoting.Contexts.IDynamicProperty" /> interface with the remoting service.</summary>
		/// <param name="prop">The dynamic property to register.</param>
		/// <param name="obj">The object/proxy for which the property is registered.</param>
		/// <param name="ctx">The context for which the property is registered.</param>
		/// <returns>
		///   <see langword="true" /> if the property was successfully registered; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">Either <paramref name="prop" /> or its name is <see langword="null" />, or it is not dynamic (it does not implement <see cref="T:System.Runtime.Remoting.Contexts.IDynamicProperty" />).</exception>
		/// <exception cref="T:System.ArgumentException">Both an object as well as a context are specified (both <paramref name="obj" /> and <paramref name="ctx" /> are not <see langword="null" />).</exception>
		// Token: 0x06002472 RID: 9330 RVA: 0x00014D00 File Offset: 0x00012F00
		[Token(Token = "0x6002472")]
		[Address(RVA = "0x5ED8C0", Offset = "0x5ECCC0", VA = "0x105ED8C0")]
		public static bool RegisterDynamicProperty(IDynamicProperty prop, ContextBoundObject obj, Context ctx)
		{
			return default(bool);
		}

		/// <summary>Unregisters a dynamic property implementing the <see cref="T:System.Runtime.Remoting.Contexts.IDynamicProperty" /> interface.</summary>
		/// <param name="name">The name of the dynamic property to unregister.</param>
		/// <param name="obj">The object/proxy for which the property is registered.</param>
		/// <param name="ctx">The context for which the property is registered.</param>
		/// <returns>
		///   <see langword="true" /> if the object was successfully unregistered; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">Both an object as well as a context are specified (both <paramref name="obj" /> and <paramref name="ctx" /> are not <see langword="null" />).</exception>
		// Token: 0x06002473 RID: 9331 RVA: 0x00014D18 File Offset: 0x00012F18
		[Token(Token = "0x6002473")]
		[Address(RVA = "0x5EDCB0", Offset = "0x5ED0B0", VA = "0x105EDCB0")]
		public static bool UnregisterDynamicProperty(string name, ContextBoundObject obj, Context ctx)
		{
			return default(bool);
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002474")]
		[Address(RVA = "0x5ED230", Offset = "0x5EC630", VA = "0x105ED230")]
		private static DynamicPropertyCollection GetDynamicPropertyCollection(ContextBoundObject obj, Context ctx)
		{
			return null;
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002475")]
		[Address(RVA = "0x5ED7D0", Offset = "0x5ECBD0", VA = "0x105ED7D0")]
		internal static void NotifyGlobalDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x00014D30 File Offset: 0x00012F30
		[Token(Token = "0x170004F8")]
		internal static bool HasGlobalDynamicSinks
		{
			[Token(Token = "0x6002476")]
			[Address(RVA = "0x5EE140", Offset = "0x5ED540", VA = "0x105EE140")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002477")]
		[Address(RVA = "0x5ED780", Offset = "0x5ECB80", VA = "0x105ED780")]
		internal void NotifyDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x00014D48 File Offset: 0x00012F48
		[Token(Token = "0x170004F9")]
		internal bool HasDynamicSinks
		{
			[Token(Token = "0x6002478")]
			[Address(RVA = "0x5EE040", Offset = "0x5ED440", VA = "0x105EE040")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06002479 RID: 9337 RVA: 0x00014D60 File Offset: 0x00012F60
		[Token(Token = "0x170004FA")]
		internal bool HasExitSinks
		{
			[Token(Token = "0x6002479")]
			[Address(RVA = "0x5EE080", Offset = "0x5ED480", VA = "0x105EE080")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns a specific context property, specified by name.</summary>
		/// <param name="name">The name of the property.</param>
		/// <returns>The specified context property.</returns>
		// Token: 0x0600247A RID: 9338 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600247A")]
		[Address(RVA = "0x5ED4B0", Offset = "0x5EC8B0", VA = "0x105ED4B0", Slot = "6")]
		public virtual IContextProperty GetProperty(string name)
		{
			return null;
		}

		/// <summary>Sets a specific context property by name.</summary>
		/// <param name="prop">The actual context property.</param>
		/// <exception cref="T:System.InvalidOperationException">The context is frozen.</exception>
		/// <exception cref="T:System.ArgumentNullException">The property or the property name is <see langword="null" />.</exception>
		// Token: 0x0600247B RID: 9339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600247B")]
		[Address(RVA = "0x5EDB50", Offset = "0x5ECF50", VA = "0x105EDB50", Slot = "7")]
		public virtual void SetProperty(IContextProperty prop)
		{
		}

		/// <summary>Freezes the context, making it impossible to add or remove context properties from the current context.</summary>
		/// <exception cref="T:System.InvalidOperationException">The context is already frozen.</exception>
		// Token: 0x0600247C RID: 9340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600247C")]
		[Address(RVA = "0x5ECEE0", Offset = "0x5EC2E0", VA = "0x105ECEE0", Slot = "8")]
		public virtual void Freeze()
		{
		}

		/// <summary>Returns a <see cref="T:System.String" /> class representation of the current context.</summary>
		/// <returns>A <see cref="T:System.String" /> class representation of the current context.</returns>
		// Token: 0x0600247D RID: 9341 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600247D")]
		[Address(RVA = "0x5EDC60", Offset = "0x5ED060", VA = "0x105EDC60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600247E")]
		[Address(RVA = "0x5ED630", Offset = "0x5ECA30", VA = "0x105ED630")]
		internal IMessageSink GetServerContextSinkChain()
		{
			return null;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600247F")]
		[Address(RVA = "0x5ED080", Offset = "0x5EC480", VA = "0x105ED080")]
		internal IMessageSink GetClientContextSinkChain()
		{
			return null;
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002480")]
		[Address(RVA = "0x5ECAD0", Offset = "0x5EBED0", VA = "0x105ECAD0")]
		internal IMessageSink CreateServerObjectSinkChain(MarshalByRefObject obj, bool forceInternalExecute)
		{
			return null;
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002481")]
		[Address(RVA = "0x5EC410", Offset = "0x5EB810", VA = "0x105EC410")]
		internal IMessageSink CreateEnvoySink(MarshalByRefObject serverObject)
		{
			return null;
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002482")]
		[Address(RVA = "0x5EDC50", Offset = "0x5ED050", VA = "0x105EDC50")]
		internal static Context SwitchToContext(Context newContext)
		{
			return null;
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002483")]
		[Address(RVA = "0x5EC580", Offset = "0x5EB980", VA = "0x105EC580")]
		internal static Context CreateNewContext(IConstructionCallMessage msg)
		{
			return null;
		}

		/// <summary>Executes code in another context.</summary>
		/// <param name="deleg">The delegate used to request the callback.</param>
		// Token: 0x06002484 RID: 9348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002484")]
		[Address(RVA = "0x5ECC50", Offset = "0x5EC050", VA = "0x105ECC50")]
		public void DoCallBack(CrossContextDelegate deleg)
		{
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004FB")]
		private LocalDataStore MyLocalStore
		{
			[Token(Token = "0x6002485")]
			[Address(RVA = "0x5EE1F0", Offset = "0x5ED5F0", VA = "0x105EE1F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Allocates an unnamed data slot.</summary>
		/// <returns>A local data slot.</returns>
		// Token: 0x06002486 RID: 9350 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002486")]
		[Address(RVA = "0x5EC340", Offset = "0x5EB740", VA = "0x105EC340")]
		public static LocalDataStoreSlot AllocateDataSlot()
		{
			return null;
		}

		/// <summary>Allocates a named data slot.</summary>
		/// <param name="name">The required name for the data slot.</param>
		/// <returns>A local data slot object.</returns>
		// Token: 0x06002487 RID: 9351 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002487")]
		[Address(RVA = "0x5EC3A0", Offset = "0x5EB7A0", VA = "0x105EC3A0")]
		public static LocalDataStoreSlot AllocateNamedDataSlot(string name)
		{
			return null;
		}

		/// <summary>Frees a named data slot on all the contexts.</summary>
		/// <param name="name">The name of the data slot to free.</param>
		// Token: 0x06002488 RID: 9352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002488")]
		[Address(RVA = "0x5ECE70", Offset = "0x5EC270", VA = "0x105ECE70")]
		public static void FreeNamedDataSlot(string name)
		{
		}

		/// <summary>Looks up a named data slot.</summary>
		/// <param name="name">The data slot name.</param>
		/// <returns>A local data slot.</returns>
		// Token: 0x06002489 RID: 9353 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002489")]
		[Address(RVA = "0x5ED440", Offset = "0x5EC840", VA = "0x105ED440")]
		public static LocalDataStoreSlot GetNamedDataSlot(string name)
		{
			return null;
		}

		/// <summary>Retrieves the value from the specified slot on the current context.</summary>
		/// <param name="slot">The data slot that contains the data.</param>
		/// <returns>The data associated with <paramref name="slot" />.</returns>
		// Token: 0x0600248A RID: 9354 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600248A")]
		[Address(RVA = "0x5ED1F0", Offset = "0x5EC5F0", VA = "0x105ED1F0")]
		public static object GetData(LocalDataStoreSlot slot)
		{
			return null;
		}

		/// <summary>Sets the data in the specified slot on the current context.</summary>
		/// <param name="slot">The data slot where the data is to be added.</param>
		/// <param name="data">The data that is to be added.</param>
		// Token: 0x0600248B RID: 9355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600248B")]
		[Address(RVA = "0x5EDB10", Offset = "0x5ECF10", VA = "0x105EDB10")]
		public static void SetData(LocalDataStoreSlot slot, object data)
		{
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600248C")]
		[Address(RVA = "0x5EDF00", Offset = "0x5ED300", VA = "0x105EDF00")]
		static Context()
		{
		}

		// Token: 0x0400157C RID: 5500
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400157C")]
		private int domain_id;

		// Token: 0x0400157D RID: 5501
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400157D")]
		private int context_id;

		// Token: 0x0400157E RID: 5502
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400157E")]
		private UIntPtr static_data;

		// Token: 0x0400157F RID: 5503
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400157F")]
		private UIntPtr data;

		// Token: 0x04001580 RID: 5504
		[Token(Token = "0x4001580")]
		[ContextStatic]
		private static object[] local_slots;

		// Token: 0x04001581 RID: 5505
		[Token(Token = "0x4001581")]
		private static IMessageSink default_server_context_sink;

		// Token: 0x04001582 RID: 5506
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001582")]
		private IMessageSink server_context_sink_chain;

		// Token: 0x04001583 RID: 5507
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001583")]
		private IMessageSink client_context_sink_chain;

		// Token: 0x04001584 RID: 5508
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001584")]
		private List<IContextProperty> context_properties;

		// Token: 0x04001585 RID: 5509
		[Token(Token = "0x4001585")]
		private static int global_count;

		// Token: 0x04001586 RID: 5510
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001586")]
		private LocalDataStoreHolder _localDataStore;

		// Token: 0x04001587 RID: 5511
		[Token(Token = "0x4001587")]
		private static LocalDataStoreMgr _localDataStoreMgr;

		// Token: 0x04001588 RID: 5512
		[Token(Token = "0x4001588")]
		private static DynamicPropertyCollection global_dynamic_properties;

		// Token: 0x04001589 RID: 5513
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001589")]
		private DynamicPropertyCollection context_dynamic_properties;

		// Token: 0x0400158A RID: 5514
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400158A")]
		private ContextCallbackObject callback_object;
	}
}
