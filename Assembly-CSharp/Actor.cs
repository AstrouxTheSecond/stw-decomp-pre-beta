using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000005 RID: 5
[Token(Token = "0x2000005")]
public class Actor : NetworkBehaviour
{
	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600010D RID: 269 RVA: 0x0000B6FC File Offset: 0x000098FC
	// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000A604 File Offset: 0x00008804
	[Token(Token = "0x17000005")]
	public int FIFPJDEFMPJ
	{
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
		get
		{
			return this.hatID;
		}
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x223530", Offset = "0x222930", VA = "0x10223530")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x0000A618 File Offset: 0x00008818
	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x219A40", Offset = "0x218E40", VA = "0x10219A40")]
	public void AFENHCPIPMF(int GIOBBLKDFOP)
	{
		if (!base.isServer)
		{
			int jehjnpjolco = this.curHealth;
			this.NCAPNENOOJA(jehjnpjolco);
			if (!this.isDead)
			{
				this.RequestDeathOrRespawn(true);
				this.DOHNFKOIMPL = true;
			}
		}
	}

	// Token: 0x060000BA RID: 186 RVA: 0x0000A654 File Offset: 0x00008854
	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x21F870", Offset = "0x21EC70", VA = "0x1021F870")]
	private void MCDBCDAADOO()
	{
		CharacterModelData characterModelData = this.characterModelData;
		bool flag;
		if (!flag)
		{
			Transform hatRoot = this.characterModelData.hatRoot;
			bool flag2;
			if (!flag2)
			{
				Transform jeboicphnkp = this.JEBOICPHNKP;
				bool flag3;
				if (flag3)
				{
					UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
				}
				Transform child = this.FJOGKOHHFEJ.hatDatabase.GetChild(0);
				Transform hatRoot2 = this.characterModelData.hatRoot;
				Transform transform;
				this.JEBOICPHNKP = transform;
				transform.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060000BB RID: 187 RVA: 0x0000A6D4 File Offset: 0x000088D4
	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x21CCC0", Offset = "0x21C0C0", VA = "0x1021CCC0")]
	private Vector3 GADIGNNOIPP(Vector3 FKBPKFLIADH, int OMHDFDNIHJG)
	{
		/*
An exception occurred when decompiling this method (060000BB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 Actor::GADIGNNOIPP(UnityEngine.Vector3,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:native int(Object::m_CachedPtr, ldloc:Actor[exp:Object](this), conv.u8:uint64[exp:native int](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0000A6EC File Offset: 0x000088EC
	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x21D0B0", Offset = "0x21C4B0", VA = "0x1021D0B0")]
	protected static void GJOANMBKJCI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			int num = AFFOKNMECNJ.ReadInt();
			return;
		}
		Debug.LogError("Vertical");
	}

	// Token: 0x060000BD RID: 189 RVA: 0x0000A720 File Offset: 0x00008920
	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x21FF30", Offset = "0x21F330", VA = "0x1021FF30")]
	private void NHCFBLMLOGK()
	{
		CharacterModelData characterModelData = this.characterModelData;
		bool flag;
		if (!flag)
		{
			int num = 0;
			float z = this.furColorData.z;
			float y = this.furColorData.y;
			Vector3 vector = this.furColorData;
			int naacnmcdlga = num;
			CharacterModelData characterModelData2 = this.characterModelData;
			this.NAACNMCDLGA = naacnmcdlga;
			SkinnedMeshRenderer[] componentsInChildren = characterModelData2.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(false);
			if (componentsInChildren.Length > 1)
			{
				if (componentsInChildren.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				Color value;
				componentsInChildren[1].GetMaterial().SetColor("[ACTORS]", value);
			}
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x0000A7B8 File Offset: 0x000089B8
	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x221060", Offset = "0x220460", VA = "0x10221060")]
	[Command]
	public void RequestAttack(int BAICBNLOALD, string JPGOOOBOEPF)
	{
	}

	// Token: 0x060000BF RID: 191 RVA: 0x0000A7C8 File Offset: 0x000089C8
	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x221310", Offset = "0x220710", VA = "0x10221310")]
	[Command]
	public void RequestFurColor(Vector3 BFGLLMCGJHB)
	{
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x0000A7D8 File Offset: 0x000089D8
	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x21A0D0", Offset = "0x2194D0", VA = "0x1021A0D0")]
	public void AKBPEPBHHDG()
	{
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x0000A7E8 File Offset: 0x000089E8
	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x21F000", Offset = "0x21E400", VA = "0x1021F000", Slot = "16")]
	public virtual void LEMLAJDHPPD(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.NPFJNIOAMBC();
		CJOBAGJEJOE.WriteULong(0UL);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		ulong <syncVarDirtyBits>k__BackingField = this.<syncVarDirtyBits>k__BackingField;
		float z = this.furColorData.z;
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		bool value = this.isDead;
		CJOBAGJEJOE.WriteBool(value);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		bool value2 = this.isDead;
		CJOBAGJEJOE.WriteBool(value2);
		CJOBAGJEJOE.WriteInt(0);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0000A880 File Offset: 0x00008A80
	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x21BAF0", Offset = "0x21AEF0", VA = "0x1021BAF0")]
	protected static void DLFFNAFMOAN(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			return;
		}
		Debug.LogError("RPC SyncScream called on server.");
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x0000A8A8 File Offset: 0x00008AA8
	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x21F6A0", Offset = "0x21EAA0", VA = "0x1021F6A0")]
	protected static void LJPICFKOPNK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0000A8D0 File Offset: 0x00008AD0
	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x21E5C0", Offset = "0x21D9C0", VA = "0x1021E5C0")]
	protected static void JMEGPOOGILH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x0000A8FC File Offset: 0x00008AFC
	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x219CC0", Offset = "0x2190C0", VA = "0x10219CC0")]
	protected void HBJMDIFNKEL(Vector3 EFMMAGJDADK)
	{
		if (!base.isOwned)
		{
			Vector3 position;
			base.transform.position = position;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000A924 File Offset: 0x00008B24
	// (set) Token: 0x060000EA RID: 234 RVA: 0x0000B298 File Offset: 0x00009498
	[Token(Token = "0x17000007")]
	public int DKLEJBDABAG
	{
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x21A340", Offset = "0x219740", VA = "0x1021A340")]
		get
		{
			return this.curHealth;
		}
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x223410", Offset = "0x222810", VA = "0x10223410")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x0000A938 File Offset: 0x00008B38
	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x21C2D0", Offset = "0x21B6D0", VA = "0x1021C2D0")]
	protected static void EFHODDNABJG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000A964 File Offset: 0x00008B64
	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x21B340", Offset = "0x21A740", VA = "0x1021B340")]
	protected static void DAGCLPFDCPG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x0000A98C File Offset: 0x00008B8C
	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x21AD10", Offset = "0x21A110", VA = "0x1021AD10")]
	public void CBBHAHGHDPO(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
	}

	// Token: 0x060000CA RID: 202 RVA: 0x0000A99C File Offset: 0x00008B9C
	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x21FB10", Offset = "0x21EF10", VA = "0x1021FB10")]
	[Command]
	private void MPFMOFHPFOP(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x060000CB RID: 203 RVA: 0x0000A9AC File Offset: 0x00008BAC
	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x222BE0", Offset = "0x221FE0", VA = "0x10222BE0")]
	static Actor()
	{
		RemoteCallDelegate func;
		RemoteProcedureCalls.RegisterCommand(typeof(Actor), "System.Void Actor::SetPlayerName(System.Int32)", func, true);
		Type componentType;
		RemoteCallDelegate func2;
		RemoteProcedureCalls.RegisterCommand(componentType, "System.Void Actor::SetTeamID(System.Int32)", func2, true);
		Type componentType2;
		RemoteCallDelegate func3;
		RemoteProcedureCalls.RegisterCommand(componentType2, "System.Void Actor::RequestActorState(System.Int32)", func3, true);
		Type componentType3;
		RemoteCallDelegate func4;
		RemoteProcedureCalls.RegisterCommand(componentType3, "System.Void Actor::RequestActorID(System.Int32)", func4, true);
		Type componentType4;
		RemoteCallDelegate func5;
		RemoteProcedureCalls.RegisterCommand(componentType4, "System.Void Actor::RequestEquipmentID(System.Int32)", func5, true);
		Type componentType5;
		RemoteCallDelegate func6;
		RemoteProcedureCalls.RegisterCommand(componentType5, "System.Void Actor::RequestExpression(System.Int32,System.Int32)", func6, true);
		Type componentType6;
		RemoteCallDelegate func7;
		RemoteProcedureCalls.RegisterCommand(componentType6, "System.Void Actor::RequestMovement(UnityEngine.Vector3,System.Int32)", func7, true);
		Type componentType7;
		RemoteCallDelegate func8;
		RemoteProcedureCalls.RegisterCommand(componentType7, "System.Void Actor::RequestFurColor(UnityEngine.Vector3)", func8, true);
		Type componentType8;
		RemoteCallDelegate func9;
		RemoteProcedureCalls.RegisterCommand(componentType8, "System.Void Actor::RequestHatID(System.Int32)", func9, true);
		Type componentType9;
		RemoteCallDelegate func10;
		RemoteProcedureCalls.RegisterCommand(componentType9, "System.Void Actor::RequestAttack(System.Int32,System.String)", func10, true);
		Type componentType10;
		RemoteCallDelegate func11;
		RemoteProcedureCalls.RegisterCommand(componentType10, "System.Void Actor::SyncDamage(System.Int32)", func11, false);
		Type componentType11;
		RemoteCallDelegate func12;
		RemoteProcedureCalls.RegisterCommand(componentType11, "System.Void Actor::RequestDeathOrRespawn(System.Boolean)", func12, false);
		Type componentType12;
		RemoteCallDelegate func13;
		RemoteProcedureCalls.RegisterCommand(componentType12, "System.Void Actor::RequestForcedPosition(UnityEngine.Vector3)", func13, true);
		Type componentType13;
		RemoteCallDelegate func14;
		RemoteProcedureCalls.RegisterCommand(componentType13, "System.Void Actor::RequestScream()", func14, true);
		Type componentType14;
		RemoteCallDelegate func15;
		RemoteProcedureCalls.RegisterCommand(componentType14, "System.Void Actor::RequestTeleport()", func15, true);
		Type componentType15;
		RemoteCallDelegate func16;
		RemoteProcedureCalls.RegisterCommand(componentType15, "System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)", func16, true);
		Type componentType16;
		RemoteCallDelegate func17;
		RemoteProcedureCalls.RegisterRpc(componentType16, "System.Void Actor::SetExpression(System.Int32,System.Int32)", func17);
		Type componentType17;
		RemoteCallDelegate func18;
		RemoteProcedureCalls.RegisterRpc(componentType17, "System.Void Actor::SetMovement(UnityEngine.Vector3,System.Int32)", func18);
		Type componentType18;
		RemoteCallDelegate func19;
		RemoteProcedureCalls.RegisterRpc(componentType18, "System.Void Actor::SyncAttack(System.Int32,System.String)", func19);
		Type componentType19;
		RemoteCallDelegate func20;
		RemoteProcedureCalls.RegisterRpc(componentType19, "System.Void Actor::SyncForcedPosition(UnityEngine.Vector3)", func20);
		Type componentType20;
		RemoteCallDelegate func21;
		RemoteProcedureCalls.RegisterRpc(componentType20, "System.Void Actor::SyncScream()", func21);
		Type componentType21;
		RemoteCallDelegate func22;
		RemoteProcedureCalls.RegisterRpc(componentType21, "System.Void Actor::SyncTeleport(UnityEngine.Vector3,UnityEngine.Vector3)", func22);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x0000AB04 File Offset: 0x00008D04
	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x21EC90", Offset = "0x21E090", VA = "0x1021EC90")]
	protected static void LCMLNJMFACF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		Vector3 vector;
		float z = vector.z;
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000143 RID: 323 RVA: 0x0000C058 File Offset: 0x0000A258
	// (set) Token: 0x060000CD RID: 205 RVA: 0x0000AB30 File Offset: 0x00008D30
	[Token(Token = "0x17000002")]
	public int MCLKCMJLBNL
	{
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
		get
		{
			return this.teamID;
		}
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x223650", Offset = "0x222A50", VA = "0x10223650")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0000AB44 File Offset: 0x00008D44
	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x220A30", Offset = "0x21FE30", VA = "0x10220A30")]
	public void PGBELAOLCCF([In] int JEHJNPJOLCO)
	{
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0000AB58 File Offset: 0x00008D58
	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x21F380", Offset = "0x21E780", VA = "0x1021F380")]
	private void LHKLEKGJGMD()
	{
		while (!this.playingExpression && !this.isAttacking)
		{
			if (!this.isDead)
			{
				if (this.equipID > -1 && this.MDJLEBPOPFM)
				{
					List<Equipment.equipmentData> equipment = this.equipmentDatabase.equipment;
				}
				Vector3 position = base.transform.position;
				float z = this.KBLOIDJEPLP.z;
				Vector3 vector;
				float z2 = vector.z;
				float deltaTime = Time.deltaTime;
				vector.z = z2;
				Vector3 vector2 = vector / 0f;
				float z3 = base.transform.position.z;
				this.KBLOIDJEPLP.z = z3;
				Actor.LCPDNDEHFJK lcpdndehfjk = this.actorState;
				ParticleSystem particleSystem;
				if (z <= 0.5f)
				{
					if (lcpdndehfjk != Actor.LCPDNDEHFJK.JUMP)
					{
						string mmilndhgbbn = "Idle" + "";
						this.OIDEDBBFDDI(mmilndhgbbn);
					}
					particleSystem = this.dustParticles;
					particleSystem.enableEmission = false;
					return;
				}
				if (particleSystem != 0)
				{
					continue;
				}
				string mmilndhgbbn2 = "Move" + "";
				this.OIDEDBBFDDI(mmilndhgbbn2);
				this.dustParticles.enableEmission = false;
				if (this.actorState == Actor.LCPDNDEHFJK.SPRINT)
				{
					string mmilndhgbbn3 = "Sprint" + "";
					this.OIDEDBBFDDI(mmilndhgbbn3);
					bool flag = this.useDustParticles;
					if (flag)
					{
						this.dustParticles.enableEmission = flag;
					}
				}
				if (this.actorState != Actor.LCPDNDEHFJK.JUMP)
				{
					break;
				}
				this.OIDEDBBFDDI("Jump");
			}
			this.OIDEDBBFDDI("Death");
			break;
		}
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x0000ACD4 File Offset: 0x00008ED4
	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x221770", Offset = "0x220B70", VA = "0x10221770")]
	[ClientRpc]
	public void SetExpression(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x0000ACE4 File Offset: 0x00008EE4
	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x21E9B0", Offset = "0x21DDB0", VA = "0x1021E9B0")]
	protected static void KNNHMEHNJIN(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x0000AD0C File Offset: 0x00008F0C
	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
	public int PPCIHFILEDI()
	{
		return this.equipID;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0000AD20 File Offset: 0x00008F20
	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x21E100", Offset = "0x21D500", VA = "0x1021E100")]
	protected static void INJPOAJFDOI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0000AD4C File Offset: 0x00008F4C
	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x21F300", Offset = "0x21E700", VA = "0x1021F300")]
	public void LGJNFDGDBLN(int KAFOOJJPNBP)
	{
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x0000AD5C File Offset: 0x00008F5C
	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x21E790", Offset = "0x21DB90", VA = "0x1021E790")]
	protected void JNPMAGJHIFB(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
		if (!this.playingExpression)
		{
			Actor.GFPBOMDHEEH gfpbomdheeh;
			gfpbomdheeh.System.IDisposable.Dispose();
			gfpbomdheeh.id = DGHLMPAFBJB;
			gfpbomdheeh.<>1__state = (int)((ulong)0L);
			gfpbomdheeh.<>4__this = this;
			gfpbomdheeh.gender = ABMKGLGEGMG;
			Coroutine coroutine = base.StartCoroutine(gfpbomdheeh);
		}
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000ADA0 File Offset: 0x00008FA0
	// (set) Token: 0x06000167 RID: 359 RVA: 0x0000C56C File Offset: 0x0000A76C
	[Token(Token = "0x17000001")]
	public int LPHIKBANJJO
	{
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
		get
		{
			return this.actorID;
		}
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x2232F0", Offset = "0x2226F0", VA = "0x102232F0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x0000ADB4 File Offset: 0x00008FB4
	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x21DB30", Offset = "0x21CF30", VA = "0x1021DB30")]
	protected void HLMCNDLHCIO(int KAFOOJJPNBP)
	{
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x0000ADC4 File Offset: 0x00008FC4
	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x221420", Offset = "0x220820", VA = "0x10221420")]
	[Command]
	public void RequestRandomTeleport(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x0000ADD4 File Offset: 0x00008FD4
	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x21AC70", Offset = "0x21A070", VA = "0x1021AC70")]
	protected void BMOOEDEOLEO(int GNKHLDPAJBF)
	{
	}

	// Token: 0x060000DA RID: 218 RVA: 0x0000ADE4 File Offset: 0x00008FE4
	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x21AED0", Offset = "0x21A2D0", VA = "0x1021AED0", Slot = "17")]
	public virtual void CFFGLFMLIEH(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.NPFJNIOAMBC();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (PCJCALJGNII)
			{
				int num2 = AFFOKNMECNJ.ReadInt();
				this.actorID = num2;
			}
			if (PCJCALJGNII)
			{
				int num3 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				int num4 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				Vector3 vector;
				float z = vector.z;
			}
			if (PCJCALJGNII)
			{
				int num5 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				Actor.LCPDNDEHFJK lcpdndehfjk = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			}
			if (PCJCALJGNII)
			{
				int num6 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				bool flag = AFFOKNMECNJ.ReadBool();
			}
			if (PCJCALJGNII)
			{
				int num7 = AFFOKNMECNJ.ReadInt();
				return;
			}
		}
		else
		{
			int num8 = AFFOKNMECNJ.ReadInt();
			this.actorID = num8;
			int num9 = AFFOKNMECNJ.ReadInt();
			this.teamID = num9;
			int num10 = AFFOKNMECNJ.ReadInt();
			this.equipID = num10;
			Vector3 vector2;
			float z2 = vector2.z;
			this.furColorData.z = z2;
			int num11 = AFFOKNMECNJ.ReadInt();
			this.hatID = num11;
			Actor.LCPDNDEHFJK lcpdndehfjk2 = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			this.actorState = lcpdndehfjk2;
			int num12 = AFFOKNMECNJ.ReadInt();
			this.curHealth = num12;
			bool flag2 = AFFOKNMECNJ.ReadBool();
			this.isDead = flag2;
			int num13 = AFFOKNMECNJ.ReadInt();
			this.usePlayerName = num13;
		}
	}

	// Token: 0x060000DB RID: 219 RVA: 0x0000AF10 File Offset: 0x00009110
	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x21BA10", Offset = "0x21AE10", VA = "0x1021BA10")]
	protected void DJPMNILEKAC(int BAICBNLOALD, string JPGOOOBOEPF)
	{
		if (!this.isAttacking)
		{
			CharacterModelData characterModelData = this.characterModelData;
			bool flag;
			if (flag)
			{
				List<CharacterModelData.attackData> attacks = this.characterModelData.attacks;
				Actor.ANCKPIALILN anckpialiln;
				anckpialiln.System.IDisposable.Dispose();
				anckpialiln.attackID = BAICBNLOALD;
				anckpialiln.<>1__state = (int)((ulong)0L);
				anckpialiln.<>4__this = this;
				anckpialiln.targetName = JPGOOOBOEPF;
				Coroutine coroutine = base.StartCoroutine(anckpialiln);
			}
		}
	}

	// Token: 0x060000DC RID: 220 RVA: 0x0000AF70 File Offset: 0x00009170
	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x21D4E0", Offset = "0x21C8E0", VA = "0x1021D4E0")]
	protected void LFCAAODDPAO(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x060000DD RID: 221 RVA: 0x0000AF80 File Offset: 0x00009180
	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x21B620", Offset = "0x21AA20", VA = "0x1021B620")]
	protected void DCPLEFIPKCM(int GIOBBLKDFOP)
	{
		int num = this.curHealth;
		double lastSyncTime = this.lastSyncTime;
		this.GAOOFKMOJHA(true);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x0000AFA4 File Offset: 0x000091A4
	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x219DA0", Offset = "0x2191A0", VA = "0x10219DA0")]
	protected static void AHLDBJFPEDJ(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000DF RID: 223 RVA: 0x0000AFCC File Offset: 0x000091CC
	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x21FDE0", Offset = "0x21F1E0", VA = "0x1021FDE0")]
	protected static void NFNDKHLECOE(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int id = AFFOKNMECNJ.ReadInt();
			int num = AFFOKNMECNJ.ReadInt();
			Actor.GFPBOMDHEEH gfpbomdheeh;
			gfpbomdheeh.System.IDisposable.Dispose();
			int gender = num;
			gfpbomdheeh.<>1__state = (int)((ulong)0L);
			gfpbomdheeh.<>4__this = EJHILPCIFDP;
			gfpbomdheeh.id = id;
			gfpbomdheeh.gender = gender;
			Coroutine coroutine = EJHILPCIFDP.StartCoroutine(gfpbomdheeh);
			return;
		}
		Debug.LogError("RPC SetExpression called on server.");
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x0000B030 File Offset: 0x00009230
	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x220F60", Offset = "0x220360", VA = "0x10220F60")]
	[Command]
	public void RequestActorID(int KAFOOJJPNBP)
	{
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x0000B040 File Offset: 0x00009240
	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x21B2A0", Offset = "0x21A6A0", VA = "0x1021B2A0")]
	public void ChangeActorState(Actor.LCPDNDEHFJK DGHLMPAFBJB)
	{
		if (this.actorState != DGHLMPAFBJB && base.isOwned)
		{
			this.BNBHNBNBBPL = DGHLMPAFBJB;
		}
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x0000B068 File Offset: 0x00009268
	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x21DF10", Offset = "0x21D310", VA = "0x1021DF10")]
	private void IJMMCOBKACE(string MMILNDHGBBN)
	{
		if (!string.Equals(MMILNDHGBBN, MMILNDHGBBN))
		{
			this.animator.CrossFade(MMILNDHGBBN, 0f);
			this.NAFLCJKJECK = MMILNDHGBBN;
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x0000B0A0 File Offset: 0x000092A0
	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x21BF20", Offset = "0x21B320", VA = "0x1021BF20")]
	public void DoDamage(int GIOBBLKDFOP)
	{
		if (!base.isServer)
		{
			int networkcurHealth = this.curHealth;
			this.DKLEJBDABAG = networkcurHealth;
			if (!this.isDead)
			{
				this.RequestDeathOrRespawn(true);
				this.DOHNFKOIMPL = true;
			}
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x0000B0DC File Offset: 0x000092DC
	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x221590", Offset = "0x220990", VA = "0x10221590", Slot = "6")]
	public override void SerializeSyncVars(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.NPFJNIOAMBC();
		CJOBAGJEJOE.WriteULong(0UL);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		ulong <syncVarDirtyBits>k__BackingField = this.<syncVarDirtyBits>k__BackingField;
		float z = this.furColorData.z;
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		bool value = this.isDead;
		CJOBAGJEJOE.WriteBool(value);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		bool value2 = this.isDead;
		CJOBAGJEJOE.WriteBool(value2);
		CJOBAGJEJOE.WriteInt(0);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x0000B174 File Offset: 0x00009374
	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x220FE0", Offset = "0x2203E0", VA = "0x10220FE0")]
	[Command]
	public void RequestActorState(int DGHLMPAFBJB)
	{
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x0000B184 File Offset: 0x00009384
	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x2201A0", Offset = "0x21F5A0", VA = "0x102201A0")]
	public void OBHGFNJMPDO()
	{
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x0000B194 File Offset: 0x00009394
	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x21F650", Offset = "0x21EA50", VA = "0x1021F650")]
	private void LJHBFHJMLAN(string MMILNDHGBBN)
	{
		if (!string.Equals(MMILNDHGBBN, MMILNDHGBBN))
		{
			this.animator.CrossFade(MMILNDHGBBN, 0f);
			this.NAFLCJKJECK = MMILNDHGBBN;
		}
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x0000B1CC File Offset: 0x000093CC
	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x2203A0", Offset = "0x21F7A0", VA = "0x102203A0")]
	private void OPDJCAJKNIL()
	{
		CharacterModelData characterModelData = this.characterModelData;
		bool flag;
		if (!flag)
		{
			int num = 0;
			float z = this.furColorData.z;
			float y = this.furColorData.y;
			Vector3 vector = this.furColorData;
			int naacnmcdlga = num;
			CharacterModelData characterModelData2 = this.characterModelData;
			this.NAACNMCDLGA = naacnmcdlga;
			SkinnedMeshRenderer[] componentsInChildren = characterModelData2.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			int num2 = 0;
			int num3 = 0;
			int length = componentsInChildren.Length;
			if (num3 < length)
			{
				if (num2 >= length)
				{
					throw new IndexOutOfRangeException();
				}
				Color naacnmcdlga2 = this.NAACNMCDLGA;
				num3.m_value = naacnmcdlga2;
				num2++;
			}
		}
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x0000B268 File Offset: 0x00009468
	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x21EFA0", Offset = "0x21E3A0", VA = "0x1021EFA0")]
	private IEnumerator LEJDOPHGLLH(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
		/*
An exception occurred when decompiling this method (060000E9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator Actor::LEJDOPHGLLH(System.Int32,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(GFPBOMDHEEH::System.IDisposable.Dispose, ldloc:GFPBOMDHEEH(var_0)); 	stfld:Actor(GFPBOMDHEEH::<>4__this, ldloc:GFPBOMDHEEH(var_0), ldloc:Actor(this)); 	stfld:int32(GFPBOMDHEEH::gender, ldloc:GFPBOMDHEEH(var_0), ldloc:int32(ABMKGLGEGMG)); 	stfld:int32(GFPBOMDHEEH::<>1__state, ldloc:GFPBOMDHEEH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:int32(GFPBOMDHEEH::id, ldloc:GFPBOMDHEEH(var_0), ldloc:int32(DGHLMPAFBJB)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x0000B2AC File Offset: 0x000094AC
	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x21A3B0", Offset = "0x2197B0", VA = "0x1021A3B0")]
	protected void BBOLMFMILML(int DGHLMPAFBJB)
	{
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0000B2BC File Offset: 0x000094BC
	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x21A340", Offset = "0x219740", VA = "0x1021A340")]
	public int APJMOIICADO()
	{
		return this.curHealth;
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060000ED RID: 237 RVA: 0x0000B2D0 File Offset: 0x000094D0
	// (set) Token: 0x060000EE RID: 238 RVA: 0x0000B2E4 File Offset: 0x000094E4
	[Token(Token = "0x17000009")]
	public int AEDMEEMKEEK
	{
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x2232E0", Offset = "0x2226E0", VA = "0x102232E0")]
		get
		{
			return this.usePlayerName;
		}
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x2236E0", Offset = "0x222AE0", VA = "0x102236E0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x060000EF RID: 239 RVA: 0x0000B2F8 File Offset: 0x000094F8
	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x21A8F0", Offset = "0x219CF0", VA = "0x1021A8F0")]
	private IEnumerator BJOKCFEHEPH(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
		/*
An exception occurred when decompiling this method (060000EF)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator Actor::BJOKCFEHEPH(System.Int32,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(GFPBOMDHEEH::System.IDisposable.Dispose, ldloc:GFPBOMDHEEH(var_0)); 	stfld:Actor(GFPBOMDHEEH::<>4__this, ldloc:GFPBOMDHEEH(var_0), ldloc:Actor(this)); 	stfld:int32(GFPBOMDHEEH::gender, ldloc:GFPBOMDHEEH(var_0), ldloc:int32(ABMKGLGEGMG)); 	stfld:int32(GFPBOMDHEEH::<>1__state, ldloc:GFPBOMDHEEH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:int32(GFPBOMDHEEH::id, ldloc:GFPBOMDHEEH(var_0), ldloc:int32(DGHLMPAFBJB)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x0000B328 File Offset: 0x00009528
	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x21E230", Offset = "0x21D630", VA = "0x1021E230")]
	protected void JCDPKNKEAFO(int GIOBBLKDFOP)
	{
		int networkcurHealth = this.curHealth;
		this.DKLEJBDABAG = networkcurHealth;
		this.GAOOFKMOJHA(true);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x0000B34C File Offset: 0x0000954C
	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x21CDD0", Offset = "0x21C1D0", VA = "0x1021CDD0")]
	public void GAOOFKMOJHA([In] bool JEHJNPJOLCO)
	{
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x0000B360 File Offset: 0x00009560
	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x220060", Offset = "0x21F460", VA = "0x10220060")]
	protected static void OBAAAGKAACO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			return;
		}
		Debug.LogError("RPC SyncTeleport called on server.");
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x0000B394 File Offset: 0x00009594
	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x219660", Offset = "0x218A60", VA = "0x10219660")]
	protected static void ABIINPCDLLM(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			if (!EJHILPCIFDP.isOwned)
			{
				Vector3 position;
				EJHILPCIFDP.transform.position = position;
				return;
			}
		}
		else
		{
			Debug.LogError("_BlendDst");
		}
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x0000B3D8 File Offset: 0x000095D8
	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x21C110", Offset = "0x21B510", VA = "0x1021C110")]
	protected static void EEOGNGMOOMF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x0000B404 File Offset: 0x00009604
	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x21D550", Offset = "0x21C950", VA = "0x1021D550")]
	protected void KLIJHMJHKMK(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x0000B414 File Offset: 0x00009614
	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x219EC0", Offset = "0x2192C0", VA = "0x10219EC0")]
	protected void MPCBGOBHFPE(int DANICKMNFGK)
	{
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x0000B424 File Offset: 0x00009624
	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x21A400", Offset = "0x219800", VA = "0x1021A400")]
	private void BFKOEEGEBNE(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x0000B434 File Offset: 0x00009634
	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x220310", Offset = "0x21F710", VA = "0x10220310")]
	public void OLGGECCGKDA(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x0000B444 File Offset: 0x00009644
	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x221520", Offset = "0x220920", VA = "0x10221520")]
	[Command]
	public void RequestTeleport()
	{
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000B454 File Offset: 0x00009654
	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x219EC0", Offset = "0x2192C0", VA = "0x10219EC0")]
	protected void AHMCAKCGFNE(int DANICKMNFGK)
	{
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000B464 File Offset: 0x00009664
	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x221800", Offset = "0x220C00", VA = "0x10221800")]
	[Command]
	public void SetPlayerName(int GNKHLDPAJBF)
	{
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0000B474 File Offset: 0x00009674
	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x21C400", Offset = "0x21B800", VA = "0x1021C400")]
	protected static void EGHNCMBBFJH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		Vector3 vector;
		float z = vector.z;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000B49C File Offset: 0x0000969C
	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x21A860", Offset = "0x219C60", VA = "0x1021A860")]
	public void BIEBNHOFCCN(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x060000FE RID: 254 RVA: 0x0000B4AC File Offset: 0x000096AC
	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x21DDF0", Offset = "0x21D1F0", VA = "0x1021DDF0")]
	protected static void IJACLKMJFFF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000B4D4 File Offset: 0x000096D4
	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x21FC10", Offset = "0x21F010", VA = "0x1021FC10")]
	public void NCAPNENOOJA([In] int JEHJNPJOLCO)
	{
	}

	// Token: 0x06000100 RID: 256 RVA: 0x0000B4E8 File Offset: 0x000096E8
	[Token(Token = "0x6000100")]
	[Address(RVA = "0x21AC70", Offset = "0x21A070", VA = "0x1021AC70")]
	protected void GKACNPMBCOF(int GNKHLDPAJBF)
	{
	}

	// Token: 0x06000101 RID: 257 RVA: 0x0000B4F8 File Offset: 0x000096F8
	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
	public int IPDAAKOFHDC()
	{
		return this.actorID;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0000B50C File Offset: 0x0000970C
	[Token(Token = "0x6000102")]
	[Address(RVA = "0x21CE60", Offset = "0x21C260", VA = "0x1021CE60")]
	protected static void GFLJJLIMOIA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			if (!EJHILPCIFDP.isOwned)
			{
				Vector3 position;
				EJHILPCIFDP.transform.position = position;
				return;
			}
		}
		else
		{
			Debug.LogError("RPC SyncForcedPosition called on server.");
		}
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0000B550 File Offset: 0x00009750
	[Token(Token = "0x6000103")]
	[Address(RVA = "0x21E300", Offset = "0x21D700", VA = "0x1021E300")]
	protected void JHEODAGIBPN(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
		if (!this.playingExpression)
		{
			Actor.GFPBOMDHEEH gfpbomdheeh;
			gfpbomdheeh.System.IDisposable.Dispose();
			gfpbomdheeh.id = DGHLMPAFBJB;
			gfpbomdheeh.<>1__state = (int)((ulong)0L);
			gfpbomdheeh.<>4__this = this;
			gfpbomdheeh.gender = ABMKGLGEGMG;
			Coroutine coroutine = base.StartCoroutine(gfpbomdheeh);
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x0000B594 File Offset: 0x00009794
	[Token(Token = "0x6000104")]
	[Address(RVA = "0x21CAC0", Offset = "0x21BEC0", VA = "0x1021CAC0")]
	protected void FCHIIHHNDML(bool LOCNBEIIGHL)
	{
		CharacterModelData characterModelData = this.characterModelData;
		bool flag;
		if (flag)
		{
			CharacterModelData characterModelData2 = this.characterModelData;
			this.DKLEJBDABAG = 0;
		}
		this.DOHNFKOIMPL = LOCNBEIIGHL;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x0000B5C8 File Offset: 0x000097C8
	[Token(Token = "0x6000105")]
	[Address(RVA = "0x219CC0", Offset = "0x2190C0", VA = "0x10219CC0")]
	protected void HBMBEJDFGGB(Vector3 EFMMAGJDADK)
	{
		if (!base.isOwned)
		{
			Vector3 position;
			base.transform.position = position;
		}
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0000B5F0 File Offset: 0x000097F0
	[Token(Token = "0x6000106")]
	[Address(RVA = "0x2209E0", Offset = "0x21FDE0", VA = "0x102209E0")]
	private void PFLNIHKOOCF(string MMILNDHGBBN)
	{
		if (!string.Equals(MMILNDHGBBN, MMILNDHGBBN))
		{
			this.animator.CrossFade(MMILNDHGBBN, 0f);
			this.NAFLCJKJECK = MMILNDHGBBN;
		}
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000107")]
	[Address(RVA = "0x221D00", Offset = "0x221100", VA = "0x10221D00")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000108 RID: 264 RVA: 0x0000B628 File Offset: 0x00009828
	[Token(Token = "0x6000108")]
	[Address(RVA = "0x220D40", Offset = "0x220140", VA = "0x10220D40")]
	private void PONJIJPDEOB()
	{
		if (!this.isDead && this.actorID > 1)
		{
			Transform transform = this.teleportEffect;
			Vector3 position = base.transform.position;
			Quaternion rotation = this.teleportEffect.rotation;
			Transform transform2;
			GameObject gameObject = transform2.gameObject;
			UnityEngine.Object.Destroy(gameObject, 0f);
			gameObject.SetActive(true);
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0000B688 File Offset: 0x00009888
	[Token(Token = "0x6000109")]
	[Address(RVA = "0x2210F0", Offset = "0x2204F0", VA = "0x102210F0")]
	[Command]
	public void RequestDeathOrRespawn(bool LOCNBEIIGHL)
	{
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000B698 File Offset: 0x00009898
	[Token(Token = "0x600010A")]
	[Address(RVA = "0x2208D0", Offset = "0x21FCD0", VA = "0x102208D0")]
	protected static void PEBPDECEOKP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000B6B8 File Offset: 0x000098B8
	[Token(Token = "0x600010B")]
	[Address(RVA = "0x21B900", Offset = "0x21AD00", VA = "0x1021B900")]
	protected static void DJFDPHHLODF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			int num = AFFOKNMECNJ.ReadInt();
			return;
		}
		Debug.LogError("_ScreenResolution");
	}

	// Token: 0x0600010C RID: 268 RVA: 0x0000B6EC File Offset: 0x000098EC
	[Token(Token = "0x600010C")]
	[Address(RVA = "0x21AAD0", Offset = "0x219ED0", VA = "0x1021AAD0")]
	public void BLBPJINBHID(int DGHLMPAFBJB)
	{
	}

	// Token: 0x0600010E RID: 270 RVA: 0x0000B710 File Offset: 0x00009910
	[Token(Token = "0x600010E")]
	[Address(RVA = "0x219910", Offset = "0x218D10", VA = "0x10219910")]
	private void ADKNNGDPGPK()
	{
		if (!this.isDead && this.actorID > 0)
		{
			Transform transform = this.teleportEffect;
			Vector3 position = base.transform.position;
			Quaternion rotation = this.teleportEffect.rotation;
			Transform transform2;
			GameObject gameObject = transform2.gameObject;
			UnityEngine.Object.Destroy(gameObject, 0f);
			gameObject.SetActive(true);
		}
	}

	// Token: 0x0600010F RID: 271 RVA: 0x0000B770 File Offset: 0x00009970
	[Token(Token = "0x600010F")]
	[Address(RVA = "0x220210", Offset = "0x21F610", VA = "0x10220210")]
	public void OGEKGIJAJNJ(Actor.LCPDNDEHFJK DGHLMPAFBJB)
	{
		if (base.isOwned)
		{
			double lastSyncTime = this.lastSyncTime;
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x0000B790 File Offset: 0x00009990
	[Token(Token = "0x6000110")]
	[Address(RVA = "0x220C80", Offset = "0x220080", VA = "0x10220C80")]
	protected void PJAEHPKOLMN()
	{
		this.SetExpression(0, 0);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x0000B7A8 File Offset: 0x000099A8
	[Token(Token = "0x6000111")]
	[Address(RVA = "0x21AB50", Offset = "0x219F50", VA = "0x1021AB50")]
	protected void BMDHOBMFCHI(Vector3 AJJINCBLOMC, Vector3 FMLHKFEKDBI)
	{
		Transform transform = this.teleportEffect;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		UnityEngine.Object.Destroy(gameObject, 0f);
		gameObject.SetActive(true);
		Vector3 position;
		base.transform.position = position;
		this.LEAMLOEBEJI.z = gameObject;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0000B7F4 File Offset: 0x000099F4
	[Token(Token = "0x6000112")]
	[Address(RVA = "0x21B490", Offset = "0x21A890", VA = "0x1021B490")]
	protected void DAMGLHIBIHB(Vector3 EFMMAGJDADK)
	{
		AI cachedPtr = this.aiParent;
		bool flag;
		if (flag && this.actorID > 0 && typeof(NetworkServer).TypeHandle != 0)
		{
			float z = base.transform.position.z;
			this.aiParent.nma.enabled = false;
			Vector3 position;
			this.aiParent.transform.position = position;
			NavMeshAgent nma = this.aiParent.nma;
			nma.enabled = true;
			nma.m_CachedPtr = cachedPtr;
			nma.m_CachedPtr = (IntPtr)z;
		}
	}

	// Token: 0x06000113 RID: 275 RVA: 0x0000B87C File Offset: 0x00009A7C
	[Token(Token = "0x6000113")]
	[Address(RVA = "0x21FA10", Offset = "0x21EE10", VA = "0x1021FA10")]
	protected void MEDEPKPLFLB()
	{
		this.SetExpression(0, 1);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000B894 File Offset: 0x00009A94
	[Token(Token = "0x6000114")]
	[Address(RVA = "0x21CC60", Offset = "0x21C060", VA = "0x1021CC60")]
	private IEnumerator FOECNGKFIJL(int BAICBNLOALD, string JPGOOOBOEPF)
	{
		/*
An exception occurred when decompiling this method (06000114)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator Actor::FOECNGKFIJL(System.Int32,System.String)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(ANCKPIALILN::System.IDisposable.Dispose, ldloc:ANCKPIALILN(var_0)); 	stfld:Actor(ANCKPIALILN::<>4__this, ldloc:ANCKPIALILN(var_0), ldloc:Actor(this)); 	stfld:string(ANCKPIALILN::targetName, ldloc:ANCKPIALILN(var_0), ldloc:string(JPGOOOBOEPF)); 	stfld:int32(ANCKPIALILN::<>1__state, ldloc:ANCKPIALILN(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:int32(ANCKPIALILN::attackID, ldloc:ANCKPIALILN(var_0), ldloc:int32(BAICBNLOALD)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0000B8C4 File Offset: 0x00009AC4
	[Token(Token = "0x6000115")]
	[Address(RVA = "0x21E270", Offset = "0x21D670", VA = "0x1021E270")]
	public void JFIOMNDFKEH(Vector3 BFGLLMCGJHB)
	{
	}

	// Token: 0x06000116 RID: 278 RVA: 0x0000B8D4 File Offset: 0x00009AD4
	[Token(Token = "0x6000116")]
	[Address(RVA = "0x220AC0", Offset = "0x21FEC0", VA = "0x10220AC0")]
	private void PIBMAJMHMHM()
	{
		if (!this.isDead && this.actorID > 0)
		{
			Transform transform = this.teleportEffect;
			Vector3 position = base.transform.position;
			Quaternion rotation = this.teleportEffect.rotation;
			Transform transform2;
			GameObject gameObject = transform2.gameObject;
			UnityEngine.Object.Destroy(gameObject, 0f);
			gameObject.SetActive(false);
		}
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000B934 File Offset: 0x00009B34
	[Token(Token = "0x6000117")]
	[Address(RVA = "0x21C690", Offset = "0x21BA90", VA = "0x1021C690")]
	protected static void EMALNAEFPFM(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0000B960 File Offset: 0x00009B60
	[Token(Token = "0x6000118")]
	[Address(RVA = "0x21DCE0", Offset = "0x21D0E0", VA = "0x1021DCE0")]
	protected static void HOLEBIJEDPO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000B980 File Offset: 0x00009B80
	[Token(Token = "0x6000119")]
	[Address(RVA = "0x221AD0", Offset = "0x220ED0", VA = "0x10221AD0")]
	[Command]
	public void SyncDamage(int GIOBBLKDFOP)
	{
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0000B990 File Offset: 0x00009B90
	[Token(Token = "0x600011A")]
	[Address(RVA = "0x21B270", Offset = "0x21A670", VA = "0x1021B270")]
	protected void CPJOFGPJDPI(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x0600011B RID: 283 RVA: 0x0000B9A0 File Offset: 0x00009BA0
	[Token(Token = "0x600011B")]
	[Address(RVA = "0x21BBF0", Offset = "0x21AFF0", VA = "0x1021BBF0")]
	protected void DLIKCLNDDEI(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
	}

	// Token: 0x0600011C RID: 284 RVA: 0x0000B9B0 File Offset: 0x00009BB0
	[Token(Token = "0x600011C")]
	[Address(RVA = "0x21B0D0", Offset = "0x21A4D0", VA = "0x1021B0D0")]
	protected static void CGOACPHOABH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x0600011D RID: 285 RVA: 0x0000B9D8 File Offset: 0x00009BD8
	[Token(Token = "0x600011D")]
	[Address(RVA = "0x219ED0", Offset = "0x2192D0", VA = "0x10219ED0", Slot = "18")]
	public virtual void AIHHBNKAMPA(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.NPFJNIOAMBC();
		CJOBAGJEJOE.WriteULong(0UL);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		ulong <syncVarDirtyBits>k__BackingField = this.<syncVarDirtyBits>k__BackingField;
		float z = this.furColorData.z;
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		bool value = this.isDead;
		CJOBAGJEJOE.WriteBool(value);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		CJOBAGJEJOE.WriteInt(0);
		bool value2 = this.isDead;
		CJOBAGJEJOE.WriteBool(value2);
		CJOBAGJEJOE.WriteInt(0);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0000BA70 File Offset: 0x00009C70
	[Token(Token = "0x600011E")]
	[Address(RVA = "0x219B10", Offset = "0x218F10", VA = "0x10219B10")]
	protected static void AFLPLCACDHG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600011F RID: 287 RVA: 0x0000BA9C File Offset: 0x00009C9C
	// (set) Token: 0x06000127 RID: 295 RVA: 0x0000BB94 File Offset: 0x00009D94
	[Token(Token = "0x17000003")]
	public int CDAKLDOAMPK
	{
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
		get
		{
			return this.equipID;
		}
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x2234A0", Offset = "0x2228A0", VA = "0x102234A0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000BAB0 File Offset: 0x00009CB0
	[Token(Token = "0x6000120")]
	[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
	public int HLMBGOEEEDM()
	{
		return this.teamID;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0000BAC4 File Offset: 0x00009CC4
	[Token(Token = "0x6000121")]
	[Address(RVA = "0x2197A0", Offset = "0x218BA0", VA = "0x102197A0")]
	protected void ABMLPOLEAED()
	{
		GameObject gameObject = GameObject.FindWithTag("Player");
		bool flag;
		if (flag)
		{
			GameObject gameObject2 = GameObject.FindWithTag("Player");
			Vector3 position = base.transform.position;
			float z = gameObject2.transform.position.z;
			gameObject2.GetComponent<PlayerController>().ScarePlayer(this);
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600013E RID: 318 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
	// (set) Token: 0x06000122 RID: 290 RVA: 0x0000BB1C File Offset: 0x00009D1C
	[Token(Token = "0x17000006")]
	public Actor.LCPDNDEHFJK BNBHNBNBBPL
	{
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x220190", Offset = "0x21F590", VA = "0x10220190")]
		get
		{
			return this.actorState;
		}
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x223380", Offset = "0x222780", VA = "0x10223380")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0000BB30 File Offset: 0x00009D30
	[Token(Token = "0x6000123")]
	[Address(RVA = "0x221880", Offset = "0x220C80", VA = "0x10221880")]
	[Command]
	public void SetTeamID(int DANICKMNFGK)
	{
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0000BB40 File Offset: 0x00009D40
	[Token(Token = "0x6000124")]
	[Address(RVA = "0x220190", Offset = "0x21F590", VA = "0x10220190")]
	public Actor.LCPDNDEHFJK OBBDBJIBAEO()
	{
		return this.actorState;
	}

	// Token: 0x06000125 RID: 293 RVA: 0x0000BB54 File Offset: 0x00009D54
	[Token(Token = "0x6000125")]
	[Address(RVA = "0x21A3C0", Offset = "0x2197C0", VA = "0x1021A3C0")]
	public void BFJFFOMIDEJ(Actor.LCPDNDEHFJK DGHLMPAFBJB)
	{
		if (this.actorState != DGHLMPAFBJB && base.isOwned)
		{
			this.BNBHNBNBBPL = DGHLMPAFBJB;
		}
	}

	// Token: 0x06000126 RID: 294 RVA: 0x0000BB7C File Offset: 0x00009D7C
	[Token(Token = "0x6000126")]
	[Address(RVA = "0x21CFA0", Offset = "0x21C3A0", VA = "0x1021CFA0")]
	private Vector3 GIMGDLKNBDA(Vector3 FKBPKFLIADH, int OMHDFDNIHJG)
	{
		/*
An exception occurred when decompiling this method (06000126)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 Actor::GIMGDLKNBDA(UnityEngine.Vector3,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:native int(Object::m_CachedPtr, ldloc:Actor[exp:Object](this), conv.u8:uint64[exp:native int](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x0000BBA8 File Offset: 0x00009DA8
	[Token(Token = "0x6000128")]
	[Address(RVA = "0x221900", Offset = "0x220D00", VA = "0x10221900")]
	private void Start()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "[ACTOR]" + str;
		gameObject.name = name;
		if (GameObject.Find("[ACTORS]"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("[ACTORS]").transform;
			transform.parent = transform2;
		}
		GameObject gameObject2 = this.blobShadow.gameObject;
		bool active = QualitySettings.GetQualityLevel() == 1;
		gameObject2.SetActive(active);
		bool isOwned = base.isOwned;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000BC38 File Offset: 0x00009E38
	[Token(Token = "0x6000129")]
	[Address(RVA = "0x21D710", Offset = "0x21CB10", VA = "0x1021D710")]
	protected void HEMJEBAECPC()
	{
		if (this.FJOGKOHHFEJ.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			AI ai = this.aiParent;
			bool flag;
			if (flag)
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag("Custard");
				int num = UnityEngine.Random.Range(0, 0);
				if (num >= array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float z = array[num].transform.position.z;
				float z2 = base.transform.position.z;
				this.aiParent.nma.enabled = false;
				Vector3 position;
				this.aiParent.transform.position = position;
				NavMeshAgent nma = this.aiParent.nma;
				nma.enabled = true;
				nma.m_CachedPtr = (IntPtr)z;
				nma.m_CachedPtr = (IntPtr)z2;
			}
		}
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000BD00 File Offset: 0x00009F00
	[Token(Token = "0x600012A")]
	[Address(RVA = "0x220BF0", Offset = "0x21FFF0", VA = "0x10220BF0")]
	public void PINIPCDJNNF([In] Actor.LCPDNDEHFJK JEHJNPJOLCO)
	{
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0000BD14 File Offset: 0x00009F14
	[Token(Token = "0x600012B")]
	[Address(RVA = "0x21D8F0", Offset = "0x21CCF0", VA = "0x1021D8F0")]
	protected static void HJBJGGALELP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0000BD3C File Offset: 0x00009F3C
	[Token(Token = "0x600012C")]
	[Address(RVA = "0x21C7C0", Offset = "0x21BBC0", VA = "0x1021C7C0")]
	protected static void EOAICOCHBIF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000BD64 File Offset: 0x00009F64
	[Token(Token = "0x600012D")]
	[Address(RVA = "0x21DB40", Offset = "0x21CF40", VA = "0x1021DB40")]
	private void HOJGKHMFGAC()
	{
		CharacterModelData characterModelData = this.characterModelData;
		bool flag;
		if (!flag)
		{
			Transform hatRoot = this.characterModelData.hatRoot;
			bool flag2;
			if (!flag2)
			{
				Transform jeboicphnkp = this.JEBOICPHNKP;
				bool flag3;
				if (flag3)
				{
					UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
				}
				Transform child = this.FJOGKOHHFEJ.hatDatabase.GetChild(0);
				Transform hatRoot2 = this.characterModelData.hatRoot;
				Transform transform;
				this.JEBOICPHNKP = transform;
				transform.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600012E RID: 302 RVA: 0x0000BDE4 File Offset: 0x00009FE4
	[Token(Token = "0x600012E")]
	[Address(RVA = "0x2202C0", Offset = "0x21F6C0", VA = "0x102202C0")]
	private void OIDEDBBFDDI(string MMILNDHGBBN)
	{
		if (!string.Equals(MMILNDHGBBN, MMILNDHGBBN))
		{
			this.animator.CrossFade(MMILNDHGBBN, 0f);
			this.NAFLCJKJECK = MMILNDHGBBN;
		}
	}

	// Token: 0x0600012F RID: 303 RVA: 0x0000BE1C File Offset: 0x0000A01C
	[Token(Token = "0x600012F")]
	[Address(RVA = "0x21C9D0", Offset = "0x21BDD0", VA = "0x1021C9D0")]
	protected static void FAFODIHOEFP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			return;
		}
		Debug.LogError("RPC SyncAttack called on server.");
	}

	// Token: 0x06000130 RID: 304 RVA: 0x0000BE50 File Offset: 0x0000A050
	[Token(Token = "0x6000130")]
	[Address(RVA = "0x21BBC0", Offset = "0x21AFC0", VA = "0x1021BBC0")]
	protected void DLFMOABEAGJ(int BAICBNLOALD, string JPGOOOBOEPF)
	{
		if (!this.isDead)
		{
			return;
		}
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0000BE68 File Offset: 0x0000A068
	[Token(Token = "0x6000131")]
	[Address(RVA = "0x21A740", Offset = "0x219B40", VA = "0x1021A740")]
	protected static void BICOCCHGKPD(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000132 RID: 306 RVA: 0x0000BE90 File Offset: 0x0000A090
	[Token(Token = "0x6000132")]
	[Address(RVA = "0x21E930", Offset = "0x21DD30", VA = "0x1021E930")]
	public void KLPALPPHJFF(int DGHLMPAFBJB)
	{
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
	[Token(Token = "0x6000133")]
	[Address(RVA = "0x21C540", Offset = "0x21B940", VA = "0x1021C540")]
	protected static void EHMGINPIJGF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
	[Token(Token = "0x6000134")]
	[Address(RVA = "0x21A1A0", Offset = "0x2195A0", VA = "0x1021A1A0")]
	protected static void AMEDFCCJENL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			int num = AFFOKNMECNJ.ReadInt();
			return;
		}
		Debug.LogError("RPC SetMovement called on server.");
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0000BEFC File Offset: 0x0000A0FC
	[Token(Token = "0x6000135")]
	[Address(RVA = "0x219CC0", Offset = "0x2190C0", VA = "0x10219CC0")]
	protected void CAPKMEDPBOO(Vector3 EFMMAGJDADK)
	{
		if (!base.isOwned)
		{
			Vector3 position;
			base.transform.position = position;
		}
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000BF24 File Offset: 0x0000A124
	[Token(Token = "0x6000136")]
	[Address(RVA = "0x21B6D0", Offset = "0x21AAD0", VA = "0x1021B6D0")]
	protected static void DEEIPNOACCK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			int num = AFFOKNMECNJ.ReadInt();
			return;
		}
		Debug.LogError("No target has been assigned.");
	}

	// Token: 0x06000137 RID: 311 RVA: 0x0000BF58 File Offset: 0x0000A158
	[Token(Token = "0x6000137")]
	[Address(RVA = "0x2213A0", Offset = "0x2207A0", VA = "0x102213A0")]
	[Command]
	public void RequestHatID(int DGHLMPAFBJB)
	{
	}

	// Token: 0x06000138 RID: 312 RVA: 0x0000BF68 File Offset: 0x0000A168
	[Token(Token = "0x6000138")]
	[Address(RVA = "0x221C50", Offset = "0x221050", VA = "0x10221C50")]
	[ClientRpc]
	public void SyncTeleport(Vector3 AJJINCBLOMC, Vector3 FMLHKFEKDBI)
	{
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0000BF78 File Offset: 0x0000A178
	[Token(Token = "0x6000139")]
	[Address(RVA = "0x21A2B0", Offset = "0x2196B0", VA = "0x1021A2B0")]
	public void AOPNOOHGOIK(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x0600013A RID: 314 RVA: 0x0000BF88 File Offset: 0x0000A188
	[Token(Token = "0x600013A")]
	[Address(RVA = "0x21A950", Offset = "0x219D50", VA = "0x1021A950")]
	protected static void BKLPKOLCEIB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x0600013B RID: 315 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
	[Token(Token = "0x600013B")]
	[Address(RVA = "0x21AC70", Offset = "0x21A070", VA = "0x1021AC70")]
	protected void DJINAGBMJIO(int GNKHLDPAJBF)
	{
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
	// (set) Token: 0x06000179 RID: 377 RVA: 0x0000C968 File Offset: 0x0000AB68
	[Token(Token = "0x17000004")]
	public Vector3 KOFMPGGMOOM
	{
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x2232C0", Offset = "0x2226C0", VA = "0x102232C0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x21EAD0", Offset = "0x21DED0", VA = "0x1021EAD0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013D")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NPFJNIOAMBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000BFD4 File Offset: 0x0000A1D4
	[Token(Token = "0x600013F")]
	[Address(RVA = "0x21A350", Offset = "0x219750", VA = "0x1021A350")]
	private void Awake()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("Mechanics");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.FJOGKOHHFEJ = component;
	}

	// Token: 0x06000140 RID: 320 RVA: 0x0000C000 File Offset: 0x0000A200
	[Token(Token = "0x6000140")]
	[Address(RVA = "0x220E70", Offset = "0x220270", VA = "0x10220E70")]
	protected static void PPMKKNOCCNL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			return;
		}
		Debug.LogError("[WEBGL-OPTIMIZATION]");
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000C034 File Offset: 0x0000A234
	[Token(Token = "0x6000141")]
	[Address(RVA = "0x21BFF0", Offset = "0x21B3F0", VA = "0x1021BFF0")]
	public void EALLKJDBBND([In] Vector3 JEHJNPJOLCO)
	{
	}

	// Token: 0x06000142 RID: 322 RVA: 0x0000C048 File Offset: 0x0000A248
	[Token(Token = "0x6000142")]
	[Address(RVA = "0x221BE0", Offset = "0x220FE0", VA = "0x10221BE0")]
	[ClientRpc]
	public void SyncScream()
	{
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0000C06C File Offset: 0x0000A26C
	[Token(Token = "0x6000144")]
	[Address(RVA = "0x21D4E0", Offset = "0x21C8E0", VA = "0x1021D4E0")]
	protected void GNKDBCJOOEE(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000145")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KNGHGJBGMDL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000146 RID: 326 RVA: 0x0000C07C File Offset: 0x0000A27C
	[Token(Token = "0x6000146")]
	[Address(RVA = "0x221A40", Offset = "0x220E40", VA = "0x10221A40")]
	[ClientRpc]
	public void SyncAttack(int BAICBNLOALD, string JPGOOOBOEPF)
	{
	}

	// Token: 0x06000147 RID: 327 RVA: 0x0000C08C File Offset: 0x0000A28C
	[Token(Token = "0x6000147")]
	[Address(RVA = "0x21F7C0", Offset = "0x21EBC0", VA = "0x1021F7C0")]
	public void LOLJDKIDOBM([In] Vector3 JEHJNPJOLCO)
	{
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0000C0A0 File Offset: 0x0000A2A0
	[Token(Token = "0x6000148")]
	[Address(RVA = "0x21B1F0", Offset = "0x21A5F0", VA = "0x1021B1F0")]
	public void CJMNJKBPDIL(int KAFOOJJPNBP)
	{
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
	[Token(Token = "0x6000149")]
	[Address(RVA = "0x21E8A0", Offset = "0x21DCA0", VA = "0x1021E8A0")]
	protected void KAJNBEEMMJO(int DGHLMPAFBJB)
	{
	}

	// Token: 0x0600014A RID: 330 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
	[Token(Token = "0x600014A")]
	[Address(RVA = "0x21DA10", Offset = "0x21CE10", VA = "0x1021DA10")]
	protected static void HJNBELHNCGB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int value__ = AFFOKNMECNJ.ReadInt();
		Actor.LCPDNDEHFJK lcpdndehfjk;
		lcpdndehfjk.value__ = value__;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0000C0EC File Offset: 0x0000A2EC
	[Token(Token = "0x600014B")]
	[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
	public int DDGPMEMPDCM()
	{
		return this.equipID;
	}

	// Token: 0x0600014C RID: 332 RVA: 0x0000C100 File Offset: 0x0000A300
	[Token(Token = "0x600014C")]
	[Address(RVA = "0x21F1F0", Offset = "0x21E5F0", VA = "0x1021F1F0")]
	private Vector3 LFHJPNIDPOL(Vector3 FKBPKFLIADH, int OMHDFDNIHJG)
	{
		/*
An exception occurred when decompiling this method (0600014C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 Actor::LFHJPNIDPOL(UnityEngine.Vector3,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:native int(Object::m_CachedPtr, ldloc:Actor[exp:Object](this), conv.u8:uint64[exp:native int](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600014D RID: 333 RVA: 0x0000C118 File Offset: 0x0000A318
	[Token(Token = "0x600014D")]
	[Address(RVA = "0x21EE60", Offset = "0x21E260", VA = "0x1021EE60")]
	public void LDBCEALJLIP(int DANICKMNFGK)
	{
	}

	// Token: 0x0600014E RID: 334 RVA: 0x0000C128 File Offset: 0x0000A328
	[Token(Token = "0x600014E")]
	[Address(RVA = "0x21DF60", Offset = "0x21D360", VA = "0x1021DF60")]
	private void ILBLKGLBALF()
	{
		CharacterModelData characterModelData = this.characterModelData;
		bool flag;
		if (!flag)
		{
			Transform hatRoot = this.characterModelData.hatRoot;
			bool flag2;
			if (!flag2)
			{
				Transform jeboicphnkp = this.JEBOICPHNKP;
				bool flag3;
				if (flag3)
				{
					UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
				}
				Transform child = this.FJOGKOHHFEJ.hatDatabase.GetChild(0);
				Transform hatRoot2 = this.characterModelData.hatRoot;
				Transform transform;
				this.JEBOICPHNKP = transform;
				transform.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0000C1A8 File Offset: 0x0000A3A8
	[Token(Token = "0x600014F")]
	[Address(RVA = "0x219C40", Offset = "0x219040", VA = "0x10219C40")]
	public void AFPMAFGMBKN(int GIOBBLKDFOP)
	{
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
	[Token(Token = "0x6000150")]
	[Address(RVA = "0x21D550", Offset = "0x21C950", VA = "0x1021D550")]
	[ClientRpc]
	private void HCFEFEKOFOD(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
	[Token(Token = "0x6000151")]
	[Address(RVA = "0x221170", Offset = "0x220570", VA = "0x10221170")]
	[Command]
	public void RequestEquipmentID(int KAFOOJJPNBP)
	{
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
	[Token(Token = "0x6000152")]
	[Address(RVA = "0x219CC0", Offset = "0x2190C0", VA = "0x10219CC0")]
	protected void AGEJDJMCIKF(Vector3 EFMMAGJDADK)
	{
		if (!base.isOwned)
		{
			Vector3 position;
			base.transform.position = position;
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x0000C200 File Offset: 0x0000A400
	[Token(Token = "0x6000153")]
	[Address(RVA = "0x21FCA0", Offset = "0x21F0A0", VA = "0x1021FCA0")]
	protected static void NEMIGJHPDNL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000C228 File Offset: 0x0000A428
	[Token(Token = "0x6000154")]
	[Address(RVA = "0x21D1C0", Offset = "0x21C5C0", VA = "0x1021D1C0")]
	protected static void GKDGDDFPPNH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000155 RID: 341 RVA: 0x0000C250 File Offset: 0x0000A450
	[Token(Token = "0x6000155")]
	[Address(RVA = "0x21EB80", Offset = "0x21DF80", VA = "0x1021EB80")]
	protected static void LCEDOJLGCGA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0000C270 File Offset: 0x0000A470
	[Token(Token = "0x6000156")]
	[Address(RVA = "0x21A140", Offset = "0x219540", VA = "0x1021A140")]
	private void ALLNCALKCLL()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("TOP HAT");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.FJOGKOHHFEJ = component;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000C29C File Offset: 0x0000A49C
	[Token(Token = "0x6000157")]
	[Address(RVA = "0x2214B0", Offset = "0x2208B0", VA = "0x102214B0")]
	[Command]
	public void RequestScream()
	{
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000C2AC File Offset: 0x0000A4AC
	[Token(Token = "0x6000158")]
	[Address(RVA = "0x21CB50", Offset = "0x21BF50", VA = "0x1021CB50")]
	private Vector3 FCIKPHDEHLD(Vector3 FKBPKFLIADH, int OMHDFDNIHJG)
	{
		/*
An exception occurred when decompiling this method (06000158)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 Actor::FCIKPHDEHLD(UnityEngine.Vector3,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:native int(Object::m_CachedPtr, ldloc:Actor[exp:Object](this), conv.u8:uint64[exp:native int](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000159 RID: 345 RVA: 0x0000C2C4 File Offset: 0x0000A4C4
	// (set) Token: 0x06000163 RID: 355 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
	[Token(Token = "0x17000008")]
	public bool DOHNFKOIMPL
	{
		[Token(Token = "0x6000159")]
		[Address(RVA = "0x220700", Offset = "0x21FB00", VA = "0x10220700")]
		get
		{
			return this.isDead;
		}
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x2235C0", Offset = "0x2229C0", VA = "0x102235C0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
	[Token(Token = "0x600015A")]
	[Address(RVA = "0x21E490", Offset = "0x21D890", VA = "0x1021E490")]
	public void JLIGANGJONH([In] Vector3 JEHJNPJOLCO)
	{
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0000C2EC File Offset: 0x0000A4EC
	[Token(Token = "0x600015B")]
	[Address(RVA = "0x2204F0", Offset = "0x21F8F0", VA = "0x102204F0")]
	private void OnDestroy()
	{
		if (!this.isDead && this.actorID > 0)
		{
			Transform transform = this.teleportEffect;
			Vector3 position = base.transform.position;
			Quaternion rotation = this.teleportEffect.rotation;
			Transform transform2;
			GameObject gameObject = transform2.gameObject;
			UnityEngine.Object.Destroy(gameObject, 0f);
			gameObject.SetActive(true);
		}
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000C34C File Offset: 0x0000A54C
	[Token(Token = "0x600015C")]
	[Address(RVA = "0x221280", Offset = "0x220680", VA = "0x10221280")]
	[Command]
	public void RequestForcedPosition(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000C35C File Offset: 0x0000A55C
	[Token(Token = "0x600015D")]
	[Address(RVA = "0x21A3B0", Offset = "0x2197B0", VA = "0x1021A3B0")]
	protected void CPMGBGPJPPE(int DGHLMPAFBJB)
	{
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000C36C File Offset: 0x0000A56C
	[Token(Token = "0x600015E")]
	[Address(RVA = "0x21C8E0", Offset = "0x21BCE0", VA = "0x1021C8E0")]
	private Vector3 EPJNBEFLEHH(Vector3 FKBPKFLIADH, int OMHDFDNIHJG)
	{
		/*
An exception occurred when decompiling this method (0600015E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 Actor::EPJNBEFLEHH(UnityEngine.Vector3,System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:native int(Object::m_CachedPtr, ldloc:Actor[exp:Object](this), conv.u8:uint64[exp:native int](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000C384 File Offset: 0x0000A584
	[Token(Token = "0x600015F")]
	[Address(RVA = "0x220700", Offset = "0x21FB00", VA = "0x10220700")]
	public bool PAMJCECLPHO()
	{
		return this.isDead;
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0000C398 File Offset: 0x0000A598
	[Token(Token = "0x6000160")]
	[Address(RVA = "0x21EEE0", Offset = "0x21E2E0", VA = "0x1021EEE0")]
	protected void LEBJPGHOMPK(int KAFOOJJPNBP)
	{
		MonoBehaviour.print("Actor ID requested");
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
	[Token(Token = "0x6000161")]
	[Address(RVA = "0x21B7E0", Offset = "0x21ABE0", VA = "0x1021B7E0")]
	protected static void DHPAJFKEEMF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
	[Token(Token = "0x6000162")]
	[Address(RVA = "0x21E6F0", Offset = "0x21DAF0", VA = "0x1021E6F0")]
	private void JNKKPIDOKDG(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0000C404 File Offset: 0x0000A604
	[Token(Token = "0x6000164")]
	[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
	public int IFBHBNAKNML()
	{
		return this.teamID;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0000C418 File Offset: 0x0000A618
	[Token(Token = "0x6000165")]
	[Address(RVA = "0x21FA40", Offset = "0x21EE40", VA = "0x1021FA40")]
	protected static void MIOJICEIGPI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			return;
		}
		Debug.LogError("Player");
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000C440 File Offset: 0x0000A640
	[Token(Token = "0x6000166")]
	[Address(RVA = "0x21BD30", Offset = "0x21B130", VA = "0x1021BD30", Slot = "7")]
	public override void DeserializeSyncVars(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.NPFJNIOAMBC();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (PCJCALJGNII)
			{
				int num2 = AFFOKNMECNJ.ReadInt();
				this.actorID = num2;
			}
			if (PCJCALJGNII)
			{
				int num3 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				int num4 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				Vector3 vector;
				float z = vector.z;
			}
			if (PCJCALJGNII)
			{
				int num5 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				Actor.LCPDNDEHFJK lcpdndehfjk = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			}
			if (PCJCALJGNII)
			{
				int num6 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				bool flag = AFFOKNMECNJ.ReadBool();
			}
			if (PCJCALJGNII)
			{
				int num7 = AFFOKNMECNJ.ReadInt();
				return;
			}
		}
		else
		{
			int num8 = AFFOKNMECNJ.ReadInt();
			this.actorID = num8;
			int num9 = AFFOKNMECNJ.ReadInt();
			this.teamID = num9;
			int num10 = AFFOKNMECNJ.ReadInt();
			this.equipID = num10;
			Vector3 vector2;
			float z2 = vector2.z;
			this.furColorData.z = z2;
			int num11 = AFFOKNMECNJ.ReadInt();
			this.hatID = num11;
			Actor.LCPDNDEHFJK lcpdndehfjk2 = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			this.actorState = lcpdndehfjk2;
			int num12 = AFFOKNMECNJ.ReadInt();
			this.curHealth = num12;
			bool flag2 = AFFOKNMECNJ.ReadBool();
			this.isDead = flag2;
			int num13 = AFFOKNMECNJ.ReadInt();
			this.usePlayerName = num13;
		}
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000C580 File Offset: 0x0000A780
	[Token(Token = "0x6000168")]
	[Address(RVA = "0x21EAD0", Offset = "0x21DED0", VA = "0x1021EAD0")]
	protected void KPMLDIMOHDH(Vector3 BFGLLMCGJHB)
	{
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000C594 File Offset: 0x0000A794
	[Token(Token = "0x6000169")]
	[Address(RVA = "0x221B50", Offset = "0x220F50", VA = "0x10221B50")]
	[ClientRpc]
	public void SyncForcedPosition(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
	[Token(Token = "0x600016A")]
	[Address(RVA = "0x2211F0", Offset = "0x2205F0", VA = "0x102211F0")]
	[Command]
	public void RequestExpression(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000C5B4 File Offset: 0x0000A7B4
	[Token(Token = "0x600016B")]
	[Address(RVA = "0x21E370", Offset = "0x21D770", VA = "0x1021E370")]
	protected static void JLAGGCCBDOK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int value__ = AFFOKNMECNJ.ReadInt();
		Actor.LCPDNDEHFJK lcpdndehfjk;
		lcpdndehfjk.value__ = value__;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
	[Token(Token = "0x600016C")]
	[Address(RVA = "0x21D2E0", Offset = "0x21C6E0", VA = "0x1021D2E0", Slot = "19")]
	public virtual void GKJAIDCCHON(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.NPFJNIOAMBC();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (PCJCALJGNII)
			{
				int num2 = AFFOKNMECNJ.ReadInt();
				this.actorID = num2;
			}
			if (PCJCALJGNII)
			{
				int num3 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				int num4 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				Vector3 vector;
				float z = vector.z;
			}
			if (PCJCALJGNII)
			{
				int num5 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				Actor.LCPDNDEHFJK lcpdndehfjk = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			}
			if (PCJCALJGNII)
			{
				int num6 = AFFOKNMECNJ.ReadInt();
			}
			if (PCJCALJGNII)
			{
				bool flag = AFFOKNMECNJ.ReadBool();
			}
			if (PCJCALJGNII)
			{
				int num7 = AFFOKNMECNJ.ReadInt();
				return;
			}
		}
		else
		{
			int num8 = AFFOKNMECNJ.ReadInt();
			this.actorID = num8;
			int num9 = AFFOKNMECNJ.ReadInt();
			this.teamID = num9;
			int num10 = AFFOKNMECNJ.ReadInt();
			this.equipID = num10;
			Vector3 vector2;
			float z2 = vector2.z;
			this.furColorData.z = z2;
			int num11 = AFFOKNMECNJ.ReadInt();
			this.hatID = num11;
			Actor.LCPDNDEHFJK lcpdndehfjk2 = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			this.actorState = lcpdndehfjk2;
			int num12 = AFFOKNMECNJ.ReadInt();
			this.curHealth = num12;
			bool flag2 = AFFOKNMECNJ.ReadBool();
			this.isDead = flag2;
			int num13 = AFFOKNMECNJ.ReadInt();
			this.usePlayerName = num13;
		}
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000C70C File Offset: 0x0000A90C
	[Token(Token = "0x600016D")]
	[Address(RVA = "0x2231B0", Offset = "0x2225B0", VA = "0x102231B0")]
	public Actor()
	{
		ulong num;
		ulong z = num;
		this.furColorData.z = (float)z;
		this.PBJDKLMFMNK.z = (float)z;
		this.hatID = (int)((ulong)4294967295L);
		this.oldHatID = (int)((ulong)4294967295L);
		this.curHealth = (int)((ulong)100L);
		this.usePlayerName = (int)((ulong)4294967295L);
		this.positionSyncInterval = 0.2f;
		this.DLDBPDICLEA = true;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
	[Token(Token = "0x600016E")]
	[Address(RVA = "0x21ADA0", Offset = "0x21A1A0", VA = "0x1021ADA0")]
	protected static void CEPEEILHAOI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0000C80C File Offset: 0x0000AA0C
	[Token(Token = "0x600016F")]
	[Address(RVA = "0x21A4A0", Offset = "0x2198A0", VA = "0x1021A4A0")]
	protected static void BHAGENDLPIO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		Vector3 vector;
		float z = vector.z;
		bool flag;
		if (flag && typeof(NetworkServer).TypeHandle != 0)
		{
			float z2 = EJHILPCIFDP.transform.position.z;
			Transform transform;
			Vector3 vector2;
			transform.position = vector2;
			vector2.z = z;
			vector2.z = z2;
			return;
		}
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0000C868 File Offset: 0x0000AA68
	[Token(Token = "0x6000170")]
	[Address(RVA = "0x21AA90", Offset = "0x219E90", VA = "0x1021AA90")]
	protected void BKMIKIMNFKI(int GIOBBLKDFOP)
	{
		int jehjnpjolco = this.curHealth;
		this.NCAPNENOOJA(jehjnpjolco);
		this.DOHNFKOIMPL = false;
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0000C88C File Offset: 0x0000AA8C
	[Token(Token = "0x6000171")]
	[Address(RVA = "0x21D510", Offset = "0x21C910", VA = "0x1021D510")]
	protected void GPPLBHHKCDI(int GIOBBLKDFOP)
	{
		int networkcurHealth = this.curHealth;
		this.DKLEJBDABAG = networkcurHealth;
		this.DOHNFKOIMPL = true;
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
	[Token(Token = "0x6000172")]
	[Address(RVA = "0x21E8B0", Offset = "0x21DCB0", VA = "0x1021E8B0")]
	public void KHALKIJHCNJ(int GIOBBLKDFOP)
	{
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000C8C0 File Offset: 0x0000AAC0
	[Token(Token = "0x6000173")]
	[Address(RVA = "0x21E800", Offset = "0x21DC00", VA = "0x1021E800")]
	private void JPACHECEJMH(Vector3 EFMMAGJDADK, int JOINEPIDDLP)
	{
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
	[Token(Token = "0x6000174")]
	[Address(RVA = "0x21BC00", Offset = "0x21B000", VA = "0x1021BC00")]
	protected static void DMEKICIJCEO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			return;
		}
		Debug.LogError("_ScreenResolution");
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000C904 File Offset: 0x0000AB04
	[Token(Token = "0x6000175")]
	[Address(RVA = "0x21AC80", Offset = "0x21A080", VA = "0x1021AC80")]
	public void CAHKIDMHNNM([In] Actor.LCPDNDEHFJK JEHJNPJOLCO)
	{
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000C918 File Offset: 0x0000AB18
	[Token(Token = "0x6000176")]
	[Address(RVA = "0x21FBB0", Offset = "0x21EFB0", VA = "0x1021FBB0")]
	private IEnumerator NAHEMLKHNBB(int BAICBNLOALD, string JPGOOOBOEPF)
	{
		/*
An exception occurred when decompiling this method (06000176)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator Actor::NAHEMLKHNBB(System.Int32,System.String)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(ANCKPIALILN::System.IDisposable.Dispose, ldloc:ANCKPIALILN(var_0)); 	stfld:Actor(ANCKPIALILN::<>4__this, ldloc:ANCKPIALILN(var_0), ldloc:Actor(this)); 	stfld:string(ANCKPIALILN::targetName, ldloc:ANCKPIALILN(var_0), ldloc:string(JPGOOOBOEPF)); 	stfld:int32(ANCKPIALILN::<>1__state, ldloc:ANCKPIALILN(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:int32(ANCKPIALILN::attackID, ldloc:ANCKPIALILN(var_0), ldloc:int32(BAICBNLOALD)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000C948 File Offset: 0x0000AB48
	[Token(Token = "0x6000177")]
	[Address(RVA = "0x219D30", Offset = "0x219130", VA = "0x10219D30")]
	public void AHDADMJGFKF()
	{
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000C958 File Offset: 0x0000AB58
	[Token(Token = "0x6000178")]
	[Address(RVA = "0x21B270", Offset = "0x21A670", VA = "0x1021B270")]
	protected void JDCIBMHKINA(Vector3 EFMMAGJDADK)
	{
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000C97C File Offset: 0x0000AB7C
	[Token(Token = "0x600017A")]
	[Address(RVA = "0x21E540", Offset = "0x21D940", VA = "0x1021E540")]
	public void JLIKAPJLJKP(int GNKHLDPAJBF)
	{
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000C98C File Offset: 0x0000AB8C
	[Token(Token = "0x600017B")]
	[Address(RVA = "0x219CC0", Offset = "0x2190C0", VA = "0x10219CC0")]
	protected void CBHENPCGLKB(Vector3 EFMMAGJDADK)
	{
		if (!base.isOwned)
		{
			Vector3 position;
			base.transform.position = position;
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
	[Token(Token = "0x600017C")]
	[Address(RVA = "0x220CB0", Offset = "0x2200B0", VA = "0x10220CB0")]
	public void PJCHAELJEIC(int DGHLMPAFBJB, int ABMKGLGEGMG)
	{
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
	[Token(Token = "0x600017D")]
	[Address(RVA = "0x21D5F0", Offset = "0x21C9F0", VA = "0x1021D5F0")]
	protected static void HEDPOMGNDCP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000C9EC File Offset: 0x0000ABEC
	[Token(Token = "0x600017E")]
	[Address(RVA = "0x21BBC0", Offset = "0x21AFC0", VA = "0x1021BBC0")]
	protected void JNAHAAMFLFP(int BAICBNLOALD, string JPGOOOBOEPF)
	{
		if (!this.isDead)
		{
			return;
		}
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000CA04 File Offset: 0x0000AC04
	[Token(Token = "0x600017F")]
	[Address(RVA = "0x21C0A0", Offset = "0x21B4A0", VA = "0x1021C0A0")]
	public void EENAGBLFLLD()
	{
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000CA14 File Offset: 0x0000AC14
	[Token(Token = "0x6000180")]
	[Address(RVA = "0x220710", Offset = "0x21FB10", VA = "0x10220710")]
	protected static void PDCOCPIBEPO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		MonoBehaviour.print("Actor ID requested");
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000CA44 File Offset: 0x0000AC44
	[Token(Token = "0x6000181")]
	[Address(RVA = "0x220620", Offset = "0x21FA20", VA = "0x10220620")]
	protected void PAGNOGKJOBE(int BAICBNLOALD, string JPGOOOBOEPF)
	{
		if (!this.isAttacking)
		{
			CharacterModelData characterModelData = this.characterModelData;
			bool flag;
			if (flag)
			{
				List<CharacterModelData.attackData> attacks = this.characterModelData.attacks;
				Actor.ANCKPIALILN anckpialiln;
				anckpialiln.System.IDisposable.Dispose();
				anckpialiln.attackID = BAICBNLOALD;
				anckpialiln.<>1__state = (int)((ulong)1L);
				anckpialiln.<>4__this = this;
				anckpialiln.targetName = JPGOOOBOEPF;
				Coroutine coroutine = base.StartCoroutine(anckpialiln);
			}
		}
	}

	// Token: 0x04000037 RID: 55
	[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000037")]
	[SyncVar]
	public int actorID = (int)((ulong)4294967295L);

	// Token: 0x04000038 RID: 56
	[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000038")]
	private int GEIDPNCCECE = (int)((ulong)4294967295L);

	// Token: 0x04000039 RID: 57
	[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000039")]
	[SyncVar]
	public int teamID = (int)((ulong)4294967295L);

	// Token: 0x0400003A RID: 58
	[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400003A")]
	private int LBEHJEOHLMK = (int)((ulong)4294967295L);

	// Token: 0x0400003B RID: 59
	[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400003B")]
	[HideInInspector]
	public CharacterModelData characterModelData;

	// Token: 0x0400003C RID: 60
	[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400003C")]
	[SyncVar]
	public int equipID = (int)((ulong)4294967295L);

	// Token: 0x0400003D RID: 61
	[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400003D")]
	private int GLEKOBIFBED = (int)((ulong)4294967295L);

	// Token: 0x0400003E RID: 62
	[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400003E")]
	[SyncVar]
	public Vector3 furColorData;

	// Token: 0x0400003F RID: 63
	[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400003F")]
	private Vector3 PBJDKLMFMNK;

	// Token: 0x04000040 RID: 64
	[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000040")]
	[SyncVar]
	public int hatID;

	// Token: 0x04000041 RID: 65
	[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000041")]
	public int oldHatID;

	// Token: 0x04000042 RID: 66
	[Cpp2IlInjected.FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000042")]
	public Equipment equipmentDatabase;

	// Token: 0x04000043 RID: 67
	[Cpp2IlInjected.FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000043")]
	private Equipment HKKGPFCHKIE;

	// Token: 0x04000044 RID: 68
	[Cpp2IlInjected.FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000044")]
	private Transform GFHDJJJOMNE;

	// Token: 0x04000045 RID: 69
	[Cpp2IlInjected.FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000045")]
	private bool MDJLEBPOPFM;

	// Token: 0x04000046 RID: 70
	[Cpp2IlInjected.FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000046")]
	[SyncVar]
	public Actor.LCPDNDEHFJK actorState;

	// Token: 0x04000047 RID: 71
	[Cpp2IlInjected.FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000047")]
	[SyncVar]
	public int curHealth;

	// Token: 0x04000048 RID: 72
	[Cpp2IlInjected.FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000048")]
	[SyncVar]
	public bool isDead;

	// Token: 0x04000049 RID: 73
	[Cpp2IlInjected.FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000049")]
	[SyncVar]
	public int usePlayerName;

	// Token: 0x0400004A RID: 74
	[Cpp2IlInjected.FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400004A")]
	public ParticleSystem dustParticles;

	// Token: 0x0400004B RID: 75
	[Cpp2IlInjected.FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400004B")]
	public Transform blobShadow;

	// Token: 0x0400004C RID: 76
	[Cpp2IlInjected.FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x400004C")]
	public Transform teleportEffect;

	// Token: 0x0400004D RID: 77
	[Cpp2IlInjected.FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400004D")]
	[HideInInspector]
	public Transform worldMessageObject;

	// Token: 0x0400004E RID: 78
	[Cpp2IlInjected.FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x400004E")]
	public float positionSyncInterval;

	// Token: 0x0400004F RID: 79
	[Cpp2IlInjected.FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400004F")]
	private float MCJJGHEPKME;

	// Token: 0x04000050 RID: 80
	[Cpp2IlInjected.FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000050")]
	private MainMechanics FJOGKOHHFEJ;

	// Token: 0x04000051 RID: 81
	[Cpp2IlInjected.FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000051")]
	[HideInInspector]
	public AI aiParent;

	// Token: 0x04000052 RID: 82
	[Cpp2IlInjected.FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000052")]
	private bool DLDBPDICLEA;

	// Token: 0x04000053 RID: 83
	[Cpp2IlInjected.FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000053")]
	private HealthBarTemplate HNLDEPICGJH;

	// Token: 0x04000054 RID: 84
	[Cpp2IlInjected.FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000054")]
	[HideInInspector]
	public bool playingExpression;

	// Token: 0x04000055 RID: 85
	[Cpp2IlInjected.FieldOffset(Offset = "0xCD")]
	[Token(Token = "0x4000055")]
	public bool useDustParticles;

	// Token: 0x04000056 RID: 86
	[Cpp2IlInjected.FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000056")]
	private Vector3 KBLOIDJEPLP;

	// Token: 0x04000057 RID: 87
	[Cpp2IlInjected.FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000057")]
	private string NAFLCJKJECK;

	// Token: 0x04000058 RID: 88
	[Cpp2IlInjected.FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000058")]
	public Animator animator;

	// Token: 0x04000059 RID: 89
	[Cpp2IlInjected.FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4000059")]
	private Vector3 LEAMLOEBEJI;

	// Token: 0x0400005A RID: 90
	[Cpp2IlInjected.FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400005A")]
	private int JEAFPBNJHPD;

	// Token: 0x0400005B RID: 91
	[Cpp2IlInjected.FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x400005B")]
	private Vector3 FEBHMIENMIH;

	// Token: 0x0400005C RID: 92
	[Cpp2IlInjected.FieldOffset(Offset = "0x100")]
	[Token(Token = "0x400005C")]
	private int LBEPNFPJGIN;

	// Token: 0x0400005D RID: 93
	[Cpp2IlInjected.FieldOffset(Offset = "0x104")]
	[Token(Token = "0x400005D")]
	private int FLHDOBLFNGB;

	// Token: 0x0400005E RID: 94
	[Cpp2IlInjected.FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400005E")]
	private Color NAACNMCDLGA;

	// Token: 0x0400005F RID: 95
	[Cpp2IlInjected.FieldOffset(Offset = "0x118")]
	[Token(Token = "0x400005F")]
	private Transform JEBOICPHNKP;

	// Token: 0x04000060 RID: 96
	[Cpp2IlInjected.FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x4000060")]
	[HideInInspector]
	public bool isAttacking;

	// Token: 0x04000061 RID: 97
	[Cpp2IlInjected.FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000061")]
	private GameObject CPIKFOADHAI;

	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public enum LCPDNDEHFJK
	{
		// Token: 0x04000063 RID: 99
		[Token(Token = "0x4000063")]
		STAND,
		// Token: 0x04000064 RID: 100
		[Token(Token = "0x4000064")]
		SPRINT,
		// Token: 0x04000065 RID: 101
		[Token(Token = "0x4000065")]
		JUMP,
		// Token: 0x04000066 RID: 102
		[Token(Token = "0x4000066")]
		SLIDE
	}

	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[CompilerGenerated]
	private sealed class GFPBOMDHEEH : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x06000182 RID: 386 RVA: 0x0000CAA4 File Offset: 0x0000ACA4
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public GFPBOMDHEEH(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000CAC0 File Offset: 0x0000ACC0
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x2431B0", Offset = "0x2425B0", VA = "0x102431B0", Slot = "6")]
		private bool MoveNext()
		{
			int num = this.<>1__state;
			Actor actor = this.<>4__this;
			if (num <= 3)
			{
				ushort num2 = MessagePacking.GetId();
				this.<>1__state = (int)((ulong)4294967295L);
				actor.playingExpression = true;
				CharacterModelData characterModelData = actor.characterModelData;
				bool flag;
				if (!flag)
				{
					List<CharacterModelData.expression> expressions = actor.characterModelData.expressions;
					if (expressions != 0)
					{
						int num3 = this.id;
						CharacterModelData characterModelData2 = actor.characterModelData;
						if (this.gender == 1)
						{
							List<CharacterModelData.expression> expressions2 = characterModelData2.expressions;
							AudioSource component = actor.characterModelData.GetComponent<AudioSource>();
							List<CharacterModelData.expression> expressions3 = actor.characterModelData.expressions;
							List<CharacterModelData.expression> expressions4 = actor.characterModelData.expressions;
						}
						List<CharacterModelData.expression> expressions5 = characterModelData2.expressions;
						AudioSource component2 = actor.characterModelData.GetComponent<AudioSource>();
						List<CharacterModelData.expression> expressions6 = actor.characterModelData.expressions;
						List<CharacterModelData.expression> expressions7 = actor.characterModelData.expressions;
						num3 = UnityEngine.Random.Range(0, 0);
						throw new IndexOutOfRangeException();
					}
				}
				WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
				this.<>2__current = waitForEndOfFrame;
				this.<>1__state = (int)((ulong)1L);
				return true;
			}
			this.<>1__state = (int)((ulong)4294967295L);
			WaitForEndOfFrame waitForEndOfFrame2 = new WaitForEndOfFrame();
			this.<>2__current = waitForEndOfFrame2;
			this.<>1__state = (int)((ulong)3L);
			return true;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000CC38 File Offset: 0x0000AE38
		[Token(Token = "0x1700000A")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x6000185")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000CC4C File Offset: 0x0000AE4C
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x243550", Offset = "0x242950", VA = "0x10243550", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (06000186)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Actor/GFPBOMDHEEH::System.Collections.IEnumerator.Reset()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:NotSupportedException(var_0_05, newobj:NotSupportedException(NotSupportedException::.ctor)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000CC60 File Offset: 0x0000AE60
		[Token(Token = "0x1700000B")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000187")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x04000067 RID: 103
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000067")]
		private int <>1__state;

		// Token: 0x04000068 RID: 104
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000068")]
		private object <>2__current;

		// Token: 0x04000069 RID: 105
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000069")]
		public Actor <>4__this;

		// Token: 0x0400006A RID: 106
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400006A")]
		public int id;

		// Token: 0x0400006B RID: 107
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400006B")]
		public int gender;
	}

	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[CompilerGenerated]
	private sealed class ANCKPIALILN : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x06000188 RID: 392 RVA: 0x0000CC74 File Offset: 0x0000AE74
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public ANCKPIALILN(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x212850", Offset = "0x211C50", VA = "0x10212850", Slot = "6")]
		private bool MoveNext()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000CC90 File Offset: 0x0000AE90
		[Token(Token = "0x1700000C")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x600018B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x212FA0", Offset = "0x2123A0", VA = "0x10212FA0", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (0600018C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Actor/ANCKPIALILN::System.Collections.IEnumerator.Reset()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:NotSupportedException(var_0_05, newobj:NotSupportedException(NotSupportedException::.ctor)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000CCB8 File Offset: 0x0000AEB8
		[Token(Token = "0x1700000D")]
		object IEnumerator.Current
		{
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x0400006C RID: 108
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006C")]
		private int <>1__state;

		// Token: 0x0400006D RID: 109
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400006D")]
		private object <>2__current;

		// Token: 0x0400006E RID: 110
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400006E")]
		public int attackID;

		// Token: 0x0400006F RID: 111
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400006F")]
		public Actor <>4__this;

		// Token: 0x04000070 RID: 112
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000070")]
		public string targetName;

		// Token: 0x04000071 RID: 113
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000071")]
		private CharacterModelData.attackData <attackData>5__2;

		// Token: 0x04000072 RID: 114
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000072")]
		private bool <hasAttacked>5__3;

		// Token: 0x04000073 RID: 115
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000073")]
		private float <attackTimer>5__4;
	}
}
