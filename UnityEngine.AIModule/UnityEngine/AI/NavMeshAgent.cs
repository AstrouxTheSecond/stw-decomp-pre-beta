using System;
using Cpp2IlInjected;

namespace UnityEngine.AI
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x2740", Offset = "0x1B40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2740", Offset = "0x1B40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2740", Offset = "0x1B40")]
	public sealed class NavMeshAgent : Behaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1072A90", Offset = "0x1071E90", VA = "0x11072A90")]
		public bool SetDestination(Vector3 target)
		{
			return default(bool);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x17000001")]
		public bool hasPath
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1072AC0", Offset = "0x1071EC0", VA = "0x11072AC0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x29E0", Offset = "0x1DE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1072A30", Offset = "0x1071E30", VA = "0x11072A30")]
		public void ResetPath()
		{
		}

		// Token: 0x17000002 RID: 2
		// (set) Token: 0x06000004 RID: 4 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000002")]
		public float speed
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1072B30", Offset = "0x1071F30", VA = "0x11072B30")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000003")]
		public float angularSpeed
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1072AF0", Offset = "0x1071EF0", VA = "0x11072AF0")]
			set
			{
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1072A60", Offset = "0x1071E60", VA = "0x11072A60")]
		private bool SetDestination_Injected(ref Vector3 target)
		{
			return default(bool);
		}
	}
}
