// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Tests.Events
{
    public class CityFilterData: GloballyIdentifiableTestUtil
    {
        public CityFilterData(int minInhabitants = 0, int maxInhabitants = 50000000, double minRating = 0.0, double maxRating = 10.0)
        {
            MinInhabitants = minInhabitants;
            MaxInhabitants = maxInhabitants;
            MinRating = minRating;
            MaxRating = maxRating;
        }
        public int MinInhabitants { get; set; }
        public int MaxInhabitants { get; set; }
        public double MinRating { get; set; }
        public double MaxRating { get; set; }
        public override string ToString()
        {
            return $"{GetType().Name}: OID={ObjectId}, Inhabitants range = {MinInhabitants}-{MaxInhabitants}, Rating range = {MinRating}-{MaxRating}.";
        }
    }
}
