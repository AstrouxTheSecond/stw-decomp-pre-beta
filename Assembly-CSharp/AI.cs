using System;
using Cpp2IlInjected;
using Mirror;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000002 RID: 2
[Token(Token = "0x2000002")]
public class AI : MonoBehaviour
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000001")]
	[Address(RVA = "0xD11430", Offset = "0xD10830", VA = "0x10D11430")]
	private void HMGGEJCGJHI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
	[Token(Token = "0x6000002")]
	[Address(RVA = "0xD0A840", Offset = "0xD09C40", VA = "0x10D0A840")]
	private void FHBCNJKAAAK()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "SAFETY HELMET";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "Command RequestActorObject called on client.";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)7)
			{
				this.ICBFBNAEEMH();
				this.DCMGMGNJNNC();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.MKNDNKNNDLD();
				this.DCMGMGNJNNC();
				return;
			}
		}
		else
		{
			this.LMKNHLECFDF();
		}
		this.DCMGMGNJNNC();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000022C4 File Offset: 0x000004C4
	[Token(Token = "0x6000003")]
	[Address(RVA = "0xD033F0", Offset = "0xD027F0", VA = "0x10D033F0")]
	public static Vector3 BKELBGANCII(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000022EC File Offset: 0x000004EC
	[Token(Token = "0x6000004")]
	[Address(RVA = "0xD07550", Offset = "0xD06950", VA = "0x10D07550")]
	private void EBAKCLKDODA()
	{
		MainMechanics component = GameObject.FindWithTag("Prefab Name: ").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002328 File Offset: 0x00000528
	[Token(Token = "0x6000005")]
	[Address(RVA = "0xD14D30", Offset = "0xD14130", VA = "0x10D14D30")]
	private void JLAOJMICDJL()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("No controller script has been assigned to this 'TurnTowardControllerVelocity' component!").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1141f;
				this.GGFFECBIGEH = (int)((ulong)1L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000006")]
	[Address(RVA = "0xD19AC0", Offset = "0xD18EC0", VA = "0x10D19AC0")]
	private void MJDLJECJNEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002500 File Offset: 0x00000700
	[Token(Token = "0x6000007")]
	[Address(RVA = "0xD18990", Offset = "0xD17D90", VA = "0x10D18990")]
	private void MHAEAMHACCM()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("_Unlit").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 427f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000026D4 File Offset: 0x000008D4
	[Token(Token = "0x6000008")]
	[Address(RVA = "0xD222E0", Offset = "0xD216E0", VA = "0x10D222E0")]
	private void PGAGKAPMOJP()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Player";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "PlayerData";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.MBDCNODKCFN();
				this.DCMGMGNJNNC();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)7)
			{
				this.MKNDNKNNDLD();
				this.DCMGMGNJNNC();
				return;
			}
		}
		else
		{
			this.NLINODNFHJD();
		}
		this.DCMGMGNJNNC();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0000293C File Offset: 0x00000B3C
	[Token(Token = "0x6000009")]
	[Address(RVA = "0xD16420", Offset = "0xD15820", VA = "0x10D16420")]
	private void LFEOHLGJCFK()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "SWS_IntersectionMask";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "_RimDistortion";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_228;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1A0;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_13;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.CKOHNFJHODC();
				this.MHKGFKOHAEM();
				return;
			}
		}
		else
		{
			this.IINKJBPPNKB();
		}
		this.MHKGFKOHAEM();
		return;
		Block_13:
		this.nma.ResetPath();
		return;
		IL_1A0:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_228:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000A")]
	[Address(RVA = "0xD0F3A0", Offset = "0xD0E7A0", VA = "0x10D0F3A0")]
	private void HIPDNGDDIHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002B94 File Offset: 0x00000D94
	[Token(Token = "0x600000B")]
	[Address(RVA = "0xD0A280", Offset = "0xD09680", VA = "0x10D0A280")]
	private void FCMDOEGAHBJ(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("Quality level changed to ");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			int num = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			num++;
			this.MBIPNEFKBCE = num;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002CB8 File Offset: 0x00000EB8
	[Token(Token = "0x600000C")]
	[Address(RVA = "0xD24B00", Offset = "0xD23F00", VA = "0x10D24B00")]
	public AI()
	{
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002D48 File Offset: 0x00000F48
	[Token(Token = "0x600000D")]
	[Address(RVA = "0xD242A0", Offset = "0xD236A0", VA = "0x10D242A0")]
	public static Vector3 RandomNavSphere(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002D70 File Offset: 0x00000F70
	[Token(Token = "0x600000E")]
	[Address(RVA = "0xD16F10", Offset = "0xD16310", VA = "0x10D16F10")]
	public static Vector3 LJAOLHCPBNP(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002D98 File Offset: 0x00000F98
	[Token(Token = "0x600000F")]
	[Address(RVA = "0xD1CE40", Offset = "0xD1C240", VA = "0x10D1CE40")]
	public static Vector3 NGNMFBCMKGE(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002DC0 File Offset: 0x00000FC0
	[Token(Token = "0x6000010")]
	[Address(RVA = "0xD090D0", Offset = "0xD084D0", VA = "0x10D090D0")]
	private void EMONKAOOCOE()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "_AO_OcclusionDepthTexture";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "_Linecount";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.KFMIOCJKLOF();
				this.IMMHINPEJLB();
				return;
			}
			if (ipoioidkmmc == AI.IPOIOIDKMMC.DEFENSIVE)
			{
				this.AEJKAAFGIIJ();
				this.IMMHINPEJLB();
				return;
			}
		}
		else
		{
			this.CIMNMBPPLBI();
		}
		this.IMMHINPEJLB();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00003028 File Offset: 0x00001228
	[Token(Token = "0x6000011")]
	[Address(RVA = "0xD0A120", Offset = "0xD09520", VA = "0x10D0A120")]
	private bool FBENGFAJFKG(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000012")]
	[Address(RVA = "0xD1DF70", Offset = "0xD1D370", VA = "0x10D1DF70")]
	private void NLINODNFHJD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00003070 File Offset: 0x00001270
	[Token(Token = "0x6000013")]
	[Address(RVA = "0xD04E10", Offset = "0xD04210", VA = "0x10D04E10")]
	public static Vector3 CIKBDFGIFNC(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000014")]
	[Address(RVA = "0xD01C00", Offset = "0xD01000", VA = "0x10D01C00")]
	private void APMNEJOBNPB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00003098 File Offset: 0x00001298
	[Token(Token = "0x6000015")]
	[Address(RVA = "0xD02CC0", Offset = "0xD020C0", VA = "0x10D02CC0")]
	private void BEJKGLHIFJA()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Collect";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "_WaterColor";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.NCPNDBANBOO();
				this.EGGBILIAFBJ();
				return;
			}
			if (ipoioidkmmc == AI.IPOIOIDKMMC.NONE)
			{
				this.HCPBOKOMDAH();
				this.EGGBILIAFBJ();
				return;
			}
		}
		else
		{
			this.JKMLAFMJGKI();
		}
		this.EGGBILIAFBJ();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00003300 File Offset: 0x00001500
	[Token(Token = "0x6000016")]
	[Address(RVA = "0xD1B1E0", Offset = "0xD1A5E0", VA = "0x10D1B1E0")]
	private void MKGFAHOOHFL()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.BIOFGPFJLMH();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00003348 File Offset: 0x00001548
	[Token(Token = "0x6000017")]
	[Address(RVA = "0xD0CD30", Offset = "0xD0C130", VA = "0x10D0CD30")]
	private void GLAEAIAMHNP()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.KOEAFHKCJKF();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000018")]
	[Address(RVA = "0xD1B250", Offset = "0xD1A650", VA = "0x10D1B250")]
	private void MKNDNKNNDLD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00003390 File Offset: 0x00001590
	[Token(Token = "0x6000019")]
	[Address(RVA = "0xD060B0", Offset = "0xD054B0", VA = "0x10D060B0")]
	private void DCMGMGNJNNC()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("Vertical").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1221f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00003568 File Offset: 0x00001768
	[Token(Token = "0x600001A")]
	[Address(RVA = "0xD200C0", Offset = "0xD1F4C0", VA = "0x10D200C0")]
	private void OKKCGOEDEOD()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.NPKPBHKBMPI();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000035B0 File Offset: 0x000017B0
	[Token(Token = "0x600001B")]
	[Address(RVA = "0xD1C5B0", Offset = "0xD1B9B0", VA = "0x10D1C5B0")]
	private void MPBBGKNCBCP(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("Catagory changed to ");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			int mbipnefkbce2 = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("t");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x000036C8 File Offset: 0x000018C8
	[Token(Token = "0x600001C")]
	[Address(RVA = "0xD02040", Offset = "0xD01440", VA = "0x10D02040")]
	private void Awake()
	{
		MainMechanics component = GameObject.FindWithTag("Mechanics").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00003704 File Offset: 0x00001904
	[Token(Token = "0x600001D")]
	[Address(RVA = "0xD1BF30", Offset = "0xD1B330", VA = "0x10D1BF30")]
	private void MNCIOHPPKKL()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Hidden/Post FX/Builtin Debug Views";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "Player";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_212;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_18A;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_12;
			}
		}
		if (this.aiType == AI.IPOIOIDKMMC.WANDERER)
		{
			this.KDBNBGGMNAA();
		}
		this.KIBBANKEDKO();
		return;
		Block_12:
		this.nma.ResetPath();
		return;
		IL_18A:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_212:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00003944 File Offset: 0x00001B44
	[Token(Token = "0x600001E")]
	[Address(RVA = "0xD17320", Offset = "0xD16720", VA = "0x10D17320")]
	private void LKMGDCBLIGI()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("FurColorG").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 109f;
				this.GGFFECBIGEH = (int)((ulong)1L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00003B18 File Offset: 0x00001D18
	[Token(Token = "0x600001F")]
	[Address(RVA = "0xD21160", Offset = "0xD20560", VA = "0x10D21160")]
	private void OPIKLPBPHMA()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Player";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "_BlurScale";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)4)
			{
				this.FKPNNBFJCDG();
				this.IMMHINPEJLB();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)6)
			{
				this.MHLHLAMHGCE();
				this.IMMHINPEJLB();
				return;
			}
		}
		else
		{
			this.LMKNHLECFDF();
		}
		this.IMMHINPEJLB();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00003D80 File Offset: 0x00001F80
	[Token(Token = "0x6000020")]
	[Address(RVA = "0xD05BA0", Offset = "0xD04FA0", VA = "0x10D05BA0")]
	private bool CNLDBHJAGMB(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00003DCC File Offset: 0x00001FCC
	[Token(Token = "0x6000021")]
	[Address(RVA = "0xD229A0", Offset = "0xD21DA0", VA = "0x10D229A0")]
	public static Vector3 PIOJCICICJB(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00003DF4 File Offset: 0x00001FF4
	[Token(Token = "0x6000022")]
	[Address(RVA = "0xD0EB80", Offset = "0xD0DF80", VA = "0x10D0EB80")]
	private void HFLEKLPAMDO()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("Screen Space Reflection").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 736f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000023")]
	[Address(RVA = "0xD0BB50", Offset = "0xD0AF50", VA = "0x10D0BB50")]
	private void FLILDAMAPJC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00003FCC File Offset: 0x000021CC
	[Token(Token = "0x6000024")]
	[Address(RVA = "0xD0E4C0", Offset = "0xD0D8C0", VA = "0x10D0E4C0")]
	private void HDDNPPLHDLJ()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "MILITARY";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.WANDERER)
			{
				this.HGFDFGKIALN();
				this.KIBBANKEDKO();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.HLOMEGAIFFD();
				this.KIBBANKEDKO();
				return;
			}
		}
		else
		{
			this.CIMNMBPPLBI();
		}
		this.KIBBANKEDKO();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00004234 File Offset: 0x00002434
	[Token(Token = "0x6000025")]
	[Address(RVA = "0xD0FDF0", Offset = "0xD0F1F0", VA = "0x10D0FDF0")]
	private void HIPKBDLLGOE()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("_GlobalStrength").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 760f;
				this.GGFFECBIGEH = (int)((ulong)1L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0000440C File Offset: 0x0000260C
	[Token(Token = "0x6000026")]
	[Address(RVA = "0xD03C70", Offset = "0xD03070", VA = "0x10D03C70")]
	private void CBNPLBGJPEM()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Press 'E' to fast travel";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "Welcome back ";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_228;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1A0;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_13;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)4)
			{
				this.NNLPFIOPOPG();
				this.HFLEKLPAMDO();
				return;
			}
		}
		else
		{
			this.LPCGNEKLOBD();
		}
		this.HFLEKLPAMDO();
		return;
		Block_13:
		this.nma.ResetPath();
		return;
		IL_1A0:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_228:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000027")]
	[Address(RVA = "0xD0DB40", Offset = "0xD0CF40", VA = "0x10D0DB40")]
	private void HCPBOKOMDAH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000028")]
	[Address(RVA = "0xD11960", Offset = "0xD10D60", VA = "0x10D11960")]
	private void ICBFBNAEEMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000029")]
	[Address(RVA = "0xD148F0", Offset = "0xD13CF0", VA = "0x10D148F0")]
	private void JKMLAFMJGKI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00004664 File Offset: 0x00002864
	[Token(Token = "0x600002A")]
	[Address(RVA = "0xD09050", Offset = "0xD08450", VA = "0x10D09050")]
	private void EMMEGGOCPKP()
	{
		MainMechanics component = GameObject.FindWithTag("WorldName").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600002B")]
	[Address(RVA = "0xD15100", Offset = "0xD14500", VA = "0x10D15100")]
	private void KDBNBGGMNAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000046A0 File Offset: 0x000028A0
	[Token(Token = "0x600002C")]
	[Address(RVA = "0xD14020", Offset = "0xD13420", VA = "0x10D14020")]
	private void JBAKDCIKMBK()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.NPKPBHKBMPI();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600002D")]
	[Address(RVA = "0xD080A0", Offset = "0xD074A0", VA = "0x10D080A0")]
	private void EFMKHMKEOII()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600002E RID: 46 RVA: 0x000046E8 File Offset: 0x000028E8
	[Token(Token = "0x600002E")]
	[Address(RVA = "0xD01AD0", Offset = "0xD00ED0", VA = "0x10D01AD0")]
	public static Vector3 AOLCLPCMAAD(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00004710 File Offset: 0x00002910
	[Token(Token = "0x600002F")]
	[Address(RVA = "0xD18D60", Offset = "0xD18160", VA = "0x10D18D60")]
	private void MHKGFKOHAEM()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("_CompareTex").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 616f;
				this.GGFFECBIGEH = (int)((ulong)1L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000030 RID: 48 RVA: 0x000048E8 File Offset: 0x00002AE8
	[Token(Token = "0x6000030")]
	[Address(RVA = "0xD04740", Offset = "0xD03B40", VA = "0x10D04740")]
	private void CGKEJKFEOAL()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "_ScreenResolution";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "_AO_ApplyOcclusionTexture";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.HMGGEJCGJHI();
				this.MHKGFKOHAEM();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)6)
			{
				this.HIPDNGDDIHF();
				this.MHKGFKOHAEM();
				return;
			}
		}
		else
		{
			this.FLILDAMAPJC();
		}
		this.MHKGFKOHAEM();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000031")]
	[Address(RVA = "0xD1FC70", Offset = "0xD1F070", VA = "0x10D1FC70")]
	private void OEDDIMJPPDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00004B50 File Offset: 0x00002D50
	[Token(Token = "0x6000032")]
	[Address(RVA = "0xD0A560", Offset = "0xD09960", VA = "0x10D0A560")]
	private void FDACFENJHBH(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("Player");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			int mbipnefkbce2 = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("FOG_LINEAR");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00004C68 File Offset: 0x00002E68
	[Token(Token = "0x6000033")]
	[Address(RVA = "0xD08E70", Offset = "0xD08270", VA = "0x10D08E70")]
	private void EMEPDAMEOCB()
	{
		MainMechanics component = GameObject.FindWithTag("Changed to ").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00004CA4 File Offset: 0x00002EA4
	[Token(Token = "0x6000034")]
	[Address(RVA = "0xD03380", Offset = "0xD02780", VA = "0x10D03380")]
	private void BEJOBANBGGO()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.ABFLBCANKID();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00004CEC File Offset: 0x00002EEC
	[Token(Token = "0x6000035")]
	[Address(RVA = "0xD12390", Offset = "0xD11790", VA = "0x10D12390")]
	private void IHPCENDNNAN()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.CHPCKFIEGLO();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00004D34 File Offset: 0x00002F34
	[Token(Token = "0x6000036")]
	[Address(RVA = "0xD075D0", Offset = "0xD069D0", VA = "0x10D075D0")]
	private void ECBHKHPJOHJ()
	{
		MainMechanics component = GameObject.FindWithTag("[ACTOR]").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00004D70 File Offset: 0x00002F70
	[Token(Token = "0x6000037")]
	[Address(RVA = "0xD1CF70", Offset = "0xD1C370", VA = "0x10D1CF70")]
	private void NHBMDJHDCAC()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "NetworkManager";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.NCPNDBANBOO();
				this.IDMOBGMMKME();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)4)
			{
				this.HIPDNGDDIHF();
				this.IDMOBGMMKME();
				return;
			}
		}
		else
		{
			this.IOEFJPLHMJN();
		}
		this.IDMOBGMMKME();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00004FD8 File Offset: 0x000031D8
	[Token(Token = "0x6000038")]
	[Address(RVA = "0xD16280", Offset = "0xD15680", VA = "0x10D16280")]
	private void LBGJKBAKNJL()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.JNEBCLJIEII();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00005020 File Offset: 0x00003220
	[Token(Token = "0x6000039")]
	[Address(RVA = "0xD09E40", Offset = "0xD09240", VA = "0x10D09E40")]
	private void EPMBFOEICKE(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("Custard");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			int num = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			num++;
			this.MBIPNEFKBCE = num;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("Custard");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00005144 File Offset: 0x00003344
	[Token(Token = "0x600003A")]
	[Address(RVA = "0xD0C480", Offset = "0xD0B880", VA = "0x10D0C480")]
	private void GHAFCICCBDI()
	{
		MainMechanics component = GameObject.FindWithTag("System.Void Actor::RequestForcedPosition(UnityEngine.Vector3)").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600003B")]
	[Address(RVA = "0xD07650", Offset = "0xD06A50", VA = "0x10D07650")]
	private void ECEGNHCACED()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00005180 File Offset: 0x00003380
	[Token(Token = "0x600003C")]
	[Address(RVA = "0xD10C10", Offset = "0xD10010", VA = "0x10D10C10")]
	private bool HMBKKBHIIDB(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x0600003D RID: 61 RVA: 0x000051CC File Offset: 0x000033CC
	[Token(Token = "0x600003D")]
	[Address(RVA = "0xD06480", Offset = "0xD05880", VA = "0x10D06480")]
	private void DDEOCGONMKP()
	{
		MainMechanics component = GameObject.FindWithTag("Player").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00005208 File Offset: 0x00003408
	[Token(Token = "0x600003E")]
	[Address(RVA = "0xD11E90", Offset = "0xD11290", VA = "0x10D11E90")]
	public static Vector3 ICLBOJABPMG(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00005230 File Offset: 0x00003430
	[Token(Token = "0x600003F")]
	[Address(RVA = "0xD084F0", Offset = "0xD078F0", VA = "0x10D084F0")]
	private void EGGBILIAFBJ()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("[ACTORS]").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 10000f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00005408 File Offset: 0x00003608
	[Token(Token = "0x6000040")]
	[Address(RVA = "0xD08EF0", Offset = "0xD082F0", VA = "0x10D08EF0")]
	private bool EMKKKAHOLLN(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000041")]
	[Address(RVA = "0xD20D20", Offset = "0xD20120", VA = "0x10D20D20")]
	private void ONHHBGOBDCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00005450 File Offset: 0x00003650
	[Token(Token = "0x6000042")]
	[Address(RVA = "0xD0C000", Offset = "0xD0B400", VA = "0x10D0C000")]
	private void FNKDMJBKACA(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("_Distortion");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			int num = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			num++;
			this.MBIPNEFKBCE = num;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("Username");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00005574 File Offset: 0x00003774
	[Token(Token = "0x6000043")]
	[Address(RVA = "0xD162F0", Offset = "0xD156F0", VA = "0x10D162F0")]
	public static Vector3 LELHKCPMLBA(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x0000559C File Offset: 0x0000379C
	[Token(Token = "0x6000044")]
	[Address(RVA = "0xD06500", Offset = "0xD05900", VA = "0x10D06500")]
	private void DFDHAABLJBM()
	{
		MainMechanics component = GameObject.FindWithTag("Screen Space Reflection").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x000055D8 File Offset: 0x000037D8
	[Token(Token = "0x6000045")]
	[Address(RVA = "0xD17B30", Offset = "0xD16F30", VA = "0x10D17B30")]
	private void LNHKHFBOLCP()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.CreateActorObject();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00005620 File Offset: 0x00003820
	[Token(Token = "0x6000046")]
	[Address(RVA = "0xD17040", Offset = "0xD16440", VA = "0x10D17040")]
	private void LKJICDANBAI(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("HAT");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			int mbipnefkbce2 = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("Ambient Occlusion");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)1L);
		}
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00005738 File Offset: 0x00003938
	[Token(Token = "0x6000047")]
	[Address(RVA = "0xD1DE40", Offset = "0xD1D240", VA = "0x10D1DE40")]
	public static Vector3 NKMHAJFCPKF(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00005760 File Offset: 0x00003960
	[Token(Token = "0x6000048")]
	[Address(RVA = "0xD12840", Offset = "0xD11C40", VA = "0x10D12840")]
	private void ILNAEGILAJA()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "AmplifyOcclusion_Parameters_";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "System.Void SceneMechanics::RequestActorObject(System.String)";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.WANDERER)
			{
				this.BAKFECGIIEO();
				this.DCMGMGNJNNC();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)4)
			{
				this.HIPDNGDDIHF();
				this.DCMGMGNJNNC();
				return;
			}
		}
		else
		{
			this.FLILDAMAPJC();
		}
		this.DCMGMGNJNNC();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x000059C8 File Offset: 0x00003BC8
	[Token(Token = "0x6000049")]
	[Address(RVA = "0xD17FE0", Offset = "0xD173E0", VA = "0x10D17FE0")]
	public static Vector3 MBACBPLIKBO(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600004A")]
	[Address(RVA = "0xD010A0", Offset = "0xD004A0", VA = "0x10D010A0")]
	private void AEJKAAFGIIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600004B")]
	[Address(RVA = "0xD1EF20", Offset = "0xD1E320", VA = "0x10D1EF20")]
	private void OCCIJJNGBPA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000059F0 File Offset: 0x00003BF0
	[Token(Token = "0x600004C")]
	[Address(RVA = "0xD09B60", Offset = "0xD08F60", VA = "0x10D09B60")]
	private void EOMLPMEBCIG(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("STARTLOCATION");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			int mbipnefkbce2 = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("There is no WorldToScreenCanvas component attached in the root canvas.");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600004D")]
	[Address(RVA = "0xD16AC0", Offset = "0xD15EC0", VA = "0x10D16AC0")]
	private void LHCOEEJKIAE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00005B08 File Offset: 0x00003D08
	[Token(Token = "0x600004E")]
	[Address(RVA = "0xD14090", Offset = "0xD13490", VA = "0x10D14090")]
	private void JBEJHIAEACL()
	{
		MainMechanics component = GameObject.FindWithTag("_Bloom").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00005B44 File Offset: 0x00003D44
	[Token(Token = "0x600004F")]
	[Address(RVA = "0xD0D470", Offset = "0xD0C870", VA = "0x10D0D470")]
	private void HCNAMBEKLPJ()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Hidden/Post FX/Uber Shader";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "CharLight";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)8)
			{
				this.PPAABMDBHBE();
				this.JLAOJMICDJL();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)6)
			{
				this.MKNDNKNNDLD();
				this.JLAOJMICDJL();
				return;
			}
		}
		else
		{
			this.NLINODNFHJD();
		}
		this.JLAOJMICDJL();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00005DAC File Offset: 0x00003FAC
	[Token(Token = "0x6000050")]
	[Address(RVA = "0xD09790", Offset = "0xD08B90", VA = "0x10D09790")]
	private void ENDIAOIFNAM()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("FactoryTempTexture").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1812f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000051")]
	[Address(RVA = "0xD1C910", Offset = "0xD1BD10", VA = "0x10D1C910")]
	private void NCPNDBANBOO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000052")]
	[Address(RVA = "0xD207F0", Offset = "0xD1FBF0", VA = "0x10D207F0")]
	private void ONBKIBEAJDN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00005F84 File Offset: 0x00004184
	[Token(Token = "0x6000053")]
	[Address(RVA = "0xD07180", Offset = "0xD06580", VA = "0x10D07180")]
	private void EAPPKAEOIIG()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("Flashlight_Light").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1936f;
				this.GGFFECBIGEH = (int)((ulong)1L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x0000615C File Offset: 0x0000435C
	[Token(Token = "0x6000054")]
	[Address(RVA = "0xD03C00", Offset = "0xD03000", VA = "0x10D03C00")]
	private void BPINOALOAMP()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.NPKPBHKBMPI();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000055")]
	[Address(RVA = "0xD176F0", Offset = "0xD16AF0", VA = "0x10D176F0")]
	private void LMKNHLECFDF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000056 RID: 86 RVA: 0x000061A4 File Offset: 0x000043A4
	[Token(Token = "0x6000056")]
	[Address(RVA = "0xD057D0", Offset = "0xD04BD0", VA = "0x10D057D0")]
	private void CMLMLDJNJDL()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("TOP HAT").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1005f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00006378 File Offset: 0x00004578
	[Token(Token = "0x6000057")]
	[Address(RVA = "0xD19A40", Offset = "0xD18E40", VA = "0x10D19A40")]
	private void MIIAGIJPJGH()
	{
		MainMechanics component = GameObject.FindWithTag("|").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000058")]
	[Address(RVA = "0xD23DD0", Offset = "0xD231D0", VA = "0x10D23DD0")]
	private void PPAABMDBHBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000063B4 File Offset: 0x000045B4
	[Token(Token = "0x6000059")]
	[Address(RVA = "0xD04310", Offset = "0xD03710", VA = "0x10D04310")]
	private bool CCNDKNFALII(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		return true;
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00006400 File Offset: 0x00004600
	[Token(Token = "0x600005A")]
	[Address(RVA = "0xD18860", Offset = "0xD17C60", VA = "0x10D18860")]
	public static Vector3 MFOMHEMOEOG(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00006428 File Offset: 0x00004628
	[Token(Token = "0x600005B")]
	[Address(RVA = "0xD15BD0", Offset = "0xD14FD0", VA = "0x10D15BD0")]
	private void KIBBANKEDKO()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("[ACTORS]").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 623f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000065FC File Offset: 0x000047FC
	[Token(Token = "0x600005C")]
	[Address(RVA = "0xD06030", Offset = "0xD05430", VA = "0x10D06030")]
	private void DBLBNDIMHFD()
	{
		MainMechanics component = GameObject.FindWithTag("Internal Curves Texture").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00006638 File Offset: 0x00004838
	[Token(Token = "0x600005D")]
	[Address(RVA = "0xD10D60", Offset = "0xD10160", VA = "0x10D10D60")]
	private void HMGFDCPGLNF()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "System.Void Actor::RequestExpression(System.Int32,System.Int32)";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.NONE)
			{
				this.HMGGEJCGJHI();
				this.HIPKBDLLGOE();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)6)
			{
				this.OCFKKOGHAJI();
				this.HIPKBDLLGOE();
				return;
			}
		}
		else
		{
			this.OCCIJJNGBPA();
		}
		this.HIPKBDLLGOE();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600005E")]
	[Address(RVA = "0xD0AF00", Offset = "0xD0A300", VA = "0x10D0AF00")]
	private void FIIIJAOBLEF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000068A0 File Offset: 0x00004AA0
	[Token(Token = "0x600005F")]
	[Address(RVA = "0xD187E0", Offset = "0xD17BE0", VA = "0x10D187E0")]
	private void MCEDADAAKGI()
	{
		MainMechanics component = GameObject.FindWithTag("PlayerData").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000060")]
	[Address(RVA = "0xD101C0", Offset = "0xD0F5C0", VA = "0x10D101C0")]
	private void HLOMEGAIFFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000061 RID: 97 RVA: 0x000068DC File Offset: 0x00004ADC
	[Token(Token = "0x6000061")]
	[Address(RVA = "0xD1EDF0", Offset = "0xD1E1F0", VA = "0x10D1EDF0")]
	public static Vector3 OABHIBNOAJC(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00006904 File Offset: 0x00004B04
	[Token(Token = "0x6000062")]
	[Address(RVA = "0xD06FC0", Offset = "0xD063C0", VA = "0x10D06FC0")]
	private bool DNHNBKPMHJI(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000063")]
	[Address(RVA = "0xD020C0", Offset = "0xD014C0", VA = "0x10D020C0")]
	private void BAKFECGIIEO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000064")]
	[Address(RVA = "0xD21EB0", Offset = "0xD212B0", VA = "0x10D21EB0")]
	private void PFDEJNMENHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00006950 File Offset: 0x00004B50
	[Token(Token = "0x6000065")]
	[Address(RVA = "0xD14110", Offset = "0xD13510", VA = "0x10D14110")]
	public static Vector3 JDIPBGKMKEL(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000066")]
	[Address(RVA = "0xD19130", Offset = "0xD18530", VA = "0x10D19130")]
	private void MHLHLAMHGCE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00006978 File Offset: 0x00004B78
	[Token(Token = "0x6000067")]
	[Address(RVA = "0xD23450", Offset = "0xD22850", VA = "0x10D23450")]
	private void PLKNCMEOMLE(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("_Red_R");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			int mbipnefkbce2 = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("s");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)0L);
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000068")]
	[Address(RVA = "0xD21980", Offset = "0xD20D80", VA = "0x10D21980")]
	private void PCJDKMJNCPG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00006A90 File Offset: 0x00004C90
	[Token(Token = "0x6000069")]
	[Address(RVA = "0xD23730", Offset = "0xD22B30", VA = "0x10D23730")]
	private void PLMPGOFEIKD()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Prefab Name: ";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_228;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1A0;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_13;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.NCPNDBANBOO();
				this.MHAEAMHACCM();
				return;
			}
		}
		else
		{
			this.OCCIJJNGBPA();
		}
		this.MHAEAMHACCM();
		return;
		Block_13:
		this.nma.ResetPath();
		return;
		IL_1A0:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_228:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00006CE8 File Offset: 0x00004EE8
	[Token(Token = "0x600006A")]
	[Address(RVA = "0xD15FA0", Offset = "0xD153A0", VA = "0x10D15FA0")]
	private void KOAIMKHDDHC(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("ROOM ");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			int num = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			num++;
			this.MBIPNEFKBCE = num;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("RenderCamera");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)1L);
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600006B")]
	[Address(RVA = "0xD06580", Offset = "0xD05980", VA = "0x10D06580")]
	private void DIMEDHNNJLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00006E0C File Offset: 0x0000500C
	[Token(Token = "0x600006C")]
	[Address(RVA = "0xD11FC0", Offset = "0xD113C0", VA = "0x10D11FC0")]
	private void IDMOBGMMKME()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("_Value").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 953f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00006FE4 File Offset: 0x000051E4
	[Token(Token = "0x600006D")]
	[Address(RVA = "0xD24440", Offset = "0xD23840", VA = "0x10D24440")]
	private void Update()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.NCPNDBANBOO();
				this.EGGBILIAFBJ();
				return;
			}
			if (ipoioidkmmc == AI.IPOIOIDKMMC.DEFENSIVE)
			{
				this.AEJKAAFGIIJ();
				this.EGGBILIAFBJ();
				return;
			}
		}
		else
		{
			this.PFDEJNMENHC();
		}
		this.EGGBILIAFBJ();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x0000724C File Offset: 0x0000544C
	[Token(Token = "0x600006E")]
	[Address(RVA = "0xD12F00", Offset = "0xD12300", VA = "0x10D12F00")]
	private void IMMHINPEJLB()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("Prefab Name: ").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1122f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600006F")]
	[Address(RVA = "0xD1F360", Offset = "0xD1E760", VA = "0x10D1F360")]
	private void OCFKKOGHAJI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000070")]
	[Address(RVA = "0xD22B40", Offset = "0xD21F40", VA = "0x10D22B40")]
	private void PLBNAEGICPD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000071")]
	[Address(RVA = "0xD18110", Offset = "0xD17510", VA = "0x10D18110")]
	private void MBDCNODKCFN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000072")]
	[Address(RVA = "0xD1D630", Offset = "0xD1CA30", VA = "0x10D1D630")]
	private void NHNHKPIHLMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00007420 File Offset: 0x00005620
	[Token(Token = "0x6000073")]
	[Address(RVA = "0xD05CF0", Offset = "0xD050F0", VA = "0x10D05CF0")]
	private bool COMCNAKMPNM(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00007468 File Offset: 0x00005668
	[Token(Token = "0x6000074")]
	[Address(RVA = "0xD038F0", Offset = "0xD02CF0", VA = "0x10D038F0")]
	private bool BLPAMOHMCAG(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000075 RID: 117 RVA: 0x000074B0 File Offset: 0x000056B0
	[Token(Token = "0x6000075")]
	[Address(RVA = "0xD15A70", Offset = "0xD14E70", VA = "0x10D15A70")]
	private bool KGLOJMEDPLC(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000076 RID: 118 RVA: 0x000074F8 File Offset: 0x000056F8
	[Token(Token = "0x6000076")]
	[Address(RVA = "0xD22AD0", Offset = "0xD21ED0", VA = "0x10D22AD0")]
	private void PJFNIHOCCLO()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.ABFLBCANKID();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00007540 File Offset: 0x00005740
	[Token(Token = "0x6000077")]
	[Address(RVA = "0xD05E50", Offset = "0xD05250", VA = "0x10D05E50")]
	private void CPPJMDDKPJH()
	{
		MainMechanics component = GameObject.FindWithTag("_ScreenResolution").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000078")]
	[Address(RVA = "0xD12400", Offset = "0xD11800", VA = "0x10D12400")]
	private void IINKJBPPNKB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0000757C File Offset: 0x0000577C
	[Token(Token = "0x6000079")]
	[Address(RVA = "0xD18770", Offset = "0xD17B70", VA = "0x10D18770")]
	private void MCACCFHMIIJ()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.LNHNFGLAMPJ();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000075C4 File Offset: 0x000057C4
	[Token(Token = "0x600007A")]
	[Address(RVA = "0xD07110", Offset = "0xD06510", VA = "0x10D07110")]
	private void DPBNPLIMMHG()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.LNHNFGLAMPJ();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000760C File Offset: 0x0000580C
	[Token(Token = "0x600007B")]
	[Address(RVA = "0xD1DA70", Offset = "0xD1CE70", VA = "0x10D1DA70")]
	private void NKMFGEIMHEB()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("Clouds").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1854f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000077E4 File Offset: 0x000059E4
	[Token(Token = "0x600007C")]
	[Address(RVA = "0xD0C500", Offset = "0xD0B900", VA = "0x10D0C500")]
	private void GIOBBOEBBAK()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "|";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "_FadeFX";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.ONBKIBEAJDN();
				this.IMMHINPEJLB();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)4)
			{
				this.HLOMEGAIFFD();
				this.IMMHINPEJLB();
				return;
			}
		}
		else
		{
			this.IOEFJPLHMJN();
		}
		this.IMMHINPEJLB();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600007D")]
	[Address(RVA = "0xD17BA0", Offset = "0xD16FA0", VA = "0x10D17BA0")]
	private void LPCGNEKLOBD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00007A4C File Offset: 0x00005C4C
	[Token(Token = "0x600007E")]
	[Address(RVA = "0xD18640", Offset = "0xD17A40", VA = "0x10D18640")]
	public static Vector3 MBMIILPHLIP(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00007A74 File Offset: 0x00005C74
	[Token(Token = "0x600007F")]
	[Address(RVA = "0xD025F0", Offset = "0xD019F0", VA = "0x10D025F0")]
	private void BCJNHCNOFCL()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 1)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "VictoryText";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "FPS: ";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)7)
			{
				this.ICBFBNAEEMH();
				this.HIPKBDLLGOE();
				return;
			}
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.OCFKKOGHAJI();
				this.HIPKBDLLGOE();
				return;
			}
		}
		else
		{
			this.KDBNBGGMNAA();
		}
		this.HIPKBDLLGOE();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00007CDC File Offset: 0x00005EDC
	[Token(Token = "0x6000080")]
	[Address(RVA = "0xD0C2E0", Offset = "0xD0B6E0", VA = "0x10D0C2E0")]
	private void GAPAOMIFFFD()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.KOEAFHKCJKF();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00007D24 File Offset: 0x00005F24
	[Token(Token = "0x6000081")]
	[Address(RVA = "0xD05ED0", Offset = "0xD052D0", VA = "0x10D05ED0")]
	private bool DANLKCAEKJD(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00007D6C File Offset: 0x00005F6C
	[Token(Token = "0x6000082")]
	[Address(RVA = "0xD04460", Offset = "0xD03860", VA = "0x10D04460")]
	private void CGFFAIDKPBF(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("FurColorG");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			int num = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			num++;
			this.MBIPNEFKBCE = num;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("_RimColor");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)1L);
		}
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000083")]
	[Address(RVA = "0xD132D0", Offset = "0xD126D0", VA = "0x10D132D0")]
	private void IOEFJPLHMJN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00007E90 File Offset: 0x00006090
	[Token(Token = "0x6000084")]
	[Address(RVA = "0xD0B340", Offset = "0xD0A740", VA = "0x10D0B340")]
	private void FJGENNEBPHK(Transform GDPPLHOADIF)
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			GameObject[] jnoedndjckd = this.JNOEDNDJCKD;
			if (jnoedndjckd == 0)
			{
				GameObject[] jnoedndjckd2 = GameObject.FindGameObjectsWithTag("Hidden/Post FX/Bloom");
				this.JNOEDNDJCKD = jnoedndjckd2;
			}
			int length = jnoedndjckd.Length;
			if (length != 0)
			{
				int mbipnefkbce = this.MBIPNEFKBCE;
				if (mbipnefkbce >= length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject = jnoedndjckd[mbipnefkbce];
				bool flag2;
				if (flag2)
				{
					GameObject khlppehbpdm = this.KHLPPEHBPDM;
					GameObject[] jnoedndjckd3 = this.JNOEDNDJCKD;
					bool flag3;
					if (!flag3)
					{
						throw new IndexOutOfRangeException();
					}
					throw new IndexOutOfRangeException();
				}
			}
			int num = this.MBIPNEFKBCE;
			GameObject[] jnoedndjckd4 = this.JNOEDNDJCKD;
			num++;
			this.MBIPNEFKBCE = num;
			GameObject[] jnoedndjckd5 = GameObject.FindGameObjectsWithTag("Player");
			this.JNOEDNDJCKD = jnoedndjckd5;
			this.MBIPNEFKBCE = (int)((ulong)1L);
		}
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00007FB4 File Offset: 0x000061B4
	[Token(Token = "0x6000085")]
	[Address(RVA = "0xD0BF90", Offset = "0xD0B390", VA = "0x10D0BF90")]
	private void FNABLODJHLE()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.MKAANEEJJFD();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00007FFC File Offset: 0x000061FC
	[Token(Token = "0x6000086")]
	[Address(RVA = "0xD03520", Offset = "0xD02920", VA = "0x10D03520")]
	private void BKNLJEIPGIE()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("FurColorR").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1873f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000087")]
	[Address(RVA = "0xD05380", Offset = "0xD04780", VA = "0x10D05380")]
	private void CKOHNFJHODC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000081D0 File Offset: 0x000063D0
	[Token(Token = "0x6000088")]
	[Address(RVA = "0xD1C890", Offset = "0xD1BC90", VA = "0x10D1C890")]
	private void NAOPKDJGBAF()
	{
		MainMechanics component = GameObject.FindWithTag("[ACTORS]").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x0000820C File Offset: 0x0000640C
	[Token(Token = "0x6000089")]
	[Address(RVA = "0xD06E90", Offset = "0xD06290", VA = "0x10D06E90")]
	public static Vector3 DJIJHGOGIIG(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00008234 File Offset: 0x00006434
	[Token(Token = "0x600008A")]
	[Address(RVA = "0xD0C350", Offset = "0xD0B750", VA = "0x10D0C350")]
	public static Vector3 GFPKHNJENPO(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000825C File Offset: 0x0000645C
	[Token(Token = "0x600008B")]
	[Address(RVA = "0xD019A0", Offset = "0xD00DA0", VA = "0x10D019A0")]
	public static Vector3 AJBPFFBHOEK(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00008284 File Offset: 0x00006484
	[Token(Token = "0x600008C")]
	[Address(RVA = "0xD24220", Offset = "0xD23620", VA = "0x10D24220")]
	private void PPFHGCLKNHP()
	{
		MainMechanics component = GameObject.FindWithTag("2").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600008D")]
	[Address(RVA = "0xD1A3D0", Offset = "0xD197D0", VA = "0x10D1A3D0")]
	private void MJMNNOMPDLG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000082C0 File Offset: 0x000064C0
	[Token(Token = "0x600008E")]
	[Address(RVA = "0xD08D10", Offset = "0xD08110", VA = "0x10D08D10")]
	private bool EKKIABILEGC(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00008308 File Offset: 0x00006508
	[Token(Token = "0x600008F")]
	[Address(RVA = "0xD21820", Offset = "0xD20C20", VA = "0x10D21820")]
	private bool PAKMKKIGMLI(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00008350 File Offset: 0x00006550
	[Token(Token = "0x6000090")]
	[Address(RVA = "0xD03A50", Offset = "0xD02E50", VA = "0x10D03A50")]
	public static Vector3 BMIAKHMJBND(Vector3 PFHMPDLDCCE, float IODJIPDOFKD, int AIINFIBMACE)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		return PFHMPDLDCCE;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000091")]
	[Address(RVA = "0xD04F40", Offset = "0xD04340", VA = "0x10D04F40")]
	private void CIMNMBPPLBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000092")]
	[Address(RVA = "0xD1E3B0", Offset = "0xD1D7B0", VA = "0x10D1E3B0")]
	private void NNLPFIOPOPG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00008378 File Offset: 0x00006578
	[Token(Token = "0x6000093")]
	[Address(RVA = "0xD14240", Offset = "0xD13640", VA = "0x10D14240")]
	private void JHJLAHPJJDF()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.SetTeamID(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "_ReflectionStrength";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "Player";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_228;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1A0;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_13;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.WANDERER)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.AGGRESSIVE)
			{
				this.HCPBOKOMDAH();
				this.CMLMLDJNJDL();
				return;
			}
		}
		else
		{
			this.JKMLAFMJGKI();
		}
		this.CMLMLDJNJDL();
		return;
		Block_13:
		this.nma.ResetPath();
		return;
		IL_1A0:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_228:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000094")]
	[Address(RVA = "0xD088C0", Offset = "0xD07CC0", VA = "0x10D088C0")]
	private void EHOCLFDOILC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000085D0 File Offset: 0x000067D0
	[Token(Token = "0x6000095")]
	[Address(RVA = "0xD0E450", Offset = "0xD0D850", VA = "0x10D0E450")]
	private void HDCEJGENPCJ()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.LNHNFGLAMPJ();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00008618 File Offset: 0x00006818
	[Token(Token = "0x6000096")]
	[Address(RVA = "0xD0CDA0", Offset = "0xD0C1A0", VA = "0x10D0CDA0")]
	private void GLPLLKLPLDH()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 1)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "Prefab Name: ";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "FOG_EXP";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.SPRINT)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == AI.IPOIOIDKMMC.WANDERER)
			{
				this.CKOHNFJHODC();
				this.MMINBBNOGGF();
				return;
			}
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)7)
			{
				this.HCPBOKOMDAH();
				this.MMINBBNOGGF();
				return;
			}
		}
		else
		{
			this.PFDEJNMENHC();
		}
		this.MMINBBNOGGF();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(0, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00008880 File Offset: 0x00006A80
	[Token(Token = "0x6000097")]
	[Address(RVA = "0xD1AE10", Offset = "0xD1A210", VA = "0x10D1AE10")]
	private void MKAAIKJCIPK()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("FactoryTempTexture").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 1325f;
				this.GGFFECBIGEH = (int)((ulong)1L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00008A54 File Offset: 0x00006C54
	[Token(Token = "0x6000098")]
	[Address(RVA = "0xD20130", Offset = "0xD1F530", VA = "0x10D20130")]
	private void OMMCKLLMABK()
	{
		for (;;)
		{
			Actor actor = this.actorParent.actor;
			bool flag;
			if (flag)
			{
				return;
			}
			ActorParent actorParent = this.actorParent;
			Actor actor2 = actorParent.actor;
			if (actor2.actorID < 0)
			{
				actor2.RequestActorID(0);
				ActorParent actorParent2 = this.actorParent;
			}
			CharacterModelData characterModelData = actorParent.actor.characterModelData;
			bool flag2;
			if (flag2)
			{
				return;
			}
			AI aiParent = this.actorParent.actor.aiParent;
			bool flag3;
			if (flag3)
			{
				this.actorParent.actor.aiParent = this;
			}
			int num = this.teamIDOverride;
			if (num > 0)
			{
				Actor actor3 = this.actorParent.actor;
				if (actor3.teamID != num)
				{
					actor3.LDBCEALJLIP(num);
				}
			}
			Transform transform = this.nearestEnemy;
			this.EANIJGNPCBM = "CameraFilterPack/Blur_Blurry";
			bool flag4;
			if (!flag4)
			{
				this.EANIJGNPCBM = "Is server, gotta disconnect everyone.";
			}
			string name = this.nearestEnemy.name;
			this.EANIJGNPCBM = name;
			bool aackbmdicmg = !this.nearestEnemy.GetComponent<Actor>().isDead;
			this.AACKBMDICMG = aackbmdicmg;
			Actor actor4 = this.actorParent.actor;
			if (actor4.playingExpression || actor4.isAttacking)
			{
				goto IL_23A;
			}
			NavMeshAgent navMeshAgent = this.nma;
			CharacterModelData characterModelData2 = actor4.characterModelData;
			if (actor4.actorState != Actor.LCPDNDEHFJK.STAND)
			{
			}
			if (this.actorParent.actor.isDead)
			{
				goto IL_1B2;
			}
			if (!this.disableAI)
			{
				break;
			}
			if (this.nma.hasPath)
			{
				goto Block_14;
			}
		}
		AI.IPOIOIDKMMC ipoioidkmmc = this.aiType;
		if (ipoioidkmmc != AI.IPOIOIDKMMC.NONE)
		{
			if (ipoioidkmmc == (AI.IPOIOIDKMMC)5)
			{
				this.MBDCNODKCFN();
				this.MKAAIKJCIPK();
				return;
			}
			if (ipoioidkmmc == AI.IPOIOIDKMMC.DEFENSIVE)
			{
				this.MHLHLAMHGCE();
				this.MKAAIKJCIPK();
				return;
			}
		}
		else
		{
			this.IINKJBPPNKB();
		}
		this.MKAAIKJCIPK();
		return;
		Block_14:
		this.nma.ResetPath();
		return;
		IL_1B2:
		if (this.nma.hasPath)
		{
			this.nma.ResetPath();
		}
		float cgdinajnohj = this.CGDINAJNOHJ;
		if (!this.canRespawn)
		{
			float deltaTime = Time.deltaTime;
			float cgdinajnohj2;
			this.CGDINAJNOHJ = cgdinajnohj2;
			NetworkServer.Destroy(this.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float deltaTime2 = Time.deltaTime;
		int max;
		int num2 = UnityEngine.Random.Range(1, max);
		Transform transform2;
		float z = transform2.position.z;
		Transform transform3;
		float z2 = transform3.position.z;
		return;
		IL_23A:
		bool flag5;
		if (flag5)
		{
		}
		bool flag6;
		while (!flag6)
		{
		}
		Transform transform4;
		Vector3 eulerAngles = transform4.eulerAngles;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000099")]
	[Address(RVA = "0xD15540", Offset = "0xD14940", VA = "0x10D15540")]
	private void KFMIOCJKLOF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00008CBC File Offset: 0x00006EBC
	[Token(Token = "0x600009A")]
	[Address(RVA = "0xD1BB60", Offset = "0xD1AF60", VA = "0x10D1BB60")]
	private void MMINBBNOGGF()
	{
		CharacterModelData characterModelData = this.actorParent.actor.characterModelData;
		bool flag;
		if (!flag)
		{
			Actor[] nenmmlafjca = this.NENMMLAFJCA;
			if (nenmmlafjca == 0)
			{
				Actor[] componentsInChildren = GameObject.Find("").GetComponentsInChildren<Actor>();
				this.NENMMLAFJCA = componentsInChildren;
				this.EMIJEJINFMK = 959f;
				this.GGFFECBIGEH = (int)((ulong)0L);
				return;
			}
			int ggffecbigeh = this.GGFFECBIGEH;
			int length = nenmmlafjca.Length;
			int pchojgmkomd = this.PCHOJGMKOMD;
			if (length > pchojgmkomd)
			{
				throw new IndexOutOfRangeException();
			}
			this.nearestEnemy = (ulong)0L;
			int teamID = this.actorParent.actor.teamID;
			Actor[] nenmmlafjca2 = this.NENMMLAFJCA;
			int pchojgmkomd2 = this.PCHOJGMKOMD;
			if (pchojgmkomd2 >= nenmmlafjca2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Actor actor = nenmmlafjca2[pchojgmkomd2];
			if (teamID == actor.teamID)
			{
				this.nearestEnemy = (ulong)0L;
			}
			this.NENMMLAFJCA = (ulong)0L;
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00008E90 File Offset: 0x00007090
	[Token(Token = "0x600009B")]
	[Address(RVA = "0xD03B80", Offset = "0xD02F80", VA = "0x10D03B80")]
	private void BNFHKJCBLAG()
	{
		MainMechanics component = GameObject.FindWithTag("FurColorR").GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
		float num = UnityEngine.Random.Range(0f, 0f);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00008ECC File Offset: 0x000070CC
	[Token(Token = "0x600009C")]
	[Address(RVA = "0xD0CBD0", Offset = "0xD0BFD0", VA = "0x10D0CBD0")]
	private bool GJOMAPBCCJC(Transform EAEBFGJHAPB)
	{
		Vector3 position = EAEBFGJHAPB.position;
		Vector3 position2 = base.transform.position;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		float z3 = base.transform.forward.z;
		throw new NullReferenceException();
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600009D")]
	[Address(RVA = "0xD0EF50", Offset = "0xD0E350", VA = "0x10D0EF50")]
	private void HGFDFGKIALN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600009E")]
	[Address(RVA = "0xD13710", Offset = "0xD12B10", VA = "0x10D13710")]
	private void JAEIOBHHGOM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600009F")]
	[Address(RVA = "0xD0B620", Offset = "0xD0AA20", VA = "0x10D0B620")]
	private void FKPNNBFJCDG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00008F14 File Offset: 0x00007114
	[Token(Token = "0x60000A0")]
	[Address(RVA = "0xD243D0", Offset = "0xD237D0", VA = "0x10D243D0")]
	private void Start()
	{
		float num = UnityEngine.Random.Range(0f, 0f);
		this.actorParent.CreateActorObject();
		this.nma.angularSpeed = 0f;
		MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
	}

	// Token: 0x04000001 RID: 1
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000001")]
	public bool disableAI;

	// Token: 0x04000002 RID: 2
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	public NavMeshAgent nma;

	// Token: 0x04000003 RID: 3
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000003")]
	public ActorParent actorParent;

	// Token: 0x04000004 RID: 4
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000004")]
	public int characterID = (int)((ulong)1L);

	// Token: 0x04000005 RID: 5
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000005")]
	public int teamIDOverride = (int)((ulong)4294967295L);

	// Token: 0x04000006 RID: 6
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000006")]
	public AI.IPOIOIDKMMC aiType;

	// Token: 0x04000007 RID: 7
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000007")]
	public int detectionDistance = (int)((ulong)10L);

	// Token: 0x04000008 RID: 8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000008")]
	private MainMechanics KNMNPDMKMFF;

	// Token: 0x04000009 RID: 9
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000009")]
	[HideInInspector]
	public bool canRespawn;

	// Token: 0x0400000A RID: 10
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000A")]
	private float CGDINAJNOHJ;

	// Token: 0x0400000B RID: 11
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400000B")]
	private string EANIJGNPCBM = "";

	// Token: 0x0400000C RID: 12
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000C")]
	private bool AACKBMDICMG;

	// Token: 0x0400000D RID: 13
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400000D")]
	private float NGOOBODDDMJ = 10f;

	// Token: 0x0400000E RID: 14
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000E")]
	private int IIGKAIGMHMI = (int)((ulong)20L);

	// Token: 0x0400000F RID: 15
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400000F")]
	private float BPLDKFCOGLL;

	// Token: 0x04000010 RID: 16
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000010")]
	private float JDGGLACDCGF = 0.1f;

	// Token: 0x04000011 RID: 17
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000011")]
	private GameObject CPIKFOADHAI;

	// Token: 0x04000012 RID: 18
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000012")]
	private bool MPBEIEDOHMG;

	// Token: 0x04000013 RID: 19
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000013")]
	private int IEIGMHNIFIF;

	// Token: 0x04000014 RID: 20
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000014")]
	private float OEADDIKKFKI = 10f;

	// Token: 0x04000015 RID: 21
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000015")]
	private float FFBBKMJEKON;

	// Token: 0x04000016 RID: 22
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000016")]
	private float KGMOGFGMHKK = 60f;

	// Token: 0x04000017 RID: 23
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000017")]
	private float NHJHOJGLNFP;

	// Token: 0x04000018 RID: 24
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000018")]
	private int LHDHEKDPLHH;

	// Token: 0x04000019 RID: 25
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000019")]
	[HideInInspector]
	public Transform nearestEnemy;

	// Token: 0x0400001A RID: 26
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400001A")]
	private Actor[] NENMMLAFJCA;

	// Token: 0x0400001B RID: 27
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400001B")]
	private int GGFFECBIGEH;

	// Token: 0x0400001C RID: 28
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400001C")]
	private int PCHOJGMKOMD;

	// Token: 0x0400001D RID: 29
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400001D")]
	private float EMIJEJINFMK = 10000f;

	// Token: 0x0400001E RID: 30
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400001E")]
	private float FGIIBHHHHDF = 10000f;

	// Token: 0x0400001F RID: 31
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x400001F")]
	private bool IOCPOEADPBE;

	// Token: 0x04000020 RID: 32
	[FieldOffset(Offset = "0x85")]
	[Token(Token = "0x4000020")]
	private bool DLDBPDICLEA = true;

	// Token: 0x04000021 RID: 33
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000021")]
	private float GJNBOFNDMJA;

	// Token: 0x04000022 RID: 34
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000022")]
	private int MBIPNEFKBCE;

	// Token: 0x04000023 RID: 35
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000023")]
	private GameObject[] JNOEDNDJCKD;

	// Token: 0x04000024 RID: 36
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000024")]
	private GameObject KHLPPEHBPDM;

	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public enum IPOIOIDKMMC
	{
		// Token: 0x04000026 RID: 38
		[Token(Token = "0x4000026")]
		NONE,
		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		WANDERER,
		// Token: 0x04000028 RID: 40
		[Token(Token = "0x4000028")]
		AGGRESSIVE,
		// Token: 0x04000029 RID: 41
		[Token(Token = "0x4000029")]
		DEFENSIVE
	}
}
