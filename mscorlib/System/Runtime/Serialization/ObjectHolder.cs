using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003FA RID: 1018
	[Token(Token = "0x20003FA")]
	internal sealed class ObjectHolder
	{
		// Token: 0x06002112 RID: 8466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002112")]
		[Address(RVA = "0x34ACC0", Offset = "0x34A0C0", VA = "0x1034ACC0")]
		internal ObjectHolder(long objID)
		{
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002113")]
		[Address(RVA = "0x34AB20", Offset = "0x349F20", VA = "0x1034AB20")]
		internal ObjectHolder(object obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex)
		{
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002114")]
		[Address(RVA = "0x34AA60", Offset = "0x349E60", VA = "0x1034AA60")]
		internal ObjectHolder(string obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex)
		{
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002115")]
		[Address(RVA = "0x34A670", Offset = "0x349A70", VA = "0x1034A670")]
		private void IncrementDescendentFixups(int amount)
		{
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002116")]
		[Address(RVA = "0x34A640", Offset = "0x349A40", VA = "0x1034A640")]
		internal void DecrementFixupsRemaining(ObjectManager manager)
		{
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002117")]
		[Address(RVA = "0x34A690", Offset = "0x349A90", VA = "0x1034A690")]
		internal void RemoveDependency(long id)
		{
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002118")]
		[Address(RVA = "0x34A5B0", Offset = "0x3499B0", VA = "0x1034A5B0")]
		internal void AddFixup(FixupHolder fixup, ObjectManager manager)
		{
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002119")]
		[Address(RVA = "0x34AA00", Offset = "0x349E00", VA = "0x1034AA00")]
		private void UpdateDescendentDependencyChain(int amount, ObjectManager manager)
		{
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600211A")]
		[Address(RVA = "0x34A480", Offset = "0x349880", VA = "0x1034A480")]
		internal void AddDependency(long dependentObject)
		{
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600211B")]
		[Address(RVA = "0x34A840", Offset = "0x349C40", VA = "0x1034A840")]
		internal void UpdateData(object obj, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainer, FieldInfo field, int[] arrayIndex, ObjectManager manager)
		{
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600211C")]
		[Address(RVA = "0x34A680", Offset = "0x349A80", VA = "0x1034A680")]
		internal void MarkForCompletionWhenAvailable()
		{
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600211D")]
		[Address(RVA = "0x34A710", Offset = "0x349B10", VA = "0x1034A710")]
		internal void SetFlags()
		{
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x00014250 File Offset: 0x00012450
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700046F")]
		internal bool IsIncompleteObjectReference
		{
			[Token(Token = "0x600211E")]
			[Address(RVA = "0x34AE70", Offset = "0x34A270", VA = "0x1034AE70")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600211F")]
			[Address(RVA = "0x34AF20", Offset = "0x34A320", VA = "0x1034AF20")]
			set
			{
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x00014268 File Offset: 0x00012468
		[Token(Token = "0x17000470")]
		internal bool RequiresDelayedFixup
		{
			[Token(Token = "0x6002120")]
			[Address(RVA = "0x34AE90", Offset = "0x34A290", VA = "0x1034AE90")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x00014280 File Offset: 0x00012480
		[Token(Token = "0x17000471")]
		internal bool RequiresValueTypeFixup
		{
			[Token(Token = "0x6002121")]
			[Address(RVA = "0x34AEC0", Offset = "0x34A2C0", VA = "0x1034AEC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x00014298 File Offset: 0x00012498
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000472")]
		internal bool ValueTypeFixupPerformed
		{
			[Token(Token = "0x6002122")]
			[Address(RVA = "0x34AEF0", Offset = "0x34A2F0", VA = "0x1034AEF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6002123")]
			[Address(RVA = "0x34AF80", Offset = "0x34A380", VA = "0x1034AF80")]
			set
			{
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x000142B0 File Offset: 0x000124B0
		[Token(Token = "0x17000473")]
		internal bool HasISerializable
		{
			[Token(Token = "0x6002124")]
			[Address(RVA = "0x34AE50", Offset = "0x34A250", VA = "0x1034AE50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x000142C8 File Offset: 0x000124C8
		[Token(Token = "0x17000474")]
		internal bool HasSurrogate
		{
			[Token(Token = "0x6002125")]
			[Address(RVA = "0x34AE60", Offset = "0x34A260", VA = "0x1034AE60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x000142E0 File Offset: 0x000124E0
		[Token(Token = "0x17000475")]
		internal bool CanSurrogatedObjectValueChange
		{
			[Token(Token = "0x6002126")]
			[Address(RVA = "0x34AD80", Offset = "0x34A180", VA = "0x1034AD80")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06002127 RID: 8487 RVA: 0x000142F8 File Offset: 0x000124F8
		[Token(Token = "0x17000476")]
		internal bool CanObjectValueChange
		{
			[Token(Token = "0x6002127")]
			[Address(RVA = "0x34AD50", Offset = "0x34A150", VA = "0x1034AD50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x00014310 File Offset: 0x00012510
		[Token(Token = "0x17000477")]
		internal int DirectlyDependentObjects
		{
			[Token(Token = "0x6002128")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x00014328 File Offset: 0x00012528
		[Token(Token = "0x17000478")]
		internal int TotalDependentObjects
		{
			[Token(Token = "0x6002129")]
			[Address(RVA = "0x34AED0", Offset = "0x34A2D0", VA = "0x1034AED0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x00014340 File Offset: 0x00012540
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000479")]
		internal bool Reachable
		{
			[Token(Token = "0x600212A")]
			[Address(RVA = "0x34AE80", Offset = "0x34A280", VA = "0x1034AE80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600212B")]
			[Address(RVA = "0x34AF40", Offset = "0x34A340", VA = "0x1034AF40")]
			set
			{
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x00014358 File Offset: 0x00012558
		[Token(Token = "0x1700047A")]
		internal bool TypeLoadExceptionReachable
		{
			[Token(Token = "0x600212C")]
			[Address(RVA = "0x34AEE0", Offset = "0x34A2E0", VA = "0x1034AEE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600212E RID: 8494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700047B")]
		internal TypeLoadExceptionHolder TypeLoadException
		{
			[Token(Token = "0x600212D")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600212E")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			set
			{
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700047C")]
		internal object ObjectValue
		{
			[Token(Token = "0x600212F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002130")]
		[Address(RVA = "0x34A790", Offset = "0x349B90", VA = "0x1034A790")]
		internal void SetObjectValue(object obj, ObjectManager manager)
		{
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700047D")]
		internal SerializationInfo SerializationInfo
		{
			[Token(Token = "0x6002131")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002132")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700047E")]
		internal ISerializationSurrogate Surrogate
		{
			[Token(Token = "0x6002133")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700047F")]
		internal LongList DependentObjects
		{
			[Token(Token = "0x6002134")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002135")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x00014370 File Offset: 0x00012570
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000480")]
		internal bool RequiresSerInfoFixup
		{
			[Token(Token = "0x6002136")]
			[Address(RVA = "0x34AEA0", Offset = "0x34A2A0", VA = "0x1034AEA0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6002137")]
			[Address(RVA = "0x34AF50", Offset = "0x34A350", VA = "0x1034AF50")]
			set
			{
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000481")]
		internal ValueTypeFixupInfo ValueFixup
		{
			[Token(Token = "0x6002138")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x00014388 File Offset: 0x00012588
		[Token(Token = "0x17000482")]
		internal bool CompletelyFixed
		{
			[Token(Token = "0x6002139")]
			[Address(RVA = "0x34AE00", Offset = "0x34A200", VA = "0x1034AE00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x000143A0 File Offset: 0x000125A0
		[Token(Token = "0x17000483")]
		internal long ContainerID
		{
			[Token(Token = "0x600213A")]
			[Address(RVA = "0x34AE30", Offset = "0x34A230", VA = "0x1034AE30")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x04001299 RID: 4761
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001299")]
		private object m_object;

		// Token: 0x0400129A RID: 4762
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400129A")]
		internal long m_id;

		// Token: 0x0400129B RID: 4763
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400129B")]
		private int m_missingElementsRemaining;

		// Token: 0x0400129C RID: 4764
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400129C")]
		private int m_missingDecendents;

		// Token: 0x0400129D RID: 4765
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400129D")]
		internal SerializationInfo m_serInfo;

		// Token: 0x0400129E RID: 4766
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400129E")]
		internal ISerializationSurrogate m_surrogate;

		// Token: 0x0400129F RID: 4767
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400129F")]
		internal FixupHolderList m_missingElements;

		// Token: 0x040012A0 RID: 4768
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40012A0")]
		internal LongList m_dependentObjects;

		// Token: 0x040012A1 RID: 4769
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40012A1")]
		internal ObjectHolder m_next;

		// Token: 0x040012A2 RID: 4770
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40012A2")]
		internal int m_flags;

		// Token: 0x040012A3 RID: 4771
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40012A3")]
		private bool m_markForFixupWhenAvailable;

		// Token: 0x040012A4 RID: 4772
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40012A4")]
		private ValueTypeFixupInfo m_valueFixup;

		// Token: 0x040012A5 RID: 4773
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40012A5")]
		private TypeLoadExceptionHolder m_typeLoad;

		// Token: 0x040012A6 RID: 4774
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40012A6")]
		private bool m_reachable;
	}
}
