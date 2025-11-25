using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/***
 * This is a class that contains all the emporicial values between the jumping distances and applied forces
 * It is only relevant when add force to the player like this: 
 *         _rigidbody.AddForce((new Vector3(0, 1, 0) + _direction) * energy * Factor, ForceMode.Impulse);
 *         "energy" presents the amount of the collected force
 *         for example, when energy is 0.50f, then the player will move about 1.250561f in the selected direction
 *         "Factor" is a const value here
 * **/
public class ForceDistances  {

    public const float Min_Forece = 0.30f;

    // a 2 x 44 array that contains all related emporicial values 
    private readonly float[,] empiricalValue =  {
        { 0.1f, 0.03982003f}, { 0.2f, 0.2208728f }, { 0.3f, 0.4231395f },

        { 0.40f, 0.767973f }, { 0.41f, 0.820783f }, { 0.42f, 0.849365f }, { 0.43f, 0.903808f }, { 0.44f, 0.934697f },
        { 0.45f, 0.990835f }, { 0.46f, 1.024111f }, { 0.47f, 1.081815f }, { 0.48f, 1.153924f }, { 0.49f, 1.176836f },

        { 0.50f, 1.250561f }, { 0.51f, 1.275857f }, { 0.52f, 1.353927f }, { 0.53f, 1.378212f }, { 0.54f, 1.459997f },
        { 0.55f, 1.485187f }, { 0.56f, 1.570068f }, { 0.57f, 1.595998f }, { 0.58f, 1.684119f }, { 0.59f, 1.710998f },

        { 0.60f, 1.802175f }, { 0.61f, 1.830986f }, { 0.62f, 1.924242f }, { 0.63f, 1.954047f }, { 0.64f, 2.050295f },
        { 0.65f, 2.081750f }, { 0.66f, 2.180341f }, { 0.67f, 2.213496f }, { 0.68f, 2.314375f }, { 0.69f, 2.349292f },

        { 0.70f, 2.451531f }, { 0.71f, 2.489136f }, { 0.72f, 2.594411f }, { 0.73f, 2.633030f }, { 0.74f, 2.740416f },
        { 0.75f, 2.780977f }, { 0.76f, 2.890409f }, { 0.77f, 2.932925f }, { 0.78f, 3.044407f }, { 0.79f, 3.170480f },

        { 0.80f, 3.202389f }, { 0.81f, 3.331890f }, { 0.82f, 3.364359f }, { 0.83f, 3.497169f }, { 0.84f, 3.530325f },
        { 0.85f, 3.666247f }, { 0.86f, 3.700260f }, { 0.87f, 3.839517f }, { 0.88f, 3.874176f }, { 0.89f, 4.016880f },

        { 0.90f, 4.0521f }};

    // a 2 x 41 array that contains the related emporicial values for generating task requirements 
    private readonly float[,] taskValues =  {
        { 0.50f, 1.250561f }, { 0.51f, 1.275857f }, { 0.52f, 1.353927f }, { 0.53f, 1.378212f }, { 0.54f, 1.459997f },
        { 0.55f, 1.485187f }, { 0.56f, 1.570068f }, { 0.57f, 1.595998f }, { 0.58f, 1.684119f }, { 0.59f, 1.710998f },

        { 0.60f, 1.802175f }, { 0.61f, 1.830986f }, { 0.62f, 1.924242f }, { 0.63f, 1.954047f }, { 0.64f, 2.050295f },
        { 0.65f, 2.081750f }, { 0.66f, 2.180341f }, { 0.67f, 2.213496f }, { 0.68f, 2.314375f }, { 0.69f, 2.349292f },
       
        { 0.70f, 2.451531f }, { 0.71f, 2.489136f }, { 0.72f, 2.594411f }, { 0.73f, 2.633030f }, { 0.74f, 2.740416f },
        { 0.75f, 2.780977f }, { 0.76f, 2.890409f }, { 0.77f, 2.932925f }, { 0.78f, 3.044407f }, { 0.79f, 3.170480f },

        { 0.80f, 3.202389f }, { 0.81f, 3.331890f }, { 0.82f, 3.364359f }, { 0.83f, 3.497169f }, { 0.84f, 3.530325f },
        { 0.85f, 3.666247f }, { 0.86f, 3.700260f }, { 0.87f, 3.839517f }, { 0.88f, 3.874176f }, { 0.89f, 4.016880f },

        { 0.90f, 4.0521f }};

    // a 41 array that saves the task orders in the game
    private readonly int[] tasksOrders =  {
        0, 10, 5, 15, 20, 30, 25, 35,
        1, 11, 6, 16, 21, 31, 26, 36,
        2, 12, 7, 17, 22, 32, 27, 37,
        3, 13, 8, 18, 23, 33, 28, 38,
        4, 14, 9, 19, 24, 34, 29, 39,
        40};

    // a 41 array that saves the task directions in the game
    private readonly JumpDirection[] taskDirections =  {
        JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.LEFT, JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.RIGHT, JumpDirection.FRONT, JumpDirection.FRONT,
        JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.RIGHT, JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.LEFT, JumpDirection.FRONT, JumpDirection.FRONT,
        JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.LEFT, JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.RIGHT, JumpDirection.FRONT, JumpDirection.FRONT,
        JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.RIGHT, JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.LEFT, JumpDirection.FRONT, JumpDirection.FRONT,
        JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.LEFT, JumpDirection.FRONT, JumpDirection.FRONT, JumpDirection.RIGHT, JumpDirection.FRONT, JumpDirection.FRONT,
        JumpDirection.FRONT
    };

    // a function that provide the empricial pressure based on a valid task no
    public float GetEmpiricalPressure(int currentTask)
    {
        if (currentTask < 0 || currentTask >= tasksOrders.Length)
        {
            Debug.LogError("current task is invalid...");
            return 0.0f;
        }
        return taskValues[tasksOrders[currentTask], 0];
    }

    // a function that provide the empricial distance based on a valid task no
    public float GetEmpiricalDistance(int currentTask)
    {
        if (currentTask < 0 || currentTask >= tasksOrders.Length)
        {
            Debug.LogError("current task is invalid...");
            return 0.0f; 
        }
        return taskValues[tasksOrders[currentTask], 1];
    }

    // a function that provide the jumping direction based on a valid task no
    public JumpDirection GetNextJumpDirection(int task)
    {
        if (task < 0 || task >= taskDirections.Length)
        {
            Debug.LogError("current task is invalid...");
            return JumpDirection.FRONT;
        }
        return taskDirections[task];
    }

    // a function that provide the jumping direction vector based on a valid task no
    public Vector3 GetNextJumpDirectionVector3(int task)
    {
        if (task < 0 || task >= taskDirections.Length)
        {
            Debug.LogError("current task is invalid...");
            return new Vector3(1, 0, 0);
        }
        switch (taskDirections[task])
        {
            case JumpDirection.FRONT:
                return new Vector3(1, 0, 0);
            case JumpDirection.LEFT:
                return new Vector3(0, 0, 1);
            case JumpDirection.RIGHT:
                return new Vector3(0, 0, -1);
        }
        return new Vector3(1, 0, 0);
    }

    //// a function that provide the max. pressure value from all empricial pressures, which is always 0.90f
    //public float GetMaxPressure()
    //{
    //    int  x = taskValues.Length;

    //    return taskValues[taskValues.Length/2 - 1, 0];
    //}

    //// a function that provide the min. pressure value from all empricial pressures, which is always 0
    //public float GetMinPressure()
    //{
    //    return 0;
    //}

    //// a function that calculates the percentage of the provided pressure according to the range from min. to max. pressure (0 - 0.9f)
    //public float GetPressurePercent( float pressure)
    //{
    //    if (pressure < GetMinPressure())
    //    {
    //        return 0.0f;
    //    } else if (pressure > GetMaxPressure())
    //    {
    //        return 1.0f;
    //    }
    //    else
    //    {
    //        return (pressure - GetMinPressure()) / (GetMaxPressure() - GetMinPressure());
    //    }
    //}

    // a function that calculate the ideal pressure by searching for relevant expricial values based on the provided "targetDistance"
    public float GetIdealPressure(float targetDistance)
    {
        if (targetDistance <= empiricalValue[0, 1])
        {
            return empiricalValue[0, 0];
        }

        if (targetDistance >= empiricalValue[empiricalValue.Length/2 - 1, 1])
        {
            return empiricalValue[empiricalValue.Length / 2 - 1, 0];
        }

        float upperLimit, lowerLimit = 0.0f;
        float upperPressure, lowerPressure = 0.0f;
        for (int index = 0; index < empiricalValue.Length/2 - 2; index++)
        {
            lowerLimit = empiricalValue[index, 1];
            upperLimit = empiricalValue[index + 1, 1];
            lowerPressure = empiricalValue[index, 0];
            upperPressure = empiricalValue[index + 1, 0];

            if (targetDistance == lowerLimit)
            {
                return lowerPressure;
            }
            else if (targetDistance == upperLimit)
            {
                return upperPressure;
            } else if ( targetDistance > lowerLimit && targetDistance < upperLimit)
            {
                return (targetDistance - lowerLimit) / (upperLimit - lowerLimit) * (upperPressure - lowerPressure) + lowerPressure;
                //return 0.5f * (lowerPressure + upperPressure);
            }
        }

        Debug.LogError("No ideal pressure was found....");
        return 0.0f;
    }

    // a function that calculate the position of the final stage depending on the position of the start position and total tasks number
    public Vector3 GetFinalStagePosition(Vector3 startStagePosition, int finalTaskNo)
    {
        Vector3 finalPosition = startStagePosition;
        if (finalTaskNo < 0 || finalTaskNo >= tasksOrders.Length)
        {
            Debug.LogError("finalTaskNo is invalid...");
        }
        else
        {
            for (int i = 0; i <= finalTaskNo; i++)
            {
                finalPosition += GetNextJumpDirectionVector3(i) * GetEmpiricalDistance(i);
            }
        }
        return finalPosition;
    }
}

public enum JumpDirection
{
    LEFT,
    RIGHT,
    FRONT
}

