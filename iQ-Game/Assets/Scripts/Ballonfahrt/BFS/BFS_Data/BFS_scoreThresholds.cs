namespace Score
{
    public class BFS_scoreThresholds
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

        public int LearningAbilitysThresholdGreen { get; set; }
        public int LearningAbilitysThresholdYellow { get; set; }
        public int LearningAbilitysThresholdRed { get; set; }





        public BFS_scoreThresholds()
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

            this.LearningAbilitysThresholdGreen = 1;
            this.LearningAbilitysThresholdYellow = 2;
            this.LearningAbilitysThresholdRed = 3;
        }
        public BFS_scoreThresholds(Game.Level gameLevel)
        {
            this.LearningAbilitysThresholdGreen = 1;
            this.LearningAbilitysThresholdYellow = 2;
            this.LearningAbilitysThresholdRed = 3;

            switch (gameLevel)
            {
                case Game.Level.shortV:
                    this.LowPressureTasksRedThreshold = 0;
                    this.LowPressureTasksYellowThreshold = 1;
                    this.LowPressureTasksGreenThreshold = 3;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 1;
                    this.MiddlePressureTasksGreenThreshold = 3;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 0;
                    this.HighPressureTasksGreenThreshold = 0;
                    this.OneStarThreshold = 0;
                    this.TwoStarsThreshold = 1;
                    this.ThreeStarsThreshold = 2;
                    this.FourStarsThreshold = 4;
                    this.FiveStarsThreshold = 6;
                    break;
                case Game.Level.middleV:
                    this.LowPressureTasksRedThreshold = 2;
                    this.LowPressureTasksYellowThreshold = 4;
                    this.LowPressureTasksGreenThreshold = 6;
                    this.MiddlePressureTasksRedThreshold = 0;
                    this.MiddlePressureTasksYellowThreshold = 2;
                    this.MiddlePressureTasksGreenThreshold = 4;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 1;
                    this.HighPressureTasksGreenThreshold = 2;
                    this.OneStarThreshold = 0;
                    this.TwoStarsThreshold = 3;
                    this.ThreeStarsThreshold = 6;
                    this.FourStarsThreshold = 9;
                    this.FiveStarsThreshold = 12;
                    break;
                case Game.Level.longV:
                    this.LowPressureTasksRedThreshold = 4;
                    this.LowPressureTasksYellowThreshold = 8;
                    this.LowPressureTasksGreenThreshold = 12;
                    this.MiddlePressureTasksRedThreshold = 2;
                    this.MiddlePressureTasksYellowThreshold = 5;
                    this.MiddlePressureTasksGreenThreshold = 8;
                    this.HighPressureTasksRedThreshold = 0;
                    this.HighPressureTasksYellowThreshold = 2;
                    this.HighPressureTasksGreenThreshold = 4;
                    this.OneStarThreshold = 0;
                    this.TwoStarsThreshold = 6;
                    this.ThreeStarsThreshold = 12;
                    this.FourStarsThreshold = 18;
                    this.FiveStarsThreshold = 24;
                    break;
                case Game.Level.extraV:
                    this.LowPressureTasksRedThreshold = 6;
                    this.LowPressureTasksYellowThreshold = 12;
                    this.LowPressureTasksGreenThreshold = 18;
                    this.MiddlePressureTasksRedThreshold = 4;
                    this.MiddlePressureTasksYellowThreshold = 8;
                    this.MiddlePressureTasksGreenThreshold = 12;
                    this.HighPressureTasksRedThreshold = 2;
                    this.HighPressureTasksYellowThreshold = 4;
                    this.HighPressureTasksGreenThreshold = 6;
                    this.OneStarThreshold = 0;
                    this.TwoStarsThreshold = 9;
                    this.ThreeStarsThreshold = 18;
                    this.FourStarsThreshold = 27;
                    this.FiveStarsThreshold = 36;
                    break;
                default:
                    break;

            }
        }
    }
}

