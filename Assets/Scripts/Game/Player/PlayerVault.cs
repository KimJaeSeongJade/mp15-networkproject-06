using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 담 앞에서 스페이스를 누르면 반대쪽으로 넘어간다. 움직임은 본인 PC가 정하고, 넘는 중인지는 모두에게 알린다.
/// 모션은 PlayerMotion이 튼다.
/// </summary>
[RequireComponent(typeof(CharacterController), typeof(PlayerInputHandler), typeof(PlayerHitState))]
public class PlayerVault : NetworkBehaviour
{
    // 맵 프리팹에서 넘을 수 있는 담을 모아 둔 그룹 이름
    private const string WallGroupName = "Walls_Vaultable";
    // 담을 찾는 높이 (발바닥 기준, m). 담 높이 1.4m의 절반이다.
    private const float CheckHeight = 0.7f;
    // 내린 뒤 담과 띄우는 틈 (m)
    private const float LandingGap = 0.1f;

    private static readonly RaycastHit[] _hits = new RaycastHit[16];
    private static readonly Collider[] _overlaps = new Collider[16];

    [Tooltip("넘는 시간과 담을 찾는 거리를 담은 규칙 데이터")]
    [SerializeField] private VaultRuleData _vaultRule;

    private readonly NetworkVariable<bool> _isVaulting = new(writePerm: NetworkVariableWritePermission.Owner);

    private CharacterController _controller;
    private PlayerInputHandler _inputHandler;
    private PlayerHitState _hitState;
    private Vector3 _start;
    private Vector3 _end;
    private float _elapsed; // 넘기 시작한 뒤 지난 시간 (초)

    /// <summary>담을 넘는 중이면 true. 이동, 공격, 스킬을 막을 때와 모션을 고를 때 읽는다.</summary>
    public bool IsVaulting => _isVaulting.Value;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _inputHandler = GetComponent<PlayerInputHandler>();
        _hitState = GetComponent<PlayerHitState>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner) _inputHandler.OnVaultPressed += TryVault;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner) _inputHandler.OnVaultPressed -= TryVault;
    }

    // 넘다가 기절하거나 시간이 끝나도 끝까지 넘는다. 담 속에 끼지 않게 한다.
    private void Update()
    {
        if (!IsOwner || !IsVaulting) return;

        _elapsed += Time.deltaTime;
        transform.position = Vector3.Lerp(_start, _end, _elapsed / _vaultRule.Duration);
        if (_elapsed < _vaultRule.Duration) return;

        _controller.enabled = true;
        _isVaulting.Value = false;
    }

    private void TryVault()
    {
        if (IsVaulting || _hitState.IsStunned || MatchTimer.IsActionBlocked) return;
        if (!TryFindWall(out RaycastHit hit)) return;

        // 담은 앞뒤(z축)가 얇다. 좁은 옆면을 보고 있으면 넘지 않는다.
        Transform wall = hit.collider.transform;
        if (Mathf.Abs(Vector3.Dot(hit.normal, wall.forward)) < 0.9f) return;

        float thickness = ((BoxCollider)hit.collider).size.z * wall.lossyScale.z;
        float distance = Vector3.Dot(transform.position - hit.point, hit.normal)
            + thickness + _controller.radius + LandingGap;
        Vector3 end = transform.position - hit.normal * distance;
        if (IsBlocked(end)) return;

        _start = transform.position;
        _end = end;
        _elapsed = 0f;
        transform.rotation = Quaternion.LookRotation(-hit.normal);
        _controller.enabled = false;
        _isVaulting.Value = true;
    }

    // 가는 쪽, 안 움직이면 보는 쪽에서 담을 찾는다.
    private bool TryFindWall(out RaycastHit wall)
    {
        Vector2 input = _inputHandler.MoveInput;
        Vector3 direction = input == Vector2.zero ? transform.forward : new Vector3(input.x, 0f, input.y).normalized;
        Vector3 origin = transform.position + Vector3.up * CheckHeight;
        int count = Physics.RaycastNonAlloc(origin, direction, _hits, _controller.radius + _vaultRule.Reach,
            Physics.AllLayers, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Transform group = _hits[i].transform.parent;
            if (group == null || group.name != WallGroupName) continue;
            wall = _hits[i];
            return true;
        }

        wall = default;
        return false;
    }

    // 내릴 자리에 벽이나 장애물이 있으면 true. 플레이어끼리는 통과하므로 사람은 빼고 본다.
    private bool IsBlocked(Vector3 position)
    {
        Vector3 center = position + _controller.center;
        Vector3 half = Vector3.up * (_controller.height * 0.5f - _controller.radius);
        int count = Physics.OverlapCapsuleNonAlloc(center - half, center + half, _controller.radius, _overlaps,
            Physics.AllLayers, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
            if (_overlaps[i].GetComponentInParent<PlayerHitState>() == null) return true;
        return false;
    }
}
