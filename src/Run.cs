using System;

namespace src {
    interface IRun {
        float speed { get; set; }

        void RobotRun();
    }
}