using BelowZeroCreatures.BzCreatureAudio;
using UnityEngine;

namespace BelowZeroCreatures.MonoBehaviours;

public class LoopingAttackSound : MonoBehaviour, IScheduledUpdateBehaviour
{
    private static readonly int Attacking = Animator.StringToHash("attacking");
    [SerializeField] private Animator animator;
    [SerializeField] private FMODAsset sound;
    [SerializeField] private float delay;
    [SerializeField] private Transform transformToPlayOn;
    [SerializeField] private FMOD_CustomLoopingEmitter emitter;

    private bool _wasAttacking;
    
    private float _timePlayNext;

    public static void ApplyToCreature(GameObject creaturePrefab, float delay, string startSound, string eventName, Transform transformToPlayOn)
    {
        var component = creaturePrefab.AddComponent<LoopingAttackSound>();
        component.animator = creaturePrefab.GetComponentInChildren<Animator>();
        component.sound = BzCreaturesAudio.GetBzCreatureFmodAsset(eventName);

        component.delay = delay;

        component.transformToPlayOn = transformToPlayOn;

        var emitter = transformToPlayOn.gameObject.AddComponent<FMOD_CustomLoopingEmitter>();
        emitter.followParent = true;
        emitter.playOnAwake = false;
        emitter.SetAsset(BzCreaturesAudio.GetBzCreatureFmodAsset(startSound));
        emitter.restartOnPlay = false;
        component.emitter = emitter;
    }

    private void Start()
    {
        _timePlayNext = Time.time;
    }

    public void ScheduledUpdate()
    {
        if (Time.time < _timePlayNext)
        {
            return;
        }
    
        _timePlayNext = Time.time + delay;

        // if not "attacking" exit early
        bool isAttackingNow = animator.GetBool(Attacking);
        if (!isAttackingNow)
        {
            _wasAttacking = false;
            emitter.Stop();
            return;
        }

        if (!_wasAttacking)
        {
            emitter.Play();
        }
            
        FMODUWE.PlayOneShot(sound, transformToPlayOn.position);
    }

    public string GetProfileTag()
    {
        return "LoopingAttackSound";
    }

    public int scheduledUpdateIndex { get; set; }

    private void OnEnable()
    {
        UpdateSchedulerUtils.Register(this);
    }

    private void OnDisable()
    {
        UpdateSchedulerUtils.Deregister(this);
    }
}