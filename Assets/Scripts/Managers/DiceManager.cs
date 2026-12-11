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

        rb.rotation = Random.rotation;
        rb.AddForce(Vector3.up * force + Random.insideUnitSphere, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * torque, ForceMode.Impulse);

        StartCoroutine(WaitForDice());


    }

    IEnumerator WaitForDice()
    {
        yield return new WaitForSeconds(0.5f);

        while (rb.linearVelocity.sqrMagnitude > 0.01f || rb.angularVelocity.sqrMagnitude > 0.01f)
            yield return null;

        int result = GetTopNumber();
        lastDNumber = result;
        GameManager.instance.ChangeState(new Dealing(GameManager.instance, result));
        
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

}
