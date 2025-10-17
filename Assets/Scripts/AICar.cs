using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 경로 따라서 움직이고만 있고 장애물을 피하거나 코너를 돌 때 속도를 줄이는 로직이 없다.
// Update AICar를 만들어보자 1. 장애물 피하기 2. 코너 돌 때 속도 줄이기
public class AICar : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider fL_c;
    public WheelCollider fR_c;
    public WheelCollider bL_c;
    public WheelCollider bR_c;

    [Header("Wheel Models")]
    public Transform fL_m;
    public Transform fR_m;
    public Transform bL_m;
    public Transform bR_m;

    [Header("Car Setting")]
    public Vector3 centerOfMess = new Vector3(0f, -0.5f, 0f);
    public float maxStreerAngle = 60f;
    public float maxMotorToque = 500;
    public float maxBreakTorque = 5000f;


    [Header("Car Status")]
    public float currentSpeed = 0f;
    public float targetSpeed = 0f; // 목표 속도 (코너링 시 속도 감소를 위한 변수

    [Header("Path Line")]
    [SerializeField] int currentNodeIdx = 0;
    [SerializeField] private PathPoints track;

    [Header("AI Driving Setting")] // 코너랑 감속을 위한 변수
    [SerializeField] private float steeringSharpness = 10f; // 코너링 감속 민감도
    [SerializeField] private float lookAheadDistance = 5f; // 전방 주시 거리 (경로를 미리 보고 대비하기 위해)
    public float maxSpeed = 150f;
    [SerializeField] private float corneringSpeedFactor = 0.5f; // 코너링 시 속도 감소 비율

    [Header("Sensors")]
    public float sensorLength = 10f; // 센서 길이
    public Vector3 frontSensorPosition = new Vector3(0f, 0.5f, 1.5f); // 전방 센서 위치
    public float frontSideSensorPosition = 0.5f; // 전방 측면 센서 위치
    public float frontSensorAngle = 30f; // 전방 센서 각도
    private bool avoiding = false; // 장애물 회피 중인지 여부
    private Rigidbody rb;
    private bool leftDiagonalHit = false;




    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.centerOfMass = centerOfMess;
        track = GameObject.Find("PathPoint").GetComponent<PathPoints>();
        //var pathArray = GameObject.Find("TrackPoints").transform;
        //if (pathArray != null)
        //    pathArray.GetComponentsInChildren<Transform>(nodeList);
        //nodeList.RemoveAt(0);

    }

    void FixedUpdate()
    {
        if (track == null) return;

        AdjustSpeedForConering();
        CarSensor();
        ApplySteer();
        Drive();
        CheckWayPointDistance();
    }

    void ApplySteer()
    {
        if (avoiding) return; // 장애물 회피 중이면 조향 적용을 건너뜀

        Vector3 relativeVector = transform.InverseTransformPoint(track.GetWaypoint(currentNodeIdx));
        float newSteer = (relativeVector.x / relativeVector.magnitude) * maxStreerAngle; // 목표 조향각 계산
        fL_c.steerAngle = fR_c.steerAngle = newSteer;

        // 조향각 부드럽게 전환
        float smoothedStear = Mathf.Lerp(fL_c.steerAngle, newSteer, Time.fixedDeltaTime * steeringSharpness);

        fL_c.steerAngle = smoothedStear;
        fR_c.steerAngle = smoothedStear;
    }

    void AdjustSpeedForConering() // 주행시 코너링 할 때 속도를 감속 하는 기능
    {
        if (track.NodeCount() < currentNodeIdx + 2)
        {
            targetSpeed = maxSpeed;
            return;
        }

        Vector3 v1 = (track.GetWaypoint(currentNodeIdx) - transform.position).normalized;
        Vector3 v2 = (track.GetWaypoint(currentNodeIdx + 1) - track.GetWaypoint(currentNodeIdx)).normalized;

        // 두 벡터 사이의 각도를 구하여 코너의 급격함을 측정 (0 ~ 180)
        float cornerAngle = Vector3.Angle(v1, v2); // 두 벡터 사이의 각도 계산

        // 각도를 0 ~ 1사이로 정규화 (0 ~ 90도 범위)
        // 각도가 클수록 코너가 급격하다는 의미이므로, 속도를 줄임
        // 예를 들면 각도가 90도면 0.5 180도면 1.0
        float normalizedAngle = Mathf.Clamp01(cornerAngle / 180f);
        // 급커브 일수록 (normalizedAngle이 작을 수록) 속도를 더 많이 줄임
        targetSpeed = Mathf.Lerp(maxSpeed, maxSpeed * corneringSpeedFactor, normalizedAngle);
    }

    void CarSensor() // 장애물 회피
    {
        #region 원래코드
        //RaycastHit hit;
        //// 센서의 기본 위치를 설정 : 자동차의 위치를 기준으로 앞쪽, 위쪽으로 약간 이동 시킨다.
        //Vector3 baseSensorPos = transform.position + transform.forward * frontSensorPosition.z + transform.up * frontSensorPosition.y;
        //// 회피 조향각을 계산하기 위한 변수 왼쪽 / 오른쪽 센서 감지에 따라 값이 변경 된다.
        //float avoidMutiplier = 1f; // 장애물 회피를 위한 가중치
        //// 현재 장애물이 회피중인지 여부를 확인
        //avoiding = false;

        //#region -- 정면 중앙 센서 --
        //if (Physics.Raycast(baseSensorPos, transform.forward, out hit, sensorLength))
        //{
        //    if (!hit.collider.CompareTag("TERRAIN"))
        //    {
        //        avoiding = true;
        //        Debug.DrawLine(baseSensorPos, hit.point, Color.red);
        //        avoidMutiplier = 0f;
        //    }
        //}
        //#endregion
        //#region -- 정면 오른쪽 센서 --
        //Vector3 rightSensorPos = baseSensorPos + transform.right * frontSideSensorPosition; // 오른쪽 센서 위치
        //if (Physics.Raycast(rightSensorPos, transform.forward, out hit, sensorLength))
        //{
        //    if (!hit.collider.CompareTag("TERRAIN"))
        //    {
        //        avoiding = true;
        //        Debug.DrawLine(rightSensorPos, hit.point, Color.red);
        //        avoidMutiplier += 1.0f;
        //    }
        //}
        //#endregion
        //#region -- 정면 오른쪽 대각선 센서 --
        //// 오른쪽 센서 위치에서 지정된 각도(frontSensorAngle) 만큼 오른쪽 대각선으로 레이를 쏨
        //if (Physics.Raycast(rightSensorPos, Quaternion.AngleAxis(frontSensorAngle, transform.up) * transform.forward, out hit, sensorLength))
        //{
        //    if (!hit.collider.CompareTag("TERRAIN"))
        //    {
        //        avoiding = true;
        //        Debug.DrawLine(rightSensorPos, hit.point, Color.red);
        //        avoidMutiplier += 0.5f;
        //    }
        //}
        //#endregion
        //#region -- 정면 왼쪽 센서 --
        //Vector3 leftSensorPos = baseSensorPos + -transform.right * frontSideSensorPosition; // 오른쪽 센서 위치
        //if (Physics.Raycast(leftSensorPos, transform.forward, out hit, sensorLength))
        //{
        //    if (!hit.collider.CompareTag("TERRAIN"))
        //    {
        //        avoiding = true;
        //        Debug.DrawLine(leftSensorPos, hit.point, Color.red);
        //        avoidMutiplier -= 1.0f;
        //    }
        //}
        //#endregion
        //#region -- 정면 왼쪽 대각선 센서 --
        //if (Physics.Raycast(leftSensorPos, Quaternion.AngleAxis(-frontSensorAngle, transform.up) * transform.forward, out hit, sensorLength))
        //{
        //    if (!hit.collider.CompareTag("TERRAIN"))
        //    {
        //        avoiding = true;
        //        Debug.DrawLine(leftSensorPos, hit.point, Color.red);
        //        avoidMutiplier -= 0.5f;
        //    }
        //}
        //#endregion

        //if (avoiding)
        //{
        //    fL_c.steerAngle = fR_c.steerAngle = maxStreerAngle * avoidMutiplier;
        //}
        #endregion
        RaycastHit hit;
        Vector3 baseSensorPos = transform.position + transform.forward * frontSensorPosition.z + transform.up * frontSensorPosition.y;
        float avoidSteer = 0f; // 초기값을 0으로 변경하여 회피 방향을 명확히 함
        avoiding = false;

        // 중앙 센서 (감지 시 멈추거나 회피 방향을 결정하기 위해 추가 로직 필요)
        if (Physics.Raycast(baseSensorPos, transform.forward, out hit, sensorLength))
        {
            if (!hit.collider.CompareTag("TERRAIN"))
            {
                avoiding = true;
                Debug.DrawLine(baseSensorPos, hit.point, Color.red);

                // 중앙 감지 시, 좌우 센서 결과를 보고 회피 방향 결정
                Vector3 relativePosition = transform.InverseTransformPoint(hit.point);
                if (relativePosition.x < 0) // 장애물이 왼쪽에 있으면 오른쪽으로 회피
                {
                    avoidSteer = 1.0f;
                }
                else // 장애물이 오른쪽에 있으면 왼쪽으로 회피
                {
                    avoidSteer = -1.0f;
                }
            }
        }

        // 오른쪽 센서
        Vector3 rightSensorPos = baseSensorPos + transform.right * frontSideSensorPosition;
        if (Physics.Raycast(rightSensorPos, transform.forward, out hit, sensorLength))
        {
            if (!hit.collider.CompareTag("TERRAIN"))
            {
                avoiding = true;
                Debug.DrawLine(rightSensorPos, hit.point, Color.red);
                avoidSteer -= 1.0f; // 오른쪽 장애물 감지 시 왼쪽으로 회피
            }
        }

        // 오른쪽 대각선 센서
        if (Physics.Raycast(rightSensorPos, Quaternion.AngleAxis(frontSensorAngle, transform.up) * transform.forward, out hit, sensorLength))
        {
            if (!hit.collider.CompareTag("TERRAIN"))
            {
                avoiding = true;
                Debug.DrawLine(rightSensorPos, hit.point, Color.red);
                avoidSteer -= 0.5f; // 오른쪽 장애물 감지 시 왼쪽으로 회피
            }
        }

        // 왼쪽 센서
        Vector3 leftSensorPos = baseSensorPos - transform.right * frontSideSensorPosition;
        if (Physics.Raycast(leftSensorPos, transform.forward, out hit, sensorLength))
        {
            if (!hit.collider.CompareTag("TERRAIN"))
            {
                avoiding = true;
                Debug.DrawLine(leftSensorPos, hit.point, Color.red);
                avoidSteer += 1.0f; // 왼쪽 장애물 감지 시 오른쪽으로 회피
            }
        }

        // 왼쪽 대각선 센서
        if (Physics.Raycast(leftSensorPos, Quaternion.AngleAxis(-frontSensorAngle, transform.up) * transform.forward, out hit, sensorLength))
        {
            if (!hit.collider.CompareTag("TERRAIN"))
            {
                avoiding = true;
                Debug.DrawLine(leftSensorPos, hit.point, Color.red);
                avoidSteer += 0.5f; // 왼쪽 장애물 감지 시 오른쪽으로 회피
            }
        }

        // 장애물 회피 중일 때 조향각 적용
        if (avoiding)
        {
            fL_c.steerAngle = fR_c.steerAngle = maxStreerAngle * avoidSteer;
        }
    }
    void Drive()
    {
        //currentSpeed = 2f * Mathf.PI * fL_c.radius * fL_c.rpm * 60f / 1000;
        currentSpeed = rb.velocity.magnitude * 3.6f; // m/s를 km/h로 변환
        AdjustSpeedForConering(); // 코너 각도에 따라 목표속도 조정
        if (currentSpeed < targetSpeed)
        {
            bL_c.motorTorque = bR_c.motorTorque = maxMotorToque;
            bL_c.brakeTorque = bR_c.brakeTorque = 0f;
        }
        else
        {
            // 목표 속도보다 빠르면 가속을 멈추고 브레이크를 적용해서 감속
            bL_c.motorTorque = bR_c.motorTorque = 0;
            bL_c.brakeTorque = bR_c.brakeTorque = maxBreakTorque;
        }
    }

    void CheckWayPointDistance()
    {

        if (Vector3.Distance(transform.position, track.GetWaypoint(currentNodeIdx)) <= 5f)
        {
            currentNodeIdx = track.GetNextIndex(currentNodeIdx);
        }
    }

    #region Mathf.Clamp01 설명
    //Mathf.Clamp01은** 숫자를 0과 1 사이의 값으로 제한(clamping)**하는 용도로 사용됩니다.

    //이 함수는 하나의 숫자(float)를 입력받아 다음과 같이 동작합니다.

    //입력된 값이 1보다 크면 1을 반환합니다.

    //입력된 값이 0보다 작으면 0을 반환합니다.

    //입력된 값이 0과 1 사이에 있으면 원래의 값을 그대로 반환합니다.

    //주요 사용 사례
    //Mathf.Clamp01은 어떤 값을 비율(percentage)이나 특정 범위의
    //계수(factor)로 정규화(normalize)할 때 매우 유용합니다.

    //Mathf.Lerp의 세 번째 인자 t: Lerp(a, b, t)
    //함수는 t값이 0과 1 사이일 때 a와 b 사이의 값을 반환합니다.
    //Clamp01을 사용하면 t값이 이 범위를 벗어나지 않도록 보장할 수 있습니다.

    //UI 요소 제어: 체력 바, 경험치 바, 로딩 바 등은 보통 0(0%)에서 1(100%)
    //사이의 값으로 채워지는 양을 조절합니다.
    //현재 체력을 최대 체력으로 나눈 값을 Clamp01로 처리하면 음수가 되거나 1을 초과하는 예외 상황을 막을 수 있습니다.

    //알파(Alpha) 값 조절: 색상이나 재질(Material)의 투명도(Alpha) 값은 0에서 1 사이의 범위를 가지므로,
    //이 범위를 벗어나지 않도록 값을 제한할 때 사용됩니다.
    #endregion
}
