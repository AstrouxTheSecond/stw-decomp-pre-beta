using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004F RID: 79
	[Token(Token = "0x2000033")]
	public abstract class KeepAliveBehaviour<T> : MonoBehaviour where T : KeepAliveBehaviour<T>
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000036")]
		public static T Instance
		{
			[Token(Token = "0x60003F5")]
			[Address(RVA = "0x871DC0", Offset = "0x8711C0", VA = "0x10871DC0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60003F6")]
			[Address(RVA = "0x871E00", Offset = "0x871200", VA = "0x10871E00")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000037")]
		protected static T GetOrCreateInstance
		{
			[Token(Token = "0x60003F7")]
			[Address(RVA = "0x871BD0", Offset = "0x870FD0", VA = "0x10871BD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x871610", Offset = "0x870A10", VA = "0x10871610", Slot = "4")]
		protected virtual void Awake()
		{
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x871A90", Offset = "0x870E90", VA = "0x10871A90", Slot = "5")]
		protected virtual void Start()
		{
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x871870", Offset = "0x870C70", VA = "0x10871870", Slot = "6")]
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x8719F0", Offset = "0x870DF0", VA = "0x108719F0", Slot = "7")]
		protected virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000053E4 File Offset: 0x000035E4
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x871700", Offset = "0x870B00", VA = "0x10871700", Slot = "8")]
		protected virtual bool Init(T instance, string detectorName)
		{
			return default(bool);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x8716B0", Offset = "0x870AB0", VA = "0x108716B0", Slot = "9")]
		protected virtual void DisposeInternal()
		{
		}

		// Token: 0x0600045C RID: 1116
		[Token(Token = "0x60003FE")]
		[Address(Slot = "10")]
		protected abstract string GetComponentName();

		// Token: 0x0600045D RID: 1117 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x871BB0", Offset = "0x870FB0", VA = "0x10871BB0")]
		protected KeepAliveBehaviour()
		{
		}

		// Token: 0x040001A2 RID: 418
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000131")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x24B0", Offset = "0x18B0")]
		public bool keepAlive;

		// Token: 0x040001A3 RID: 419
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000132")]
		protected int instancesInScene;

		// Token: 0x040001A4 RID: 420
		[Token(Token = "0x4000133")]
		[CompilerGenerated]
		private static T <Instance>k__BackingField;
	}
}
