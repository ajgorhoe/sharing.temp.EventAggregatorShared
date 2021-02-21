// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Lib.Events
{
    
    public delegate bool NotificationFilterDelegate<TSender, TEventArgs, TFilterData>(TSender sender, TEventArgs eventArgs, TFilterData filterData)
        where TSender: class
        where TFilterData: class;

    public delegate bool NotificationFilterDelegate<TEventArgs, TFilterData>(object sender, TEventArgs eventArgs, TFilterData filterData)
        where TFilterData : class;

    public delegate bool NotificationFilterDelegate<TEventArgs>(object sender, TEventArgs eventArgs, object filterData);

}
