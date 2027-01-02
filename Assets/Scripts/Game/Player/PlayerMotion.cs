using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 캐릭터의 지금 상태를 보고 모션을 고른다. 각 PC가 이미 받은 값으로 정해서, 네트워크로 따로 보내는 것이 없다.
/// 온몸은 대기, 달리기, 담 넘기, 기절이고 상체는 발사, 장전이다.
/// </summary>
[RequireComponent(typeof(PlayerCharacter), typeof(PlayerHitState))]
[RequireComponent(typeof(PlayerAttack), typeof(PlayerVault))]
public class PlayerMotion : NetworkBehaviour
{
    // 애니메이션 컨트롤러의 레이어 번호
    private const int BodyLayer = 0;
    private const int UpperLayer = 1;
    // 다음 모션으로 섞이는 시간 (초)
    private const float BlendTime = 0.1f;
    // 이보다 빠르면 달리는 것으로 본다 (m/s). 가장 느린 캐릭터가 5m/s다.
    private const float MinRunSpeed = 1f;
    // 멈춘 뒤 이만큼은 계속 달린다 (초). 남의 위치가 뚝뚝 끊겨 와도 모션이 깜빡이지 않는다.
    private const float RunHoldTime = 0.1f;
    // 연사 간격보다 더 기다리는 시간 (초). 총알 수가 조금 늦게 와도 발사 모션이 끊기지 않는다.
    private const float ShootHoldTime = 0.1f;

    private static readonly int IdleMotion = Animator.StringToHash("InGame_Idle");
    private static readonly int RunMotion = Animator.StringToHash("InGame_Run");
    private static readonly int VaultMotion = Animator.StringToHash("InGame_Vault");
    private static readonly int StunMotion = Animator.StringToHash("InGame_Stun");
    private static readonly int EmptyMotion = Animator.StringToHash("Empty");
    private static readonly int ShootMotion = Animator.StringToHash("InGame_Shoot");
    private static readonly int ReloadMotion = Animator.StringToHash("InGame_Reload");

    [Tooltip("넘는 시간과 남의 화면에서 늦게 트는 시간을 담은 규칙 데이터")]
    [SerializeField] private VaultRuleData _vaultRule;

    private PlayerCharacter _character;
    private PlayerHitState _hitState;
    private PlayerAttack _attack;
    private PlayerVault _vault;
    private Animator _animator;
    private int _bodyMotion = IdleMotion;
    private int _upperMotion = EmptyMotion;
    private Vector3 _lastPosition;
    private int _lastAmmo;
    private bool _wasVaulting;
    private float _nextVaultTime = float.PositiveInfinity; // 담 넘기 모션을 시작할 시각 (초)
    // 아래 셋은 그 모션을 끝낼 시각 (초)
    private float _vaultEndTime;
    private float _runEndTime;
    private float _shootEndTime;

    private void Awake()
    {
        _character = GetComponent<PlayerCharacter>();
        _hitState = GetComponent<PlayerHitState>();
        _attack = GetComponent<PlayerAttack>();
        _vault = GetComponent<PlayerVault>();
    }

    public override void OnNetworkSpawn() => _lastPosition = transform.position;

    // 이동과 담 넘기가 이번 프레임 계산을 끝낸 뒤에 읽는다.
    private void LateUpdate()
    {
        if (!IsSpawned) return;
        // 모델은 네트워크에 생길 때 끼워지므로, 처음 쓸 때 찾는다.
        if (_animator == null) _animator = GetComponentInChildren<Animator>();

        UpdateRun();
        UpdateShoot();
        UpdateVault();
        PlayBody(ChooseBody());
        PlayUpper(ChooseUpper());
    }

    private void UpdateRun()
    {
        Vector3 move = transform.position - _lastPosition;
        move.y = 0f;
        _lastPosition = transform.position;
        if (move.magnitude > MinRunSpeed * Time.deltaTime) _runEndTime = Time.time + RunHoldTime;
    }

    private void UpdateShoot()
    {
        // 총알이 줄었으면 쏜 것이다.
        if (_attack.Ammo < _lastAmmo) _shootEndTime = Time.time + _character.Data.FireInterval + ShootHoldTime;
        _lastAmmo = _attack.Ammo;
    }

    private bool IsVaultShown => Time.time < _vaultEndTime;

    // 남의 위치는 조금 늦게 따라오므로 담 넘기도 그만큼 늦게 시작하고 끝낸다.
    private void UpdateVault()
    {
        if (_vault.IsVaulting && !_wasVaulting)
            _nextVaultTime = Time.time + (IsOwner ? 0f : _vaultRule.RemoteMotionDelay);
        _wasVaulting = _vault.IsVaulting;

        if (Time.time < _nextVaultTime) return;
        _nextVaultTime = float.PositiveInfinity;
        _vaultEndTime = Time.time + _vaultRule.Duration;
        // 내리자마자 또 넘으면 같은 모션이 이어지므로, 처음부터 다시 틀게 비워 둔다.
        _bodyMotion = EmptyMotion;
    }

    private int ChooseBody()
    {
        // 넘다가 기절해도 끝까지 넘으므로 담 넘기가 먼저다.
        if (IsVaultShown) return VaultMotion;
        if (_hitState.IsStunned) return StunMotion;
        return Time.time < _runEndTime ? RunMotion : IdleMotion;
    }

    private int ChooseUpper()
    {
        if (IsVaultShown || _hitState.IsStunned) return EmptyMotion;
        if (_attack.IsReloading) return ReloadMotion;
        return Time.time < _shootEndTime ? ShootMotion : EmptyMotion;
    }

    private void PlayBody(int motion)
    {
        if (_bodyMotion == motion) return;
        _bodyMotion = motion;

        _animator.speed = 1f;
        if (motion != VaultMotion)
        {
            _animator.CrossFadeInFixedTime(motion, BlendTime, BodyLayer);
            return;
        }

        // 모션 길이가 달라도 넘는 시간에 딱 맞춰 끝나게 한다.
        _animator.Play(motion, BodyLayer, 0f);
        _animator.Update(0f);
        _animator.speed = _animator.GetCurrentAnimatorStateInfo(BodyLayer).length / _vaultRule.Duration;
    }

    private void PlayUpper(int motion)
    {
        if (_upperMotion == motion) return;
        _upperMotion = motion;
        _animator.CrossFadeInFixedTime(motion, BlendTime, UpperLayer);
    }
}
