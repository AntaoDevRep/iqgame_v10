namespace Score
{
    public class AFS_scoreThresholds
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

        public int OneStarThreshold { get; set; }
        public int TwoStarsThreshold { get; set; }
        public int ThreeStarsThreshold { get; set; }
        public int FourStarsThreshold { get; set; }
        public int FiveStarsThreshold { get; set; }


        public AFS_scoreThresholds()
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

            this.OneStarThreshold = 0;
            this.TwoStarsThreshold = 0;
            this.ThreeStarsThreshold = 0;
            this.FourStarsThreshold = 0;
            this.FiveStarsThreshold = 0;
        }
        public AFS_scoreThresholds(Game.Level gameLevel)
        {
            switch (gameLevel)
            {
                case Game.Level.shortV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 0;
                    this.LowPressureTasksGreenThreshold = 1;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 1;
                    this.MiddlePressureTasksGreenThreshold = 2;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 1;
                    this.HighPressureTasksGreenThreshold = 2;
                    this.OneStarThreshold = 2;
                    this.TwoStarsThreshold = 4;
                    this.ThreeStarsThreshold = 6;
                    this.FourStarsThreshold = 8;
                    this.FiveStarsThreshold = 10;
                    break;
                case Game.Level.middleV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 1;
                    this.LowPressureTasksGreenThreshold = 2;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 1;
                    this.MiddlePressureTasksGreenThreshold = 2;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 1;
                    this.HighPressureTasksGreenThreshold = 3;
                    this.OneStarThreshold = 2;
                    this.TwoStarsThreshold = 5;
                    this.ThreeStarsThreshold = 8;
                    this.FourStarsThreshold = 11;
                    this.FiveStarsThreshold = 14;
                    break;
                case Game.Level.longV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 1;
                    this.LowPressureTasksGreenThreshold = 3;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 1;
                    this.MiddlePressureTasksGreenThreshold = 3;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 1;
                    this.HighPressureTasksGreenThreshold = 3;
                    this.OneStarThreshold = 2;
                    this.TwoStarsThreshold = 6;
                    this.ThreeStarsThreshold = 10;
                    this.FourStarsThreshold = 14;
                    this.FiveStarsThreshold = 18;
                    break;
                case Game.Level.extraV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 1;
                    this.LowPressureTasksGreenThreshold = 3;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 2;
                    this.MiddlePressureTasksGreenThreshold = 4;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 2;
                    this.HighPressureTasksGreenThreshold = 4;
                    this.OneStarThreshold = 2;
                    this.TwoStarsThreshold = 7;
                    this.ThreeStarsThreshold = 12;
                    this.FourStarsThreshold = 17;
                    this.FiveStarsThreshold = 22;
                    break;
                default:
                    break;

            }
        }
    }
}

