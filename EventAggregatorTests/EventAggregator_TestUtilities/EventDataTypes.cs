// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Tests.Events
{
    public class WindowData: GloballyIdentifiableTestUtil
    {
        public WindowData(string windowName, int windowHandle, string ownerName) 
        { WindowName = windowName; WindowHandle = windowHandle; OwnerName = ownerName; }
        public string WindowName { get; protected set; }
        public int WindowHandle { get; protected set; }
        public string OwnerName { get; protected set; }
        public override string ToString()
        {
            return $"{GetType().Name}: OID={ObjectId}, Windowname={WindowName}, WindowHandle={WindowHandle}, OwnerName={OwnerName}";
        }
    }

    public class CityData: GloballyIdentifiableTestUtil
    {
        public CityData(string name, int inhabitants) 
        { Name = name; Inhabitants = inhabitants; }
        public string Name { get; protected set; }
        public int Inhabitants { get; protected set; }
        public override string ToString()
        {
            return $"{GetType().Name}: OID={ObjectId}, Name={Name}, Inhabitants={Inhabitants}";
        }
    }


    public class CityDataExtended : CityData
    {
        public CityDataExtended(string name, int inhabitants, double rating) : base(name, inhabitants)
        { Rating = rating; }
        public double Rating { get; protected set; }
        public override string ToString()
        {
            return $"{GetType().Name}: OID={ObjectId}, Name={Name}, Inhabitants={Inhabitants}, Rating={Rating}";
        }
    }

}
