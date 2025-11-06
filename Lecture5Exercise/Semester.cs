using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture5Exercise
{
    enum Season
    {
        Spring,
        Summer,
        Fall,
        Winter
    }
    internal class Semester
    {
        public DateTime startDate;
        public int duration; // number of weeks
        public Season season;

        public Semester()
        {
            startDate = DateTime.Now;
            duration = 16; // Default to 16 weeks
            season = Season.Fall; // Default to Fall semester
        }

        public Semester(DateTime startDate, int duration, Season season)
        {
            this.startDate = startDate;
            this.duration = duration;
            this.season = season;
        }
    }
}
