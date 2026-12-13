using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;


public class DiceManager : MonoBehaviour, IPointerClickHandler
{
    public static DiceManager instance { get; private set; }

    [SerializeField] private Rigidbody rb;

    [SerializeField] private Transform[] Faces;
    float force = 5f;
    float torque = 10f;


    [SerializeField] private Rules rules;
    System.Random rng;
    private int lastDNumber;
    bool canPlay;
    public bool notWaiting;
    public bool canSound;

    void Awake()
    {
        instance = this;
    }
    void OnEnable()
    {
        GameManager.OnEnablePlay += VerifyIfPlayable;

    }
    void OnDisable()
    {
        GameManager.OnEnablePlay -= VerifyIfPlayable;
    }

    void VerifyIfPlayable(bool enable)
    {
        canPlay = enable;

    }

    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (canPlay && notWaiting)
        {
            notWaiting = false;
            ThrowDice();

        }

    }

    void ThrowDice()
    {
        GameManager.instance.EnablePlay(false);
        GameManager.instance.EnableDiscard(false);
        rb.rotation = Random.rotation;
        rb.AddForce(Vector3.up * force + Random.insideUnitSphere, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * torque, ForceMode.Impulse);

        StartCoroutine(WaitForDice());


    }

    IEnumerator WaitForDice()
    {
        canSound = true;
        yield return new WaitForSeconds(0.5f);

        while (rb.linearVelocity.sqrMagnitude > 0.01f || rb.angularVelocity.sqrMagnitude > 0.01f)
            yield return null;

        int result = GetTopNumber();
        lastDNumber = result;

        AudioClip clip = rules.audioData.diceEnd[Random.Range(0, rules.audioData.diceEnd.Length)];
        SFXManager.instance.PlaySound(0, clip, 1f, false, () => GameManager.instance.ChangeState(new Dealing(GameManager.instance, result)));


    }

    int GetTopNumber()
    {
        int d;
        Transform choose = null;

        for (int i = 0; i < Faces.Length; i++)
        {
            if (choose == null || choose.position.y < Faces[i].position.y)
                choose = Faces[i];


        }
        d = System.Array.IndexOf(Faces, choose) + 1;


        return d;
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("BoxGround") && canSound)
        {
            AudioClip clip = rules.audioData.diceHit[Random.Range(0, rules.audioData.diceHit.Length)];
            SFXManager.instance.PlaySound(clip, 1f);
        }

    }
}
