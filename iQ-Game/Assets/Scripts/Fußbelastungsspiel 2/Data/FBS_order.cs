using Score;
using System.Collections.Generic;
using UnityEngine;

public class FbsFootOrder
{
    public FootRegions FootRegion { get; set; }
    public PressureLevels FootPressure { get; set; }
    public float ZeroPreThreshold { get; set; }
    public float MinPreThreshold { get; set; }
    public float MaxPreThreshold { get; set; }
    public bool Reacted { get; set; }
    public float ReactionTime { get; set; }
    public float ErrorTime { get; set; }
    public bool Released { get; set; }
    public float ReleaseTime { get; set; }


    public FbsFootOrder(FootRegions fr, PressureLevels fp, float zeroP, float minP, float maxP)
    {
        this.FootRegion = fr;
        this.FootPressure = fp;
        this.ZeroPreThreshold = zeroP;
        this.MinPreThreshold = minP;
        this.MaxPreThreshold = maxP;

        this.Reacted = false;
        this.Released = false;

        this.ReactionTime = 0.0f;
        this.ErrorTime = 0.0f;
        this.ReleaseTime = 0.0f;
    }

    public bool WasReacted(float pre)
    {
        if (this.FootRegion == FootRegions.empty || this.FootPressure == PressureLevels.empty)
        {
            return true;
        }

        this.Reacted = ( pre >= MinPreThreshold && pre <= MaxPreThreshold );
        this.ReactionTime += Time.deltaTime;
        return this.Reacted;

        //if (this.Reacted)
        //{
        //    return true;
        //}
        //else
        //{
        //    this.Reacted = pre > MinPreThreshold;
        //    this.ReactionTime += Time.deltaTime;
        //    return this.Reacted;
        //}
    }

    public bool PreOutOfRange(float pre)
    {
        if (this.FootRegion == FootRegions.empty || this.FootPressure == PressureLevels.empty)
        {
            return false;
        }

        if (pre < MinPreThreshold || pre > MaxPreThreshold)
        {
            this.ErrorTime += Time.deltaTime;
            return true;
        }
        return false;
    }

    public bool WasReleased(float pre)
    {
        if (this.FootRegion == FootRegions.empty || this.FootPressure == PressureLevels.empty)
        {
            return true;
        }

        if (this.Released)
        {
            return true;
        }
        else
        {
            this.Released = pre < MinPreThreshold;
            this.ReleaseTime += Time.deltaTime;
            return this.Released;
        }
    }


    public string provideFootRegionString()
    {
        switch (this.FootRegion)
        {
            case FootRegions.lf:
                return "LV";
            case FootRegions.lb:
                return "LH";
            case FootRegions.rf:
                return "RV";
            case FootRegions.rb:
                return "RH";
            case FootRegions.empty:
                return "empty";
            default:
                return "Wrong";
        }
    }

    public int provideFootPressureInt()
    {
        switch (this.FootPressure)
        {
            case PressureLevels.low:
                return 1;
            case PressureLevels.middle:
                return 2;
            case PressureLevels.high:
                return 3;
            case PressureLevels.empty:
                return 0;
            default:
                return 1;
        }
    }
}

public class FbsFeetOrder
{
    public int TaskNum { get; set; }
    public FbsFootOrder LeftFootOrder { get; set; }
    public FbsFootOrder RightFootOrder { get; set; }
    public bool Reacted { get; set; }
    public float ReactionTime { get; set; }
    public bool Executed { get; set; }
    public bool OutOfRange { get; set; }
    public float ExecutionTime { get; set; }
    public float ErrorTime { get; set; }
    public bool Released { get; set; }
    public float ReleaseTime { get; set; }
    public bool Succeed { get; set; }
    private IFbsTaskOrderCallback orderCallback;

    public FbsFeetOrder(int taskNum, FbsFootOrder leftFootOrder, FbsFootOrder rightFootOrder)
    {
        this.TaskNum = taskNum;
        this.LeftFootOrder = leftFootOrder;
        this.RightFootOrder = rightFootOrder;

        this.Reacted = false;
        this.ReactionTime = 0.0f;
        this.Executed = false;
        this.ExecutionTime = 0.0f;
        this.ErrorTime = 0.0f;
        this.Released = false;
        this.ReleaseTime = 0.0f;
        this.Succeed = false;
    }

    public void SetOrderCallback(IFbsTaskOrderCallback callback)
    {
        this.orderCallback = callback;
    }


    public string provideOrderType()
    {
        string type = string.Empty;
        if (LeftFootOrder.FootRegion != FootRegions.empty && RightFootOrder.FootRegion != FootRegions.empty)
        {
            type = LeftFootOrder.provideFootRegionString() + "_" + RightFootOrder.provideFootRegionString();
        }
        else if (RightFootOrder.FootRegion == FootRegions.empty)
        {
            type = LeftFootOrder.provideFootRegionString();
        }
        else if (LeftFootOrder.FootRegion == FootRegions.empty)
        {
            type = RightFootOrder.provideFootRegionString();
        }
        else
        {
            //Debug.LogError("foot region is wrong!");
        }
        return type;
    }

    public bool WasReacted(float preLeft, float preRight)
    {
        if (this.Reacted)
        {
            return true;
        }
        else
        {
            this.Reacted = LeftFootOrder.WasReacted(preLeft) && RightFootOrder.WasReacted(preRight);
            this.ReactionTime += Time.deltaTime;
            if (this.Reacted && this.orderCallback != null)
            {
                orderCallback.OnReactionPhaseFinished();
            }
            return this.Reacted;
        }
    }

    public bool WasExecuted(float preLeft, float preRight)
    {
        if (this.Executed)
        {
            return true;
        }
        else
        {
            if (this.ExecutionTime > FbsConsts.TASK_EXECUTION_DURATION)
            {
                this.Executed = true;
            }
            else
            {
                this.ExecutionTime += Time.deltaTime;

                if (LeftFootOrder.PreOutOfRange(preLeft) || RightFootOrder.PreOutOfRange(preRight))
                {
                    this.ErrorTime += Time.deltaTime;
                    this.OutOfRange = true;
                }
                else
                {
                    this.OutOfRange = false;
                }
            }

            if (this.Executed && this.orderCallback != null)
            {
                this.Succeed = this.ReactionTime < FbsConsts.THRESHOLD_MAX_REACTION_TIME && this.ErrorTime < FbsConsts.THRESHOLD_MAX_ERROR_TIME;
                orderCallback.OnExecutionPhaseFinished();
            }
            return this.Executed;
        }
    }

    public bool WasReleased(float preLeft, float preRight)
    {
        if (this.Released)
        {
            return true;
        }

        //if (this.ReleaseTime > FbsConsts.RELEASE_DURATION)
        //{
        //    if (this.orderCallback != null)
        //    {
        //        orderCallback.OnReleasePhaseFinshed();
        //    }
        //    return true;
        //}

        this.Released = LeftFootOrder.WasReleased(preLeft) && RightFootOrder.WasReleased(preRight);
        this.ReleaseTime += Time.deltaTime;
        if (this.Released && this.orderCallback != null)
        {
            orderCallback.OnReleasePhaseFinshed();
        }
        return this.Released;
    }

    public void SkipRelease()
    {
        this.Released = true;
        LeftFootOrder.Released = true;
        RightFootOrder.Released = true;
        if (this.orderCallback != null)
        {
            orderCallback.OnReleasePhaseFinshed();
        }
    }

    public bool WasSucceed()
    {
        Debug.Log("Reaction time: "+ this.ReactionTime + " error time: " + this.ErrorTime + " succeed? " + this.Succeed);
        return this.Succeed;
    }
}



/// <summary>
/// A class to provide the pressure requirements of the task (order information)
/// </summary>
public class FbsTaskOrderProvider
{
    private const float PRE_RANGE_MAX = 4096.0f; // the max value of the pressure range
    private const float PRE_RANGE_MIN = 1000.0f; // the min value of the pressure range
    private const float TARGET_PRE_WIDTH = 1.0f; // the width of the target pressure level, max. value is 1.0f, which means the whole range
    private const float LOW_PRE_RANGE_MAX = (PRE_RANGE_MAX - PRE_RANGE_MIN) / 2.0f + PRE_RANGE_MIN; // the max value of the low level pressure
    private const float LOW_PRE_RANGE_MIN = LOW_PRE_RANGE_MAX - (PRE_RANGE_MAX - PRE_RANGE_MIN) / 2.0f * TARGET_PRE_WIDTH; // the min value of of the low level pressure
    private const float HIGH_PRE_RANGE_MAX = PRE_RANGE_MAX; // the max value of the high level pressure
    private const float HIGH_PRE_RANGE_MIN = PRE_RANGE_MAX - (PRE_RANGE_MAX - PRE_RANGE_MIN) / 2.0f * TARGET_PRE_WIDTH; // the min value of of the high level pressure

    public List<FbsFeetOrder> Orders { get; set; }
    //private int[] ShortLevelOrdersNums = new int[12] { 1, 2, 3, 4, 5, 6, 9, 10, 11, 12, 13, 14 };
    //private int[] MiddleLevelOrdersNums = new int[16] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
    //private int[] LongLevelOrdersNums = new int[20] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
    //private int[] ExtraLevelOrdersNums = new int[24] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24 };

    /// <summary>
    /// Contructer of the FBS_OrdersProvider, it build 24 task requirements into a list
    /// </summary>
    /// <param name="zeroBalanceData"> zero pressure value </param>
    public FbsTaskOrderProvider(ZeroPressure zeroBalanceData, Game.Level level)
    {
        if (Orders == null || Orders.Count > 0)
        {
            Orders = new List<FbsFeetOrder>();
        }

        if (level == Game.Level.shortV)
        {
            //1. create the orders for short level game , 12 tasks
            //order 1
            FbsFootOrder leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            FbsFootOrder rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            FbsFeetOrder feetOrder = new FbsFeetOrder(1, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 2
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(2, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 3
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(3, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 4
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(4, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 5
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(5, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 6
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(6, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

            //order 9
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(9, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 10
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(10, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 11
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(11, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 12
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(12, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 13
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(13, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 14
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(14, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
        }
        else if (level == Game.Level.middleV)
        {//1. create the orders for middle level game , 16 tasks
            //order 1
            FbsFootOrder leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            FbsFootOrder rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            FbsFeetOrder feetOrder = new FbsFeetOrder(1, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 2
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(2, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 3
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(3, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 4
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(4, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 5
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(5, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 6
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(6, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 7
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(7, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 8
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(8, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

            //order 9
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(9, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 10
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(10, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 11
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(11, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 12
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(12, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 13
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(13, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 14
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(14, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 15
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(15, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 16
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(16, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
        }
        else if (level == Game.Level.longV)
        {
            //1. create the orders for long level game, 20 tasks
            //order 1
            FbsFootOrder leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            FbsFootOrder rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            FbsFeetOrder feetOrder = new FbsFeetOrder(1, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 2
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(2, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 3
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(3, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 4
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(4, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 5
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(5, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 6
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(6, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 7
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(7, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 8
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(8, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

            //order 9
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(9, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 10
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(10, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 11
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(11, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 12
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(12, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 13
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(13, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 14
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(14, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 15
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(15, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 16
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(16, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

            //order 17
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(17, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 18
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(18, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 19
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(19, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 20
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(20, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

        }
        else
        {
            //1. create the orders for extra long level game, 24 tasks
            //order 1
            FbsFootOrder leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            FbsFootOrder rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            FbsFeetOrder feetOrder = new FbsFeetOrder(1, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 2
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(2, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 3
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(3, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 4
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(4, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 5
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(5, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 6
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(6, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 7
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(7, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 8
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(8, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

            //order 9
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(9, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 10
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            feetOrder = new FbsFeetOrder(10, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 11
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(11, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 12
            leftFootOrder = new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(12, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 13
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(13, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 14
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(14, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 15
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(15, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 16
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(16, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);

            //order 17
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(17, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 18
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.LeftHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(18, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 19
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(19, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 20
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.RightForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(20, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 21
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(21, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 22
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.middle, zeroBalanceData.RightHeel, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.low, zeroBalanceData.LeftForefoot, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(22, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 23
            leftFootOrder = new FbsFootOrder(FootRegions.lb, PressureLevels.low, zeroBalanceData.LeftHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rf, PressureLevels.middle, zeroBalanceData.RightForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(23, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
            //order 24
            leftFootOrder = new FbsFootOrder(FootRegions.lf, PressureLevels.middle, zeroBalanceData.LeftForefoot, HIGH_PRE_RANGE_MIN, HIGH_PRE_RANGE_MAX);
            rightFootOrder = new FbsFootOrder(FootRegions.rb, PressureLevels.low, zeroBalanceData.RightHeel, LOW_PRE_RANGE_MIN, LOW_PRE_RANGE_MAX);
            feetOrder = new FbsFeetOrder(24, leftFootOrder, rightFootOrder);
            Orders.Add(feetOrder);
        }      
    }

    /// <summary>
    /// A method to provide the task requirements (FbsFeetOrder) according to the providede task number and game level
    /// </summary>
    /// <param name="taskNum">the order number of the task </param>
    /// <param name="gameLevel">the game level pointing to the count of the tasks </param>
    /// <returns></returns>
    public FbsFeetOrder provideOrder(int taskNum, Game.Level gameLevel)
    {
        if ((taskNum - 1) >= 0 && (taskNum - 1) < Orders.Count)
        {
            return Orders[taskNum - 1];
        } else
        {
            Debug.LogError("invalid task number " + taskNum + " by getting the task order ");
            return null;
        }




        //int orderNum = 0;
        //switch (gameLevel)
        //{
        //    case Game.Level.shortV:
        //        if ((taskNum - 1) >= 0 && (taskNum - 1) < ShortLevelOrdersNums.Length)
        //        {
        //            orderNum = ShortLevelOrdersNums[taskNum - 1];
        //        }
        //        else
        //        {
        //            //Debug.LogError("task num : " + taskNum + " has no related order in short level orders library.");
        //        }
        //        break;
        //    case Game.Level.middleV:
        //        if ((taskNum - 1) >= 0 && (taskNum - 1) < MiddleLevelOrdersNums.Length)
        //        {
        //            orderNum = MiddleLevelOrdersNums[taskNum - 1];
        //        }
        //        else
        //        {
        //            //Debug.LogError("task num : " + taskNum + " has no related order in middle level orders library.");
        //        }
        //        break;
        //    case Game.Level.longV:
        //        if ((taskNum - 1) >= 0 && (taskNum - 1) < LongLevelOrdersNums.Length)
        //        {
        //            orderNum = LongLevelOrdersNums[taskNum - 1];
        //        }
        //        else
        //        {
        //            //Debug.LogError("task num : " + taskNum + " has no related order in long level orders library.");
        //        }
        //        break;
        //    case Game.Level.extraV:
        //        if ((taskNum - 1) >= 0 && (taskNum - 1) < ExtraLevelOrdersNums.Length)
        //        {
        //            orderNum = ExtraLevelOrdersNums[taskNum - 1];
        //        }
        //        else
        //        {
        //            //Debug.LogError("task num : " + taskNum + " has no related order in extra level orders library.");
        //        }
        //        break;
        //    default: break;
        //}
        //////Debug.Log("return an order num :" + orderNum);
        //return Orders[orderNum - 1];
    }

    public List<FbsTaskSummary> provideScoreData(Game.Level gameLevel, string testId)
    {
        int activeTasks = 12;
        switch (gameLevel)
        {
            case Game.Level.shortV:
                activeTasks = 12;
                break;
            case Game.Level.middleV:
                activeTasks = 16;
                break;
            case Game.Level.longV:
                activeTasks = 20;
                break;
            case Game.Level.extraV:
                activeTasks = 24;
                break;
        }
        List<FbsTaskSummary> taskSummaries = new List<FbsTaskSummary>();

        for (int i = 0; i < activeTasks; i++)
        {
            FbsFeetOrder fbsFeetOrder = Orders[i];
            FbsTaskSummary summary = new FbsTaskSummary(testId, fbsFeetOrder);
            taskSummaries.Add(summary);
        }

        return taskSummaries;

    }
}


public enum FootRegions
{
    lf,
    lb,
    rf,
    rb,
    empty
}

public enum PressureLevels
{
    low,
    middle,
    high,
    empty
}

public interface IFbsTaskOrderCallback
{
    void OnReactionPhaseFinished();
    void OnExecutionPhaseFinished();
    void OnReleasePhaseFinshed();
}
