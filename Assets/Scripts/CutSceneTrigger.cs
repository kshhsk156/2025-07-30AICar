using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
public class CutSceneTrigger : MonoBehaviour
{
    public PlayableDirector timeLine;
    public PlayerCar playerCar;
    public GameObject fpsObj;

    void Start()
    {
        playerCar = GetComponentInParent<PlayerCar>();
        timeLine.Stop();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GetComponent<BoxCollider>().enabled = false;
            Debug.Log("탑승 준비완료");
            timeLine.Play();
            Invoke("TimeLinePlayBefore", 4f);
            var scripts = fpsObj.GetComponents<MonoBehaviour>();
            foreach (var script in scripts) 
            {
                script.enabled = false;
            }

        }
    }

    void TimeLinePlayBefore()
    {
        playerCar.carOnOff = true;
        fpsObj.SetActive(false);
        GetComponent<BoxCollider>().enabled = true;
    }

}
