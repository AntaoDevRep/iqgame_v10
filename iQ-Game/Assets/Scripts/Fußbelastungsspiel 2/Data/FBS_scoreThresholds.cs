namespace Score
{
    public class FBS_scoreThresholds
    {
        public int LowPressureTasksRedThreshold { get; set; }
        public int LowPressureTasksYellowThreshold { get; set; }
        public int LowPressureTasksGreenThreshold { get; set; }

        public int MiddlePressureTasksRedThreshold { get; set; }
        public int MiddlePressureTasksYellowThreshold { get; set; }
        public int MiddlePressureTasksGreenThreshold { get; set; }


        public int HighPressureTasksRedThreshold { get; set; }
        public int HighPressureTasksYellowThreshold { get; set; }
        public int HighPressureTasksGreenThreshold { get; set; }

        public int lFrFCoordinationRedThreshold { get; set; }
        public int lFrFCoordinationYellowThreshold { get; set; }
        public int lFrFCoordinationGreenThreshold { get; set; }

        public int lBrBCoordinationRedThreshold { get; set; }
        public int lBrBCoordinationYellowThreshold { get; set; }
        public int lBrBCoordinationGreenThreshold { get; set; }

        public int lBrFCoordinationRedThreshold { get; set; }
        public int lBrFCoordinationYellowThreshold { get; set; }
        public int lBrFCoordinationGreenThreshold { get; set; }

        public int lFrBCoordinationRedThreshold { get; set; }
        public int lFrBCoordinationYellowThreshold { get; set; }
        public int lFrBCoordinationGreenThreshold { get; set; }


        public int OneStarThreshold { get; set; }
        public int TwoStarsThreshold { get; set; }
        public int ThreeStarsThreshold { get; set; }
        public int FourStarsThreshold { get; set; }
        public int FiveStarsThreshold { get; set; }


        public FBS_scoreThresholds()
        {
            this.LowPressureTasksRedThreshold = 0;
            this.LowPressureTasksYellowThreshold = 0;
            this.LowPressureTasksGreenThreshold = 0;
            this.MiddlePressureTasksRedThreshold = 0;
            this.MiddlePressureTasksYellowThreshold = 0;
            this.MiddlePressureTasksGreenThreshold = 0;
            this.HighPressureTasksRedThreshold = 0;
            this.HighPressureTasksYellowThreshold = 0;
            this.HighPressureTasksGreenThreshold = 0;

            this.lFrFCoordinationRedThreshold = 0;
            this.lFrFCoordinationYellowThreshold = 0;
            this.lFrFCoordinationGreenThreshold = 0;
            this.lBrBCoordinationRedThreshold = 0;
            this.lBrBCoordinationYellowThreshold = 0;
            this.lBrBCoordinationGreenThreshold = 0;
            this.lBrFCoordinationRedThreshold = 0;
            this.lBrFCoordinationYellowThreshold = 0;
            this.lBrFCoordinationGreenThreshold = 0;
            this.lFrBCoordinationRedThreshold = 0;
            this.lFrBCoordinationYellowThreshold = 0;
            this.lFrBCoordinationGreenThreshold = 0;

            this.OneStarThreshold = 0;
            this.TwoStarsThreshold = 0;
            this.ThreeStarsThreshold = 0;
            this.FourStarsThreshold = 0;
            this.FiveStarsThreshold = 0;
        }
        public FBS_scoreThresholds(Game.Level gameLevel)
        {
            switch (gameLevel)
            {
                case Game.Level.shortV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 1;
                    this.LowPressureTasksGreenThreshold = 2;

                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 1;
                    this.MiddlePressureTasksGreenThreshold = 2;

                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 1;
                    this.HighPressureTasksGreenThreshold = 2;

                    this.lFrFCoordinationRedThreshold = 0;
                    this.lFrFCoordinationYellowThreshold = 1;
                    this.lFrFCoordinationGreenThreshold = 2;
                    this.lBrBCoordinationRedThreshold = 0;
                    this.lBrBCoordinationYellowThreshold = 1;
                    this.lBrBCoordinationGreenThreshold = 2;
                    this.lBrFCoordinationRedThreshold = -1; //-1 means no result of this option
                    this.lBrFCoordinationYellowThreshold = -1;
                    this.lBrFCoordinationGreenThreshold = -1;
                    this.lFrBCoordinationRedThreshold = -1;
                    this.lFrBCoordinationYellowThreshold = -1;
                    this.lFrBCoordinationGreenThreshold = -1;

                    this.OneStarThreshold = 1;
                    this.TwoStarsThreshold = 3;
                    this.ThreeStarsThreshold = 6;
                    this.FourStarsThreshold = 9;
                    this.FiveStarsThreshold = 12;
                    break;
                case Game.Level.middleV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 1;
                    this.LowPressureTasksGreenThreshold = 3;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 1;
                    this.MiddlePressureTasksGreenThreshold = 3;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 1;
                    this.HighPressureTasksGreenThreshold = 3;

                    this.lFrFCoordinationRedThreshold = 0;
                    this.lFrFCoordinationYellowThreshold = 1;
                    this.lFrFCoordinationGreenThreshold = 2;
                    this.lBrBCoordinationRedThreshold = 0;
                    this.lBrBCoordinationYellowThreshold = 1;
                    this.lBrBCoordinationGreenThreshold = 2;
                    this.lBrFCoordinationRedThreshold = 0;
                    this.lBrFCoordinationYellowThreshold = 1;
                    this.lBrFCoordinationGreenThreshold = 2;
                    this.lFrBCoordinationRedThreshold = 0;
                    this.lFrBCoordinationYellowThreshold = 1;
                    this.lFrBCoordinationGreenThreshold = 2;

                    this.OneStarThreshold = 2;
                    this.TwoStarsThreshold = 4;
                    this.ThreeStarsThreshold = 8;
                    this.FourStarsThreshold = 12;
                    this.FiveStarsThreshold = 16;
                    break;
                case Game.Level.longV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 2;
                    this.LowPressureTasksGreenThreshold = 4;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 2;
                    this.MiddlePressureTasksGreenThreshold = 4;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 2;
                    this.HighPressureTasksGreenThreshold = 4;

                    this.lFrFCoordinationRedThreshold = 0;
                    this.lFrFCoordinationYellowThreshold = 2;
                    this.lFrFCoordinationGreenThreshold = 4;
                    this.lBrBCoordinationRedThreshold = 0;
                    this.lBrBCoordinationYellowThreshold = 2;
                    this.lBrBCoordinationGreenThreshold = 4;
                    this.lBrFCoordinationRedThreshold = 0;
                    this.lBrFCoordinationYellowThreshold = 1;
                    this.lBrFCoordinationGreenThreshold = 2;
                    this.lFrBCoordinationRedThreshold = 0;
                    this.lFrBCoordinationYellowThreshold = 1;
                    this.lFrBCoordinationGreenThreshold = 2;

                    this.OneStarThreshold = 3;
                    this.TwoStarsThreshold = 5;
                    this.ThreeStarsThreshold = 10;
                    this.FourStarsThreshold = 15;
                    this.FiveStarsThreshold = 20;
                    break;
                case Game.Level.extraV:
                    this.LowPressureTasksRedThreshold = 1;
                    this.LowPressureTasksYellowThreshold = 3;
                    this.LowPressureTasksGreenThreshold = 5;
                    this.MiddlePressureTasksRedThreshold = 1;
                    this.MiddlePressureTasksYellowThreshold = 3;
                    this.MiddlePressureTasksGreenThreshold = 5;
                    this.HighPressureTasksRedThreshold = 1;
                    this.HighPressureTasksYellowThreshold = 3;
                    this.HighPressureTasksGreenThreshold = 5;

                    this.lFrFCoordinationRedThreshold = 0;
                    this.lFrFCoordinationYellowThreshold = 2;
                    this.lFrFCoordinationGreenThreshold = 4;
                    this.lBrBCoordinationRedThreshold = 0;
                    this.lBrBCoordinationYellowThreshold = 2;
                    this.lBrBCoordinationGreenThreshold = 4;
                    this.lBrFCoordinationRedThreshold = 0;
                    this.lBrFCoordinationYellowThreshold = 2;
                    this.lBrFCoordinationGreenThreshold = 4;
                    this.lFrBCoordinationRedThreshold = 0;
                    this.lFrBCoordinationYellowThreshold = 2;
                    this.lFrBCoordinationGreenThreshold = 4;

                    this.OneStarThreshold = 3;
                    this.TwoStarsThreshold = 6;
                    this.ThreeStarsThreshold = 12;
                    this.FourStarsThreshold = 18;
                    this.FiveStarsThreshold = 24;
                    break;
                default:
                    break;

            }
        }
    }
}

