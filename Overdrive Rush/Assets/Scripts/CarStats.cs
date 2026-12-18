using UnityEngine;

[CreateAssetMenu(fileName = "NewCarStats", menuName = "Racing/Car Stats")]
public class CarStats : ScriptableObject
{
    public string carName = "Car";

    [Header("Engine and brakes")]
    public float motorTorque = 1500f;      
    public float brakeTorque = 3000f;      
    public float maxSpeed = 40f;          

    [Header("Steering")]
    public float maxSteerAngle = 30f;      

    [Header("Nitro")]
    public float nitroTorqueMultiplier = 2f;   
    public float nitroMaxSpeedBonus = 15f;     
    public float nitroExtraAcceleration = 12f; 
}